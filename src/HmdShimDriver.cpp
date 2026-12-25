// MIT License
//
// Copyright(c) 2025 Matthieu Bucchianeri
//
// Permission is hereby granted, free of charge, to any person obtaining a copy
// of this software and associated documentation files (the "Software"), to deal
// in the Software without restriction, including without limitation the rights
// to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
// copies of the Software, and to permit persons to whom the Software is
// furnished to do so, subject to the following conditions:
//
// The above copyright notice and this permission notice shall be included in all
// copies or substantial portions of the Software.
//
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
// IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
// FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
// AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
// LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
// OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
// SOFTWARE.

#include "pch.h"

#include "ShimDriverManager.h"
#include "DetourUtils.h"
#include "Tracing.h"

#include "SharedMemory.h"
#include "DepthWheel.h"
extern "C" IMAGE_DOS_HEADER __ImageBase;
namespace {
    // The per-user installer only registers the driver. Start its sibling helper
    // once the HMD has activated, without writing Steam's app configuration.
    void StartDashboard() noexcept {
        try {
            wchar_t module[32768]{};
            DWORD count=GetModuleFileNameW(reinterpret_cast<HMODULE>(&__ImageBase),module,32768);
            if (!count || count>=32768) return;
            auto folder=std::filesystem::path(module).parent_path();
            auto exe=folder / L"VRMouse.exe";
            PROCESS_INFORMATION proc{};
            STARTUPINFOW info{}; info.cb=sizeof(info);
            if (CreateProcessW(exe.c_str(),nullptr,nullptr,nullptr,FALSE,0,nullptr,folder.c_str(),&info,&proc)) {
                CloseHandle(proc.hThread); CloseHandle(proc.hProcess);
            } else DriverLog("Unable to start VR Mouse dashboard (%lu)", GetLastError());
        } catch(...) {DriverLog("Could not locate VR Mouse dashboard");}
    }
}

namespace {
    using namespace driver_shim;

    static constexpr std::chrono::milliseconds k_MinimumClickDuration{50};

    // The HmdShimDriver driver wraps another ITrackedDeviceServerDriver instance with the intent to override
    // properties and behaviors.
    struct HmdShimDriver : public IHmdShimDriver {
        HmdShimDriver(vr::ITrackedDeviceServerDriver* shimmedDevice) : m_shimmedDevice(shimmedDevice) {
            TraceLocalActivity(local);
            TraceLoggingWriteStart(local, "HmdShimDriver_Ctor");
            TraceLoggingWriteStop(local, "HmdShimDriver_Ctor");
        }

        vr::EVRInitError Activate(uint32_t unObjectId) override {
            TraceLocalActivity(local);
            TraceLoggingWriteStart(local, "HmdShimDriver_Activate", TLArg(unObjectId, "ObjectId"));

            // Activate the real device driver.
            const auto status = m_shimmedDevice->Activate(unObjectId);

            if (status != vr::VRInitError_None) return status; m_deviceIndex = unObjectId;

            const vr::PropertyContainerHandle_t container =
                vr::VRProperties()->TrackedDeviceToPropertyContainer(m_deviceIndex);

            vr::VRProperties()->SetStringProperty(
                container, vr::Prop_InputProfilePath_String, "{vrmouse}/input/vrmouse_hmd_profile.json");

            vr::VRDriverInput()->CreateBooleanComponent(container, "/input/system/click", &m_clickComponent);

            auto input=vr::VRDriverInput();
            const auto x=input->CreateScalarComponent(container,"/input/thumbstick/x",&m_x,vr::VRScalarType_Absolute,vr::VRScalarUnits_NormalizedTwoSided);
            const auto y=input->CreateScalarComponent(container,"/input/thumbstick/y",&m_y,vr::VRScalarType_Absolute,vr::VRScalarUnits_NormalizedTwoSided);
            const bool axisReady=x==vr::VRInputError_None && y==vr::VRInputError_None &&
                input->UpdateScalarComponent(m_x,0.f,0)==vr::VRInputError_None &&
                input->UpdateScalarComponent(m_y,0.f,0)==vr::VRInputError_None;
            DriverLog("Depth wheel axes x=%d y=%d ready=%d",int(x),int(y),int(axisReady));
            *m_sharedFileHandle.put() = CreateFileMapping(
                INVALID_HANDLE_VALUE, nullptr, PAGE_READWRITE, 0, sizeof(*m_sharedMemory), L"VRMouse.Input.v3");
            if (m_sharedFileHandle) {
                m_sharedMemory = (shared::SharedMemory*)MapViewOfFile(
                    m_sharedFileHandle.get(), FILE_MAP_READ | FILE_MAP_WRITE, 0, 0, sizeof(*m_sharedMemory));
                if (m_sharedMemory) {
                    memset(m_sharedMemory, 0, sizeof(*m_sharedMemory)); m_sharedMemory->wheelReady=axisReady; m_sharedMemory->driverPid=GetCurrentProcessId(); m_sharedMemory->driverHeartbeat=GetTickCount(); m_sharedMemory->mouseProtocol=0x564D0003;
                }
            }
            if (!m_sharedMemory) {
                DriverLog("Failed to create the shared memory: %d", GetLastError());
            }
            UpdateSettings();
            if (m_sharedMemory) StartDashboard();

            m_active = true;
            m_updateThread = std::thread(&HmdShimDriver::BackgroundThread, this);

            TraceLoggingWriteStop(local, "HmdShimDriver_Activate");

            return status;
        }

        void Deactivate() override {
            TraceLocalActivity(local);
            TraceLoggingWriteStart(local, "HmdShimDriver_Deactivate", TLArg(m_deviceIndex, "ObjectId"));

            if (m_active.exchange(false) && m_updateThread.joinable()) {
                m_updateThread.join();
            }

            if (m_sharedMemory) {
                m_sharedMemory->mouseProtocol=0; UnmapViewOfFile(m_sharedMemory);
                m_sharedMemory = nullptr;
            }
            if (m_sharedFileHandle) {
                m_sharedFileHandle.reset();
            }

            m_deviceIndex = vr::k_unTrackedDeviceIndexInvalid;

            m_shimmedDevice->Deactivate();

            DriverLog("Deactivated device shimmed with HmdShimDriver");

            TraceLoggingWriteStop(local, "HmdShimDriver_Deactivate");
        }

        void EnterStandby() override {
            m_shimmedDevice->EnterStandby();
        }

        void* GetComponent(const char* pchComponentNameAndVersion) override {
            return m_shimmedDevice->GetComponent(pchComponentNameAndVersion);
        }

        vr::DriverPose_t GetPose() override {
            return m_shimmedDevice->GetPose();
        }

        void DebugRequest(const char* pchRequest, char* pchResponseBuffer, uint32_t unResponseBufferSize) override {
            m_shimmedDevice->DebugRequest(pchRequest, pchResponseBuffer, unResponseBufferSize);
        }

        void UpdateSettings() override {
            // Optional keyboard navigation does not gate the mouse path.
            vr::EVRSettingsError err=vr::VRSettingsError_None;
            const float speed=vr::VRSettings()->GetFloat("driver_vrmouse","scroll_sensitivity",&err);
            const int percent=(err==vr::VRSettingsError_None && speed>=25 && speed<=200) ? int(speed+0.5f) : 100;
            if(m_speed.exchange(percent)!=percent) DriverLog("Wheel sensitivity %d percent",percent);
            const bool enabled = vr::VRSettings()->GetBool("driver_vrmouse","keyboard_enabled");
            const int key = vr::VRSettings()->GetInt32("driver_vrmouse","keyboard_click_key");
            m_keyboardKey.store(enabled && key>=0 && key<=255 ? key : -1);
        }

        void BackgroundThread() {
            TraceLocalActivity(local);
            TraceLoggingWriteStart(local, "HmdShimDriver_UpdateThread");

            DriverLog("Hello from HmdShimDriver::UpdateThread");
            SetThreadDescription(GetCurrentThread(), L"HmdShimDriver_UpdateThread");

            DepthWheel wheel; float lastY=0.f; unsigned lastPress = 0; while (true) {
                // Wait for the next time to update.
                {
                    TraceLocalActivity(sleep);
                    TraceLoggingWriteStart(sleep, "HmdShimDriver_UpdateThread_Sleep");

                    std::this_thread::sleep_for(std::chrono::milliseconds(5));

                    TraceLoggingWriteStop(sleep, "HmdShimDriver_UpdateThread_Sleep", TLArg(m_active.load(), "Active"));

                    if (!m_active) {
                        break;
                    }
                }

                if (m_sharedMemory) InterlockedExchange(&m_sharedMemory->driverHeartbeat, static_cast<LONG>(GetTickCount()));
                const int key=m_keyboardKey.load();
                const auto down=[](int vk){ return (GetAsyncKeyState(vk)&0x8000)!=0; };
                const bool keyDown = key<0 ? false : key==0 ? (down(VK_LWIN)||down(VK_RWIN)) :
                    (down(key) && !(key==VK_LCONTROL && down(VK_RMENU)));
                const bool keyboardPress = keyDown && !m_keyDown;
                m_keyDown=keyDown;
                // Hold the button for a minimum time to make sure SteamVR sees it.
                const auto now = std::chrono::steady_clock::now();
                const unsigned state = m_sharedMemory ? static_cast<unsigned>(InterlockedCompareExchange(&m_sharedMemory->mouseState,0,0)) : 0;
                const bool fresh = m_sharedMemory && (GetTickCount() - static_cast<DWORD>(m_sharedMemory->mouseHeartbeat)) < 2200;
                const bool mouseHeld = fresh && (state & 1u);
                if (m_sharedMemory && m_sharedMemory->wheelReady) {
                    const float y=wheel.step(GetTickCount(),static_cast<unsigned>(m_sharedMemory->wheelTotal),state,mouseHeld,m_speed.load());
                    if (lastY!=y) {
                        const auto result=vr::VRDriverInput()->UpdateScalarComponent(m_y,y,0);
                        if (result!=vr::VRInputError_None) {
                            DriverLog("Depth wheel update failed %d",int(result));
                            InterlockedExchange(&m_sharedMemory->wheelReady,0);
                        }
                        lastY=y;
                    }
                }
                const bool mousePress = fresh && (state >> 1) != lastPress;
                lastPress = state >> 1;
                if (mousePress || keyboardPress || (mouseHeld && !m_inClickEvent)) {
                    if (!m_inClickEvent) vr::VRDriverInput()->UpdateBooleanComponent(m_clickComponent, true, 0);
                    m_inClickEvent = true;
                    m_clickReleaseTime = now + k_MinimumClickDuration;
                } else if (m_inClickEvent && !mouseHeld && now >= m_clickReleaseTime) {
                    vr::VRDriverInput()->UpdateBooleanComponent(m_clickComponent, false, 0);
                    m_inClickEvent = false;
                }
            }

            DriverLog("Bye from HmdShimDriver::UpdateThread");

            TraceLoggingWriteStop(local, "HmdShimDriver_UpdateThread");
        }

        vr::ITrackedDeviceServerDriver* const m_shimmedDevice;
        vr::TrackedDeviceIndex_t m_deviceIndex = vr::k_unTrackedDeviceIndexInvalid;
        vr::VRInputComponentHandle_t m_clickComponent = vr::k_ulInvalidInputComponentHandle;
        vr::VRInputComponentHandle_t m_x=0,m_y=0;
        wil::unique_handle m_sharedFileHandle;
        shared::SharedMemory* m_sharedMemory = nullptr;
        std::atomic<bool> m_active = false;
        std::thread m_updateThread;
        std::atomic<int> m_speed{0};
        std::atomic<int> m_keyboardKey{-1};
        bool m_keyDown=false;
        bool m_inClickEvent = false;
        std::chrono::steady_clock::time_point m_clickReleaseTime = {};
    };
} // namespace

namespace driver_shim {
    IHmdShimDriver* CreateHmdShimDriver(vr::ITrackedDeviceServerDriver* shimmedDriver) {
        return new HmdShimDriver(shimmedDriver);
    }

} // namespace driver_shim





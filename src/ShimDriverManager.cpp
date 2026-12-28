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
#include "DeviceOwners.h"

#include "ShimDriverManager.h"
#include "DetourUtils.h"
#include "Tracing.h"

namespace {
    using namespace driver_shim;

    DeviceOwners<IHmdShimDriver, vr::k_unMaxTrackedDeviceCount> devices;

    DEFINE_DETOUR_FUNCTION(bool,
                           IVRServerDriverHost_TrackedDeviceAdded,
                           vr::IVRServerDriverHost* driverHost,
                           const char* pchDeviceSerialNumber,
                           vr::ETrackedDeviceClass eDeviceClass,
                           vr::ITrackedDeviceServerDriver* pDriver) {
        TraceLocalActivity(local);
        TraceLoggingWriteStart(local,
                               "IVRServerDriverHost_TrackedDeviceAdded",
                               TLArg(pchDeviceSerialNumber, "DeviceSerialNumber"),
                               TLArg((int)eDeviceClass, "DeviceClass"));

        auto submit = [&](vr::ITrackedDeviceServerDriver* device) {
            return original_IVRServerDriverHost_TrackedDeviceAdded(
                driverHost, pchDeviceSerialNumber, eDeviceClass, device);
        };
        const bool wrap = eDeviceClass == vr::TrackedDeviceClass_HMD && IsTargetDriver(_ReturnAddress());
        const bool status = wrap ? devices.add(CreateHmdShimDriver(pDriver), submit) : submit(pDriver);

        TraceLoggingWriteStop(local, "IVRServerDriverHost_TrackedDeviceAdded", TLArg(status, "Status"));

        return status;
    }

} // namespace

namespace driver_shim {

    void InstallShimDriverHook() {
        TraceLocalActivity(local);
        TraceLoggingWriteStart(local, "InstallShimDriverHook");

        DriverLog("Installing IVRServerDriverHost::TrackedDeviceAdded hook");

        // TODO: Consider hooking all flavors, though 006 is the most common it appears.
        vr::EVRInitError eError;
        DetourMethodAttach(vr::VRDriverContext()->GetGenericInterface("IVRServerDriverHost_006", &eError),
                           0 /* TrackedDeviceAdded() */,
                           hooked_IVRServerDriverHost_TrackedDeviceAdded,
                           original_IVRServerDriverHost_TrackedDeviceAdded);

        TraceLoggingWriteStop(local, "InstallShimDriverHook");
    }

    bool IsTargetDriver(void* returnAddress) {
#if 0
        HMODULE callerModule;
        if (GetModuleHandleExA(GET_MODULE_HANDLE_EX_FLAG_FROM_ADDRESS | GET_MODULE_HANDLE_EX_FLAG_UNCHANGED_REFCOUNT,
                               (LPCSTR)returnAddress,
                               &callerModule)) {
            return callerModule == GetModuleHandleA("driver_oculus.dll");
        }
        return false;
#else
        // Any driver.
        return true;
#endif
    }

    bool RemoveShimDriverHook() {
        auto& original=original_IVRServerDriverHost_TrackedDeviceAdded;
        if(original) {
            if(DetourTransactionBegin()!=NO_ERROR) return false;
            if(DetourUpdateThread(GetCurrentThread())!=NO_ERROR ||
               DetourDetach((PVOID*)&original, hooked_IVRServerDriverHost_TrackedDeviceAdded)!=NO_ERROR) {
                DetourTransactionAbort();
                return false;
            }
            if(DetourTransactionCommit()!=NO_ERROR) return false;
            original=nullptr;
        }
        devices.clear();
        return true;
    }

    std::shared_ptr<IHmdShimDriver> GetHmdShimDriver() {
        return devices.current();
    }

} // namespace driver_shim

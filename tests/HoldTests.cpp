#include <windows.h>
#include <chrono>
#include <cassert>
#include <cstdio>
#include "SharedMemory.h"
int presses=0,ups=0;
shared::SharedMemory data{},*m_sharedMemory=&data;
unsigned lastPress=0;
bool m_inClickEvent=false;
std::chrono::milliseconds m_clickReleaseTime{}, k_MinimumClickDuration{50};
#include <atomic>
std::atomic<int> m_keyboardKey{-1}; bool m_keyDown=false; int testKey=0; void tick(int t){std::chrono::milliseconds now{t};                if (m_sharedMemory) InterlockedExchange(&m_sharedMemory->driverHeartbeat, static_cast<LONG>(GetTickCount()));
                const int key=m_keyboardKey.load();
                const auto down=[](int vk){ return (testKey==vk)!=0; };
                const bool keyDown = key<0 ? false : key==0 ? (down(VK_LWIN)||down(VK_RWIN)) :
                    (down(key) && !(key==VK_LCONTROL && down(VK_RMENU)));
                const bool keyboardPress = keyDown && !m_keyDown;
                m_keyDown=keyDown;
                // Hold the button for a minimum time to make sure SteamVR sees it.
                
                const unsigned state = m_sharedMemory ? static_cast<unsigned>(InterlockedCompareExchange(&m_sharedMemory->mouseState,0,0)) : 0;
                const bool fresh = m_sharedMemory && (GetTickCount() - static_cast<DWORD>(m_sharedMemory->mouseHeartbeat)) < 2200;
                const bool mouseHeld = fresh && (state & 1u);
                const bool mousePress = fresh && (state >> 1) != lastPress;
                lastPress = state >> 1;
                if (mousePress || keyboardPress || (mouseHeld && !m_inClickEvent)) {
                    if (!m_inClickEvent) ++presses;
                    m_inClickEvent = true;
                    m_clickReleaseTime = now + k_MinimumClickDuration;
                } else if (m_inClickEvent && !mouseHeld && now >= m_clickReleaseTime) {
                    ++ups;
                    m_inClickEvent = false;
                }
            } int main(){
data.mouseHeartbeat=GetTickCount();
data.mouseState=3;tick(0);tick(60);tick(3000);assert(presses==1&&ups==0);
data.mouseState=2;tick(3005);assert(ups==1);
data.mouseState=4;tick(3010);tick(3055);assert(presses==2&&ups==1);tick(3060);assert(ups==2);
testKey=163;tick(3900);assert(presses==2);m_keyboardKey.store(163);tick(4000);tick(4050);assert(presses==3&&ups==3);
testKey=0;data.mouseState=7;tick(4500);data.mouseHeartbeat=GetTickCount()-2400;tick(6900);assert(presses==4&&ups==4);
puts("Hold, release, fast tap, keyboard, lost heartbeat PASS");}



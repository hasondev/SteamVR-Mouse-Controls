#include <windows.h>
#include <cstdint>
#include <cstddef>
#include "SharedMemory.h"
#include "QuickPulse.h"
static_assert(offsetof(shared::SharedMemory,quickReady)==28);
static_assert(offsetof(shared::SharedMemory,quickStamp)==32);
static QuickPulse pulse;
extern "C" __declspec(dllexport) int SimStep(shared::SharedMemory* m, uint32_t now,int error){
    int result=0;
    auto stamp=static_cast<uint32_t>(InterlockedExchange(&m->quickStamp,0));
    pulse.step(now,stamp,m->quickReady!=0,[&](bool down){
        result=down?1:-1;
        if(error) InterlockedExchange(&m->quickReady,0);
        return error==0;
    });
    return result;
}

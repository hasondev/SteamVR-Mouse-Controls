#pragma once
#include <cstdint>

// A nonzero tick is a single-use request. Never queue behind an active pulse.
struct QuickPulse {
    bool pressed=false;
    uint32_t began=0;
    unsigned releaseAttempts=0;
    template<class Send>
    void step(uint32_t now,uint32_t stamp,bool enabled,Send send) {
        if(pressed) {
            if(!enabled || uint32_t(now-began)>=65) {
                // Component is disabled on first error. Bound recovery retries.
                if(send(false) || ++releaseAttempts>=3) pressed=false;
            }
            return;
        }
        if(enabled && stamp && uint32_t(now-stamp)<=60) {
            // On submission failure attempt a neutral edge on the next update.
            releaseAttempts=0;
            pressed=true;
            began=now;
            send(true);
        }
    }
};

#pragma once
// Each wheel detent produces a short vertical stick pulse. Never continue after release.
struct DepthWheel {
    unsigned previous=0;
    unsigned press=0;
    int remainder=0;
    int direction=0;
    unsigned until=0;
    float step(unsigned now, unsigned total, unsigned button, bool held, unsigned percent=100) {
        const int delta=static_cast<int>(total-previous);
        previous=total;
        if (!held || press!=(button>>1)) {
            direction=0; remainder=0; press=button>>1;
        }
        if (!held) return 0;
        if (delta>0 && remainder<0 || delta<0 && remainder>0) remainder=0;
        if (delta>=-12000 && delta<=12000) remainder+=delta;
        const int ticks=remainder/120;
        remainder%=120;
        if (direction && static_cast<int>(now-until)>=0) direction=0;
        if (ticks) {
            int sign=ticks>0?1:-1;
            if (percent<25 || percent>200) percent=100;
            const unsigned pulse=(65u*percent*static_cast<unsigned>(sign*ticks)+50u)/100u;
            unsigned duration=(direction==sign?until-now:0)+pulse;
            const unsigned cap=(170u*percent+50u)/100u; until=now+(duration>cap?cap:duration);
            direction=sign;
        }
        return 0.76f*direction;
    }
};


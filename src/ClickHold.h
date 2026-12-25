#pragma once
#include <chrono>

// Merge both physical inputs into a single SteamVR click. Preserve taps
// shorter than one frame, but never release while either input is held.
class ClickHold {
    using Clock = std::chrono::steady_clock;
    Clock::time_point earliestRelease{};
    bool previousKey = false;
    unsigned previousSequence = 0;
    bool active = false;
public:
    enum class Edge { none, press, release };

    Edge step(Clock::time_point now, unsigned state, bool fresh, bool keyDown) {
        const unsigned sequence = state >> 1;
        const bool newPress = (fresh && sequence != previousSequence) ||
                              (keyDown && !previousKey);
        previousKey = keyDown;
        previousSequence = sequence;
        const bool held = keyDown || (fresh && (state & 1u));
        if (newPress || (held && !active)) {
            earliestRelease = now + std::chrono::milliseconds(50);
            if (!active) {
                active = true;
                return Edge::press;
            }
        } else if (active && !held && now >= earliestRelease) {
            active = false;
            return Edge::release;
        }
        return Edge::none;
    }
};

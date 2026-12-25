#include "ClickHold.h"
#include <cassert>
#include <cstdio>

int main() {
    using Edge = ClickHold::Edge;
    using namespace std::chrono;
    ClickHold click;
    auto tick = [&](int ms, unsigned mouse, bool fresh, bool key, Edge expected) {
        auto time = steady_clock::time_point{} + milliseconds(ms);
        assert(click.step(time, mouse, fresh, key) == expected);
    };
    // Keyboard alone, no helper. A held key must never produce repeat taps.
    tick(0, 0, false, true, Edge::press);
    for (int i=5; i<15000; i+=5) tick(i, 0, false, true, Edge::none);
    tick(15000, 0, false, false, Edge::release);
    tick(15100, 0, true, true, Edge::press);
    tick(15105, 0, true, false, Edge::none);
    tick(15150, 0, true, false, Edge::release);
    // Overlap, release each input first in turn.
    tick(16000, 3, true, false, Edge::press);
    tick(16100, 3, true, true, Edge::none);
    tick(16200, 2, true, true, Edge::none);
    tick(16300, 2, true, false, Edge::release);
    tick(17000, 2, true, true, Edge::press);
    tick(17100, 5, true, true, Edge::none);
    tick(17200, 5, true, false, Edge::none);
    tick(20200, 5, true, false, Edge::none);
    tick(20205, 4, true, false, Edge::release);
    // A mouse tap entirely between polls, followed by stale helper data.
    tick(21000, 6, true, false, Edge::press);
    tick(21049, 6, true, false, Edge::none);
    tick(21050, 6, true, false, Edge::release);
    tick(22000, 9, true, false, Edge::press);
    tick(24400, 9, false, false, Edge::release);
    tick(25000, 11, true, true, Edge::press);
    tick(27400, 11, false, true, Edge::none);
    tick(27500, 11, false, false, Edge::release);
    puts("Keyboard hold, overlap, mouse drag, fast taps and stale heartbeat PASS");
}

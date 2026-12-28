#pragma once
#include <array>
#include <memory>
#include <mutex>

// SteamVR borrows accepted devices until provider teardown. Never evict a
// live pointer to make space. Rejected registrations release their slot.
template<class T, size_t N> class DeviceOwners {
    std::mutex lock;
    std::array<std::shared_ptr<T>, N> entries{};
    std::shared_ptr<T> latest;
public:
    template<class Register>
    bool add(std::shared_ptr<T> candidate, Register submit) {
        size_t slot=0;
        {
            std::lock_guard<std::mutex> guard(lock);
            while(slot<N && entries[slot]) ++slot;
            if(slot==N) return false;
            entries[slot]=candidate;
        }
        // No lock across a foreign call, including synchronous activation.
        bool accepted=false;
        try { accepted=submit(candidate.get()); }
        catch(...) {
            std::lock_guard<std::mutex> guard(lock);
            entries[slot].reset();
            throw;
        }
        std::lock_guard<std::mutex> guard(lock);
        if(accepted) latest=candidate;
        else entries[slot].reset();
        return accepted;
    }
    std::shared_ptr<T> current() {
        std::lock_guard<std::mutex> guard(lock);
        return latest;
    }
    // Provider cleanup must be quiescent. Never destroy a worker under lock.
    void clear() {
        std::array<std::shared_ptr<T>, N> retired{};
        {
            std::lock_guard<std::mutex> guard(lock);
            latest.reset();
            entries.swap(retired);
        }
    }
};

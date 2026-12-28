#include "DeviceOwners.h"
#include <cassert>
#include <cstdio>
struct FakeDevice {
    static inline int count=0;
    FakeDevice(){++count;}
    ~FakeDevice(){--count;}
};
int main(){
    DeviceOwners<FakeDevice, 2> owners;
    auto accept=[](FakeDevice*){return true;};
    auto reject=[](FakeDevice*){return false;};
    assert(owners.add(std::make_shared<FakeDevice>(),accept));
    std::weak_ptr<FakeDevice> first=owners.current();
    for(int i=0;i<10000;++i){
        assert(!owners.add(std::make_shared<FakeDevice>(),reject));
        assert(owners.current()==first.lock() && FakeDevice::count==1);
    }
    assert(owners.add(std::make_shared<FakeDevice>(),accept));
    assert(!first.expired() && FakeDevice::count==2);
    assert(!owners.add(std::make_shared<FakeDevice>(),accept));
    owners.clear();
    assert(first.expired() && !owners.current() && FakeDevice::count==0);
    puts("PASS 10000 rejected HMD adds, accepted ownership, capacity and cleanup");
}

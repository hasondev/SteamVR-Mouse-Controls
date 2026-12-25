#include "DepthWheel.h"
#include <cassert>
#include <cstdio>
int main(){
 DepthWheel w;
 assert(w.step(100,0,3,true)==0);
 assert(w.step(110,60,3,true)==0);
 assert(w.step(120,120,3,true)>0);
 assert(w.step(160,120,3,true)>0);
 assert(w.step(190,120,3,true)==0);
 assert(w.step(200,0,3,true)<0);
 assert(w.step(220,120,3,true)>0);
 assert(w.step(222,120,2,false)==0);
 assert(w.step(223,120,5,true)==0);
 assert(w.step(224,1200,5,true)>0);
 assert(w.step(396,1200,5,true)==0);
 for(unsigned p=25;p<=200;p+=5){
   DepthWheel a;
   const unsigned duration=(65*p+50)/100;
   assert(a.step(0,120,1,true,p)>0);
   assert(a.step(duration-1,120,1,true,p)>0);
   assert(a.step(duration,120,1,true,p)==0);
   assert(a.step(200,0,1,true,p)<0);
   assert(a.step(201,0,0,false,p)==0);
 }
 puts("PASS: 36 sensitivity values");
 puts("PASS: partial steps, pulse, reverse, reset, bounded burst");
}


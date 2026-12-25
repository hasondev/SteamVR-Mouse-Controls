const fs=require('node:fs'),vm=require('node:vm'),assert=require("node:assert/strict");
let raw=fs.readFileSync('Preview.html','utf8'),files=[];
function run(html){
 class El{
 constructor(){this.parentElement={};this.dataset={};this.children=[];this.classList={toggle(){},remove(){}};this.events={}}
 append(c){this.children.push(c)}
 add(c){this.append(c)}
 setAttribute(){}
 addEventListener(n,h){this.events[n]=h}
 insertRow(){return new El()}
 click(){if(this.download)files.push(this.href)}
 }
 const nodes={};
 for(const m of html.matchAll(/ id="([^"]+)"/g)){nodes[m[1]]=new El();nodes[m[1]].id=m[1]}
 nodes.seed.textContent=html.match(/id="seed">([^<]+)</)[1];
 const ctx={document:{getElementById:id=>nodes[id],createElement:()=>new El(),documentElement:{outerHTML:html,style:{setProperty(){}}},querySelectorAll:s=>s==='section'?['setup','read','test','dev'].map(id=>nodes[id]):[]},Option:El,Image:El,Blob,URL:{createObjectURL:b=>b},setTimeout(){},location:{hash:"#developer"}};
 vm.runInNewContext(html.split('<script>')[1].split('</script>')[0],ctx);
 return nodes
}
(async()=>{
 const n=run(raw);assert.equal(n.dev.hidden,false);assert.equal(n.setup.hidden,true);
 assert(n.doc.children.length>20);assert.equal(n.buttons.children.length,5);
 n.begin.onclick();assert.equal(n.review.hidden,false);n.simulate.onclick();assert.equal(n.done.hidden,false);
 n.repair.onclick();n.simulate.onclick();n.remove.onclick();n.simulate.onclick();assert(n.remove.hidden);
 for(let i=0;i<5;i++){n.pad.events.mousedown({type:"mousedown",button:i,preventDefault(){}});assert.match(n.eventText.textContent,/pressed/)}
 n.headline.value='Change <safe> & $';n.sensitivity.value='145';n.save.onclick();n.savejson.onclick();
 const copy=run(await files[0].text());assert.equal(copy.title.textContent,n.headline.value);
 assert.equal(JSON.parse(await files[1].text()).driver_vrmouse.scroll_sensitivity,145);
 n.sensitivity.value='37';n.save.onclick();assert.equal(files.length,2);
 console.log("PASS offline preview logic with simulated controls, README, five buttons, install/repair/remove, exported HTML reload, settings JSON and bounds");
})().catch(e=>{console.error(e.message.slice(0,180));process.exitCode=1})


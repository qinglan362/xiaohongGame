'use strict';
const run=require('./Browser.cjs');
run(async({page,ready,wait,data,key,click,snap,move,check})=>{
  const pos=async()=>{const {px,pz,gx,gz,pathDone,line}= (await data()).now;return {px,pz,gx,gz,pathDone,line};};
  const waitFor=async test=>{
    for(let k=0;k<145;k++){if(test(await pos()))return;await wait(110);}
    throw Error('Timed out '+JSON.stringify(await pos()));
  };
  await click(386,472,1000);await move(10,10);await snap('start');
  const start=await pos();console.log('Before',start);check.equal(start.pathDone,0);
  await key('d',832,280);await snap('east');let r=await pos();console.log('Walking',r);
  check.ok(r.px>start.px+.5,'Keyboard movement');
  await key('ArrowDown',326,260);check((await pos()).pz<r.pz-.09);
  await click(562,503,1300);await snap('click');
  let moved=await pos();
  check(Math.abs(moved.px-r.px)>.35,'Mouse ground movement');
  await page.reload({waitUntil:'domcontentloaded'});await ready();await key('Space',120,900);
  let back=await pos();
  check(Math.abs(back.px-moved.px)<.55,'Walking position retained');
  await key('k');await click(1010,314);await key('Escape');await snap('restored');
  check.equal((await data()).slots[0].px,back.px);
  await click(800,63);
  await waitFor(p=>p.pathDone===1);
  await wait(1050);await snap('talk');
  let seen=await pos();console.log('Met',seen);check.equal(seen.line,0);
  await key('Tab',120,710);await snap('explore');
  await key('q');await snap('banter');await key('e');await key('Tab',140,670);
  await key('Space');await waitFor(p=>p.line===1);
  await snap('response');
  console.log('Movement, bookmark, resume, scene interaction and walk mode OK');
}).catch(e=>{console.error(e);process.exitCode=1;});

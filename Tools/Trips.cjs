'use strict';
const run=require('./Browser.cjs');
run(async({page,wait,ready,click,key,data,snap,move,check})=>{
  const places=[0,12,1,2,3,4,5,6,13,7,8,9,10,11];
  await click(386,472,900);
  await key('d',440,420);
  await key('Escape');await click(800,668,910);
  const story=(await data()).now;
  check.equal(story.pathDone,0);
  await click(386,538,1200);
  await snap('places');
  let collected=0;
  for(let i=0;i<places.length;i++){
    const room=places[i],mask=3<<(room*2);
    await click(283+i%5*258,266+Math.floor(i/5)*219,800);
    await move(12,12);
    await snap('trip-'+String(i+1).padStart(2,'0'),290);
    for(let j=0;j<2;j++){
      const old=collected;
      if(j===0)await key('Space',150,200);else await click(1350,827,240);
      const end=Date.now()+25000;
      while(collected===old && Date.now()<end){
        await wait(140);collected=(await data()).found;
      }
      check.notEqual(collected,old,'Discovery '+j+' in room '+room);
      check.equal(collected&~mask,old&~mask);
      check.deepEqual((await data()).now,story,'Trips never change the story');
      if(i===0 || j===1&&room===12)await snap('tiny-'+room+'-'+j,400);
      await wait(225);await key('e',120,360);
    }
    check.equal(collected&mask,mask);
    console.log('Room',room,'both discoveries',collected.toString(16));
    if(i%2===0)await key('Tab',155,520);else await key('Escape',140,470);
  }
  check.equal(collected,(1<<28)-1);
  await snap('complete');
  await page.reload({waitUntil:'domcontentloaded'});await ready();
  check.equal((await data()).found,collected);
  await key('Space',115,890);await snap('story');
  check.deepEqual((await data()).now,story);
  console.log('All 14 trips, 28 discoveries and story position verified');
}).catch(e=>{console.error(e);process.exitCode=1;});

'use strict';
const fs=require('node:fs'),path=require('node:path');
const run=require('./Browser.cjs');
const walks=[[0,12,13,20],[0,6,13],[0,9,15],[0,8,15],[0,5,8],[0,3,10],[0,7,11],[0,13,20],[0,6,11],[0,5,9,16],[0,8,16],[0,5,6,12]];
function parseBook() {
  return fs.readFileSync(path.join(__dirname,'../Assets/Scripts/Script.cs'),'utf8').split('new Chapter("').slice(1).map(c=>{
    const name=c.split('"')[0], lines=[];
    for (const m of c.matchAll(/\.Tell\(@"([^"]*)"\)|\.Pick\(([^\n]+)\)|\.Play\(Turn\.(\w+),([^\n]+)\)/g)){
      if(m[1])lines.push(...m[1].split('\n').map(s=>s.trim()).filter(Boolean).map(text=>({kind:'Line',text})));
      else{
        const args=m[2]||m[4];
        lines.push({kind:m[3]||'Choose',flag:parseInt(args),options:args.split('"').length/2-1.5});
      }
    }
    return {name,lines};
  });
}
module.exports=parseBook;
module.exports.walks=walks;
if(require.main===module)run(async({page,wait,ready,snap,click,move,drag,key,data,qa,originKey,check})=>{
  const book=parseBook();
  check.equal(book.length,12);
  const mode=+(process.env.ROUTE||1);
  const fast=process.env.FAST==='1';
  const large=process.env.BIG==='1';
  const full=process.env.SHOTS!=='0';
  const flags=new Array(15).fill(0);
  const milestone=async(mark,pause=330)=>{if(full){await move(20,20);await snap(mark,pause);}};
  const waitFor=async(pred,ms=3800)=>{
    const until=Date.now()+ms;
    let d;
    while(Date.now()<until){d=await data();if(pred(d))return d;await wait(90);}
    throw new Error('Progress timeout '+JSON.stringify(d?.now));
  };
  await milestone('00-cover');
  await key('Escape');await click(696,471);
  if(fast)await click(696,536);
  if(large)await click(1066,471);
  await key('Escape');
  const initial=await data();
  check(initial?.instant && initial.big===large && initial.lowMotion===fast);
  await click(386,472,880);
  let count=0,visits=0;
  const begin=+(process.env.START||0);
  if(begin){
    check(!process.env.GAME_URL,'Debug resume only permitted on local builds');
    const prev=JSON.parse(fs.readFileSync(path.join(qa,'chapter-'+begin+'.json')));
    await page.evaluate(([k,d])=>localStorage.setItem(k,JSON.stringify(d)),[originKey,prev]);
    await page.reload({waitUntil:'domcontentloaded'});await ready();await key('Space',130,700);
    flags.splice(0,flags.length,...prev.now.flags);
  }
  for(let c=begin;c<book.length;c++) {
    const {name,lines}=book[c];
    const id=String(c+1).padStart(2,'0')+'-'+name;
    const start=await waitFor(d=>d?.started&&d.now.chapter===c&&d.now.line===0);
    fs.writeFileSync(path.join(qa,'chapter-'+c+'.json'),JSON.stringify(start));
    console.log(id,lines.length,'beats');
    await milestone(id,650);
    for(let l=0;l<lines.length;l++){
      const {kind,options,flag}=lines[l];
      const d=await data();
      check.equal(d.now.line,l);
      check.equal(d.now.chapter,c);
      count++;
      if(walks[c].includes(l)){
        visits++;
        check.equal(d.now.pathDone&(1<<l),0,'Goal must be pending');
        await milestone(id+'-walk-'+l,350);
        await wait(260);
        if(c===8 && l===6){
          let mask=(await data()).now.picked;
          while(mask!==15){
            await key('Space',120,210);
            const next=await waitFor(dd=>dd.now.picked!==mask,16000);
            check.equal(next.now.pathDone&(1<<l),0,'Picking up photos must not finish the album');
            mask=next.now.picked;
            console.log('Photos',mask.toString(2).padStart(4,'0'));
            await wait(300);
          }
          await milestone(id+'-collected',410);
        }
        if(l%2===0)await key('Space',130,150);
        else await click(1350,826,210);
        await waitFor(dd=>(dd.now.pathDone&(1<<l))!==0,28000);
        await wait(395);
        if(l===0||c===0&&l===13)await milestone(id+'-meet-'+l,450);
      }
      const pick=options>0?((mode+options-1)%options):0;
      if(flag>=0)flags[flag]=pick;
      const action=async()=>{
        if(kind!=='Line'){
          console.log(id,l,kind,options>0?pick+1:'');
          await wait(260);await milestone(id+'-'+kind,490);
        }
        switch(kind) {
        case 'Line':
          if(full&&(l===4 || (c===0&&l===14) || (l>0&&lines[l-1].kind==='Choose')))await milestone(id+'-'+l,260);
          await key('Space',120,105);
          break;
        case 'Choose':await key(''+(pick+1));break;
        case 'Map':
          await drag(670,392,780,392);await milestone(id+'-rotate');
          await click(pick?978:622,761);break;
        case 'Note':
          await click([562,800,1038][pick],696);await milestone(id+'-note2');
          await drag(504,440,1090,448);break;
        case 'Umbrella':await drag(597,520,800,526,560);break;
        case 'Radio':await drag(580,600,910,600,530);await milestone(id+'-steps');break;
        case 'Photo':
          await click(800,755);await drag(450,340,800,340);await milestone(id+'-frame');
          await click(800,755);break;
        case 'Listen':await click(800,732);await milestone(id+'-quiet',2100);break;
        case 'Mail':
          await click([492,800,1108][pick],700);await milestone(id+'-postcard');
          await drag(1219,456,982,345);break;
        case 'Calendar':
          await click(646,450);await milestone(id+'-busy');await click(pick?1129:807,450);break;
        case 'Timeline':
          await click(290,456);for(const x of [630,1310,290,970])await click(x,456,330);break;
        case 'Build':
          for(let n=1;n<=3;n++)await click(800,767,520);
          await milestone(id+'-roof');await click([568,800,1032][pick],766);break;
        case 'Rings':await drag(531,656,800,656);break;
        default:throw new Error(kind);
        }
      };
      await action();
      const last=l===lines.length-1;
      const updated=dd=>last?dd.now.letter&&!!(dd.collected&(1<<c)):dd.now.line===l+1;
      const progress=await waitFor(updated,kind==='Line'?4500:22000);
      if(flag>=0)check.equal(progress.now.flags[flag],pick,kind+' choice');
      if(kind!=='Line')await wait(260);
    }
    await wait(430);
    await milestone(id+'-letter');
    if(c===0) {
      await page.reload({waitUntil:'domcontentloaded'});await ready();
      await key('Space',110,840);check((await data()).now.letter);
    }
    await key('Space',110,550);
  }
  const result=await data();
  check.equal(result.collected,4095);
  check.equal(result.opened,11);
  check(result.now.completed);
  check.deepEqual(result.now.flags,flags);
  fs.writeFileSync(path.join(qa,'finish.json'),JSON.stringify(result));
  console.log('Ending reached.',count,'beats,',visits,'walking goals. Decisions',flags.join(''));
  await wait(1150);await snap('final');
  await key('Space',140,650);await snap('album');
  await key('Escape');await page.reload({waitUntil:'domcontentloaded'});await ready();await snap('resume');
  await key('Space',140,1400);await snap('resumedEnd');
  check.deepEqual((await data()).now,result.now);
}).catch(e=>{console.error(e);process.exitCode=1;});

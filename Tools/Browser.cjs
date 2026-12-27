'use strict';
const fs=require('node:fs'),path=require('node:path');
const {chromium}=require('../Local/node_modules/playwright-core');
const originKey='qinglan.sameway.v1';
const qa=path.resolve(__dirname,'../Local/QA',process.env.QA||'run');
const check=require('node:assert/strict');
async function run(fn,preparePage){
  fs.mkdirSync(qa,{recursive:true});
  const {server,url}=process.env.GAME_URL?{url:process.env.GAME_URL}:await require('./Serve.cjs')();
  let browser;
  const log=fs.createWriteStream(path.join(qa,'browser.log'));
  const errors=[];
  try {
    const executablePath=process.env.CHROME||'C:\\Program Files\\Google\\Chrome\\Application\\chrome.exe';
    browser=await chromium.launch({executablePath,headless:true,args:['--enable-unsafe-swiftshader','--use-gl=angle','--use-angle=swiftshader','--disable-background-timer-throttling','--disable-renderer-backgrounding','--disable-backgrounding-occluded-windows']});
    const width=Number(process.env.WIDTH||1280),height=Number(process.env.HEIGHT||width*9/16);
    const page=await browser.newPage({viewport:{width,height}, locale:'zh-CN'});
    const err=s=>{errors.push(s);log.write('ERROR '+s+'\n');if(errors.length<7)console.error(s.slice(0,350));};
    page.on('pageerror',e=>err(e.toString()));
    page.on('requestfailed',r=>err(r.url()+' '+r.failure().errorText));
    page.on('response',r=>{log.write(r.status()+' '+r.url()+'\n');if(r.status()>=400)err(r.url()+' '+r.status());});
    page.on('console',m=>{if(m.type()==='error'||m.text().includes('Exception:'))err(m.text());else log.write(m.type()+' '+m.text()+'\n');});
    page.on('dialog',async d=>{err(d.message());await d.dismiss();});
    const wait=ms=>page.waitForTimeout(ms);
    const ready=async()=>{
      await page.locator('#loading').waitFor({state:'detached',timeout:120000});
      await wait(900);
    };
    const snap=async(name,pause=360)=>{
      if(pause)await wait(pause);
      await page.screenshot({path:path.join(qa,name+'.png'),timeout:30000});
    };
    const data=()=>page.evaluate(k=>JSON.parse(localStorage.getItem(k)),originKey);
    const key=async(k,ms=105,after=170)=>{await page.keyboard.down(k);await wait(ms);await page.keyboard.up(k);if(after)await wait(after);};
    function point(x,y){
      const {width:w,height:h}=page.viewportSize(),s=Math.min(w/1600,h/900);
      return [(x-800)*s+w/2,(y-450)*s+h/2];
    }
    const move=async(x,y,steps=1)=>page.mouse.move(...point(x,y),{steps});
    const click=async(x,y,after=260)=>{await move(x,y);await page.mouse.down();await wait(80);await page.mouse.up();if(after)await wait(after);};
    const drag=async(x,y,u,v,hold=200)=>{await move(x,y);await page.mouse.down();await wait(180);await move(u,v,6);await wait(hold);await page.mouse.up();await wait(230);};
    // Instrument only the isolated test browser. Ensure that decoded clips reach the speakers.
    await page.addInitScript(()=>{
      const original=AudioNode.prototype.connect;
      const sources=AudioBufferSourceNode.prototype.start;
      const audit=window.__testAudio={peaks:[],clips:[],nodes:{}};
      const meters=new Map();
      AudioBufferSourceNode.prototype.start=function(...args){
        if(this.buffer)audit.clips.push([Math.round(this.buffer.duration*1000),this.loop]);
        return sources.apply(this,args);
      };
      AudioNode.prototype.connect=function(target,...args){
        const route=this.constructor.name+'->'+target.constructor.name;
        audit.nodes[route]=(audit.nodes[route]||0)+1;
        if(target instanceof AudioDestinationNode){
          const analyser=this.context.createAnalyser();
          analyser.fftSize=2048;
          meters.set(this,analyser);
          original.call(analyser,target);
          original.call(this,analyser,...args);
          return target;
        }
        return original.call(this,target,...args);
      };
      const wave=new Float32Array(2048);
      setInterval(()=>{
        let max=0;
        for(const analyser of meters.values()){
          audit.clock=analyser.context.currentTime;
          audit.state=analyser.context.state;
          analyser.getFloatTimeDomainData(wave);
          for(const sample of wave)max=Math.max(max,Math.abs(sample));
        }
        audit.peaks.push(Math.round(1000*max));
      },150);
    });
    if(preparePage)await preparePage(page);
    const start=Date.now();
    await page.goto(url,{waitUntil:'domcontentloaded',timeout:120000});
    try{
      await ready();
      console.log('Ready',width+'x'+height,((Date.now()-start)/1000).toFixed(2)+'s');
      await fn({page,url,wait,ready,snap,click,move,drag,key,data,qa,originKey,check});
    }catch(e){await snap('fail',0).catch(()=>{});throw e;}
    const audio=await page.evaluate(()=>window.__testAudio);
    fs.writeFileSync(path.join(qa,'audio.json'),JSON.stringify(audio));
    console.log('Audio peak',Math.max(...audio.peaks)/1000,'clips',new Set(audio.clips.map(c=>c[0])));
    check.equal(errors.length,0,'See '+path.join(qa,'browser.log'));
  }finally{
    if(browser)await browser.close();
    if(server){server.closeAllConnections();server.close();}
    log.end();
  }
}
module.exports=run;
if(require.main===module)run(async({page,snap,click,data,key,check})=>{
  await snap('cover');
  await click(386,472,1300);await snap('gate');
  await key('Space',110,2900);await snap('gate2');
  const d=await data();console.log('Progress',d?.now);check(d?.started);
  await key('Escape');await snap('options');
  await page.setViewportSize({width:1500,height:660});await snap('wide',550);
  await key('Escape');await snap('wideScene');
}).catch(e=>{console.error(e);process.exitCode=1;});

'use strict';
// Package the built Unity web player in one HTML file. No localhost server,
// browser flags, extension, network access or extra runtime installation needed.
const fs=require('node:fs'),path=require('node:path');
const folder=path.resolve(__dirname,'../Builds/Web');
const read=name=>fs.readFileSync(path.join(folder,name),'utf8');
const encode=name=>fs.readFileSync(path.join(folder,name)).toString('base64');
let head=read('index.html'), js=read('entrance.js');
const compressed={};
const urls=[...js.matchAll(/'(Build\/[0-9a-f]{32}\.(?:loader\.js|framework\.js\.gz|wasm\.gz|data\.gz))'/g)];
if(urls.length!==4)throw Error('Expected four named files in the Unity loader');
for(const [quoted,file] of urls){
  const ext=file.endsWith('.js')?'loader':file.split('.').slice(-2,-1)[0];
  const kind={loader:'text/javascript',framework:'text/javascript',wasm:'application/wasm',data:'application/octet-stream'}[ext];
  compressed[ext]=[kind,encode(file)];
  js=js.replace(quoted,'bundle.'+ext);
}
const content={};
for(const dir of ['art','art/t','music']){
  for(const file of fs.readdirSync(path.join(folder,'StreamingAssets',dir))){
    if(!/^[a-z0-9_-]+\.(jpg|mp3)$/i.test(file))continue;
    const k=dir+'/'+file;
    content[k]=encode('StreamingAssets/'+k);
  }
}
if(Object.keys(content).length!==32 || !content['art/cover.jpg'])throw Error('Missing StreamingAssets');
const legal=fs.readdirSync(path.join(folder,'Licenses')).filter(s=>s.endsWith('-OFL.txt')).map(s=>read('Licenses/'+s)).join('\n');
if(!legal)throw Error('Missing font licenses');
const setup=String.raw`
'use strict';
window.sameWayOffline=true;
(async()=>{
  const unpack=value=>{
    const raw=atob(value), bytes=new Uint8Array(raw.length);
    for(let i=0;i<raw.length;i++)bytes[i]=raw.charCodeAt(i);
    return bytes;
  };
  const local=new Map();
  const fileRef=name=>{
    if(!Object.hasOwn(files,name))throw new Error('Missing offline file '+name);
    if(!local.has(name)){
      const type=name.endsWith('.mp3')?'audio/mpeg':'image/jpeg';
      local.set(name,URL.createObjectURL(new Blob([unpack(files[name])],{type})));
    }
    return local.get(name);
  };
  document.getElementById('loading').style.backgroundImage='url("'+fileRef('art/cover.jpg')+'")';
  const fetchNative=window.fetch.bind(window);
  window.fetch=(request,init)=>{
    const url=new URL(request instanceof Request ? request.url : String(request),location.href);
    const marker='/StreamingAssets/',i=url.pathname.indexOf(marker);
    if(i>=0)return fetchNative(fileRef(decodeURIComponent(url.pathname.slice(i+marker.length))));
    return fetchNative(request,init);
  };
  const bundle={};
  await Promise.all(Object.entries(code).map(async ([key,pair])=>{
    const parts=new Blob([unpack(pair[1])],{type:pair[0]});
    const raw=key==='loader'?parts:await new Response(parts.stream().pipeThrough(new DecompressionStream('gzip'))).arrayBuffer();
    bundle[key]=URL.createObjectURL(new Blob([raw],{type:pair[0]}));
  }));
  __ENTRY_POINT__
})().catch(err=>{
  console.error('Offline startup failed',err);
  const m=document.getElementById('message');
  m.textContent='请用新版 Chrome 或 Edge 打开这个文件，并开启硬件加速。';
  m.parentNode.parentNode.classList.add('error');
});
`;
const inline=setup.replace('__ENTRY_POINT__',()=>js);
const source='const files='+JSON.stringify(content)+';const code='+JSON.stringify(compressed)+';\n'+inline;
const html=head.replace(/<link rel="preload".*?>/g,'')
  .replace('href="mark.png"','href="data:image/png;base64,'+encode('mark.png')+'"')
  .replace('src="lettering.png"','src="data:image/png;base64,'+encode('lettering.png')+'"')
  .replace('<link rel="stylesheet" href="entrance.css">',()=>'<style>'+read('entrance.css').replace('url(StreamingAssets/art/cover.jpg)','none')+'</style>')
  .replace('<script src="entrance.js"></script>',()=>'<script>'+source+'</script>')
  .replace('</body>',()=>'<pre hidden>'+legal.replace(/&/g,'&amp;').replace(/</g,'&lt;')+'</pre></body>');
if(!html.includes('window.sameWayOffline=true')||html.includes('__ENTRY_POINT__'))throw Error('Unrecognized HTML template');
const dest=path.join(folder,'Offline.html');
fs.writeFileSync(dest+'.part',html);
fs.renameSync(dest+'.part',dest);
const game=path.resolve(folder,'../明天也顺路.html');
fs.copyFileSync(dest,game+'.part');
fs.renameSync(game+'.part',game);
console.log('Offline.html',fs.statSync(dest).size,'bytes,',Object.keys(content).length,'local assets');

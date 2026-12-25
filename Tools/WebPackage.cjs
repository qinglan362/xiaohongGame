'use strict';
const fs=require('node:fs'),path=require('node:path'),crypto=require('node:crypto'),zlib=require('node:zlib');
const root=path.join(__dirname,'..','Builds','Web');
const out=path.join(__dirname,'..','Local','Deploy');
fs.mkdirSync(out,{recursive:true});
const boot=fs.readFileSync(path.join(root,'entrance.js'),'utf8');
const files=['index.html','entrance.css','entrance.js','lettering.png','mark.png'];
const refs=Array.from(boot.matchAll(/['"](Build\/[0-9a-f]{32}\.(?:loader\.js|framework\.js\.gz|data\.gz|wasm\.gz))['"]/g),m=>m[1]);
if(refs.length!==4 || new Set(refs).size!==4)throw new Error('Bad paths for the Unity loader');
files.push(...refs);
for(const [folder,pattern,n] of [['StreamingAssets/art',/^\w+\.jpg$/,14],['StreamingAssets/art/t',/^\w+\.jpg$/,14],['StreamingAssets/music',/^\w+\.mp3$/,4],['Licenses',/^[\w.-]+-OFL\.txt$/,2]]){
  const content=fs.readdirSync(path.join(root,folder)).filter(name=>pattern.test(name)).sort().map(s=>folder+'/'+s);
  if(content.length!==n)throw new Error(folder+' expected '+n+', got '+content.length);
  files.push(...content);
}
let bytes=0;
const hashes=files.map(file=>{
  const b=fs.readFileSync(path.join(root,file));
  if(b.length===0)throw new Error(file+' is empty');
  if(file.endsWith('.gz'))zlib.gunzipSync(b);
  bytes+=b.length;
  return crypto.createHash('sha256').update(b).digest('hex')+'  '+file;
});
fs.writeFileSync(path.join(out,'files.txt'),files.join('\n')+'\n');
fs.writeFileSync(path.join(out,'SHA256SUMS'),hashes.join('\n')+'\n');
const result=require('node:child_process').spawnSync('tar',['-czf',path.join(out,'game.tar.gz'),'-T',path.join(out,'files.txt')],{cwd:root,stdio:'inherit'});
if(result.error||result.status!==0)throw result.error||new Error('tar failed');
console.log(files.length+' assets verified, '+bytes+' bytes.');

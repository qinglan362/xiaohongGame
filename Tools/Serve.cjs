'use strict';
const http = require('node:http');
const path = require('node:path');
const fs = require('node:fs');
const root = path.join(__dirname,'..','Builds','Web');
const policy = "default-src 'self'; script-src 'self' 'wasm-unsafe-eval' blob:; style-src 'self' 'unsafe-inline'; img-src 'self' data: blob:; media-src 'self' data: blob:; connect-src 'self' blob:; worker-src 'self' blob:; frame-ancestors 'none'; base-uri 'none'; object-src 'none'";
const mime = {'.js':'application/javascript', '.css':'text/css','.html':'text/html; charset=utf-8','.jpg':'image/jpeg','.png':'image/png','.mp3':'audio/mpeg','.wasm':'application/wasm','.txt':'text/plain; charset=utf-8'};
const serve = (port=0)=>new Promise((resolve,reject)=>{
  if(!fs.existsSync(path.join(root,'index.html'))) return reject(new Error('Builds/Web is missing. Build the Unity web player first.'));
  const server = http.createServer((req,res)=>{
    const fail = () => { res.writeHead(404); res.end(); };
    try {
      const url=decodeURIComponent(new URL(req.url,'http://localhost/').pathname);
      if(url==='/' || url==='/sameway'){res.writeHead(302,{Location:'/sameway/'});res.end();return;}
      if(!url.startsWith('/sameway/'))return fail();
      const file=path.resolve(root,url.slice(9)||'index.html');
      if(!file.startsWith(root+path.sep))return fail();
      fs.stat(file,(e,s)=>{
        if(e || !s.isFile())return fail();
        const type=path.extname(file.replace(/\.gz$/,''));
        res.setHeader('Content-Security-Policy',policy);
        res.setHeader('Cache-Control','no-cache');
        res.setHeader('X-Content-Type-Options','nosniff');
        res.setHeader('Content-Type',mime[type]||'application/octet-stream');
        if(file.endsWith('.gz'))res.setHeader('Content-Encoding','gzip');
        res.setHeader('Content-Length',s.size);
        if(req.method==='HEAD')return res.end();
        fs.createReadStream(file).on('error',()=>res.destroy()).pipe(res);
      });
    }catch(e){fail();}
  });
  server.once('error',reject);
  server.listen(port,'127.0.0.1',()=>resolve({server,url:'http://127.0.0.1:'+server.address().port+'/sameway/'}));
});
module.exports=serve;
if(require.main===module)serve(Number(process.argv[2]||8848)).then(s=>console.log(s.url));

'use strict';
if(location.protocol==='file:' && !window.sameWayOffline) {
  location.replace('Offline.html');
} else {
const screenCanvas = document.querySelector('#unity-canvas');
const veil = document.querySelector('#loading');
const description = document.querySelector('#message');
const bar = document.querySelector('#progress span');
const percent = document.querySelector('#percent');
const retry = document.querySelector('#retry');
const fail = (reason) => {
  console.error('Game startup', reason);
  veil.classList.remove('end');
  veil.querySelector('.load-copy').classList.add('error');
  description.textContent = '校园地图加载失败。请检查网络，使用开启硬件加速的电脑浏览器再试一次。';
  retry.hidden = false;
};
retry.onclick = () => location.reload();
let ready = false;
window.sameWayReady = () => {
  if (ready) return;
  ready = true;
  bar.style.transform = 'scaleX(1)';
  percent.textContent = '100%';
  veil.classList.add('end');
  screenCanvas.focus();
  setTimeout(() => veil.remove(), 600);
};
document.addEventListener('fullscreenchange', () => screenCanvas.focus());
document.addEventListener('keydown', e => {
  if(e.code === 'KeyF' && !e.repeat && !e.altKey && !e.ctrlKey && !e.metaKey) {
    if (document.fullscreenElement) document.exitFullscreen().catch(()=>{});
    else document.documentElement.requestFullscreen?.().catch(()=>{});
  }
});
const loader = document.createElement('script');
loader.src = 'Build/{{{ LOADER_FILENAME }}}';
loader.onerror = fail;
loader.onload = () => {
  createUnityInstance(screenCanvas, {
    arguments: [],
    dataUrl: 'Build/{{{ DATA_FILENAME }}}',
    frameworkUrl: 'Build/{{{ FRAMEWORK_FILENAME }}}',
    codeUrl: 'Build/{{{ CODE_FILENAME }}}',
    streamingAssetsUrl: 'StreamingAssets',
    companyName: {{{ JSON.stringify(COMPANY_NAME) }}},
    productName: {{{ JSON.stringify(PRODUCT_NAME) }}},
    productVersion: {{{ JSON.stringify(PRODUCT_VERSION) }}},
    devicePixelRatio: Math.min(window.devicePixelRatio||1, 1.75, Math.max(1, 2600 / innerWidth))
  }, p => {
    const f = Math.min(.97, p*.96+.01);
    bar.style.transform = 'scaleX('+ f +')';
    percent.textContent = Math.floor(f*100)+'%';
    if(f>.78) description.textContent='在南门等你';
  }).then(() => {
    setTimeout(() => { if(!ready) window.sameWayReady(); }, 12000);
  }).catch(fail);
};
document.head.appendChild(loader);
}

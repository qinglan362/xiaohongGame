// Encode original full-resolution paintings for Unity's runtime texture loader.
const path = require('node:path'), fs = require('node:fs')
const sharp = require('../Local/node_modules/sharp')
const {Resvg} = require('../Local/node_modules/@resvg/resvg-js')
const root = path.resolve(__dirname,'..')
process.chdir(root)
const tpl='Assets/WebGLTemplates/SameWay/'
const ink='Assets/Resources/Ink/'
const rgb = '#235c5e'
const font = 'Local/Fonts/Brush.ttf'
function svg(width,height,contents,scale=1) {
    const doc = '<svg xmlns="http://www.w3.org/2000/svg" width="'+width+'" height="'+height+'" viewBox="0 0 '+width+' '+height+'">'+contents+'</svg>'
    return new Resvg(doc,{fitTo:{mode:'zoom',value:scale},font:{fontFiles:[font],loadSystemFonts:false,defaultFontFamily:'Ma Shan Zheng'}}).render().asPng()
}
function flower(x,y,s=1,r=0) {
    let petals='';
    for(let i=0;i<8;i++)petals+='<ellipse cx="0" cy="-14" rx="5.8" ry="11" fill="#ffc35b" transform="rotate('+(i*45)+')"/>'
    return '<g transform="translate('+x+' '+y+') rotate('+r+') scale('+s+')">'+petals+'<circle r="8.5" fill="#fff5c3"/><circle r="5.8" fill="#ea844a"/></g>'
}
const plane='<path d="M5 28L76 4 52 66 35 48 21 61 21 40Z" fill="#fff9e2" stroke="#32686a" stroke-linejoin="round" stroke-width="3"/><path d="M21 59L33 46 76 4 21 40Z" fill="#f9bf60"/><path d="M22 56L30 43 73 7 21 40ZM30 43L36 49" fill="none" stroke-width="2.6" stroke-linejoin="round" stroke="#32686a"/>'
const titleBody=[
    [8,163,-7,142],[144,159,4,138],[281,146,-6,107],[392,149,-4,152],[532,141,5,150]
].map(([x,y,r,f],i)=>'<text transform="translate('+x+' '+y+') rotate('+r+')" font-family="Ma Shan Zheng" font-size="'+f+'" fill="'+(i===2?'#e98a4f':rgb)+'" style="paint-order:stroke" stroke="#fff9e9" stroke-width="6" stroke-linejoin="round">'+'明天也顺路'[i]+'</text>').join('')
const logo=svg(727,262,`<g transform="translate(12 13)">${titleBody}
<path d="M54 184 C194 155 426 193 613 161 Q625 161 620 165 C420 204 203 169 54 187Z" fill="#edac57"/>
<path d="M455 42C478 9 513 13 501 35C486 55 463 39 495 21C527 3 571 41 618 11" fill="none" stroke="#518e85" stroke-width="2.8" stroke-linecap="round" stroke-dasharray="7,8"/>
<g transform="translate(611 0) scale(.82) rotate(7 32 20)">${plane}</g>
${flower(77,26,.82,15)}
<path d="M80 32Q83 48 93 52M79 36Q53 41 58 30Q71 27 79 36" fill="#6baf82" stroke="#6baf82" stroke-width="2"/>
<text x="342" y="224" font-family="Ma Shan Zheng" text-anchor="middle" fill="#366867" font-size="30" letter-spacing="6">Same Way Tomorrow</text>
<path d="M87 211l40 -1 M560 210l39 -1" stroke="#679a89" stroke-width="2.6" stroke-linecap="round"/>
</g>`,2)
fs.writeFileSync(tpl+'lettering.png',logo)
fs.writeFileSync(ink+'title.png',logo)
const app=svg(128,128,`<rect width="128" height="128" rx="30" fill="#398e87"/><path d="M4 92C42 118 43 79 24 85Q18 97 46 87" fill="none" stroke="#fae6b7" stroke-width="3" stroke-dasharray="6 4"/><g transform="translate(14 15) scale(1.27)">${plane}</g>${flower(94,91,.91)}`,4)
fs.writeFileSync('Assets/Editor/App.png',app)
fs.writeFileSync(tpl+'mark.png',svg(128,128,`<rect width="128" height="128" rx="30" fill="#398e87"/><g transform="translate(14 15) scale(1.27)">${plane}</g>${flower(94,91,.91)}`))
fs.writeFileSync(ink+'flower.png',svg(60,60,flower(30,30),2))
fs.writeFileSync(ink+'plane.png',svg(82,72,plane,3))
;(async()=>{
    const files=fs.readdirSync('Local/Art').filter(x=>x.endsWith('.png'))
    const sheet=[]
    fs.mkdirSync('Assets/StreamingAssets/art/t',{recursive:true})
    fs.mkdirSync('Local/QA',{recursive:true})
    for(let i=0;i<files.length;i++){
        const art=sharp('Local/Art/'+files[i])
        const key=path.parse(files[i]).name
        await art.clone().jpeg({quality:90,mozjpeg:true,chromaSubsampling:'4:4:4'}).toFile('Assets/StreamingAssets/art/'+key+'.jpg')
        await art.clone().resize(384,216).jpeg({quality:83,mozjpeg:true}).toFile('Assets/StreamingAssets/art/t/'+key+'.jpg')
        sheet.push({input:await art.clone().resize(336,189,{fit:'inside'}).png().toBuffer(), left: i%3*340,top:Math.floor(i/3)*194})
    }
    await sharp({create:{width:1020,height:Math.ceil(files.length/3)*194,channels:3,background:'#fff6de'}}).composite(sheet).jpeg({quality:84}).toFile('Local/QA/art.jpg')
    await sharp(logo).resize(632).flatten({background:'#fff9f0'}).png().toFile('Local/QA/title.png')
    console.log(files.join(' '))
})().catch(e=>{console.error(e);process.exitCode=1})

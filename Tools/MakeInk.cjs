// Hand-drawn interface symbols and interactive props, rasterized for Unity IMGUI.
const fs = require('node:fs'),path = require('node:path')
const { Resvg } = require('../Local/node_modules/@resvg/resvg-js')
process.chdir(path.join(__dirname,'..'))
function save(file,w,h,body,z=2) {
    const svg='<svg xmlns="http://www.w3.org/2000/svg" width="'+w+'" height="'+h+'" viewBox="0 0 '+w+' '+h+'">'+body+'</svg>'
    fs.writeFileSync('Assets/Resources/Ink/'+file+'.png',new Resvg(svg,{fitTo:{mode:'zoom',value:z}}).render().asPng())
}
const icons=[
'<path d="M6 6L25 16 6 26Z" fill="white"/>',
'<path d="M4 5q7-2 12 3q4-5 12-3v21q-6-2-12 2q-6-4-12-2ZM16 8v19"/>',
'<path d="M5 8h22M5 16h22M5 24h22"/><path d="M10 5v6M21 13v6M14 21v6" stroke-width="5"/>',
'<path d="M6 16h20M19 9l7 7-7 7"/>',
'<path d="M26 16H6M13 9l-7 7 7 7"/>',
'<path d="M7 7l18 18M25 7L7 25"/>',
'<path d="M4 12h6l7-7v22l-7-7H4ZM21 11q5 5 0 10M25 7q9 9 0 18"/>',
'<path d="M4 12h6l7-7v22l-7-7H4ZM22 12l8 8M30 12l-8 8"/>',
'<path d="M4 12V5h8M20 5h8v7M28 20v7h-8M4 20v7h8"/>',
'<path d="M5 8h22M5 16h22M5 24h22"/>',
'<path d="M6 6v8h8M6 14a11 11 0 1 1 1 8M16 10v7l4 3"/>',
'<path d="M4 15L16 4l12 11M7 13v14h7v-8h4v8h7V13"/>',
'<path d="M3 16Q15-1 29 16Q16 33 3 16ZM6 4l20 24"/><circle cx="16" cy="16" r="4"/>',
'<path d="M11 6v20M21 6v20" stroke-width="5"/>',
'<path d="M5 17l7 7L27 8" stroke-width="3.5"/>',
'<path d="M8 4h16v24l-8-6-8 6Z"/>',
'<path d="M9 14V9a7 7 0 0 1 14 0v5M5 14h22v14H5ZM16 20v3"/>',
'<path d="M16 27C0 16 1 7 8 5q5-1 8 4q4-5 8-4c8 2 9 11-8 22Z"/>',
'<path d="M4 9h6l2-4h8l2 4h6v17H4Z"/><circle cx="16" cy="17" r="5"/>',
'<path d="M4 8h24v17H4ZM4 9l12 9L28 9"/>',
'<path d="M8 20l2-11 14-3v14"/><ellipse cx="6" cy="22" rx="4" ry="3"/><ellipse cx="20" cy="21" rx="4" ry="3"/>',
'<path d="M3 5l9 3 8-3 9 3v19l-9-3-8 3-9-3ZM12 8v19M20 5v19"/>',
'<path d="M4 15h24M16 3v24"/>',
'<path d="M4 16h24"/>',
'<path d="M3 25h26M7 24V10l10-6 9 6v14M11 12v4m6-4v4m5-4v4m-8 9v-5h5v5"/>',
'<path d="M7 10V4M7 10h6M7 10a11 11 0 1 1-1 11"/>',
'<path d="M7 4h18v24H7ZM11 10h10M11 15h10M11 20h5"/>',
'<path d="M4 15h4m4-6v13m5-18v24m5-18v12m5-9v5"/>',
'<circle cx="16" cy="16" r="12"/><path d="M16 14v9M16 10h.2" stroke-width="3"/>',
'<path d="M4 23l2-6 14-14 6 6-14 14-7 1ZM17 7l5 5M5 28h23"/>',
'<path d="M10 7l11 9-11 9"/>',
'<path d="M22 7l-11 9 11 9"/>'
]
let atlas=''
icons.forEach((body,i)=>atlas+='<g transform="translate('+(i%8*36+2)+' '+(Math.floor(i/8)*36+2)+')" stroke="white" stroke-width="2.45" stroke-linejoin="round" stroke-linecap="round" fill="none">'+body+'</g>')
save('icons',288,144,atlas,3)
save('leaf',56,28,'<path fill="white" d="M2 25C11 2 33 2 54 3C40 11 42 29 2 25Z"/><path d="M3 25Q26 12 49 6" stroke="#dddddd" stroke-width="1.3" fill="none"/>')
save('gleam',28,28,'<path d="M14 0Q16 12 28 14Q16 16 14 28Q12 16 0 14Q12 12 14 0Z" fill="white"/>')
save('cat',192,148,`<g stroke-linejoin="round" stroke-linecap="round" stroke="#7d4a32" stroke-width="4"><path fill="#fdc366" d="M26 65L22 15Q21 4 33 11L69 28Q94 20 122 28L157 10Q168 5 167 17L164 61Q180 99 151 117C119 144 43 142 25 107Q15 91 26 65Z"/>
<g fill="#e9966e" stroke="none"><path d="M31 21L36 51 58 34Z M158 20L136 34 155 47Z"/><path d="M73 29l9 27 5-29m4 0 8 25 3-26m4 2 4 26 12-23" fill="#d68035"/></g>
<path d="M63 98Q79 66 95 83Q119 69 133 101C134 118 69 130 63 98Z" fill="#fff2d9" stroke="none"/>
<path d="M54 78q8-14 17-1M121 77q8-14 17 0M83 91q3 11 13 1q9 10 15-1M92 84l4 4 5-4ZM39 86L6 80m32 14L8 99M151 86l33-6m-31 13 32 5" fill="none"/>
<path d="M42 96l3-7m5 7 3-7m84 6 3-7m5 7 3-7" stroke="#e07949" stroke-width="3"/></g>`)
save('umbrella',460,297,`<g stroke="#7a6047" stroke-width="5" stroke-linecap="round" stroke-linejoin="round">
<path d="M230 13V251a26 26 0 1 0 52 0" fill="none" stroke-width="8"/><path d="M230 225v26a26 26 0 1 0 52 0" fill="none" stroke="#db8240" stroke-width="13"/>
<path fill="#fec25b" d="M9 176 Q38 39 230 33 Q415 36 451 176 Q392 140 342 178 Q285 140 230 177 Q170 140 117 178 Q51 142 9 176Z"/>
<path fill="#ffe290" d="M117 178Q136 56 230 33V177Q170 140 117 178ZM342 178Q325 60 230 33Q415 36 451 176Q392 140 342 178Z"/>
<path stroke="#fff2bb" d="M123 67Q70 91 53 123" stroke-width="9" fill="none"/></g>`)
save('stamp',132,158,`<defs><clipPath id="a"><rect width="108" height="133" x="12" y="12" rx="4"/></clipPath></defs>
<rect x="4" y="4" width="124" height="150" fill="#fff8df" stroke="#fdf4dd" stroke-width="8" stroke-dasharray="5,6"/><g clip-path="url(#a)"><rect width="132" height="150" fill="#a9dace"/><circle cx="88" cy="49" r="19" fill="#fff3b1"/><path d="M0 94L62 57 128 109V159H0Z" fill="#528f88"/><path d="M50 121H86L78 42H58Z" fill="#fcf0ce"/><path d="M45 48L67 27 91 48ZM52 99H85L83 80H54Z" fill="#ec8058"/><path d="M64 55h8v12h-8" fill="#31565c"/><path d="M0 114C66 132 78 103 135 113V158H0" fill="#72a8b6"/><path d="M9 118L41 123M70 121H109M28 134H62" fill="none" stroke="#f4e9ce" stroke-width="3"/></g>`)
save('ring',200,200,`<defs><linearGradient id="gold" x1="0" x2="1" y1=".1" y2=".4"><stop stop-color="#d79544"/><stop offset=".35" stop-color="#ffe399"/><stop offset=".5" stop-color="#fff3c2"/><stop offset="1" stop-color="#df9034"/></linearGradient></defs><g fill="none"><circle cx="100" cy="100" r="78" stroke="#9c6531" stroke-width="23"/><circle cx="100" cy="100" r="78" stroke="url(#gold)" stroke-width="18"/><path d="M38 51Q76 0 139 26" stroke="white" stroke-linecap="round" stroke-width="4"/></g>`)
save('tape',184,55,'<path fill="#fff" d="M5 4L182 1L177 7L182 11L178 17L182 23L175 27L182 33L177 39L181 44L178 51L3 54L7 48L3 43L8 36L3 29L6 23L2 19L7 14L3 9Z"/>')
save('dot',60,60,'<circle r="29.25" cx="30" cy="30" fill="#fff"/>')
save('paper',1180,200,'<path d="M5 6 L37 4 Q385 0 785 5L1155 1 Q1177 4 1175 19L1177 171Q1181 197 1159 194L777 197Q681 194 469 196L26 197 Q1 198 4 178L2 27Q1 8 5 6Z" fill="#fff"/>',1.5)
save('wash',370,84,'<path d="M19 5C136 7 286 0 351 4Q368 6 363 14L368 23L365 60Q365 78 354 76L94 80L19 79Q2 80 7 71L3 65L4 33L2 26L5 20Q2 6 19 5Z" fill="#fff"/>')
save('blush',160,160,'<defs><radialGradient id="s"><stop stop-color="white"/><stop offset=".7" stop-color="#fff" stop-opacity=".21"/><stop offset="1" stop-color="#fff" stop-opacity="0"/></radialGradient></defs><circle cx="80" cy="80" r="80" fill="url(#s)"/>',1)

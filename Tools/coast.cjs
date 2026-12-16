// Render the layered source art with @resvg/resvg-js. Run from the project root.
const {Resvg} = require('@resvg/resvg-js')
const fs = require('fs')
const out = 'Assets/Resources/Coast/'
const font = out+'LilitaOne-Regular.ttf'
const ink = '#123655', ivory = '#fff9e7'
const coverOnly = process.argv.includes('--itch')
function render(name,w,h,art,zoom=1) {
  if (coverOnly !== (name === 'cover')) return
  const svg = `<svg xmlns="http://www.w3.org/2000/svg" width="${w}" height="${h}" viewBox="0 0 ${w} ${h}" stroke-linecap="round" stroke-linejoin="round">${art}</svg>`
  const res = new Resvg(svg,{font:{fontFiles:[font],loadSystemFonts:false},fitTo:{mode:'zoom',value:zoom}})
  const folder = coverOnly ? 'Builds/Itch/' : out
  fs.mkdirSync(folder,{recursive:true})
  fs.writeFileSync(folder+name+'.png',res.render().asPng())
}
const g=(t,s,a=1)=>`<g transform="${t}" opacity="${a}">${s}</g>`
const at=(x,y,k,s,a=1)=>g(`translate(${x} ${y}) scale(${k})`,s,a)
const p=(d,c='none',stroke='none',w=1)=>`<path d="${d}" fill="${c}" stroke="${stroke}" stroke-width="${w}"/>`
const e=(x,y,r,b,c)=>`<ellipse cx="${x}" cy="${y}" rx="${r}" ry="${b}" fill="${c}"/>`
const box=(x,y,w,h,r,c,s='none',l=1)=>`<rect x="${x}" y="${y}" width="${w}" height="${h}" rx="${r}" fill="${c}" stroke="${s}" stroke-width="${l}"/>`
const grad=(id,...colors)=>`<defs><linearGradient id="${id}" x2="0" y2="1">${colors.map((c,i)=>`<stop offset="${i/(colors.length-1)}" stop-color="${c}"/>`).join('')}</linearGradient></defs>`
const star=p('M0 -28 Q4 -5 23 0 Q4 4 0 28 Q-4 4 -23 0 Q-4 -5 0 -28','#fff9b5')
const cloud = c=>p('M-260 0 Q-265 -18 -205 -19 Q-198 -55 -138 -47 C-120 -136 -15 -132 14 -75 Q90 -100 103 -37 Q177 -57 194 -17 Q243 -17 262 0Z',c)
const palm=(x,y,k,a)=>g(`translate(${x} ${y}) rotate(${a}) scale(${k})`,
 p('M-16 6 Q27 -91 -3 -206 L9 -206 Q47 -95 13 6','#915240')+
 p('M-9 4 Q33 -104 0 -204 Q38 -104 3 4','#ef9d51')+
 [-90,-45,4,55,109].map((r,i)=>g('translate(0 -200) rotate('+r+')',
 p('M0 0 Q18 -119 143 -79 Q102 -72 81 -44 L67 -49 L72 -36 L51 -21 L39 -27 L39 -13Z',i%2?'#087a70':'#009c77')+
 p('M0 0 Q18 -119 143 -79 Q53 -78 0 0',i%2?'#5fd960':'#c8ef53'))).join('')+e(0,-198,15,13,'#95503b'))
let sea=grad('sky','#1caef0','#67dcff','#d7fbf5','#fff3bd')+box(0,0,2048,676,0,'url(#sky)')+
 grad('sea','#48e7ea','#11bfdc','#0889c5','#1462af')+box(0,667,2048,500,0,'url(#sea)')+
 e(1590,278,155,155,'#fffce532')+e(1590,278,129,129,'#fffcd751')+e(1590,278,107,107,'#fffbc4')
for(const [x,y,k] of [[45,221,.93],[500,157,.34],[1850,399,1.47],[1475,419,.47],[298,494,1.55],[708,533,.63],[1130,509,.58],[2048,125,.62]]) {
 sea+=at(x,y,k,cloud('#caf5ff')+at(-15,-15,.92,cloud('#fffff3')))
}
let seed=91
const random=()=> (seed=seed*16807%2147483647)/2147483647
for(let i=0;i<19;i++){
 const x=i*126-80,h=random()*119+20
 sea+=box(x-55,667-h,202,h+100,82,'#8ad9df')
}
sea+=box(0,667,2048,500,0,'url(#sea)')+box(0,665,2048,6,0,'#e2ffff')
for(let i=0;i<184;i++){
 const x=random()*2048, y=random()*446
 sea+=box(x,672+y,random()*96+9,3+y/50,7,i%3?'#bbfff959':'#0064aa31')
}
for(let i=0;i<36;i++){
 sea+=e(1590+(random()-.5)*340,676+random()*250,random()*86,4,'#fffbc483')
}
for(const [x,y,k] of [[479,241,1],[390,223,.66],[431,290,.49],[1801,180,.85],[1735,155,.63],[1267,313,.44]]){
 sea+=at(x,y,k,p('M-30 -10 Q-8 -11 0 5 Q8 -11 27 -15','none','#2371a1',7))
}
const tower=p('M-23 0 L-14 -152 H14 L23 0Z','#fffde9')+p('M-18 -117 H18 L19 -89 H-19Z M-21 -58 H21 L22 -30 H-22Z','#ff6853')+
 box(-23,-158,46,9,4,ink)+box(-15,-183,30,25,1,'#ffc547',ink,5)+p('M-24 -184 L0 -206 L24 -184Z','#f24d45')+
 box(-5,-81,10,15,4,ink)+box(-8,-20,16,23,6,ink)
const island=p('M-193 0 Q-156 -8 -134 -52 Q-104 -84 -50 -60 Q-12 -113 51 -80 Q64 -93 103 -61 L132 -17 L196 0Z','#178fa0')+
 p('M-161 -12 Q-134 -69 -69 -68 Q-10 -121 77 -85 L118 -61 L130 -34 Q-26 -60 -161 -12','#33c679')+
 p('M-121 -47 Q-30 -124 75 -86 L112 -64 Q14 -86 -121 -47','#b5ec60')+
 e(0,0,235,11,'#fff1a8')
sea+=at(272,697,1.24,at(21,-82,1,tower)+palm(-86,-51,.48,-20)+island)+at(1946,749,1.6,palm(-32,-73,.85,-28)+palm(46,-66,.56,12)+island)
const sail=p('M-62 0 H63 L40 24 H-35Z',ink)+p('M-59 1 H57 L43 13 H-48Z','#ff6853')+p('M-53 -9 L9 -106 L9 -9Z M17 -88 L53 -9 H17Z','#fffde9')+p('M10 -105 V-124 L-22 -115Z','#f55447')+e(2,23,82,5,'#a5fff7')
sea+=at(1520,731,.77,sail)+at(541,786,.54,sail)
for(const [x,y,k] of [[637,711,.66],[357,868,.78],[1460,895,.74],[1730,787,.55],[1854,923,1],[120,800,.52],[671,921,.51]])sea+=at(x,y,k,star)
function bush(x,y,k){
 return at(x,y,k,[-75,-49,-12,23,43,72,98].map((a,i)=>g('rotate('+a+') scale('+(i%2?.75:1)+')',
 p('M0 0 Q-72 -117 -20 -248 Q64 -195 58 -104 L24 -114 L56 -86 Q46 -38 0 0',i%2?'#078584':'#085779')+p('M0 0 Q-72 -117 -20 -248 Q23 -120 0 0',i%2?'#18b48f':'#08768a'))).join(''))
}
const bloom = [0,72,144,216,288].map(a=>g('rotate('+a+')',e(0,-25,21,30,'#ff7056'))).join('')+e(0,0,15,15,'#ffea75')
for(const dir of [1,-1])sea+=g(dir>0?'translate(0 0)':'translate(2048 60) scale(-1 1)',bush(16,1124,1.53)+bush(283,1220,1)+bush(447,1250,.77)+at(174,1020,1.19,bloom)+at(95,1093,.78,bloom)+at(341,1121,.66,bloom))
render('sea',2048,1152,sea)
render('spark',64,64,at(32,32,1,star),2)
const titleGrad = grad('gold','#fffba5','#ffde47','#ffab20')
const chars = [['S',99,180,-10],['Q',211,159,-6],['U',338,150,-3],['A',458,150,3],['R',579,159,6],['E',693,180,10]]
let title=titleGrad
for (const [offset,fill,stroke,w] of [[16,ink,ink,31],[8,'#f4771f',ink,28],[14,'#f4771f','#f4771f',5],[0,'url(#gold)','#fff8bf',5]]){
 title+=chars.map(([letter,x,y,r])=>g(`translate(${x} ${y+offset}) rotate(${r})`,`<text font-family="Lilita One" font-size="194" text-anchor="middle" fill="${fill}" stroke="${stroke}" stroke-width="${w}">${letter}</text>`)).join('')
}
render('title',800,252,title,2)
const cat='M23 78 Q26 13 40 14 Q53 11 94 43 Q129 39 164 43 Q207 10 219 14 Q232 15 234 83 Q241 108 238 184 Q238 234 186 237 Q128 241 68 237 Q18 236 18 184 Q14 108 23 78Z'
let body=grad('fur','#ff9c65','#ff7053','#fa454b')+p(cat,'#bf364c',ink,10)+
 at(6,1,.952,p(cat,'url(#fur)'))+
 p('M37 65 Q37 41 44 31 L69 47Z M193 47 L215 30 Q221 47 220 65Z','#ce414a')+
 p('M39 86 Q42 64 69 61 M81 60 H85','none','#ffcea0',9)+
 e(126,178,51,33,'#ffe4bd')+
 e(59,172,21,11,'#ff4053')+e(198,172,21,11,'#ff4053')+
 p('M118 157 Q128 154 138 157 Q141 161 128 168 Q115 161 118 157',ink)+
 p('M106 173 Q116 185 128 169 Q139 185 150 173','none',ink,6)+
 p('M6 151 L34 158 M7 178 L34 175 M222 158 L250 151 M222 175 L249 178','none',ink,6)
const eye=(x)=>e(x,139,14,21,ink)+e(x-4,130,5,6,'white')
render('cat',256,256,body+eye(80)+eye(176),2)
if (coverOnly) {
  const board = box(88,341,454,95,30,ink) + box(88,337,454,87,30,'#1d5478',ink,7)
  const tiles = [0,1,2,3,4].map(i=>{
    const x = 99+i*87
    return box(x,348,84,68,15,i<3?'#c33953':'#9cccd6')+
      box(x,348,84,58,15,i<3?'#ff7358':'#fffdf0')+
      e(x+42,377,6,4,i<3?'#ffac78':'#d6e5df')
  }).join('')
  const mascot = g('translate(315 277) rotate(-7) scale(.94) translate(-128 -128)',body+eye(80)+eye(176))
  render('cover',630,500,g('scale(.308 .435)',sea)+board+tiles+mascot+
    at(59,8,.64,title)+at(160,209,.8,star)+at(458,264,.65,star)+at(483,238,.33,star),2)
}
render('happy',256,256,body+p('M65 143 Q80 113 95 143 M161 143 Q176 113 191 143','none',ink,11),2)
render('blink',256,256,body+p('M65 143 H95 M161 143 H191','none',ink,9),2)
for(const [name,top,side,edge] of [['cream','#fffbea','#f1c99e',ink],['gold','#ffdc42','#ff9b28',ink],['dark','#194b72','#102f52','#102f52'],['ice','#d4f7fa','#72c8db',ink],['coral','#ff745a','#dc4250',ink],['mint','#73eed0','#2bccb7',ink],['panel','#fff9e7','#fad598',ink]]) {
 render(name,128,128,box(4,5,120,119,32,side,edge,8)+box(8,7,112,104,28,top)+p('M16 32 Q20 14 40 14 H88','none','#ffffff55',6))
}
for(const [name,base,top,spot] of [['tile','#9cccd6','#fffdf0','#d6e5df'],['paint','#c33953','#ff7358','#ffac78'],['rock','#0c2d4e','#467696','#355878'],['arrow','#e18728','#ffdb50','none'],['gate','#654ab7','#b9a0ff','none']]){
 let art=box(5,5,150,151,26,base)+box(5,4,150,138,25,top)+box(17,10,126,43,21,'#ffffff29')
 art+=name=='rock'?p('M43 53 L67 35 H110 L128 80 L96 109 H50 L34 81Z',spot)+p('M43 53 L67 35 H110 L89 61 L56 69Z','#7ca7bb'):e(80,75,10,10,spot)
 if(name=='gate')art+=e(80,74,51,50,'#563491')+e(80,74,39,39,'#fff8ed')+e(80,74,31,31,'#915cf1')+at(80,74,.8,star)
 render(name,160,160,art,2)
}
const icons={
 play:'M32 19 L80 50 L32 81Z',
 levels:'M19 19 H42 V42 H19Z M58 19 H81 V42 H58Z M19 58 H42 V81 H19Z M58 58 H81 V81 H58Z',
 pause:'M28 21 H39 V79 H28Z M61 21 H72 V79 H61Z',
 home:'M12 48 L50 15 L88 48 H78 V82 H58 V59 H42 V82 H22 V48Z',
 back:'M77 50 H22 M48 22 L20 50 L48 78',
 right:'M19 50 H77 M51 22 L80 50 L51 78',
 rail:'M15 34 H85 M15 66 H85',
 undo:'M40 20 L15 42 L40 63 M20 42 H57 Q88 42 82 64 Q79 81 54 81',
 reset:'M19 23 V46 H42 M20 44 A32 32 0 1 1 24 71',
 hint:'M40 68 C40 56 23 55 23 37 A27 27 0 1 1 77 37 C77 55 60 56 60 68Z M44 83 H56',
 sound:'M14 39 H29 L48 21 V79 L29 61 H14Z M63 36 Q75 50 63 64 M76 21 Q99 50 76 79',
 mute:'M14 39 H29 L48 21 V79 L29 61 H14Z M63 39 L85 61 M63 61 L85 39',
 edit:'M18 82 L23 60 L67 16 Q71 12 76 17 L84 25 Q89 30 84 35 L40 78Z M57 26 L74 43',
 check:'M16 53 L40 77 L84 23',
 close:'M24 24 L76 76 M76 24 L24 76',
 lock:'M32 42 V31 A18 18 0 0 1 68 31 V42 M23 42 H77 V82 H23Z',
 star:'M50 10 L62 35 L90 39 L70 59 L75 87 L50 74 L25 87 L30 59 L10 39 L38 35Z'
}
for (const [name,d] of Object.entries(icons)) {
 const solid = ['play','levels','pause','home','lock','star'].includes(name)
 render('i-'+name,100,100,p(d,name=='star'?'#ffcf39':solid?ink:'none',ink,solid?7:11),2)
}
render('dock',160,160,box(5,5,150,151,26,'#228eae')+box(5,4,150,138,25,'#6ef3ec')+
 e(80,41,12,12,ink)+e(80,41,5,5,'#6ef3ec')+
 p('M80 56 V110 M61 65 H99 M39 84 Q46 109 80 112 Q115 109 121 84 M34 95 L39 80 L53 88 M107 88 L121 80 L126 95','none',ink,9),2)
render('i-shirt',100,100,p('M33 16 Q50 42 67 16 L93 32 L81 52 L70 45 V84 H30 V45 L19 52 L7 32Z','#ff795e',ink,7)+at(50,56,.47,star),2)

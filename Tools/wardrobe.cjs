// Each costume is a strip of three 256px frames. IDs are stable save keys.
const fs = require('fs')
const {Resvg} = require('@resvg/resvg-js')
const out = 'Assets/Resources/Coast/Skins/'
fs.mkdirSync(out,{recursive:true})
const D='#153450', W='#fff9e5', Y='#ffd248', R='#ff5356', B='#42bcf4', G='#74de87', V='#ad7cee', P='#ff90bb', T='#43e2c2', O='#ff9741'
const g=(s,t)=>'<g transform="'+t+'">'+s+'</g>'
const p=(d,c=D,k='none',w=7)=>'<path d="'+d+'" fill="'+c+'" stroke="'+k+'" stroke-width="'+w+'"/>'
const e=(x,y,r,b,c,k='none',w=7)=>'<ellipse cx="'+x+'" cy="'+y+'" rx="'+r+'" ry="'+b+'" fill="'+c+'" stroke="'+k+'" stroke-width="'+w+'"/>'
const q=(x,y,w,h,r,c,k='none',l=7)=>'<rect x="'+x+'" y="'+y+'" width="'+w+'" height="'+h+'" rx="'+r+'" fill="'+c+'" stroke="'+k+'" stroke-width="'+l+'"/>'
const line=(d,c=D,w=7)=>p(d,'none',c,w)
const pair=s=>s+g(s,'translate(256 0) scale(-1 1)')
const star=(x,y,s,c=Y)=>g(p('M0 -20 L6 -7 L21 -6 L10 4 L13 19 L0 12 L-13 19 L-10 4 L-21 -6 L-6 -7Z',c),'translate('+x+' '+y+') scale('+s+')')
const ears=(c,i)=>pair(e(55,54,36,36,c,D)+e(55,54,21,21,i))
const points=(c,i)=>pair(p('M26 87 Q25 -1 46 14 L111 59Z',c,D)+p('M42 62 L42 29 L77 54Z',i))
const snout=(c=W)=>e(128,175,47,32,c)+p('M116 158 Q128 151 140 158 Q141 165 128 171 Q115 164 116 158')+line('M106 174 Q117 186 128 171 Q139 186 150 174',D,5)
const beak=p('M108 166 Q128 150 148 166 Q128 192 108 166',O,D,4)
const goggles=pair(q(45,109,65,52,22,'#c8f8ff',D,6))+line('M110 129 H146')
const gogglesRim=pair(line('M39 133 H24 M62 121 L73 115',W,6))
const cross=c=>p('M120 19 H136 V33 H150 V49 H136 V63 H120 V49 H106 V33 H120Z',c)
const leaves=c=>p('M130 85 L74 47 L106 48 L90 11 L126 30 L157 7 L149 37 L193 32Z',c,D,6)
const scarf=c=>q(33,199,190,31,14,c,D,6)+q(155,202,35,46,8,c,D,5)
const cap=(c,tag='')=>p('M28 87 Q29 12 128 12 Q226 12 228 87Z',c,D)+q(18,71,220,26,13,c,D)+tag
const band=c=>q(26,61,204,32,15,c,D,5)
const hood=c=>q(41,83,174,126,56,c,D,5)
const fins=c=>pair(p('M30 124 Q-7 123 10 177 Q23 180 37 162Z',c,D))
const stripe=c=>pair(line('M27 112 L52 122 M27 145 L48 149',c,9))
const jewel=(x,y)=>g(p('M0 -15 Q2 -2 13 0 Q2 3 0 15 Q-3 3 -13 0 Q-3 -3 0 -15',W),'translate('+x+' '+y+')')
const skins = []
function add(name,base,back='',pattern='',mouth='',front='',eyes=D){
 const i=skins.length+1
 const rim=q(20,41,216,199,52,base,D,9)
 const body=rim+q(25,46,206,190,46,'#16134749')+q(25,45,206,172,46,base)+
   p('M40 143 V91 Q40 57 77 57 H178 Q215 56 218 90 Q176 71 126 88 Q50 98 40 143','#ffffff16')
 const shine=line('M40 89 Q45 63 71 62 M85 62 H90','#ffffff8a',8)
 const face=pair(e(56,167,17,9,'#ff385365'))+(mouth||line('M111 164 Q127 186 145 164'))
 const poses=[
  pair(e(79,138,13,18,eyes)+e(76,131,4.8,5,eyes===W?B:W)),
  pair(line('M65 141 H93',eyes,8)),
  pair(line('M64 143 Q78 114 94 143',eyes,9))
 ]
 const frames=poses.map((expr,k)=>g(back+body+shine+pattern+face+expr+front,'translate('+256*k+' 0)')).join('')
 const id=name.toLowerCase().replaceAll(' ','-')
 skins.push({name,id,art:back+body+shine+pattern+face+poses[0]+front})
 save(out+id+'.png',768,256,frames)
}
function save(file,w,h,body){
 const svg='<svg xmlns="http://www.w3.org/2000/svg" width="'+w+'" height="'+h+'" stroke-linejoin="round" stroke-linecap="round">'+body+'</svg>'
 fs.writeFileSync(file,new Resvg(svg).render().asPng())
}
// Beach buddies, following the original cat.
add('Cherry','#ff505b','',pair(e(53,163,14,8,'#df304a')),line('M106 159 Q128 193 150 159',D,9))
add('Panda',W,ears(D,'#477597'),pair(e(80,139,32,36,D)),snout('#ffeddf'),'',W)
add('Cinnamon','#d98a4a',ears('#d98a4a','#f6c778'),'',snout('#ffdc9d'))
add('Peaches','#ffa6b6',points(P,'#e4547e'),'',e(128,171,40,26,'#ff718e',D,5)+pair(e(114,171,5,10,D)))
add('Biscuit','#ffce85','',e(76,117,40,48,'#b87945'),snout(),pair(p('M69 48 Q-4 -5 10 94 Q20 135 69 48','#9b593a',D)))
add('Maple',O,points(O,D),pair(p('M25 132 Q91 153 134 214 L78 216 Q21 215 25 132',W)),snout())
add('Mochi',W,pair(q(48,4,49,102,25,W,D)+q(61,15,23,73,12,P)),'',snout('#ffe0ea'),e(127,161,10,7,'#e97292'))
add('Tango',O,ears(O,W),stripe(D)+p('M91 46 L106 86 L117 46 H139 L149 86 L163 46 M117 46 L128 99 L139 46'),snout())
// Lagoon
add('Spout',B,fins(B)+line('M127 47 Q100 -3 83 22 M127 47 Q153 -3 174 22',D,18)+line('M127 47 Q100 -3 83 22 M127 47 Q153 -3 174 22','#80fafa',9),p('M36 192 Q130 158 220 192 Q202 218 176 217 H79 Q56 217 36 192',W))
add('Inky','#de78ee',[39,84,128,172,217].map(x=>q(x-17,188,35,59,17,'#be66d9',D)).join(''),pair(e(84,86,12,9,'#ffc8ef'))+e(128,69,15,12,'#ffc8ef'),e(128,169,19,18,P,D,6)+e(128,169,7,7,D))
add('Reef',O,fins(O),pair(p('M75 46 Q115 130 67 215 Q45 210 34 194 Q83 130 39 64 Q56 46 75 46',W)))
add('Kelp',G,fins('#359978'),pair(p('M37 91 L65 53 L105 53 L88 90Z','#36b890'))+p('M97 46 L108 88 H148 L159 46','#36b890'),line('M94 166 Q128 188 162 166'))
add('Lotus','#ffbad8',pair(line('M28 121 L9 88 M28 132 L9 130 M28 140 L9 168',D,17)+line('M28 121 L9 88 M28 132 L9 130 M28 140 L9 168','#fb548b',10)),pair(e(108,91,6,6,P)))
add('Pebble','#a7d5df',fins('#97c3d8'),'',snout(),pair(line('M5 159 L42 166 M8 183 L44 180',D,5)))
add('Chomp','#6799d9',p('M77 63 Q171 -33 163 66Z','#6296d3',D)+fins('#6296d3'),'',p('M83 165 Q127 181 173 165 Q131 229 83 165',D)+p('M103 173 L112 187 L119 175 M137 175 L144 187 L153 173',W))
add('Pip',Y,fins(O)+p('M80 67 L79 18 L114 42 L130 7 L150 45 L181 26 L169 71Z',O,D),pair(e(65,85,7,7,O)+e(95,76,10,10,O)),e(128,166,21,12,O,D,4))
add('Skipper','#315277',fins(D),pair(e(94,148,62,66,W)),beak)
// Picnic
add('Berry',R,'',pair(e(58,100,4,8,W)+e(80,76,4,8,W)+e(84,189,4,7,W)),'',leaves(G))
add('Clementine',O,p('M130 51 Q110 3 183 13 Q185 48 130 51',G,D),pair(e(57,88,4,4,'#ea6b28')+e(68,92,3,3,'#ea6b28')))
add('Melon','#ff6f76','',p('M26 164 Q128 219 230 164 Q231 233 178 235 H76 Q25 232 26 164','#2ec58d')+line('M30 164 Q128 220 226 164','#cdffac',10)+pair(e(80,92,5,10,D)+e(110,73,5,10,D)))
add('Guac','#269f70','',q(42,60,172,156,50,'#d1f576')+e(128,188,39,32,'#c57939',D,4)+e(115,174,9,5,'#ffa168'),line('M112 136 Q128 155 144 136'))
add('Sunny',Y,'',pair(line('M34 90 L94 53 M44 65 L100 96 M52 190 L87 210','#f5a433',9)),'',leaves('#11bd83'))
add('Kiwi','#ae7245','',q(35,56,186,164,73,'#a9ec65')+e(128,140,42,48,'#f4ffbc')+pair(e(88,96,4,7,D)+e(109,85,4,6,D)+e(94,174,4,6,D)))
add('Custard','#ffe58a','',p('M26 96 Q27 44 81 45 H181 Q226 46 230 99 Q191 69 174 98 Q157 117 135 97 Q106 72 84 100 Q72 118 53 98 Q41 87 26 96','#bb6835'),'',e(128,41,26,24,R,D)+line('M128 26 Q126 10 145 6',D,6))
add('Sprinkles','#efab64','',q(30,52,196,158,46,'#ff9ecb')+pair(line('M51 95 L64 81 M86 188 L73 182',W,8)+line('M93 73 L104 88 M205 72 L191 84',T,7))+e(128,115,18,17,'#cf7740',D,5))
add('Onigiri',W,'',q(86,184,84,52,6,D)+pair(line('M64 91 L73 85 M110 72 L107 79','#cea765',5)))
// Harbor jobs
add('Captain',Y,'',scarf(B),'',cap(W,star(128,46,1.1))+q(47,78,162,24,13,D))
add('Scuba',T,line('M225 146 H244 V25 H226',D,15)+line('M225 146 H244 V25 H226',O,7),q(33,89,190,85,34,'#8dfbff',D,10),e(128,183,27,26,B,D,8)+line('M116 183 H140'),pair(line('M51 115 L66 103',W,7)))
add('Chef',O,'',scarf(R),'',e(75,56,47,35,W,D)+e(181,56,47,35,W,D)+e(128,43,52,37,W,D)+q(46,62,164,38,11,W,D)+q(58,44,140,28,11,W))
add('Black Fin','#fbc078','',scarf(R),line('M115 171 Q139 175 149 158'),cap(D,cross(W))+line('M220 72 L86 162',D,9)+e(178,137,32,29,D)+star(178,137,.65,W))
add('Lookout',O,'',scarf(W),'',band(R)+pair(q(31,111,85,53,18,D)+line('M47 142 L66 120 M64 151 L89 121',B,6))+line('M113 125 H143'))
add('Painter','#b4a2ff','',scarf(Y)+e(43,122,11,17,T)+e(210,157,12,9,R),'',g(e(120,54,105,41,R,D)+q(42,71,161,17,8,D)+line('M126 25 L109 8',D,8),'rotate(-8 124 55)'))
add('Scout','#efac6a','',scarf(G),'',cap('#dca559',band('#975633'))+q(8,80,240,22,11,'#f7cc7c',D,6))
add('Medic',P,'',scarf(W),'',cap(W,cross(R)))
add('Builder',V,'',scarf(O),'',cap(Y,line('M105 28 V60 M151 28 V60','#ef9217',10)))
// Sky
add('Beacon','#79dfed',line('M128 51 V17')+e(128,21,16,16,R,D)+pair(q(7,105,32,62,12,O,D)),q(37,98,182,78,31,D)+q(99,67,58,13,6,B),line('M109 152 H147',G,6),'',T)
add('Orbit','#8affae',pair(line('M78 68 L54 29',D,11)+e(54,26,17,17,V,D)),e(128,77,11,16,T))
add('Luna','#8f87f2','',e(123,79,32,29,Y)+e(135,71,25,24,'#8f87f2')+jewel(68,94)+jewel(197,62)+star(179,90,.48))
add('Ray',Y,Array.from({length:12},(_,i)=>g(p('M101 41 L128 5 L155 41Z',O,D,5),'rotate('+i*30+' 128 128)')).join(''),pair(e(56,167,20,12,O)))
add('Mystic',V,'',scarf(T),'',p('M38 84 Q104 -8 186 9 L161 34 L213 89Z',D,D)+q(17,79,222,23,10,'#6948c1',D)+star(123,53,1.13)+jewel(168,69))
add('Ember',G,points(O,Y)+fins(T),p('M96 45 L128 103 L160 45','#1cbc87'),snout('#a2ff9a'),pair(e(109,165,5,5,D)))
add('Prism','#ffcdee',points(W,P),pair(e(74,68,29,27,T)+e(107,66,28,29,V)),snout(W),p('M104 79 L129 7 L151 79Z',Y,D)+line('M119 48 L137 36',W,5))
add('Sentry','#abbcd4',e(150,34,36,27,R,D),q(32,109,192,55,15,D),q(118,177,20,25,8,D),pair(line('M69 182 V201 M92 180 V205',D,7))+p('M25 96 L128 66 L231 96 L128 113Z','#e5faff',D,5),Y)
add('Nova',W,pair(q(8,107,30,71,12,O,D)),q(36,72,184,135,62,'#265997',D)+line('M64 107 Q73 91 110 89','#76d9ff',10),line('M112 165 Q128 181 144 165',W),star(194,94,.66),W)
// Celebrations
add('Squash',O,q(111,12,35,50,8,G,D),pair(line('M82 52 Q26 119 80 207','#ef6d20',11)),p('M92 162 L117 171 L127 163 L146 174 L167 157 Q139 222 92 162'))
add('Count','#c7aaff',p('M77 227 L6 152 L250 152 L186 229Z',R,D),p('M26 106 Q19 42 92 44 H180 Q229 44 230 106 Q185 55 128 98 Q72 55 26 106'),p('M93 161 Q129 174 163 161 Q135 211 93 161')+pair(p('M104 166 L112 181 L119 167',W)))
add('Wisp',W,fins(W),pair(e(58,181,11,5,'#8fe8ff')),e(128,172,10,14,D),g(q(162,51,51,14,7,P)+line('M179 30 V76 M199 30 V76',P,7),'rotate(24 188 52)'))
add('Honey',Y,pair(line('M83 62 L66 24',D,10)+e(66,22,14,14,D))+fins(W),stripe(D)+band(D))
add('Dot',R,pair(line('M90 51 L75 26',D,10)+e(75,21,14,14,D)),pair(e(62,86,17,17,D)+e(56,192,12,12,D))+e(128,66,15,15,D))
add('Lily','#79e57c',ears('#79e57c',W),e(128,197,78,21,'#beff88'),line('M89 164 Q128 187 167 164'),star(188,61,1.18,P)+e(188,61,8,8,Y))
add('Noel','#ffcda4','',e(128,185,87,47,W),snout(W),cap(R)+q(15,68,226,33,15,W,D)+e(225,54,24,24,W,D))
add('Snowcap','#e5faff','',scarf(R),p('M114 151 L165 163 L114 170Z',O,D,4),q(61,11,134,73,16,D)+q(61,47,134,22,4,T)+q(19,68,218,24,12,D))
add('Ribbon',T,'',q(107,46,42,188,6,R)+q(25,86,206,21,5,R),'',pair(p('M126 55 Q55 59 64 19 Q82 -2 126 42Z',R,D))+e(128,47,18,17,Y,D))
if(skins.length!==53) throw Error('Wardrobe size')
if(process.argv[2])save(process.argv[2],1350,900,skins.map(({art},i)=>g(art,'translate('+i%9*150+' '+Math.floor(i/9)*150+') scale(.58)')).join(''))
console.log(JSON.stringify(skins.map(s=>s.name)))

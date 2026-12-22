"""Render original vector UI assets using librsvg and Cairo."""
from ctypes import CDLL,c_void_p as P,c_int as I,c_char_p as S,c_size_t
from pathlib import Path
out=Path(__file__).resolve().parents[1]/'Assets/Resources/Interface'
out.mkdir(exist_ok=True)
def bind(lib,name,result,*args):
    f=getattr(CDLL(lib),name)
    f.argtypes=args;f.restype=result
    return f
svg=bind('librsvg-2.so.2','rsvg_handle_new_from_data',P,S,c_size_t,P)
draw=bind('librsvg-2.so.2','rsvg_handle_render_cairo',I,P,P)
surface=bind('libcairo.so.2','cairo_image_surface_create',P,I,I,I)
context=bind('libcairo.so.2','cairo_create',P,P)
write=bind('libcairo.so.2','cairo_surface_write_to_png',I,P,S)
def asset(name,body,w=128,h=128,view='0 0 128 128'):
    data=f'<svg xmlns="http://www.w3.org/2000/svg" width="{w}" height="{h}" viewBox="{view}">{body}</svg>'.encode()
    im=surface(0,w,h)
    assert draw(svg(data,len(data),None),context(im))
    assert write(im,str(out/(name+'.png')).encode())==0
def rect(x,y,w,h,c,r=0):
    return f'<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="{r}" fill="#{c}"/>'
def dot(x,y,r,c):return f'<circle cx="{x}" cy="{y}" r="{r}" fill="#{c}"/>'
def path(d,c):return f'<path d="{d}" fill="#{c}"/>'
def line(d,c='ffffff',w=2):return f'<path d="{d}" stroke="#{c}" stroke-width="{w}" fill="none" stroke-linecap="round" stroke-linejoin="round"/>'
def label(x,y,t,size,c,space=0):
    return f'<text x="{x}" y="{y}" letter-spacing="{space}" fill="#{c}" font-family="DejaVu Sans" font-size="{size}" font-weight="bold" text-anchor="middle">{t}</text>'
icons={
'jobs':'M8 5H5Q3 5 3 7V20Q3 22 5 22H19Q21 22 21 20V7Q21 5 19 5H16M8 3H16V7H8ZM8 14L11 17L16 11',
'crew':'M15 8A4 4 0 1 1 7 8A4 4 0 1 1 15 8M3 21V19Q3 15 10 15Q17 15 17 19V21M18 5Q23 9 18 12M20 16Q23 17 22 21',
'shop':'M2 21V7L12 2L22 7V21H18V10H6V21ZM6 14H18M6 18H18',
'clock':'M22 12A10 10 0 1 1 2 12A10 10 0 1 1 22 12M12 6V12L16 14',
'settings':'M3 6H7M11 6H21M3 18H13M17 18H21M11 6A2 2 0 1 1 7 6A2 2 0 1 1 11 6M17 18A2 2 0 1 1 13 18A2 2 0 1 1 17 18M3 12H12M16 12H21M16 12A2 2 0 1 1 12 12A2 2 0 1 1 16 12',
'close':'M6 6L18 18M18 6L6 18','back':'M15 5L8 12L15 19','check':'M4 13L10 19L20 5',
'plus':'M12 4V20M4 12H20','wrench':'M14 3L17 7L21 6Q22 13 15 13L7 21Q3 23 2 18L10 10Q8 4 14 3Z',
'bolt':'M12 2L21 7V17L12 22L3 17V7ZM16 12A4 4 0 1 1 8 12A4 4 0 1 1 16 12'}
for k,d in icons.items():asset(k,line(d,w=2.1),96,96,'0 0 24 24')
asset('star',path('M12 1L15 8L23 9L17 15L19 23L12 19L5 23L7 15L1 9L9 8Z','ffffff'),96,96,'0 0 24 24')
ink='191E2A';orange='FF9124';cream='FFF2D6'
for i,c in enumerate('FF9830 387ECB D87057 44A595 9773CD D89533 5289A7 B64F65 45875D E86B33'.split()):
    skin=['E5A16F','AD6646','F6BF8A','C47B53','EAB487'][i%5]
    hair=['472D2B','24242D','903F28','39292B','643737'][i%5]
    s=rect(1,1,126,126,'373F4C',25)+dot(64,60,52,'59626E')
    if i%3==1:s+=rect(27,48,74,61,hair,20)
    s+=path('M10 123Q12 93 48 90L80 90Q116 93 118 123Z',c)+path('M40 92L64 120L88 92Z',ink)
    s+=dot(64,91,15,skin)+dot(30,63,9,skin)+dot(98,63,9,skin)+rect(28,21,72,72,hair,29)
    s+=rect(34,32,60,62,skin,24)+path('M35 59V42L73 38L92 46V62L83 48L49 51Z',hair)
    if i%3==0:s+=path('M34 66Q63 94 94 66Q94 98 64 98Q34 98 34 66Z',hair)
    for x in (51,77):
        s+=rect(x-3,60,6,10,ink,3)+line(f'M{x-6} 55h12',hair,3)
        if i in (2,6,9):s+=line(f'M{x-11} 59h22v6q0 10 -11 10q-11 0 -11 -10Z',ink,3)
    s+=line('M58 81Q64 85 70 81',cream if i%3==0 else hair,3)
    s+=path('M26 44Q24 9 63 9Q104 9 101 44Z',c)+rect(24,38,85,9,ink,4)+rect(33,36,77,8,c,4)+rect(55,17,19,15,cream,4)
    s+=path('M38 101L48 105V125H38ZM80 105L90 101V125H80Z',ink)+rect(22,111,12,4,cream)
    asset('person'+str(i),s,256,256)
for i in range(4):
    s=rect(0,0,128,128,'414959',22)+rect(10,18,108,78,'242D38',6)+rect(10,16,108,9,'ABB4B9',3)+rect(32,27,64,4,cream,2)
    s+=path('M8 110L32 81H96L120 110Z','778796')+rect(14,107,100,6,ink,3)
    y=[68,62,51,44][i]
    for x in (23,91):
        if i>=2:s+=rect(x,32,12,74,'3999BF')+rect(x-1,30,14,7,orange)
        if i==3:s+=rect(x-9,40,8,69,'86CDE1')
    s+=rect(25,y+20,78,6,orange,2)+path(f'M31 {y}l11 -17h44l11 17Z',orange)+path(f'M39 {y}l8 -13h34l8 13Z','303F51')
    for x in (33,81):
        s+=rect(x,y+6,14,14,ink,3)
        if i<2:s+=rect(x,y+23,14,102-y-23,'F6673F' if i==0 else '42D0BA',2)
    s+=rect(29,y-2,70,17,'FA7131',5)+rect(35,y+1,14,6,cream,2)+rect(79,y+1,14,6,cream,2)+rect(52,y+4,24,7,ink,2)
    asset('bay'+str(i),s,256,256)
# Original two-colour sign, sunset skyline, open service door and parked coupe.
s='''<defs><linearGradient id="sky" x2="0%" y2="100%"><stop stop-color="#101726"/><stop offset=".26" stop-color="#3F455F"/><stop offset=".49" stop-color="#FD9968"/><stop offset=".76" stop-color="#252637"/><stop offset="1" stop-color="#13171E"/></linearGradient></defs><rect width="600" height="1200" fill="url(#sky)"/>'''
s+=dot(442,530,118,'FFCF7A')
for i in range(25):
    x=i*26;y=525-(i*53)%107
    s+=rect(x,y,27,200,'655062')+rect(x+7,y-14,9,14,'655062')
    for j in range(i%5):s+=rect(x+5,y+9+j*14,6,6,'FFBA6B')
s+=line('M0 390Q310 570 600 408M0 410Q310 585 600 424','322F42',3)+rect(519,422,10,309,'332F3F')+rect(491,435,68,6,'332F3F')
s+=path('M0 708L600 669V1200H0Z',ink)+path('M0 480L331 429L573 544V733L0 776Z','C55031')+path('M331 430L573 544V730L331 755Z','763335')
s+=path('M0 478L333 424L592 545V562L331 455L0 509Z','272637')+path('M0 482L330 431V437L0 490Z',orange)
s+=path('M34 552L301 520V753L34 765Z','242635')+path('M45 572L289 546V725L45 736Z','424055')
for j in range(4):s+=line(f'M42 {557+j*9}l253 -29','AAAAA4',6)
s+=line('M68 605L264 587','FFF6CE',7)+rect(57,658,85,75,'C94629',3)
for j in range(5):s+=rect(63,665+j*13,71,4,ink)
for x in (365,423,481):
    s+=rect(x,578,48,85,ink)+rect(x+4,582,40,72,'FFAD4F')+rect(x+21,580,4,79,ink)+rect(x,614,46,4,ink)
s+=path('M0 754L321 728L600 754V793L0 808Z','47394A')+path('M0 803L550 767L600 798L0 891Z','313040')
s+='<ellipse cx="314" cy="800" rx="226" ry="34" fill="#121620"/>'
for x in (176,404):s+=dot(x,770,47,'121621')+dot(x,770,28,'748298')+dot(x,770,17,'253344')+dot(x,770,7,orange)
s+=path('M106 721L151 694L211 635Q231 619 349 630L431 686L510 709L528 764L504 783L452 785Q450 718 405 718Q357 718 355 782H226Q225 718 173 718Q128 718 128 780L98 765Z','E34A29')
s+=path('M108 722L151 689L210 633Q239 615 350 629L432 683L515 710L423 702L388 695L155 711Z','FF942F')
s+=path('M176 689L221 642L268 637L274 686ZM284 686L277 637L324 642L380 687Z','2C374C')+path('M341 642L364 651L424 683L397 683Z','A7CFD0')
s+=path('M286 681L290 643L308 643L349 680Z','526982')+rect(248,703,25,6,ink,3)+path('M232 752L344 740L339 768H232Z','A23629')+rect(461,720,56,15,cream,6)+rect(465,748,58,13,ink,3)+rect(105,728,22,15,'FECC4D')
s+='<g transform="translate(300 294) skewX(-12)">'+label(0,7,'REDLINE',100,'10131E',-4)+label(0,0,'REDLINE',100,cream,-4)+rect(-212,19,427,55,'FF8B24',6)+label(4,62,'GARAGE',50,'151925',11)+'</g>'
s+=path('M278 187L296 149H310L292 187ZM300 187L318 149H332L314 187ZM256 187L274 149H288L270 187Z',orange)
asset('Launch',s,1024,2048,'0 0 600 1200')

# The route network is drawn under live property pins and price controls.
atlas=rect(0,0,344,290,'183448',16)
atlas+='<clipPath id="coast"><rect width="344" height="290" rx="16"/></clipPath><g clip-path="url(#coast)">'
atlas+=path('M0 11L42 23L58 15L110 33L135 14L160 25L205 3L259 28L326 3L344 12V290H0Z','34504e')
atlas+=path('M0 87L99 68L174 89L231 54L344 78V150L301 170L195 135L80 169L0 152Z','584a43')
atlas+=path('M0 217L68 232L153 203L211 233L288 208L344 224V290H0Z','374354')
atlas+=line('M344 130Q250 141 237 171T161 192Q99 163 77 210T0 222','286080',16)
for x,y in [(14,111),(94,87),(143,104),(202,81),(319,93),(247,121),(50,100)]:
    atlas+=path(f'M{x} {y}l12 -19l13 19Z','847264')
    atlas+=path(f'M{x+8} {y-12}l4 -7l5 7Z','ccc4ac')
for x in range(0,360,21):
    atlas+=line(f'M{x} 230l-22 68','4a586b',3)
for y in [235,249,263,277]:atlas+=line(f'M0 {y}H344','4a586b',3)
for x in range(10,350,22):
    atlas+=dot(x,160+x%23,5,'486c5c')+dot(x+6,160+x%23,3,'679178')
for d in ['M-5 48L59 35L168 55L285 33L346 55','M59 35L77 112L57 183L81 255L210 255L288 180L279 102L285 33','M77 112L182 97L279 102M57 183L172 169L288 180M168 55L182 97L172 169L210 255']:
    atlas+=line(d,'25323f',8)+line(d,'bba988',3)
for x,y,t in [(53,12,'HARBOR'),(294,72,'HIGHLANDS'),(43,151,'LAKES'),(290,242,'METRO')]:
    atlas+=label(x,y,t,9,'e5ebdc',1.2)
asset('Coast',atlas+'</g>',1032,870,'0 0 344 290')
asset('activities',line('M17 87V62L29 52L41 27H87L99 52L111 62V87H17ZM29 52H99M25 89V102H38V89M90 89V102H103V89M31 69H44M84 69H97',w=8))
asset('flag',line('M28 112V16H100L83 42L100 70H28',w=10)+path('M34 22H55V43H34ZM55 43H76V64H55Z','FFFFFF'))

"""Paint editable, deterministic feature masks. Red = tint, green = tongue, blue = tears."""
from pathlib import Path
from math import sin,cos,pi
from PIL import Image,ImageDraw
N=256
atlas=Image.new('RGB',(16*128,5*128))
red=(255,0,0); green=(0,255,0); blue=(0,0,255)
def tile(row,index):
    im=Image.new('RGB',(N,N))
    draw=ImageDraw.Draw(im)
    def pts(points):return [(round(x*N),round(y*N)) for x,y in points]
    def line(points,w=.07,c=red):
        p=pts(points); width=max(1,int(w*N))
        draw.line(p,fill=c,width=width,joint='curve')
        for x,y in [p[0],p[-1]]:
            r=width/2;draw.ellipse((x-r,y-r,x+r,y+r),fill=c)
    def oval(x,y,w,h,c=red,outline=False):
        box=(int((x-w)*N),int((y-h)*N),int((x+w)*N),int((y+h)*N))
        draw.ellipse(box,outline=c,width=14) if outline else draw.ellipse(box,fill=c)
    def arc(x,y,w,h,a,b,stroke=.07,c=red):
        line([(x+w*cos(a+(b-a)*i/40),y+h*sin(a+(b-a)*i/40)) for i in range(41)],stroke,c)
    def spiral():
        line([(.5+.32*i/75*cos(i*.15),.5+.34*i/75*sin(i*.15)) for i in range(76)],.066)
    if row==0:
        if index<4:
            w,h=[(.23,.39),(.31,.32),(.135,.14),(.074,.36)][index]
            oval(.5,.5,w,h)
        elif index in [4,5,6,12]:
            y=[.38,.48,.56,.41][[4,5,6,12].index(index)]
            oval(.5,y+.05,.235,.26)
            slope={4:.14,5:0,6:0,12:-.16}[index]
            draw.polygon(pts([(0,0),(1,0),(1,y+slope),(0,y-slope)]),fill=0)
            line([(.18,y-slope*.64),(.82,y+slope*.64)],.075)
        elif index in [7,8]:arc(.5,.5,.33,.2,0,pi) if index==7 else arc(.5,.56,.32,.25,pi,2*pi)
        elif index==9:
            oval(.65,.77,.18,.15,blue);oval(.47,.44,.20,.30)
        elif index==10:oval(.5,.50,.25,.36,outline=True)
        elif index==11:line([(.30,.21),(.72,.5),(.30,.79)],.10)
        else:spiral()
    elif row==1 and index:
        count=[0,1,2,2,2,3,2][index]
        for j in range(count):
            x=.49+j*.12; y=.44+j*.045
            if index==6:line([(x,.52),(x+.12,.72)],.07)
            else:line([(x,y),(x+.12,y-.03),(x+(.21 if index in [3,4] else .14),y-(.30 if index==3 else .17))],.068)
    elif row==2:
        if index==0:
            arc(.30,.42,.20,.22,0,pi,.075);arc(.70,.42,.20,.22,0,pi,.075)
        elif index in [1,2,7]:
            oval(.5,.50,.31,.30 if index!=7 else .40)
            oval(.5,.62,.18,.115 if index!=2 else .20,green)
            if index==2:line([(.47,.61),(.47,.71)],.028)
        elif index==3:arc(.5,.64,.30,.20,pi,2*pi)
        elif index==4:line([(.31,.39),(.58,.46),(.40,.56),(.61,.61)],.075)
        elif index==5:oval(.5,.5,.19,.28,outline=True)
        elif index==6:line([(.25,.52),(.75,.52)],.07)
        elif index==8:arc(.5,.36,.33,.32,0,pi)
        elif index==9:line([(.2,.6),(.48,.6),(.7,.5),(.79,.34)])
        elif index==10:
            draw.polygon(pts([(.5+sin(t)**3*.30,.47-(13*cos(t)-5*cos(2*t)-2*cos(3*t)-cos(4*t))*.020) for t in [i*2*pi/80 for i in range(81)]]),fill=red)
        elif index==11:
            line([(.5,.28),(.5,.5),(.27,.67)])
            line([(.5,.5),(.73,.67)])
            oval(.5,.28,.11,.08)
        elif index==12:line([(.14+i*.72/60,.5+.1*sin(i*pi/15)) for i in range(61)])
        elif index==13:
            arc(.5,.36,.34,.20,0,pi)
            line([(.23,.49),(.32,.75),(.4,.55)],.055)
        elif index==14:oval(.5,.5,.13,.16)
        elif index==15:
            arc(.5,.32,.32,.19,0,pi)
            line([(.36,.5),(.36,.74),(.64,.74),(.64,.5)],.05)
            line([(.5,.53),(.5,.74)],.04)
    elif row==3 and index:
        if index==7:
            for x,y in [(.30,.38),(.68,.41),(.50,.66)]:oval(x,y,.065,.08)
        else:
            n={1:1,2:2,3:3,4:2,5:2,6:2}[index]
            for j in range(n):
                y=.5+(j-(n-1)/2)*.32
                line([(.17,y),(.50,y+.022*j),(.84 if index!=4 else .64,y+.09*j+(.16 if index==6 else 0))],.145 if index==4 else .055 if index==5 else .09)
    elif row==4 and index:
        if index in [1,2]:oval(.5,.5,.36,.36 if index==1 else .24)
        elif index==3:
            for x in [.22,.47,.72]:line([(x-.045,.65),(x+.085,.35)],.074)
        elif index==4:
            draw.polygon(pts([(.5+sin(t)**3*.38,.50-(13*cos(t)-5*cos(2*t)-2*cos(3*t)-cos(4*t))*.024) for t in [i*2*pi/80 for i in range(81)]]),fill=red)
        elif index==5:spiral()
        else:
            for x,y,w in [(.28,.55,.19),(.48,.44,.25),(.71,.54,.19),(.49,.60,.23)]:oval(x,y,w,w*.78)
    atlas.paste(im.resize((128,128),Image.Resampling.LANCZOS),(index*128,row*128))
for row,count in enumerate([14,7,16,8,7]):
    for i in range(count):tile(row,i)
# Decode the same masks for transparent creator swatches.
mouths=Image.new('RGBA',(16*128,128))
for x in range(16*128):
    for y in range(128):
        r,g,_=atlas.getpixel((x,y+256))
        if r+g:
            mouths.putpixel((x,y),tuple(round((i*r+j*g)/(r+g)) for i,j in zip((72,43,34),(251,126,143)))+(min(255,r+g),))
mouths.save(Path(__file__).resolve().parents[2]/'Assets/DesktopPet/Resources/Creator/Mouths.png')
atlas.save(Path(__file__).resolve().parents[2]/'Assets/DesktopPet/Art/Textures/Features.png')


"""Encode only synthetic Unity Game render frames saved by MiniGameReview."""
from pathlib import Path
import re
from PIL import Image, ImageDraw, ImageFont
root=Path(__file__).resolve().parents[2]
src=root/'Logs/GameFrames'
dst=root/'Docs/Validation/MiniGames'
import sys
log=(Path(sys.argv[1]) if len(sys.argv)>1 else dst/'review.log').read_text(encoding='utf-8-sig')
assert 'PASS' in log
for tag in ['Nine','Bomb','Water','Catch']:
    length=36 if tag=='Catch' else int(re.search(tag+r' complete frames=(\d+)',log)[1])
    seq=[]
    for i in range(length):
        with Image.open(src/f'{tag}{i:03}.png') as f:
            if i==0:
                stamp=(src/f'{tag}{i:03}.png').stat().st_mtime
            assert (src/f'{tag}{i:03}.png').stat().st_mtime>=stamp-1
            seq.append(f.convert('RGB').resize((854,round(f.height*854/f.width)),Image.Resampling.LANCZOS))
    seq[0].save(dst/(tag+'.gif'),save_all=True,append_images=seq[1:],duration=121,loop=0,disposal=2,optimize=False)
    print(tag,length,Image.open(dst/(tag+'.gif')).n_frames)
    if tag=='Catch':
        seq[17].save(dst/'Caught.png')
names=['Celebrate','Angry','Sad','Guilty','Nervous','Smug','Shocked','Cry','Laugh','CoverEars','Beg','TurnAway']
labels='开心 生气 失落 心虚 紧张 得意 惊讶 哭泣 大笑 捂耳朵 请求安慰 转身'.split()
out=Image.new('RGB',(960,702),'#fff7df')
d=ImageDraw.Draw(out)
font=ImageFont.truetype('msyh.ttc',18)
for i,n in enumerate(names):
    with Image.open(src/f'Face{n}.png') as f:
        s=min(f.width/960,f.height/720)
        cx=f.width/2+(284-480)*s
        cy=f.height/2+(222-360)*s
        rect=[round(cx-205*s),round(cy-148*s),round(cx+205*s),round(cy+162*s)]
        x,y=i%4*240,i//4*234
        out.paste(f.crop(rect).convert('RGB').resize((228,174),Image.Resampling.LANCZOS),(x+6,y+9))
        d.text((x+120,y+206),labels[i],font=font,fill='#513b44',anchor='mm')
out.save(dst/'expressions.png')

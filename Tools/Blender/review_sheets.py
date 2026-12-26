"""Assemble side-by-side reviews from actual Blender and Unity captures."""
from pathlib import Path
from PIL import Image, ImageDraw, ImageFont
from zipfile import ZipFile
root=Path(__file__).resolve().parents[2]
p=root/'Docs/Validation'
def sheet(name,files,cols,side=176,crop=None):
    files=list(files)
    width=cols*side
    im=Image.new('RGB',(width,((len(files)+cols-1)//cols)*(side+24)),'#f4ede5')
    draw=ImageDraw.Draw(im)
    for i,f in enumerate(files):
        source=Image.open(f)
        if crop:source=source.crop(crop)
        x,y=i%cols*side,i//cols*(side+24)
        im.paste(source.resize((side,side),Image.Resampling.LANCZOS),(x,y))
        draw.text((x+8,y+side+4),f.stem,fill='#513e31')
    im.save(p/name,quality=93)
def paths(stage,ids):return [p/stage/(i+'.png') for i in ids.split()]
sheet('B1/Face-presets.jpg',paths('B1','Round Puffy Tapered Oval Flat SoftSquare'),6)
sheet('B1/Body-presets.jpg',paths('B1','Slim Standard RoundBody Chubby Stocky Tall'),6)
sheet('B2/Modules.jpg',sorted((p/'B2').glob('Tail_*.png'))+sorted((p/'B2').glob('Tuft_*.png')),6)
sheet('B2/Tail-backs.jpg',sorted((p/'B2').glob('Rear-*.png')),6)
sheet('B3/Features.jpg',sorted((p/'B3').glob('Face*.png')),7,145,(80,94,304,318))
sheet('B4/Coats.jpg',sorted((p/'B4').glob('Coat-*.png')),7,148)
sheet('B4/Backs.jpg',sorted((p/'B4').glob('Rear-*.png')),7,148)
sheet('B4/Accessories.jpg',sorted((p/'B4').glob('Acc*.png')),5)
sheet('B5/Animations.jpg',[p/'B5'/(f'{face}-{act}{i}.png') for face,act in [('Round','Idle'),('Tapered','Wave'),('Flat','Walk')] for i in range(5)],5)
sheet('B5/Ears.jpg',paths('','Ear-dog Ear-cat Ear-rabbit Ear-panda'),4)
sheet('B1/Turnaround.jpg',paths('','Front Quarter Side Back'),4,256)
with ZipFile(root/'ArtSource/Archive/Stage1.zip') as z:
    before=Image.open(z.open(next(n for n in z.namelist() if n.endswith('Turnaround.jpg'))))
    after=Image.open(p/'B1/Turnaround.jpg')
    im=Image.new('RGB',(1024,568),'#f4ede5')
    im.paste(before,(0,0));im.paste(after,(0,284));im.save(p/'B1/Before-after.jpg',quality=94)

sheet('B5/Extremes.jpg',[p/'B5'/(face+'-Wave'+str(i)+'.png') for face in ['Expanded','Compact'] for i in range(5)],5)

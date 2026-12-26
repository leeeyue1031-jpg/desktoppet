from pathlib import Path
from PIL import Image
root=Path(__file__).resolve().parents[2]/'Docs/Validation/Devices'
names='Keyboard Mouse Gamepad Headphones Earbuds DrawingTablet'.split()
def sheet(files,out,cols,side):
    result=Image.new('RGB',(side*cols,side*((len(files)+cols-1)//cols)),'#f8f3ea')
    for i,f in enumerate(files):
        im=Image.open(root/(f+'.png')).convert('RGB')
        result.paste(im.resize((side,side),Image.Resampling.LANCZOS),(i%cols*side,i//cols*side))
    result.save(root/(out+'.jpg'),quality=95)
for name in names:
    sheet([name+'/'+v for v in 'ThreeQuarter Front Side Back Top Bottom'.split()],name+'/Views',3,512)
for v in ['ThreeQuarter','Parts','Use','Articulation','Unity']:
    if (root/names[-1]/(v+'.png')).exists():sheet([n+'/'+v for n in names],v,3,320)


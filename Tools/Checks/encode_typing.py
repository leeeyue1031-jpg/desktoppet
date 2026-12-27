from PIL import Image
from pathlib import Path
v=Path("Docs/Validation")
def save(folder,prefix,ids,file,delay):
    frames=[]
    for i in ids:
        f=Image.open(Path("Logs")/folder/(prefix+str(i)+".png")).convert("RGB")
        if f.width>870:f=f.resize((864,486),Image.Resampling.LANCZOS)
        frames.append(f)
    frames[0].save(v/file,save_all=True,append_images=frames[1:],optimize=False,loop=0,duration=delay)
    print(file,Image.open(v/file).n_frames)
save("TypingFrames","",range(41),"Typing/Alternating.gif",86)
save("TypingFrames","",range(41,86),"Typing/Burst.gif",70)
save("","Gift",range(30),"Chest/Opening.gif",90)
save("PawQA0994b7f-final","",range(78),"Typing/Notepad.gif",80)
save("PawQAb256712-frames","",range(77),"Typing/Edge.gif",80)

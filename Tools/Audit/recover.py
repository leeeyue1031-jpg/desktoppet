from pathlib import Path
import bpy,zipfile
root=Path.cwd()
p=root/'Tools/Blender/build.py'
d={'__file__':str(p)}
exec(compile(p.read_text(encoding='utf-8-sig').split('bpy.ops.wm.save_as_mainfile')[0],str(p),'exec'),d)
bpy.ops.wm.save_as_mainfile(filepath=str(root/'ArtSource/Blender/Character/Vanilla_Recovered.blend'))

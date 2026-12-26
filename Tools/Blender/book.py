import bpy,json
from pathlib import Path
root=Path(__file__).resolve().parents[2]
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=str(root/'ArtSource/KayKit/spellbook_open.fbx'))
o=next(o for o in bpy.context.selected_objects if o.type=='MESH')
mesh=o.data
mesh.calc_loop_triangles()
points=[o.matrix_world @ v.co for v in mesh.vertices]
lo=[min(v[k] for v in points) for k in range(3)]
hi=[max(v[k] for v in points) for k in range(3)]
print(lo,hi)
xyz=[dict(x=v.x-(lo[0]+hi[0])*.5,y=-(v.y-(lo[1]+hi[1])*.5),z=-(v.z-(lo[2]+hi[2])*.5)) for v in points]
paper=[]
cover=[]
for tri in mesh.loop_triangles:
    ids=list(tri.vertices)
    (cover if sum(xyz[i]['y'] for i in ids)/3<-.025 else paper).extend(ids[::-1])
print(len(xyz),len(paper),len(cover))
assert len(paper)*len(cover)>0
(root/'Assets/DesktopPet/Resources/OpenBook.json').write_text(json.dumps(dict(points=xyz,cover=cover,paper=paper))+'\n')

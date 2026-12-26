import bpy,json
from pathlib import Path
r=Path.cwd()
data={}
for p in (r/'ArtSource').rglob('*.blend'):
    bpy.ops.wm.open_mainfile(filepath=str(p))
    meshes=[o for o in bpy.context.scene.objects if o.type=='MESH']
    data[p.stem]=dict(网格=len(meshes),顶点=sum(len(o.data.vertices) for o in meshes),三角面=sum(len(o.data.loop_triangles) for o in meshes),材质=len({m for o in meshes for m in o.data.materials}),骨骼=sum(len(a.bones) for a in bpy.data.armatures),形态键=sum(len(o.data.shape_keys.key_blocks)-1 for o in meshes if o.data.shape_keys),动作=[a.name for a in bpy.data.actions])
(r/'Docs/Validation/Labs/blender.json').write_text(json.dumps(data,ensure_ascii=False,indent=2),encoding='utf8')

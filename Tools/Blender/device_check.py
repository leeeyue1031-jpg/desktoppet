"""Round-trip FBX verification and independent articulation samples."""
from pathlib import Path
import bpy, sys, json, math
from mathutils import Matrix, Vector
sys.path.insert(0,str(Path(__file__).resolve().parent))
import devices as d

stats=json.loads((d.proof/'Geometry.json').read_text())
records=[]
def measure():
    bpy.context.view_layer.update()
    return {o.name:[o.matrix_world@v.co for v in o.data.vertices] for o in bpy.context.scene.objects if o.type=='MESH'}
def dims(points):
    coords=list(zip(*[v for vs in points.values() for v in vs]))
    return [round(max(c)-min(c),4) for c in coords]
for name in d.makers:
    bpy.ops.wm.open_mainfile(filepath=str(d.source/(name+'.blend')))
    initial=measure()
    origins={o.name:o.matrix_world.translation.copy() for o in bpy.context.scene.objects if o.type in ('EMPTY','MESH')}
    d.reset()
    bpy.ops.import_scene.fbx(filepath=str(d.models/(name+'.fbx')),use_anim=False)
    loaded=measure()
    assert loaded.keys()==initial.keys(),name
    assert max((bpy.data.objects[k].matrix_world.translation-p).length for k,p in origins.items())<.0001
    count=0
    for k in loaded:
        ob=bpy.data.objects[k]
        assert ob.data.uv_layers.active and ob.data.materials[0].name.startswith('Macaron_')
        count+=len(ob.data.loop_triangles)
    assert count==stats[name]['triangles']
    assert max(abs(a-b) for a,b in zip(dims(loaded),dims(initial)))<.0002
    obj=bpy.data.objects
    def turn(key,axis,angle):
        obj[key].rotation_euler[axis]+=math.radians(angle)
    if name=='Keyboard':
        assert len([k for k in loaded if k.startswith('Key_')])==33
        obj['Space'].location.z-=.028
        obj['Key_2_02'].location.z-=.027
    elif name=='Mouse':
        turn('Click_Left',0,-5)
        wheel=obj['ScrollWheel']
        wheel.matrix_basis=wheel.matrix_basis@Matrix.Rotation(math.radians(30),4,'Z')
    elif name=='Gamepad':
        turn('Stick_Left',1,-23)
        turn('Stick_Right',0,18)
        obj['Button_2'].location.z-=.03
        turn('DPad',0,7)
    elif name=='Headphones':
        obj['Headband'].scale.x=obj['SoftLining'].scale.x=1.14
        for key in ['Hinge_Left','Hinge_Right']:obj[key].location.x*=1.14
        turn('CupPivot_Right',2,23)
    elif name=='Earbuds':
        turn('LidHinge',0,107)
    else:
        obj['Stylus'].location=(.19,.025,.485)
        turn('Stylus',1,-55)
        obj['Shortcut_1'].location.z-=.018
    moved=measure()
    changed=[k for k in moved if any((a-b).length>.0001 for a,b in zip(moved[k],loaded[k]))]
    assert changed,name
    d.setup()
    d.shot(name+'/Articulation',27,29)
    records.append(dict(device=name,dimensions=dims(initial),pivots=len(origins),articulated=changed,**stats[name]))
(d.proof/'Roundtrip.json').write_text(json.dumps(records,indent=2))
print('FBX PASS',len(records))

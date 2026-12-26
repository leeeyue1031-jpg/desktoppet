"""Render the actual six Blender files together and beside the stage-two pet."""
from pathlib import Path
import sys, bpy
from math import radians
from mathutils import Vector
sys.path.insert(0,str(Path(__file__).resolve().parent))
import devices as d

def append(name):
    with bpy.data.libraries.load(str(d.source/(name+'.blend'))) as (src,dst):
        dst.objects=[s for s in src.objects if s!='Studio']
    for obj in dst.objects:
        d.scene.collection.objects.link(obj)
    return next(o for o in dst.objects if o.parent is None)
def child(obj,name):
    return next(o for o in obj.children_recursive if o.name.split('.')[0]==name)
def place(obj,pos,angles):
    obj.location=pos
    obj.rotation_euler=tuple(map(radians,angles))
def overview():
    d.reset()
    d.setup()
    d.scene.render.resolution_x=2240
    d.scene.render.resolution_y=1480
    for name,pos,rot in [
        ('Headphones',(-1.02,.41,.02),(0,0,-19)),
        ('Keyboard',(-1.10,-.90,.02),(0,0,-9)),
        ('Mouse',(.13,-.91,.03),(0,0,-21)),
        ('Gamepad',(.66,.48,.08),(12,0,13)),
        ('Earbuds',(1.78,.47,.02),(0,0,19)),
        ('DrawingTablet',(1.35,-.94,.02),(0,0,10))]:
        place(append(name),pos,rot)
    d.shot('Collection',0,46,1.13)
    bpy.ops.wm.save_as_mainfile(filepath=str(d.source/'Collection.blend'))
def character():
    # Execute only the source-construction part. Never touch character exports.
    script=Path(__file__).with_name('build.py')
    code=script.read_text(encoding='utf-8-sig').split('bpy.ops.wm.save_as_mainfile')[0]
    values={'__file__':str(script)}
    exec(compile(code,str(script),'exec'),values)
    d.scene=bpy.context.scene
    d.setup()
    d.scene.render.resolution_x=d.scene.render.resolution_y=640
    return values
def use(name):
    g=character()
    rig=g['rig']
    rig.animation_data.action=None
    item=append(name)
    if name=='Headphones':
        g['ears']('panda')
        place(item,(0,-.12,1.20),(0,0,0))
        child(item,'Headband').scale.z=.87
        child(item,'SoftLining').scale.z=.87
        child(item,'Headband').location.y=-.07
        child(item,'SoftLining').location.y=-.07
    elif name=='Earbuds':
        place(item,(.58,-.72,0),(0,0,10))
        for s,label in [(-1,'Left'),(1,'Right')]:
            bud=child(item,'Bud_'+label)
            bud.parent=None
            place(bud,(s*.825,-.269,1.459),(82,0,18*s))
    else:
        pos,angles={
            'Keyboard':((0,-.67,.386),(0,0,0)),
            'Mouse':((.53,-.511,.344),(0,0,-8)),
            'Gamepad':((0,-.493,.699),(44,0,0)),
            'DrawingTablet':((0,-.775,.23),(0,0,0))}[name]
        place(item,pos,angles)
        for side in ['L','R']:
            arm=rig.pose.bones['Arm.'+side]
            if side=='L' or name in ('Keyboard','Gamepad'):
                arm.rotation_euler.x=radians(-39 if name!='Gamepad' else -52)
        if name=='DrawingTablet':
            pen=child(item,'Stylus')
            pen.parent=None
            place(pen,(.474,-.625,.724),(12,32,-6))
    d.shot(name+'/Use',23,19 if name!='Headphones' else 8)
    if name=='Headphones':
        for style in ['cat','rabbit','dog','panda']:
            g['ears'](style)
            if style=='dog':
                item.scale.x=1.20
            else:item.scale.x=1.00
            d.shot(name+'/Fit-'+style,11,12)
        item.scale=(.72,.72,.72)
        place(item,(0,-.483,1.03),(-103,0,0))
        d.shot(name+'/Neck',26,20)
        item.scale=(.72,.72,.72)
        place(item,(.551,-.396,.53),(0,0,-12))
        item.rotation_euler.y=radians(-78)
        item.location+=Vector((.72,0,-.02))
        d.shot(name+'/Carry',16,14)
        item.scale=(1,1,1)
        place(item,(1.10,-.42,.07),(0,0,15))
        d.shot(name+'/Off',19,15)
overview()
for name in d.makers:use(name)


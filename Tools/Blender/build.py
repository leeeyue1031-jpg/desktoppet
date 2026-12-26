"""Run with Blender 4.3 --background --python build.py"""
import bpy, math, bmesh
from pathlib import Path
from math import sin, cos, pi
from mathutils import Vector
root=Path(__file__).resolve().parents[2]
proof=root/'Docs/Validation'
import sys
sys.path.insert(0,str(Path(__file__).resolve().parent))
import modules, morphs, stage_proofs
bpy.ops.wm.read_factory_settings(use_empty=True)
scene=bpy.context.scene
def material(name,rgb):
    m=bpy.data.materials.new(name)
    m.diffuse_color=(*rgb,1)
    return m
cream=material('Vanilla',(.97,.79,.60))
pink=material('Apricot',(.96,.48,.40))
ink=material('Cocoa',(.105,.050,.026))
gold=material('Honey',(1,.57,.082))
blush=material('Peach',(.99,.62,.52))
bindings={}
def mesh(name,verts,faces,mat,bone):
    data=bpy.data.meshes.new(name)
    data.from_pydata(verts,[],faces)
    bm=bmesh.new()
    bm.from_mesh(data)
    bmesh.ops.recalc_face_normals(bm,faces=bm.faces)
    bm.to_mesh(data)
    bm.free()
    data.update()
    obj=bpy.data.objects.new(name,data)
    scene.collection.objects.link(obj)
    data.materials.append(mat)
    bindings[obj]=bone
    return obj
def loft(name,rows,mat,bone,n=16):
    verts=[(x+w*cos(i*2*pi/n),y+d*sin(i*2*pi/n),z) for x,y,z,w,d in rows for i in range(n)]
    m=len(rows)
    faces=[tuple(reversed(range(n))),tuple(range((m-1)*n,m*n))]
    for j in range(m-1):
        for i in range(n):
            a=j*n+i
            b=j*n+(i+1)%n
            faces.append((a,b,b+n,a+n))
    return mesh(name,verts,faces,mat,bone)
def shell(name,rows,bone):
    return loft(name,[(0,0,z,w,d) for z,w,d in rows],cream,bone,20)
body=shell('Body',[(.11,.32,.24),(.18,.44,.32),(.33,.54,.397),(.52,.575,.42),(.72,.55,.40),(.94,.46,.35),(1.15,.32,.26)],'Spine')
head=shell('Head',[(.99,.32,.25),(1.045,.48,.355),(1.145,.65,.454),(1.29,.755,.528),(1.46,.765,.548),(1.65,.716,.52),(1.82,.618,.46),(1.955,.471,.363),(2.052,.298,.24),(2.102,.098,.082)],'Head')
for shell_obj in (head,body):
    # Combine soft normals with broad geometric facets. Keep the silhouette polygonal.
    data=shell_obj.data
    for poly in data.polygons: poly.use_smooth=True
    normals=[None]*len(data.loops)
    for poly in data.polygons:
        for idx in poly.loop_indices:
            vn=data.vertices[data.loops[idx].vertex_index].normal
            normals[idx]=tuple(vn.lerp(poly.normal,.32).normalized())
    data.normals_split_custom_set(normals)
def sweep(name,points,mat,bone,n=8):
    verts=[]
    for j,(x,y,z,r,d) in enumerate(points):
        a=points[max(0,j-1)]
        b=points[min(len(points)-1,j+1)]
        angle=math.atan2(b[2]-a[2],b[0]-a[0])+pi/2
        for i in range(n):
            t=2*pi*i/n
            verts.append((x+r*cos(angle)*cos(t),y+d*sin(t),z+r*sin(angle)*cos(t)))
    faces=[tuple(range(n)),tuple(range(len(verts)-n,len(verts)))]
    for j in range(len(points)-1):
        for i in range(n):
            a=j*n+i
            b=j*n+(i+1)%n
            faces.append((a,b,b+n,a+n))
    return mesh(name,verts,faces,mat,bone)
for side,s in [('L',1),('R',-1)]:
    arm='Arm.'+side
    loft('Mitten.'+side,[(s*(x-.035),-.14,z,w,d) for z,x,w,d in [(.50,.56,.08,.09),(.56,.59,.145,.14),(.69,.59,.165,.17),(.87,.55,.14,.14),(1.03,.48,.10,.10)]],cream,arm,12)
    loft('Foot.'+side,[(s*.28,-.085,z,w,d) for z,w,d in [(0,.13,.15),(.055,.18,.21),(.19,.20,.23),(.26,.14,.16)]],cream,'Foot.'+side,12)
    for style,rows in {
      'dog':[(1.22,.80,.075,.09),(1.28,.81,.18,.145),(1.47,.78,.215,.19),(1.71,.68,.19,.17),(1.94,.51,.143,.13),(2,.46,.060,.065)],
      'cat':[(1.71,.49,.19,.16),(1.85,.54,.207,.16),(2.03,.59,.14,.10),(2.20,.665,.032,.031)],
      'rabbit':[(1.84,.44,.11,.11),(2.04,.51,.15,.14),(2.33,.60,.17,.13),(2.55,.67,.12,.09),(2.62,.68,.04,.04)],
      'panda':[(1.79,.49,.12,.11),(1.89,.55,.192,.13),(2.05,.55,.18,.13),(2.15,.54,.12,.09),(2.18,.53,.055,.045)]}.items():
        ear=loft('Ear_'+style+'_'+side,[(s*x,-.09,z,w,d) for z,x,w,d in rows],cream,'Ear.'+side,12)
        # Inset follows the front surface with a cream rim.
        mid=(rows[-1][0]+rows[0][0])/2
        inset=[(s*x,-.09-d*.79,mid+(z-mid)*.72,w*.61,d*.33) for z,x,w,d in rows]
        loft('Ear_'+style+'_'+side+'_inner',inset,pink,'Ear.'+side,12)
for name,cx,cy,cz,rad,start,bone in [('Tuft_curl',.065,0,2.26,.218,-125,'Tuft'),('Tail_curl',.65,.38,.53,.335,-150,'Tail')]:
    pts=[]
    for i in range(19):
        u=i/18
        a=math.radians(start+(322 if bone=="Tail" else -310)*u)
        radius=rad*(1-.68*u)
        width=rad*(.48*sin(pi*u)**.7+.18*(1-u)+.045)
        pts.append((cx+radius*cos(a),cy,cz+radius*sin(a),width,width*.88))
    if bone=='Tail':
        pts.insert(0,(.21,.36,.44,.092,.09))
    sweep(name,pts,cream,bone)
bpy.context.view_layer.update()
def surface(obj,x,z):
    hit,p,_,_=obj.ray_cast(Vector((x,-3,z)),Vector((0,1,0)))
    assert hit,(x,z)
    return p.y-.009
def badge(name,obj,cx,cz,outline,mat,bone):
    xy=[(cx,cz)]+[(cx+x,cz+z) for x,z in outline]
    return mesh(name,[(x,surface(obj,x,z)-(.007 if i==0 else 0),z) for i,(x,z) in enumerate(xy)],[(0,i+1,(i+1)%len(outline)+1) for i in range(len(outline))],mat,bone)
def oval(w,h):
    return [(w*cos(i*pi/12),h*sin(i*pi/12)) for i in range(24)]
for s in [-1,1]:
    badge('Eye'+str(s),head,s*.27,1.51,oval(.06,.106),ink,'Head')
    badge('Blush'+str(s),head,s*.44,1.365,oval(.086,.032),blush,'Head')
    for i in range(2):
        x=s*.51
        z=1.42-.068*i
        points=[(x+s*t,surface(head,x+s*t,z-i*t*.34)-.008,z-i*t*.34,r,r) for t,r in [(0,.004),(.009,.014),(.09,.014),(.101,.004)]]
        sweep('Whisker',points,ink,'Head')
points=[]
for i in range(25):
    x=(i-12)*.010
    z=1.409-.037*sin(pi*(i%12)/12)**.74
    points.append((x,surface(head,x,z)-.011,z,.014,.014))
sweep('Smile',points,ink,'Head')
badge('Acc_chest_star',body,0,.72,[((.151 if i%2==0 else .075)*sin(i*pi/5),(.151 if i%2==0 else .075)*cos(i*pi/5)) for i in range(10)],gold,'Spine')
modules.modules(globals())
# Consolidate identical attachment materials into editable mesh islands.
from collections import defaultdict
batches=defaultdict(list)
for obj,bone_id in list(bindings.items()):
    if obj.name.startswith('Acc_'):
        key='_'.join(obj.name.split('_')[:3]).split('.')[0]
        batches[(key,obj.data.materials[0],bone_id)].append(obj)
for (key,mat,bone_id),parts in batches.items():
    if len(parts)<2:continue
    vs=[]; fs=[]
    for obj in parts:
        offset=len(vs)
        vs.extend([tuple(v.co) for v in obj.data.vertices])
        fs.extend([tuple(offset+i for i in p.vertices) for p in obj.data.polygons])
        del bindings[obj]
        bpy.data.objects.remove(obj,do_unlink=True)
    mesh(key+'_'+mat.name,vs,fs,mat,bone_id)
for obj,bone_id in bindings.items():
    morphs.apply_keys(obj,bone_id)
    if obj.name.startswith(('Tail_','Tuft_','Acc_')) and not obj.name.startswith(('Tail_curl','Tuft_curl','Acc_chest_star')):
        obj.hide_render=obj.hide_viewport=True
armature=bpy.data.armatures.new('PetSkeleton')
rig=bpy.data.objects.new('PetRig',armature)
scene.collection.objects.link(rig)
bpy.context.view_layer.objects.active=rig
rig.select_set(True)
bpy.ops.object.mode_set(mode='EDIT')
def bone(name,head,tail,parent=None):
    b=armature.edit_bones.new(name)
    b.head,b.tail=head,tail
    if parent:b.parent=armature.edit_bones[parent]
bone('Root',(0,0,0),(0,0,.30))
bone('Spine',(0,0,.29),(0,0,1.08),'Root')
bone('Head',(0,0,1.08),(0,0,1.94),'Spine')
bone('Tuft',(0,0,1.95),(.08,0,2.26),'Head')
bone('Tail',(.13,.35,.4),(.52,.38,.62),'Spine')
for side,s in [('L',1),('R',-1)]:
    bone('Arm.'+side,(s*.47,-.14,1),(s*.6,-.14,.55),'Spine')
    bone('Foot.'+side,(s*.28,0,.26),(s*.28,-.085,.04),'Root')
    bone('Ear.'+side,(s*.46,-.09,1.89),(s*.78,-.09,1.40),'Head')
bpy.ops.object.mode_set(mode='OBJECT')
rig.show_in_front=True
for obj,name in bindings.items():
    obj.parent=rig
    group=obj.vertex_groups.new(name=name)
    if obj==body:
        low=obj.vertex_groups.new(name='Root')
        for v in obj.data.vertices:
            w=min(1,max(0,(v.co.z-.19)/.7))
            group.add([v.index],w,'REPLACE')
            low.add([v.index],1-w,'REPLACE')
    else:group.add(list(range(len(obj.data.vertices))),1,'REPLACE')
    mod=obj.modifiers.new('Skin','ARMATURE')
    mod.object=rig
def ears(style):
    for o in bindings:
        if o.name.startswith('Ear_'):
            o.hide_viewport=o.hide_render=o.name.split('_')[1]!=style
rig.animation_data_create()
scene.render.fps=24
for action,length in [('Idle',48),('Wave',36),('Walk',24)]:
    act=bpy.data.actions.new(action)
    act.use_fake_user=True
    rig.animation_data.action=act
    for j in range(9):
        t=2*pi*j/8
        for p in rig.pose.bones:
            p.rotation_mode='XYZ'
            p.rotation_euler=(0,0,0)
            p.location=(0,0,0)
            side=1 if p.name.endswith('L') else -1
            if p.name=='Spine':p.location.y=(1-cos(t*(2 if action=='Walk' else 1)))*.022
            if p.name=='Head':p.rotation_euler.z=.045*sin(t)
            if p.name.startswith('Ear') or p.name in ('Tail','Tuft'):p.rotation_euler.z=.095*sin(t)*side
            if p.name.startswith('Arm'):
                if action=='Wave' and side==1:p.rotation_euler.z=-1.96*sin(t/2)**.7-.22*sin(3*t)
                if action=='Walk':p.rotation_euler.x=.52*sin(t)*side
            if p.name.startswith('Foot') and action=='Walk':p.rotation_euler.x=-.76*sin(t)*side
            p.keyframe_insert(data_path='rotation_euler',frame=1+j*length/8)
            if p.name=='Spine':p.keyframe_insert(data_path='location',frame=1+j*length/8)
rig.animation_data.action=bpy.data.actions['Idle']
scene.frame_end=49
scene.frame_set(1)
bpy.ops.object.camera_add()
camera=bpy.context.object
scene.camera=camera
camera.data.type='ORTHO'
camera.data.ortho_scale=3.04
def view(degrees):
    t=math.radians(degrees)
    target=Vector((0,0,1.28))
    camera.location=target+Vector((5*sin(t),-5*cos(t),.52))
    camera.rotation_euler=(target-camera.location).to_track_quat('-Z','Y').to_euler()
view(0)
scene.render.engine='BLENDER_WORKBENCH'
sh=scene.display.shading
sh.light='STUDIO'
sh.studio_light='paint.sl'
sh.color_type='MATERIAL'
sh.show_shadows=False
sh.show_specular_highlight=False
sh.show_object_outline=True
sh.object_outline_color=(.28,.165,.095)
scene.world=bpy.data.worlds.new('Paper')
scene.world.color=(.90,.845,.79)
sh.background_type='WORLD'
scene.view_settings.view_transform='Standard'
scene.render.resolution_x=scene.render.resolution_y=480
scene.render.resolution_percentage=100
ears('dog')
for area in bpy.context.screen.areas:
    if area.type=='VIEW_3D':
        area.spaces.active.region_3d.view_perspective='CAMERA'
        area.spaces.active.overlay.show_overlays=False
        area.spaces.active.shading.color_type='MATERIAL'
bpy.ops.object.select_all(action='DESELECT')
rig.select_set(True)
bpy.context.view_layer.objects.active=rig
bpy.context.preferences.filepaths.save_version=0
bpy.ops.wm.save_as_mainfile(filepath=str(root/'ArtSource/Blender/Vanilla.blend'))
for o in bindings:
    o.hide_viewport=o.hide_render=False
bpy.ops.export_scene.fbx(filepath=str(root/'Assets/DesktopPet/Art/Models/Vanilla.fbx'),object_types={'ARMATURE','MESH'},add_leaf_bones=False,use_mesh_modifiers=False,bake_anim_use_nla_strips=False,bake_anim_simplify_factor=0)
for o in bindings:
    if o.name.startswith(('Tail_','Tuft_','Acc_')) and not o.name.startswith(('Tail_curl','Tuft_curl','Acc_chest_star')):
        o.hide_render=o.hide_viewport=True
def render(name):
    scene.render.filepath=str(proof/(name+'.png'))
    bpy.ops.render.render(write_still=True)
ears('dog')
for angle,name in [(0,'Front'),(90,'Side'),(180,'Back'),(32,'Quarter')]:
    view(angle)
    render(name)
stage_proofs.proofs(globals())
view(8)
for style in ['dog','cat','rabbit','panda']:
    ears(style)
    rig.animation_data.action=bpy.data.actions['Wave']
    scene.frame_set(19)
    render('Ear-'+style)
ears('dog')
for action,length in [('Idle',48),('Wave',36),('Walk',24)]:
    rig.animation_data.action=bpy.data.actions[action]
    for j in range(9):
        scene.frame_set(1+round(length*j/8))
        render(action+str(j))
        if action=='Wave':
            for o in bindings:
                for k in o.data.shape_keys.key_blocks: k.value=1 if k.name in ('Belly','CheekWidth') else 0
            render('Full'+str(j))
            for o in bindings:
                for k in o.data.shape_keys.key_blocks: k.value=0

# Diagnostic geometry is generated after saving the editable asset.
rig.animation_data.action=bpy.data.actions['Idle']
scene.frame_set(1)
view(18)
for o in list(bindings):
    if o.hide_render:continue
    wire=o.copy()
    wire.data=o.data.copy()
    scene.collection.objects.link(wire)
    wire.data.materials.clear()
    wire.data.materials.append(ink)
    mod=wire.modifiers.new('Edge inspection','WIREFRAME')
    mod.thickness=.004
    mod.offset=1
    wire.name='TopologyOverlay'
render('Topology')
for o in scene.objects:
    if o.name.startswith('TopologyOverlay'):o.hide_render=True
view(0)
# Project rest bone endpoints forward for an unobscured front inspection.
blue=material('Bone overlay',(.04,.43,.60))
for b in rig.data.bones:
    a,e=b.head_local,b.tail_local
    if (Vector((a.x,a.z))-Vector((e.x,e.z))).length<.01:continue
    sweep('BoneGuide',[(a.x,-.72,a.z,.008,.008),(a.x*.8+e.x*.2,-.72,a.z*.8+e.z*.2,.038,.02),(e.x,-.72,e.z,.006,.006)],blue,'Root',4)
render('Skeleton')
for o in scene.objects:
    if o.name.startswith('BoneGuide'):o.hide_render=True
for i in range(5):
    body.data.materials.append(material('SpineWeight'+str(i),(i/4,.22,1-i/4)))
for poly in body.data.polygons:
    weight=sum(next((g.weight for g in body.data.vertices[idx].groups if g.group==body.vertex_groups['Spine'].index),0) for idx in poly.vertices)/len(poly.vertices)
    poly.material_index=1+round(weight*4)
render('SpineWeights')

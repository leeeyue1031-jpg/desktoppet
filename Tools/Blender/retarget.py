"""Blender 4.3.2 --background --factory-startup --disable-autoexec --python Tools/Blender/retarget.py"""
import bpy, math, json, sys
from pathlib import Path

root = Path(__file__).resolve().parents[2]
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.gltf(filepath=str(root/'ArtSource/KayKit/Knight.glb'))
donor = next(o for o in bpy.context.scene.objects if o.type=='ARMATURE')
scene = bpy.context.scene
donor.animation_data.use_nla = False
bones = donor.pose.bones
clips = dict(Run='Running_A', Jump='Jump_Full_Short', Celebrate='Cheer',
             SitDown='Sit_Floor_Down', SitIdle='Sit_Floor_Idle', StandUp='Sit_Floor_StandUp',
             LieDown='Lie_Down', Sleep='Lie_Idle', WakeUp='Lie_StandUp', Land='Jump_Land')
tracks=[]
for label, name in list(clips.items())[:3 if '--pilot' in sys.argv else None]:
    action = bpy.data.actions[name+'_Rig']
    donor.animation_data.action=action
    start,end=map(round,action.frame_range)
    rows=[]
    for i in range(start,end+1):
        scene.frame_set(i)
        def swing(j):
            v=bones[j].tail-bones[j].head
            return math.asin(max(-1,min(1,v.normalized().y)))
        row=[swing(b+s) for b in ['upperarm','upperleg'] for s in ['.l','.r']]
        row+=[bones['hips'].head.z,swing('spine')]
        rows.append(row)
    # Preserve asymmetric swings and height changes without copying bind offsets.
    for k,limit in enumerate([.84,.84,.65,.65,.32,.24]):
        column=[r[k] for r in rows]
        lo,hi=min(column),max(column)
        ref=(lo+hi)*.5 if k!=4 else column[0]
        gain=min([.85,.85,.72,.72,.48,.6][k], limit/max(.0001,hi-ref,ref-lo))
        for r in rows:r[k]=round((r[k]-ref)*gain,5)
    assert len(rows)>1 and any(abs(x)>.001 for r in rows for x in r),label
    print(label,len(rows),[round(max(abs(r[i]) for r in rows),3) for i in range(6)])
    tracks.append(dict(name=label,seconds=(end-start)/scene.render.fps,keys=[x for r in rows for x in r]))
bpy.ops.wm.open_mainfile(filepath=str(root/'ArtSource/Blender/Character/Vanilla_Recovered.blend'),load_ui=False)
rig=bpy.data.objects['PetRig']
scene=bpy.context.scene
for tr in tracks:
    a=bpy.data.actions.new('Companion_'+tr['name'])
    a.use_fake_user=True
    rig.animation_data_create().action=a
    for i in range(0,len(tr['keys']),6):
        frame=1+scene.render.fps*tr['seconds']*i/(len(tr['keys'])-6)
        for k,n in enumerate(['Arm.L','Arm.R','Foot.L','Foot.R','Root','Spine']):
            p=rig.pose.bones[n]
            p.rotation_mode='XYZ'
            if k==4:
                p.location.y=tr['keys'][i+k]
                p.keyframe_insert('location',index=1,frame=frame)
            else:
                p.rotation_euler.x=tr['keys'][i+k]
                p.keyframe_insert('rotation_euler',index=0,frame=frame)
rig.animation_data.action=bpy.data.actions['Companion_Run']
scene.frame_set(1)
bpy.context.preferences.filepaths.save_version=0
bpy.ops.wm.save_as_mainfile(filepath=str(root/'ArtSource/Blender/Character/Companion.blend'))
out=root/'Assets/DesktopPet/Resources/CompanionMotion.json'
out.write_text(json.dumps(dict(clips=tracks),indent=1)+'\n')

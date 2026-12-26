"""Shared rest-space fields for matching body shells, markings and attachment roots."""
from math import exp
from mathutils import Vector

FACE = ['HeadWidth','HeadHeight','HeadDepth','Dome','Forehead','CheekWidth','CheekVolume','ChinWidth','ChinLength','HeadRatio']
BODY = ['BodyWidth','BodyDepth','BodyHeight','Belly','ArmLength','ArmGirth','FootSize']

def displacement(key, co, bone):
    x,y,z=co
    head=bone in ('Head','Tuft') or bone.startswith('Ear.')
    arm=bone.startswith('Arm.')
    foot=bone.startswith('Foot.')
    cheek=exp(-((z-1.35)/.24)**2)
    chin=exp(-((z-1.045)/.18)**2)
    upper=max(0,min(1,(z-1.60)/.46))
    waist=max(0,min(1,(z-.12)/.88))
    belly=exp(-((z-.56)/.34)**2)
    if head:
        fields={'HeadWidth':(.14*x,0,0),'HeadHeight':(0,0,.14*(z-1.06)),
                'HeadDepth':(0,.17*y,0),'Dome':(.06*x*upper,0,.085*upper*upper),
                'Forehead':(0,0,.07*upper),'CheekWidth':(.16*x*cheek,0,0),
                'CheekVolume':(.075*x*cheek,.14*y*cheek,0),'ChinWidth':(.23*x*chin,0,0),
                'ChinLength':(0,0,-.073*chin),'HeadRatio':(.09*x,.09*y,.09*(z-1.06)),
                'BodyHeight':(0,0,.14)}
    else:
        fields={'BodyWidth':(.16*x,0,0),'BodyDepth':(0,.17*y,0),
                'BodyHeight':(0,0,.14*waist),'Belly':(.13*x*belly,.20*y*belly,0)}
        if arm:
            fields['ArmLength']=(0,0,.24*(z-1.01))
            fields['ArmGirth']=(.24*(x-(.56 if x>0 else -.56)),.24*(y+.14),0)
        if foot:
            fields['FootSize']=(.22*(x-(.28 if x>0 else -.28)),.22*(y+.085),.18*z)
    return Vector(fields.get(key,(0,0,0)))

def apply_keys(obj,bone):
    obj.shape_key_add(name='Basis')
    for key in FACE+BODY:
        offsets=[displacement(key,v.co,bone) for v in obj.data.vertices]
        if all(v.length_squared<1e-12 for v in offsets):continue
        shape=obj.shape_key_add(name=key)
        shape.slider_min=-1
        for p,d in zip(shape.data,offsets):p.co+=d
    if obj.name.startswith(('Ear_','Tuft_','Tail_')):
        side=1 if bone.endswith('L') else -1
        pivot=(side*.46,-.09,1.89) if bone.startswith('Ear') else (0,0,2.04) if bone=='Tuft' else (.13,.35,.40)
        for label in ['Size','X','Y','Z']:
            k=obj.shape_key_add(name='Module'+label)
            k.slider_min=-1
            for p in k.data:
                if label=='Size':p.co+=(p.co-Vector(pivot))*.32
                elif label=='X':p.co.x+=.065*(side if bone.startswith('Ear') else 1)
                elif label=='Y':p.co.y+=.055
                else:p.co.z+=.055
    # Rest coordinates survive skinning and morphs for surface-locked paint.
    for channel in ['RestXZ','RestY']:
        uv=obj.data.uv_layers.new(name=channel)
        for loop in obj.data.loops:
            x,y,z=obj.data.vertices[loop.vertex_index].co
            uv.data[loop.index].uv=(.5+x/4,z/4) if channel=='RestXZ' else (.5+y/4,.5)


"""Vanilla desk collection. Blender 4.3, local X right, -Y front, Z up."""
import bpy, bmesh, math, json, sys
from pathlib import Path
from math import pi, sin, cos, radians
from mathutils import Vector, Matrix

root=Path(__file__).resolve().parents[2]
source=root/'ArtSource/Blender/Devices'
models=root/'Assets/DesktopPet/Art/Models/Devices'
proof=root/'Docs/Validation/Devices'
for path in (source,models,proof):path.mkdir(parents=True,exist_ok=True)
palette=dict(Cream='FFF0D8',Oat='E5CFB4',Peach='EAB2AE',Butter='F2D99B',Sage='B8C9AE',Mist='B2C8DC',Taro='C9BBD9',Cocoa='806655',Gray='AAA29B')
def linear(h):
    return tuple(((int(h[i:i+2],16)/255+.055)/1.055)**2.4 for i in (0,2,4))+(1,)
def reset():
    global scene,mats,base
    bpy.ops.wm.read_factory_settings(use_empty=True)
    scene=bpy.context.scene
    scene.unit_settings.system='METRIC'
    bpy.context.preferences.filepaths.save_version=0
    mats={}
    for key,h in palette.items():
        m=bpy.data.materials.new('Macaron_'+key)
        m.diffuse_color=linear(h)
        m.roughness=.94
        m.use_fake_user=True
        m.use_nodes=True
        bs=m.node_tree.nodes.get('Principled BSDF')
        bs.inputs['Base Color'].default_value=m.diffuse_color
        bs.inputs['Roughness'].default_value=.94
        bs.inputs['Specular IOR Level'].default_value=.08
        mats[key]=m
    base=None
def node(name,pos=(0,0,0),parent=None,data=None):
    ob=bpy.data.objects.new(name,data)
    scene.collection.objects.link(ob)
    ob.parent=parent or base
    ob.location=pos
    if data is None:
        ob.empty_display_type='PLAIN_AXES'
        ob.empty_display_size=.032
    return ob
def geo(name,verts,faces,mat,pos,parent=None):
    data=bpy.data.meshes.new(name)
    data.from_pydata(verts,[],faces)
    bm=bmesh.new()
    bm.from_mesh(data)
    bmesh.ops.recalc_face_normals(bm,faces=bm.faces)
    assert all(e.is_manifold for e in bm.edges),name
    bm.to_mesh(data)
    bm.free()
    data.update()
    data.materials.append(mats[mat])
    return node(name,pos,parent,data)
def rings(name,sections,mat,pos,parent=None,closed=False):
    n=len(sections[0])
    count=len(sections)
    faces=[]
    for j in range(count if closed else count-1):
        for i in range(n):
            a,b=i,(i+1)%n
            c,d=j*n,((j+1)%count)*n
            faces.append((a+c,b+c,b+d,a+d))
    if not closed:faces.extend([tuple(range(n)),tuple(range(n*(count-1),n*count))])
    return geo(name,[p for row in sections for p in row],faces,mat,pos,parent)
def oval(w,d,z,n=16,x=0,y=0):
    return [(x+w*.5*cos(i*2*pi/n),y+d*.5*sin(i*2*pi/n),z) for i in range(n)]
def rect(w,d,r,z,n=3):
    r=min(r,w*.498,d*.498)
    return [(sx*(w*.5-r)+r*cos(a),sy*(d*.5-r)+r*sin(a),z)
            for j,(sx,sy) in enumerate(((1,1),(-1,1),(-1,-1),(1,-1)))
            for a in [(j+i/n)*pi/2 for i in range(n+1)]]
def pad(name,pos,w,d,h,r,mat='Cream',parent=None,b=None,n=3):
    b=min(h*.29,r*.55) if b is None else b
    return rings(name,[rect(w-2*t,d-2*t,max(.002,r-t),z,n) for t,z in [(b,0),(0,b),(0,h-b),(b,h)]],mat,pos,parent)
def roundel(name,pos,w,d,h,mat='Cream',parent=None,n=16):
    return rings(name,[oval(w*s,d*s,z*h,n) for s,z in [(.82,0),(1,.23),(1,.72),(.84,1)]],mat,pos,parent)
def pebble(name,pos,w,d,h,mat,parent=None,n=12):
    return rings(name,[oval(w*s,d*s,z*h,n) for s,z in [(.35,0),(.80,.16),(1,.46),(.91,.73),(.6,.93),(.26,1)]],mat,pos,parent)
def paw(parent,pos,scale):
    x,y,z=pos
    for i,(a,b,r) in enumerate([(0,-.15,.53),(-.43,.23,.24),(0,.39,.25),(.43,.23,.24)]):
        roundel('Paw_'+str(i),(x+a*scale,y+b*scale,z),r*scale,r*scale,.002,'Cream',parent,8)
def keyboard():
    pad('Base',(0,0,0),1.50,.67,.072,.105,'Oat')
    deck=node('SlopedDeck',(0,0,.062))
    deck.rotation_euler.x=radians(4)
    pad('Housing',(0,0,-.024),1.52,.68,.092,.103,'Cream',deck)
    pad('KeyWell',(0,0,.063),1.422,.588,.021,.069,'Oat',deck)
    for j,widths in enumerate([[1,1,1,4,1,1,1],[1.5,1,1,1,1,1,1,1.5],[1,1,1,1,1,1,1,1,2],[1]*10]):
        x=-.685
        for i,u in enumerate(widths):
            w=u*.137
            color='Peach' if u==4 or (j==2 and u==2) else 'Butter' if (j,i)==(3,0) else 'Cream'
            key=pad('Space' if u==4 else f'Key_{j+1}_{i+1:02}',(x+w/2,(j-1.5)*.137,.078),w-.014,.122,.066,.034,color,deck,.015,2)
            if j==2 and u==2:paw(key,(0,0,.066),.068)
            x+=w
    for s in [-1,1]:node('PawContact_'+str(s),(s*.43,.03,.146),deck)
def mouse():
    roundel('Sole',(0,0,0),.425,.60,.062,'Oat')
    rings('Palm',[oval(w,d,z,18,0,y) for w,d,z,y in [(.428,.607,.044,0),(.452,.62,.091,0),(.434,.586,.135,-.012),(.395,.441,.172,-.064),(.316,.301,.216,-.125),(.168,.146,.242,-.144)]],'Cream',(0,0,0))
    for s,label in [(-1,'Left'),(1,'Right')]:
        sections=[]
        for y,inner,outer,z in [(-.065,.008,.157,.251),(.01,.009,.186,.247),(.057,.032,.194,.241),(.133,.033,.187,.224),(.205,.012,.156,.197),(.259,.01,.11,.165),(.285,.009,.055,.142)]:
            sections.append([(s*x,y+.065,z+dz-.251) for x,dz in [(inner,-.023),(inner+.008,0),((inner+outer)*.5,.004),(outer-.009,-.022),(outer,-.037),(outer-.009,-.053),(inner,-.049)]])
        rings('Click_'+label,sections,'Cream',(0,-.065,.251))
    pad('WheelSocket',(0,.098,.186),.091,.171,.035,.039,'Oat')
    wheel=roundel('ScrollWheel',(-.028,.102,.239),.12,.12,.056,'Peach',n=14)
    wheel.rotation_euler.y=pi/2
    node('PawContact',(0,-.045,.25))
def gamepad():
    # Continuous waisted shell with two rounded grips.
    half=[(0,.258),(.17,.262),(.327,.292),(.459,.26),(.533,.17),(.57,.03),(.592,-.135),(.57,-.243),(.51,-.302),(.427,-.312),(.369,-.277),(.272,-.148),(.184,-.115),(0,-.112)]
    contour=half+[(-x,y) for x,y in half[-2:0:-1]]
    for name,mat,rows in [('LowerShell','Oat',[(.88,0),(.98,.034),(1,.089)]),('UpperShell','Cream',[(1,.085),(1.006,.126),(.974,.171),(.915,.194)])]:
        rings(name,[[(x*s,y*s,z) for x,y in contour] for s,z in rows],mat,(0,0,0))
    for s,label in [(-1,'Left'),(1,'Right')]:
        pad('Shoulder_'+label,(s*.352,.257,.10),.248,.108,.076,.047,'Peach')
        roundel('StickSocket_'+label,(s*.176,-.032,.19),.191,.191,.022,'Oat')
        stick=node('Stick_'+label,(s*.176,-.032,.204))
        roundel('Stalk',(0,0,0),.089,.089,.05,'Cocoa',stick)
        roundel('ThumbPad',(0,0,.034),.156,.156,.052,'Peach',stick)
        pad('Menu_'+label,(s*.067,.145,.19),.084,.041,.028,.019,'Oat')
        node('Grip_'+label,(s*.459,-.154,.124))
    cross=[(-1,-3),(1,-3),(1,-1),(3,-1),(3,1),(1,1),(1,3),(-1,3),(-1,1),(-3,1),(-3,-1),(-1,-1)]
    rings('DPad',[[(x*s,y*s,z) for x,y in cross] for s,z in [(.037,0),(.037,.042),(.033,.052)]],'Peach',(-.355,.098,.193))
    for i in range(4):
        a=i*pi/2
        roundel('Button_'+str(i),(.355+.092*cos(a),.097+.092*sin(a),.19),.101,.101,.055,['Peach','Butter','Oat','Peach'][i],n=12)

def headphones():
    # Band cross-sections lie in the radial / depth plane.
    def arch(name,r,thickness,depth,mat):
        sections=[]
        for i in range(19):
            a=radians(-3+186*i/18)
            sections.append([(cos(a)*(r+x),y,sin(a)*(r+x)) for x,y,_ in rect(thickness,depth,.023,0,2)])
        rings(name,sections,mat,(0,0,.36))
    arch('Headband',.897,.082,.228,'Cream')
    arch('SoftLining',.84,.048,.184,'Oat')
    for s,label in [(-1,'Left'),(1,'Right')]:
        hinge=node('Hinge_'+label,(s*.892,0,.36))
        pad('Yoke_'+label,(0,0,-.122),.121,.192,.22,.046,'Peach',hinge)
        cup=node('CupPivot_'+label,(0,0,-.07),hinge)
        cup.rotation_euler.y=s*pi/2
        roundel('CupShell_'+label,(0,0,-.054),.57,.496,.168,'Cream',cup,20)
        roundel('CupInset_'+label,(0,0,.097),.405,.357,.042,'Peach',cup)
        paw(cup,(0,0,.14),.211)
        rings('Cushion_'+label,[oval(w,d,z,20) for w,d,z in [(.50,.43,-.045),(.55,.47,-.09),(.52,.45,-.161),(.46,.39,-.19),(.304,.245,-.19),(.259,.20,-.145),(.26,.20,-.063)]],'Oat',(0,0,0),cup,True)
        roundel('Speaker_'+label,(0,0,-.092),.33,.3,.041,'Cocoa',cup)
        node('EarContact_'+label,(0,0,-.175),cup)
    node('Wear',(0,0,.29))
    node('Carry',(0,0,1.26))
    node('Neck',(0,0,.56))
def earbuds():
    # Twin open wells constructed as two continuous annuli in the tray.
    def shell(name,z,rows,mat,parent=None):
        rings(name,[rect(w,d,min(d*.49,w*.29),h,5) for w,d,h in rows],mat,(0,0,z),parent,True)
    shell('CaseBody',0,[(.56,.312,.003),(.701,.413,.042),(.752,.478,.14),(.75,.48,.233),(.699,.43,.241),(.68,.41,.074),(.56,.313,.045)],'Cream')
    pad('CaseFloor',(0,0,.002),.588,.339,.057,.159,'Oat')
    shell('CaseRim',0,[(.751,.481,.222),(.753,.483,.238),(.692,.419,.24),(.69,.417,.222)],'Oat')
    lid=node('LidHinge',(0,.237,.241))
    shell('LidShell',0,[(.751,.481,.006),(.753,.482,.051),(.719,.45,.105),(.642,.371,.143),(.525,.276,.158),(.505,.26,.123),(.626,.36,.099),(.69,.42,.01)],'Cream',lid)
    bpy.data.objects['LidShell'].location.y=-.237
    pad('LidCrown',(0,-.237,.119),.555,.298,.04,.148,'Cream',lid)
    pad('LidLining',(0,-.237,.113),.589,.31,.025,.15,'Peach',lid)
    lid.rotation_euler.x=radians(-107)
    pad('TrayBed',(0,0,.057),.657,.384,.046,.165,'Peach')
    pad('StatusLight',(0,-.241,.152),.074,.013,.023,.006,'Butter')
    for s,label in [(-1,'Left'),(1,'Right')]:
        x=s*.158
        rings('Well_'+label,[oval(w,d,z,16) for w,d,z in [(.319,.388,.145),(.343,.396,.206),(.332,.389,.234),(.27,.32,.235),(.243,.281,.208),(.195,.212,.127),(.15,.16,.104)]],'Peach',(x,0,0),closed=True)
        roundel('WellFloor_'+label,(x,0,.093),.188,.195,.035,'Peach')
        bud=node('Bud_'+label,(x,-.004,.233))
        pebble('Bean_'+label,(0,.035,-.063),.212,.222,.161,'Cream',bud,14)
        pad('Stem_'+label,(s*.019,-.067,-.052),.112,.183,.102,.055,'Cream',bud)
        pebble('Silicone_'+label,(-s*.058,.078,-.095),.127,.121,.107,'Oat',bud)
        roundel('Touch_'+label,(0,.035,.084),.105,.105,.021,'Peach',bud,12)
        node('Fit_'+label,(-s*.058,.078,-.083),bud)
def tablet():
    pad('TabletBase',(0,0,0),1.42,.929,.072,.129,'Oat')
    pad('Frame',(0,0,.053),1.44,.946,.073,.128)
    pad('DrawingArea',(.091,0,.121),1.116,.754,.015,.069,'Gray')
    for i in range(4):
        pad('Shortcut_'+str(i),(-.578,.255-i*.17,.123),.124,.13,.043,.043,'Butter' if i==0 else 'Peach')
    for x in [-.29,.29]:
        pad('PenRest',(x,.398,.119),.093,.173,.052,.035,'Oat')
        for y in [.352,.481]:pad('RestLip',(x,y,.154),.093,.038,.079,.018,'Oat')
    pen=node('Stylus',(0,.417,.23))
    pen.rotation_euler.y=pi/2
    rings('Barrel',[oval(d,d,z,12) for z,d in [(-.22,.115),(.337,.118),(.39,.108),(.415,.068),(.423,.028)]],'Cream',(0,0,0),pen)
    roundel('PenGrip',(0,0,-.324),.132,.132,.234,'Peach',pen,12)
    rings('Nib',[oval(d,d,z,10) for z,d in [(-.43,.019),(-.409,.041),(-.32,.101)]],'Cocoa',(0,0,0),pen)
    node('Tip',(0,0,-.43),pen)
    node('Grip',(0,0,-.17),pen)
    node('SurfaceCenter',(.091,0,.137))
makers=dict(Keyboard=keyboard,Mouse=mouse,Gamepad=gamepad,Headphones=headphones,Earbuds=earbuds,DrawingTablet=tablet)
def setup():
    scene.render.engine='BLENDER_WORKBENCH'
    scene.render.resolution_x=scene.render.resolution_y=800
    scene.render.resolution_percentage=100
    scene.view_settings.view_transform='Standard'
    sh=scene.display.shading
    sh.light='STUDIO'
    sh.studio_light='paint.sl'
    sh.show_specular_highlight=False
    sh.color_type='MATERIAL'
    sh.show_cavity=True
    sh.cavity_type='WORLD'
    sh.curvature_ridge_factor=.45
    sh.cavity_valley_factor=1.1
    sh.cavity_ridge_factor=.34
    sh.show_object_outline=True
    sh.object_outline_color=(.46,.336,.254)
    scene.world=bpy.data.worlds.new('IvoryStudio')
    scene.world.color=linear('F8F3EA')[:3]
    sh.background_type='WORLD'
    cam=bpy.data.objects.new('Studio',bpy.data.cameras.new('Ortho'))
    scene.collection.objects.link(cam)
    scene.camera=cam
    cam.data.type='ORTHO'
    for area in bpy.context.screen.areas:
        if area.type=='VIEW_3D':
            space=area.spaces.active
            space.shading.color_type='MATERIAL'
            space.shading.studio_light='paint.sl'
            space.overlay.show_overlays=False
            space.region_3d.view_perspective='CAMERA'
def frame(az,el,margin=1.18):
    bpy.context.view_layer.update()
    cam=scene.camera
    cam.rotation_euler=(radians(90-el),0,radians(az))
    rot=cam.rotation_euler.to_matrix()
    pts=[rot.transposed()@(o.matrix_world@v.co) for o in scene.objects if o.type=='MESH' and not o.hide_render for v in o.data.vertices]
    lo=Vector(map(min,zip(*pts)))
    hi=Vector(map(max,zip(*pts)))
    cam.location=rot@((hi+lo)/2+Vector((0,0,8)))
    cam.data.ortho_scale=max(hi.x-lo.x,(hi.y-lo.y)*scene.render.resolution_x/scene.render.resolution_y)*margin
def shot(name,az,el,margin=1.18):
    frame(az,el,margin)
    scene.render.filepath=str(proof/(name+'.png'))
    bpy.ops.render.render(write_still=True)
def unwrap():
    bpy.ops.object.select_all(action='DESELECT')
    for o in scene.objects:
        if o.type=='MESH':
            o.select_set(True)
            bpy.context.view_layer.objects.active=o
    bpy.ops.object.mode_set(mode='EDIT')
    bpy.ops.mesh.select_all(action='SELECT')
    bpy.ops.uv.smart_project(angle_limit=radians(58),island_margin=.002,scale_to_bounds=True)
    bpy.ops.object.mode_set(mode='OBJECT')
    bpy.ops.object.select_all(action='DESELECT')
def explode(name):
    for ob in list(base.children):
        if ob.type=='EMPTY' and not ob.children:continue
        if name=='Headphones':
            if ob.name.startswith('Hinge'):
                ob.location.x*=1.36
                for c in ob.children_recursive:
                    if 'Cushion' in c.name:c.location.z-=.30
                    if 'CupInset' in c.name or 'Paw' in c.name:c.location.z+=.15
            elif ob.name=='Headband':ob.location.z+=.28
        elif name=='Keyboard' and ob.name=='SlopedDeck':
            ob.location.z+=.20
            for c in ob.children:
                if c.name=='KeyWell':c.location.z+=.12
                elif c.name!='Housing':c.location.z+=.30
        elif name=='Earbuds':
            if ob.name.startswith('Bud_'):ob.location+=Vector((0,-.22,.46))
            elif ob.name.startswith('Well'):ob.location.z+=.18
            elif ob.name=='LidHinge':ob.location+=Vector((0,.23,.15))
        elif name=='Mouse':
            ob.location.z+=dict(Palm=.12,Click_Left=.30,Click_Right=.30,ScrollWheel=.41,WheelSocket=.24).get(ob.name,0)
            if 'Click' in ob.name:ob.location.x+=-.08 if 'Left' in ob.name else .08
        elif name=='Gamepad':
            ob.location.z+=0 if 'Lower' in ob.name else .16 if 'Upper' in ob.name else .27 if 'Socket' in ob.name else .41
        elif name=='DrawingTablet':
            ob.location.z+=0 if 'Base' in ob.name else .19 if 'Frame' in ob.name else .57 if 'Stylus' in ob.name else .38
def build(name):
    global base
    reset()
    base=node(name)
    makers[name]()
    unwrap()
    obs=[o for o in scene.objects if o.type=='MESH']
    summary=dict(vertices=sum(len(o.data.vertices) for o in obs),triangles=sum(len(o.data.loop_triangles) for o in obs),parts=len(obs))
    assert all(o.data.uv_layers.active for o in obs)
    setup()
    frame(35,32)
    bpy.ops.wm.save_as_mainfile(filepath=str(source/(name+'.blend')))
    bpy.ops.export_scene.fbx(filepath=str(models/(name+'.fbx')),object_types={'MESH','EMPTY'},apply_scale_options='FBX_SCALE_UNITS',bake_anim=False,axis_forward='-Z',axis_up='Y',use_tspace=False)
    for view,az,el in [('Front',0,0),('Side',90,0),('Back',180,0),('Top',0,90),('Bottom',180,-90),('ThreeQuarter',45,34)]:
        shot(name+'/'+view,az,el)
    if name=='Earbuds':
        hinge=bpy.data.objects['LidHinge']
        hinge.rotation_euler.x=0
        shot(name+'/Closed',35,22)
        hinge.rotation_euler.x=radians(-107)
    explode(name)
    shot(name+'/Parts',24,25)
    return summary
if __name__=='__main__':
    report={name:build(name) for name in makers}
    (proof/'Geometry.json').write_text(json.dumps(report,indent=2))


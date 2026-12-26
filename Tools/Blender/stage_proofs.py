def proofs(g):
    render,view,bindings,rig,scene=[g[k] for k in ('render','view','bindings','rig','scene')]
    import bpy
    def show(prefix,choice):
        for o in bindings:
            if o.name.startswith(prefix):
                o.hide_render=o.hide_viewport=not o.name.startswith(prefix+choice)
    for name,params in {
        'Round':{},'Puffy':{'CheekWidth':.9,'CheekVolume':1},
        'Tapered':{'ChinWidth':-.95,'CheekWidth':-.5,'ChinLength':.55},
        'Oval':{'HeadHeight':.85,'HeadWidth':-.45},'Flat':{'HeadHeight':-.9,'HeadWidth':.83},
        'SoftSquare':{'ChinWidth':.9,'CheekWidth':.22,'Forehead':-.42},
        'Slim':{'BodyWidth':-.8,'BodyDepth':-.55},'Standard':{},'RoundBody':{'Belly':.7,'BodyWidth':.4},
        'Chubby':{'Belly':1,'BodyWidth':.95,'BodyDepth':.75},'Stocky':{'BodyHeight':-.9,'BodyWidth':.85,'Belly':.75},
        'Tall':{'BodyHeight':1,'BodyWidth':-.65,'ArmLength':.5}}.items():
        for o in bindings:
            for k in list(o.data.shape_keys.key_blocks)[1:]:k.value=params.get(k.name,0)
        render('B1/'+name)
    for o in bindings:
        for k in list(o.data.shape_keys.key_blocks)[1:]:k.value=0
    view(32)
    for slot,styles in [('Tail_',['cat','curl','dog','ball','short','none']),('Tuft_',['curl','single','double','triple','leaf','none'])]:
        for style in styles:
            show(slot,style)
            render('B2/'+slot+style)
            if slot=='Tail_':
                view(145)
                render('B2/Rear-'+style)
                view(32)
        show(slot,'curl')
    for o in bindings:
        if o.name.startswith('Acc_'):
            key='_'.join(o.name.split('_')[:3])
            if key in done:continue
            done.add(key)
            for a in bindings:
                if a.name.startswith('Acc_'):a.hide_render=a.hide_viewport=not a.name.startswith(key)
            view(154 if '_back_' in key else 16)
            render('B4/'+key)
    for a in bindings:
        if a.name.startswith('Acc_'):a.hide_render=a.hide_viewport=not a.name.startswith('Acc_chest_star')
    view(0)
done=set()



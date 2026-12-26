"""Author the optional silhouettes around the existing three attachment bones."""
def modules(g):
    loft,sweep,mesh,mat=[g[k] for k in ('loft','sweep','mesh','material')]
    cream,gold,pink=g['cream'],g['gold'],g['pink']
    from math import sin,cos,pi
    coral=mat('Coral',(.84,.19,.20))
    teal=mat('Lagoon',(.17,.47,.48))
    grape=mat('Plum',(.36,.22,.49))
    hide=mat('Leather',(.45,.24,.12))
    ivory=mat('Ivory',(1,.91,.70))
    def tuft(name,strokes):
        for j,(end,mid,h,w) in enumerate(strokes):
            sweep('Tuft_'+name+'_'+str(j),[(0,0,2.035,.048,.05),(mid*.58,0,2.105,w,.072),(mid,0,2.12+h*.48,w*.77,.049),(end,0,2.10+h,.009,.011)],cream,'Tuft')
    tuft('single',[(.115,.053,.26,.081)])
    tuft('double',[(-.14,-.083,.20,.066),(.11,.072,.29,.08)])
    tuft('triple',[(-.18,-.10,.17,.067),(.01,.008,.28,.076),(.20,.13,.19,.067)])
    sweep('Tuft_leaf',[(0,0,2.034,.043,.031),(.045,0,2.155,.075,.046),(.129,0,2.236,.119,.063),(.227,0,2.301,.073,.041),(.315,0,2.34,.008,.008)],cream,'Tuft',6)
    for name,points in {
      'cat':[(.16,.34,.4,.085),(.43,.44,.34,.074),(.69,.47,.39,.063),(.83,.44,.59,.057),(.85,.41,.78,.052),(.91,.40,.84,.025)],
      'dog':[(.16,.33,.40,.085),(.44,.46,.43,.14),(.68,.48,.55,.177),(.81,.45,.71,.15),(.87,.40,.88,.093),(.82,.39,.97,.014)],
    }.items():sweep('Tail_'+name,[(x,y,z,r,r*.84) for x,y,z,r in points],cream,'Tail',10)
    for name,cx,cy,cz,r in [('ball',.27,.52,.47,.23),('short',.21,.48,.42,.155)]:
        loft('Tail_'+name,[(cx,cy,cz+r*h,r*w,r*w*.89) for h,w in [(-.96,.26),(-.58,.8),(0,1),(.64,.77),(.96,.26)]],cream,'Tail',11)
    def band(name,cx,cy,cz,w,d,thick,mat,bone):
        loft(name,[(cx,cy,cz+h,w*s,d*s) for h,s in [(-thick,.95),(-thick*.65,1),(thick*.72,1),(thick,.94)]],mat,bone,20)
    def ribbon(name,x,y,z,w,h,mat,bone):
        for s in [-1,1]:
            sweep(name+'_'+str(s),[(x,y,z,.038,.04),(x+s*w*.70,y,z+.02,h,.05),(x+s*w,y,z+.032,h*.63,.033)],mat,bone)
        loft(name+'_knot',[(x,y-.015,z+a,b,b*.78) for a,b in [(-.052,.031),(0,.061),(.052,.035)]],mat,bone,8)
    ribbon('Acc_neck_bow',0,-.398,1.038,.215,.11,coral,'Spine')
    band('Acc_neck_scarf',0,0,1.038,.49,.385,.075,teal,'Spine')
    sweep('Acc_neck_scarf_end',[(.21,-.34,1.06,.085,.05),(.25,-.384,.94,.09,.045),(.30,-.39,.77,.082,.033)],teal,'Spine')
    band('Acc_neck_bell',0,0,1.034,.47,.38,.033,coral,'Spine')
    loft('Acc_neck_bell_charm',[(0,-.402,z,w,w*.72) for z,w in [(.85,.039),(.88,.078),(.95,.074),(.98,.029)]],gold,'Spine',12)
    def loop(name,pts,r,mat,bone):
        sweep(name,[(x,y,z,r,r) for x,y,z in pts],mat,bone)
    for s in [-1,1]:
        loop('Acc_face_glasses_'+str(s),[(s*.27+.174*cos(i*pi/12),-.558+.133*abs(s*.27+.174*cos(i*pi/12)),1.51+.147*sin(i*pi/12)) for i in range(25)],.015,hide,'Head')
    loop('Acc_face_glasses_bridge',[(-.095,-.557,1.53),(0,-.573,1.56),(.095,-.557,1.53)],.014,hide,'Head')
    band('Acc_hat_witch',-.18,0,2.035,.36,.29,.034,grape,'Head')
    loft('Acc_hat_witch_cone',[(-.18,0,2.05,.25,.19),(-.21,0,2.21,.159,.13),(-.29,0,2.37,.077,.07),(-.39,0,2.38,.011,.01)],grape,'Head',12)
    band('Acc_hat_witch_ribbon',-.19,0,2.11,.218,.17,.031,gold,'Head')
    verts=[];faces=[]
    for i in range(24):
        a=i*pi/12
        for r,z in [(.254,2.013),(.273,2.15+(.091 if i%4==0 else 0)),(.243,2.15+(.091 if i%4==0 else 0)),(.224,2.013)]:
            verts.append((r*cos(a),r*.83*sin(a),z))
    for i in range(24):
        for j in range(4):faces.append((4*i+j,4*((i+1)%24)+j,4*((i+1)%24)+(j+1)%4,4*i+(j+1)%4))
    mesh('Acc_hat_crown',verts,faces,gold,'Head')
    for j in range(9):
        a=2*pi*j/9
        x,y=.381*cos(a),.29*sin(a)
        for i in range(5):
            t=i*2*pi/5
            loft('Acc_hat_wreath_petal',[(x+.052*cos(t),y+.052*sin(t),2.046+h,w,w) for h,w in [(0,.021),(.034,.047),(.053,.025)]],pink if j%2 else ivory,'Head',6)
        loft('Acc_hat_wreath_center',[(x,y,2.073,.029,.029),(x,y,2.106,.026,.026)],gold,'Head',8)
    ribbon('Acc_clip_barrette',.515,-.33,1.78,.105,.054,pink,'Head')
    loft('Acc_back_pack',[(0,.43,z,w,d) for z,w,d in [(.36,.17,.10),(.44,.25,.17),(.81,.25,.16),(.89,.18,.10)]],hide,'Spine',10)
    band('Acc_back_pack_flap',0,.48,.748,.26,.146,.055,coral,'Spine')
    for s in [-1,1]:
        for j in range(3):
            sweep('Acc_back_wings_feather',[(s*.20,.34,.69,.085,.065),(s*(.49+.065*j),.40,.78+.056*j,.10,.07),(s*(.67+.075*j),.40,.76+.14*j,.018,.027)],ivory,'Spine')


using System;
using UnityEngine;
using M=PetActivityMode;

public partial class DesktopInputActivity
{
    // Undo only the procedural layer before the Animator supplies the next rest pose.
    sealed class Joint {
        public readonly Transform t;
        Quaternion local;
        Vector3 position,scale;
        bool saved;
        public Joint(Transform bone){t=bone;}
        public void Save(){if(!t)return;local=t.localRotation;position=t.localPosition;scale=t.localScale;saved=true;}
        public void Add(float pitch,float yaw,float roll){
            if(t)t.rotation=Quaternion.Euler(pitch,yaw,roll)*t.rotation;
        }
        public void Restore(){
            if(!saved || !t)return;
            t.localScale=scale;t.SetLocalPositionAndRotation(position,local);saved=false;
        }
    }
    readonly Joint[] joints=new Joint[11];
    readonly SkinnedMeshRenderer[] paws=new SkinnedMeshRenderer[2];
    readonly Vector3[] targets=new Vector3[2],goal=new Vector3[2],palmCenter=new Vector3[2];
    readonly float[] amount=new float[2];
    readonly Transform[] controls=new Transform[11];
    readonly Vector3[] original=new Vector3[11];
    readonly Quaternion[] orientation=new Quaternion[11];
    readonly float[] depth=new float[11],velocity=new float[11];
    readonly int[] masks={8192,32768,16384,4096,256,512,32,16,64,128,15};
    Transform pen,tip,grip,head,earL,earR;
    
    Vector2 inkPoint;
    float inkHeight=.15f,groove,nextBlink;
    Mesh baked;
    partial void InitPose(){
        var bones=pet.meshes[0].bones;
        string[] names={"Arm.L","Arm.R","Head","Spine","Tail","Ear.L","Ear.R","Tuft","Foot.L","Foot.R","Root"};
        for(int i=0;i<names.Length;i++)joints[i]=new Joint(Array.Find(bones,b=>b && b.name==names[i]));
        paws[0]=Array.Find(pet.meshes,m=>m && m.name=="Mitten.L");
        paws[1]=Array.Find(pet.meshes,m=>m && m.name=="Mitten.R");
        baked=new Mesh();
        head=joints[2].t;earL=Part(4,"Bud_Left");earR=Part(4,"Bud_Right");
        foreach(var r in devices[4].GetComponentsInChildren<Renderer>(true))
            r.enabled=(earL && r.transform.IsChildOf(earL)) || (earR && r.transform.IsChildOf(earR));
        pen=Part(5,"Stylus");tip=Part(5,"Tip");grip=Part(5,"Grip");

        string[] parts={"Button_0","Button_1","Button_2","Button_3","Shoulder_Left","Shoulder_Right","Menu_Left","Menu_Right","Stick_Left","Stick_Right","DPad"};
        for(int i=0;i<parts.Length;i++){
            var t=controls[i]=Part(2,parts[i]);
            if(!t)continue;
            original[i]=t.localPosition;orientation[i]=t.localRotation;
        }
        nextBlink=3;
    }
    void RestorePose(){foreach(var j in joints)j?.Restore();}
    partial void ReleasePose(){RestorePose();if(baked)Destroy(baked);}
    void PadPose(){
        var tilt=Quaternion.AngleAxis(42,Vector3.right);
        var root=motion[2].root;
        root.rotation=tilt*motion[2].rest;
        for(int i=0;i<controls.Length;i++){
            var t=controls[i];if(!t)continue;
            float v=(buttons&masks[i])!=0?1:0;
            if(i==4 || i==5)v=Mathf.Max(v,i==4?triggerL:triggerR);
            depth[i]=Mathf.SmoothDamp(depth[i],v,ref velocity[i],.046f,100,dt);
            t.localPosition=original[i]+t.parent.InverseTransformVector(tilt*Vector3.down)*(.019f*depth[i]*motion[2].Weight);
            Vector2 axis=i==8?stickL:i==9?stickR:i==10?new Vector2(((buttons&8)!=0?1:0)-((buttons&4)!=0?1:0),((buttons&1)!=0?1:0)-((buttons&2)!=0?1:0)):Vector2.zero;
            if(i>=8)t.rotation=tilt*Quaternion.Euler(axis.y*(i==10?9:25),0,-axis.x*(i==10?9:25))*Quaternion.Inverse(tilt)*t.parent.rotation*orientation[i];
        }
    }
    void PlaceProps(){
        float height=.055f*pet.look.Weight(12)+.035f*pet.look.Weight(13);
        float front=.09f*pet.look.Weight(11)+.04f*pet.look.Weight(13);
        bool both=Active(M.Keyboard)&&Active(M.Mouse);
        if(tune==null)motion[0].root.position=new Vector3(both?-.22f:0,.39f+height,.67f+front);
        else if(motion[0].Weight>0){
            var keyboard=motion[0].root;
            keyboard.SetPositionAndRotation(new Vector3(tune.offset+(both?-.24f:0),tune.height+height,tune.front+front),Quaternion.Euler(tune.tilt,0,0));
            keyboard.localScale*=tune.scale*(both?.82f:1);
        }
        motion[1].root.position=new Vector3((both?.88f:.51f)+mouseTravel.x,.34f+height,.56f+front+mouseTravel.y);
        motion[2].root.position=new Vector3(0,.69f+height,.51f+front);
        if(motion[2].Weight>0)PadPose();
        motion[5].root.position=new Vector3(0,.23f+height,.76f+front);
        if(pen && tip && motion[5].Weight>0){
            inkPoint=Vector2.Lerp(inkPoint,nib,1-Mathf.Exp(-dt*25));
            inkHeight=Mathf.MoveTowards(inkHeight,tipDown?0:.15f,dt*1.6f);
            pen.rotation=Quaternion.FromToRotation(grip.position-tip.position,new Vector3(.85f,1+pressure*.3f,-.45f))*pen.rotation;
            var center=Part(5,"SurfaceCenter");
            Vector3 at=center?center.position:motion[5].root.position+Vector3.up*.14f;
            pen.position+=at+new Vector3((inkPoint.x-.5f)*.92f,inkHeight,(.5f-inkPoint.y)*.60f)*motion[5].Weight-tip.position;
        }
        if(!head)return;
        float width=1+.14f*pet.look.Weight(0)+.04f*pet.look.Weight(5)+.035f*pet.look.modules[0].size;
        var phones=motion[3].root;
        phones.SetPositionAndRotation(head.position+Vector3.up*.10f+Vector3.forward*.12f,Quaternion.Euler(0,0,groove*4)*motion[3].rest);
        if(motion[3].Weight>0)phones.localScale=Vector3.Scale(phones.localScale,new Vector3((pet.look.modules[0].id=="dog"?1.19f:1)*width,1+.13f*pet.look.Weight(1),1));
        if(motion[4].Weight>0 && earL && earR){
            var center=head.position+new Vector3(0,.40f,.38f);
            var offset=Vector3.right*(.70f*width*motion[4].Weight);
            earL.position=center-offset;earR.position=center+offset;
        }
    }
    void Reach(int index){
        var arm=joints[index].t;var hand=paws[index];
        if(!arm || !hand || !hand.enabled)return;
        bool right=arm.position.x>pet.transform.position.x;
        int side=right?1:0;
        float sign=right?1:-1;
        Vector3 at=Vector3.zero;
        bool use=false;
        if(Reading){
            at=book.root.position+new Vector3(sign*.42f,.00f,-.02f);use=true;
        }else if(Active(M.Gamepad)){
            var anchor=Part(2,right?"Grip_Right":"Grip_Left");
            var opposite=Part(2,right?"Grip_Left":"Grip_Right");
            if(anchor && opposite && (opposite.position-arm.position).sqrMagnitude<(anchor.position-arm.position).sqrMagnitude)anchor=opposite;
            if(anchor){
                var stick=right?stickR:stickL;
                float action=right?Mathf.Max(Mathf.Max(depth[0],depth[1]),Mathf.Max(depth[2],depth[3])):depth[10];
                action=Mathf.Max(action,right?depth[5]:depth[4]);
                at=anchor.position+new Vector3(-sign*.04f+stick.x*.06f,.095f+stick.y*.052f-.034f*action,.04f);
                use=true;
            }
        }else if(Active(M.Tablet)&&grip){
            at=right?grip.position:motion[5].root.position+new Vector3(-.48f,.25f,-.13f);
            use=true;
        }else if(right && Active(M.Mouse) && Part(1,"PawContact")){
            at=Part(1,"PawContact").position+new Vector3((click[1]-click[0])*.035f,.11f-.042f*Mathf.Max(click[0],Mathf.Max(click[1],click[2])),0);
            use=true;
        }else if(Active(M.Keyboard)){
            var beat=beats[side];float strike=tune==null?beat.Amount(sessions.Now):0;
            at=motion[0].root.position+new Vector3(sign*.36f,.345f,0);
            if(deck!=null){
                int playerSide=right?0:1;
                var b=beats[playerSide];
                var neutral=deck.Root.TransformPoint(sign*.435f,.12f,0);
                bool exact=tune.precise&&!tune.privacy&&b.cap>0;
                Vector3 target=exact?deck.Find(b.cap,playerSide).Contact:neutral;
                at=Vector3.Lerp(neutral,target,Mathf.Clamp01(b.impact*2+b.height*5));
                at+=deck.Root.up*Mathf.Lerp(.22f,.088f,b.impact)+Vector3.up*b.height;
            }
            if(deck==null && beat.cap>=0 && caps[beat.cap].t){
                var key=caps[beat.cap].t;
                at.x=Mathf.Lerp(at.x,motion[0].root.position.x+sign*Mathf.Abs(key.position.x-motion[0].root.position.x),.65f);
                at.z=Mathf.Lerp(at.z,key.position.z,.72f);
                at.y=Mathf.Lerp(at.y,key.position.y+.175f,strike);
            }
            use=true;
        }
        amount[index]=Mathf.MoveTowards(amount[index],use?1:0,dt*10);
        if(amount[index]<=0)return;
        // Mitten is rigidly weighted to Arm. BakeMesh uses mesh-local coordinates
        // (the imported FBX transform has a 100x scale). Sample on the palm side.
        hand.BakeMesh(baked,true);
        Vector3 center=hand.transform.TransformPoint(baked.bounds.center);
        Vector3 palm=arm.position+1.36f*(center-arm.position);
        if(amount[index]<=dt*10)goal[index]=palm;
        if(use)goal[index]=Vector3.Lerp(goal[index],at,1-Mathf.Exp(-dt*55));
        targets[index]=Vector3.Lerp(palm,goal[index],amount[index]);
        var attachment=arm.InverseTransformPoint(palm);
        var distance=(targets[index]-arm.position).magnitude;
        float extend=Mathf.Clamp(distance/Mathf.Max(.01f,(palm-arm.position).magnitude),.85f,Active(M.Tablet)?1.84f:1.73f);
        arm.localScale=Vector3.Scale(arm.localScale,new Vector3(1,extend,1));
        var projected=arm.TransformPoint(attachment);
        arm.rotation=Quaternion.FromToRotation(projected-arm.position,targets[index]-arm.position)*arm.rotation;
        var predicted=arm.TransformPoint(attachment);
        arm.position+=Vector3.ClampMagnitude(targets[index]-predicted,Active(M.Tablet)?.16f:.14f);
        palmCenter[index]=arm.TransformPoint(attachment);
    }
    partial void Pose(){
        foreach(var j in joints)j.Save();
        float t=sessions.Now;
        groove=Mathf.Lerp(groove,listening && musicEnabled?Mathf.Sin(t*5):0,1-Mathf.Exp(-dt*10));
        LivingPose();
        if(diary!=null && diary.online && autonomous && Mode==M.Idle && !heldPet && !settings && !listening && action=="Idle" && Today.weather.StartsWith("大风")){
            float breeze=Mathf.Sin(5*t)*9;
            joints[5].Add(0,0,breeze);joints[6].Add(0,0,breeze);
            joints[4].Add(0,2*breeze,0);joints[7].Add(0,0,breeze);
        }
        joints[3].Add(procedural?Mathf.Sin(t*2)*.75f:0,0,groove*2);
        joints[2].Add(groove*(EnabledPrize("2-3600")?6:2),0,groove*(EnabledPrize("2-36000")?9:4));
        if(Active(M.Keyboard)&&tune!=null){
            float force=tune.body*(beats[0].impact+beats[1].impact);
            float lean=tune.body*(beats[0].impact-beats[1].impact);
            joints[3].Add((EnabledPrize("0-200000")?3:1)*force,0,-lean*2);
            if(joints[3].t)joints[3].t.position-=Vector3.up*(force*.021f);
            joints[5].Add(0,0,force*6);joints[6].Add(0,0,-force*6);
            joints[7].Add(0,0,4*lean);joints[4].Add(0,lean*8,0);
        }
        if(procedural && pet.look.modules[1].id!="none")joints[4].Add(0,Mathf.Sin(t*2.7f)*6,0);
        if(procedural && pet.look.modules[0].id!="none"){
            joints[5].Add(0,0,Mathf.Sin(t*2.8f)*2);
            joints[6].Add(0,0,-Mathf.Sin(t*2.8f)*2);
        }
        if(procedural && pet.look.modules[2].id!="none")joints[7].Add(0,0,Mathf.Sin(t*3)*3);
        if(procedural && !paused && t>=nextBlink && !pet.HasExpression){
            nextBlink=t+UnityEngine.Random.Range(2.6f,6f);
            pet.Expression("closed",null,.11f);
        }
        PlaceProps();PastimePose();Reach(0);Reach(1);
    }
}

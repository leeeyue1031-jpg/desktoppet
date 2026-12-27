using UnityEngine;
using M=PetActivityMode;

// Action clocks are independent of saved appearance and the Animator's bind transforms.
public partial class DesktopInputActivity {
    public bool autonomous=true, procedural=true;
    public bool motionLab;
    public string CurrentMotion=>action;
    string action="Idle",lastRandom;
    float actionStart,duration,nextAction,lastInput,hoverDistance,petCooldown,pressTime,dragSpeed;
    float direction=1,ear,earSpeed,tail,tailSpeed,tilt,tiltSpeed;
    Vector2 lastPoint,pressPoint;
    bool heldPet,draggingPet,oldLeft,oldRight,overPet;
    SampleTrack track;
    bool manual=false,loop=false;
    float Elapsed=>sessions.Now-actionStart;
    float Phase=>Mathf.Clamp01(Elapsed/Mathf.Max(duration,.01f));
    float Blend=>Mathf.SmoothStep(0,1,Mathf.Min(Elapsed*7,(duration-Elapsed)*6));
    readonly string[] habits={"Walk","SitDown","LieDown","Sleep","Stretch","Yawn","GroomFace","Think","Curious","Wave","ScratchHead","Bored","Happy","Run"};
    public float[] weights={4,3,2,2,3,2,3,2,4,1,2,1,2,1};
    readonly float[] cooldowns=new float[14];
    static void Spring(ref float x,ref float v,float target,float delta){
        for(float t=Mathf.Min(delta,.12f);t>0;t-=.01f){
            float h=Mathf.Min(.01f,t);
            v+=(155*(target-x)-17*v)*h;x+=v*h;
        }
    }
    void React(string id){
        (string eye,string mouth) e=id switch{
            "PetReaction" or "Happy" or "Wave" or "Dance"=>("smile","grin"),
            "Sleep" or "LieDown"=>("closed",null),
            "Yawn" or "Sleepy"=>("droop","yawn"),
            "PokeReaction" or "Surprised" or "PickedUp"=>("surprise","tinyO"),
            "Excited" or "Celebrate"=>("excited","grin"),
            "Sad"=>("droop","pout"),"Cry"=>("cry","pout"),
            "Struggle" or "Angry"=>("angry","fang"),"Shy"=>("squint","kitten"),
            "Bored"=>("deadpan","deadpan"),"Curious"=>("round","tinyO"),
            _=>(null,null)
        };
        if(e.eye!=null || pet.HasExpression)pet.Expression(e.eye,e.mouth,e.eye==null?0:duration);
    }
    public void Perform(string id,float seconds=0){
        action=id;actionStart=sessions.Now;track=FindTrack(id);
        duration=seconds>0?seconds:id switch{
            "Idle"=>0,"Walk"=>4,"Run"=>2.6f,"Sleep"=>18,"LieDown"=>4,"SitIdle"=>6,
            "LandingBounce" or "Land" or "PutDown"=>.82f,"PokeReaction"=>.68f,
            "Read" or "WatchVideo"=>12,"Jump"=>1.15f,_=>track?.seconds??2.1f};
        if(pet.animator && pet.animator.runtimeAnimatorController)
            pet.animator.CrossFadeInFixedTime(id=="Walk"||id=="Wave"?id:"Idle",.14f);
        if(id=="LandingBounce"||id=="Land")earSpeed+=110;
        if(id=="PokeReaction"||id=="PetReaction")earSpeed-=95;
        MoodFrom(id);React(id);
    }
    void Touch(){
        overPet=false;
        if(!creator || lab || simulate)return;
        var p=DesktopPoint();
        var delta=p-lastPoint;lastPoint=p;
        if(delta.sqrMagnitude>2)lastInput=sessions.Now;
        var wp=creator.previewCamera.ScreenToWorldPoint(new Vector3(desktop.pointer.x,desktop.pointer.y,6));
        float y=wp.y;
        float width=(y>1?.87f:.70f)*(1+.14f*pet.look.Weight(y>1?0:10));
        overPet=desktop.over && (desktop.Active || (y>.01f && y<2.52f && Mathf.Abs(wp.x)<width));
        bool left=Down(1),right=Down(2);
        if(right && !oldRight && overPet && !heldPet)settings=!settings;
        if(!settings && overPet && left && !oldLeft){
            if(Counting){totals.touches++;diary.now.touches++;}
            manual=false;heldPet=true;pressPoint=p;pressTime=sessions.Now;lastInput=sessions.Now;
            sessions.Stop((M)15);
        }
        if(settings && oldLeft && !left)released=true;
        oldRight=right;oldLeft=left;
        dragSpeed=0;
        if(heldPet){
            float age=sessions.Now-pressTime;
            if(!left){
                Perform(draggingPet?"LandingBounce":"PokeReaction");
                draggingPet=heldPet=false;desktop.Move(Vector2.zero);desktop.Save();lastInput=sessions.Now;
            }else if(draggingPet || (p-pressPoint).sqrMagnitude>36 || age>.33f){
                if(!draggingPet){draggingPet=true;Perform("PickedUp");}
                desktop.Move(delta,true);dragSpeed=Mathf.Clamp(delta.x*.65f,-22,22);
                if(age>2.7f && action!="Struggle")Perform("Struggle",3600);
                else if(age>.65f && age<=2.7f && action!="Dangling")Perform("Dangling",3);
            }
        }else if(overPet && !settings && !left && Mode==M.Idle){
            hoverDistance+=Mathf.Min(25,delta.magnitude);
            if(hoverDistance>54 && sessions.Now>petCooldown){
                if(Counting){totals.touches++;diary.now.touches++;}
                hoverDistance=0;petCooldown=sessions.Now+1.1f;
                Perform("PetReaction",y>1.65f?1.5f:y>1?.92f:1.18f);
            }
        }else hoverDistance=0;
    }
    void Habit(){
        float now=sessions.Now;
        nextAction=now+Random.Range(6f,15f);
        float Weight(int i)=>i>=weights.Length || cooldowns[i]>now || habits[i]==lastRandom ||
            (habits[i]=="Sleep" && now-lastInput<45)?0:Mathf.Max(0,weights[i]);
        float sum=0;
        for(int i=0;i<habits.Length;i++)sum+=Weight(i);
        float pick=Random.value*sum;
        for(int i=0;i<habits.Length;i++){
            float w=Weight(i);
            if(w<=0)continue;
            if((pick-=w)>0)continue;
            direction=Random.value>.5f?1:-1;
            lastRandom=habits[i];Perform(lastRandom);
            cooldowns[i]=now+duration+Random.Range(20f,45f);nextAction+=duration;break;
        }
    }
    void Life(){
        float now=sessions.Now;
        if(heldPet)return;
        if(Mode!=M.Idle){
            lastInput=now;nextAction=now+6;
            if(action!="Idle"){manual=false;Perform("Idle");}
            return;
        }
        if(action!="Idle" && !manual && now-lastInput<.08f && action is "Walk" or "Run" or "Sleep" or "SitIdle" or "LieDown"){
            Perform(action=="Sleep"?"WakeUp":"Idle");
        }
        if(action!="Idle" && Elapsed>=duration){
            string next=manual&&loop?action:action switch{"Jump"=>"Land","SitDown"=>"SitIdle","SitIdle"=>"StandUp","Sleep"=>"WakeUp",_=>"Idle"};
            if(next=="Idle")manual=false;
            Perform(next);
        }
        if(action=="Idle" && !settings && autonomous && (!lab || motionLab) && now-lastInput>7 && now>nextAction)Habit();
        if(!lab && (action=="Walk"||action=="Run"))desktop.Move(new Vector2(direction*dt*(action=="Walk"?42:98),0));
    }
    void LivingPose(){
        float t=sessions.Now,u=Phase,b=Blend,w=Mathf.Sin(Elapsed*7),hop=Mathf.Sin(Mathf.PI*u);
        float angle=0,squeeze=0,raise=0,reach=0,lift=0;
        var spine=joints[3].t;
        var root=joints[10].t;
        var gaze=pet.LookVector;
        MoodPose();
        if(procedural){
            Spring(ref tilt,ref tiltSpeed,dragSpeed,dt);
            Spring(ref ear,ref earSpeed,-tilt*.62f+Mathf.Sin(t*4)*2,dt);
            Spring(ref tail,ref tailSpeed,tilt+Mathf.Sin(t*2.8f)*7,dt);
            joints[2].Add(-gaze.y*5,gaze.x*7,0);
            joints[3].Add(0,0,tilt);
            joints[5].Add(0,0,ear);joints[6].Add(0,0,-ear);
            joints[4].Add(0,tail,0);joints[7].Add(0,0,-tilt*.8f);
        }
        if(action=="Idle" || Mode!=M.Idle)return;
        SampleMotion(track,action=="Run"||action=="Sleep"||action=="SitIdle"?Mathf.Repeat(Elapsed/track.seconds,1):u,b);
        switch(action){
            case "Walk": case "Run":angle=direction*4;
                if(root)root.Rotate(Vector3.up,-direction*31*b,Space.World);
                break;
            case "Jump":lift=.31f*hop;raise=42;squeeze=-.10f*hop;break;
            case "Land":case "PutDown":case "LandingBounce":squeeze=.26f*Mathf.Sin(11*u)*Mathf.Exp(-3*u);break;
            case "SitDown":case "SitIdle":case "StandUp":squeeze=.16f;reach=31;break;
            case "LieDown":case "Sleep":squeeze=.26f;angle=-12;reach=52;joints[2].Add(13*b,0,8*b);break;
            case "RollOver":if(root)root.RotateAround(new Vector3(0,1.18f,0),Vector3.forward,360*Mathf.SmoothStep(0,1,u));break;
            case "WakeUp":case "Stretch":raise=96*hop;squeeze=-.08f*hop;break;
            case "Yawn":case "Sleepy":joints[2].Add(-16*b,0,0);squeeze=.06f;break;
            case "Wave":joints[1].Add(-28*b,0,(77+w*22)*b);break;
            case "GroomFace":case "ScratchHead":case "Think":case "Eat":case "Drink":case "TurnPage":
                joints[1].Add(-(103+14*w)*b,0,(action=="ScratchHead"?84:25)*b);angle=6;break;
            case "Dance":case "Celebrate":case "Excited":case "Happy":raise=90+22*w;angle=7*w;lift=.08f*Mathf.Abs(w);break;
            case "Bored":case "Sad":case "Cry":squeeze=.085f;angle=4;joints[2].Add(11*b,0,0);break;
            case "Shy":reach=116;break;
            case "Curious":angle=8;joints[2].Add(0,10*b,6*b);break;
            case "PokeReaction":case "Surprised":raise=48;lift=.13f*hop;break;
            case "PetReaction":squeeze=.095f*hop;angle=w*4;break;
            case "Angry":squeeze=.06f;angle=3*w;break;
            case "PickedUp":case "Dangling":case "Struggle":
                lift=.09f;raise=action=="Struggle"?40+30*w:-10;angle=action=="Struggle"?6*w:0;
                joints[8].Add(w*19*b,0,0);joints[9].Add(-w*19*b,0,0);break;
        }
        if(root)root.position+=Vector3.up*lift*b;
        if(spine)spine.localScale=Vector3.Scale(spine.localScale,new Vector3(1+.34f*squeeze*b,1-squeeze*b,1+.34f*squeeze*b));
        joints[3].Add(0,0,angle*b);
        joints[0].Add(-reach*b,0,-raise*b);joints[1].Add(-reach*b,0,raise*b);
    }
}

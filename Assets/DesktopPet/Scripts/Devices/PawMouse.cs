using UnityEngine;
using UnityEngine.InputSystem;
using M=PetActivityMode;

public partial class DesktopInputActivity
{
    readonly float[] clickEnd=new float[3], click=new float[3];
    readonly Quaternion[] clickRest=new Quaternion[3];
    readonly Transform[] switches=new Transform[3];
    Vector2 mouseTravel, prevPoint;
    float wheel;

    bool havePoint;
    #if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
    [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
    struct Cursor { public int x,y; }
    [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool GetCursorPos(out Cursor cursor);
    #endif
    static Vector2 DesktopPoint(){
        #if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
        if(GetCursorPos(out var c))return new Vector2(c.x,-c.y);
        #endif
        return Input.mousePosition;
    }
    void MouseAction(int mask,float scroll,Vector2 delta){
        if(!mouseEnabled)return;
        
        if(mask!=0 || scroll!=0 || (Active(M.Mouse)&&delta.sqrMagnitude>9))sessions.Touch(M.Mouse,mouseIdle);
        for(int i=0;i<3;i++)if((mask&(1<<i))!=0)clickEnd[i]=sessions.Now+.085f;
        if(scroll!=0){wheel=(wheel+scroll*28)%360;clickEnd[2]=sessions.Now+.11f;}
        if(Active(M.Mouse))mouseTravel=Vector2.ClampMagnitude(mouseTravel+delta*.0006f,.108f);
    }
    partial void Pointer(){
        if(!switches[0]){
            switches[0]=Part(1,"Click_Left");switches[1]=Part(1,"Click_Right");switches[2]=Part(1,"ScrollWheel");
            for(int i=0;i<3;i++)if(switches[i])clickRest[i]=switches[i].localRotation;
        }
        if(mouseEnabled && !simulate){
            var point=DesktopPoint();
            var mouse=Mouse.current;
            int buttons=(Down(1)?1:0)|(Down(2)?2:0)|(Down(4)?4:0);
            if(mouse!=null && Application.isFocused){
                if(mouse.leftButton.wasPressedThisFrame)buttons|=1;
                if(mouse.rightButton.wasPressedThisFrame)buttons|=2;
                if(mouse.middleButton.wasPressedThisFrame)buttons|=4;
            }
            float scroll=mouse==null || !mouse.enabled?0:mouse.scroll.ReadValue().y;
            if(Counting){
                int clicks=diary.Mouse(buttons,havePoint?(point-prevPoint).magnitude:0,scroll,Clock);
                if(clicks!=0){totals.mouse++;if(chestRules)EarnPaw(chestRules.clickPoints*((clicks&1)+((clicks>>1)&1)+((clicks>>2)&1)));}
            }
            float px=Input.mousePosition.x/Mathf.Max(1,Screen.width);
            bool onPanel=Application.isFocused && (settings || (lab && (px<.225f || px>.75f)));
            if(!onPanel && !overPet && !settings)MouseAction(buttons,Mathf.Clamp(scroll,-3,3),havePoint?point-prevPoint:Vector2.zero);
            prevPoint=point;havePoint=true;
        }else{havePoint=false;}
        if(!Active(M.Mouse))mouseTravel=Vector2.zero;
        for(int i=0;i<3;i++){
            click[i]=Mathf.MoveTowards(click[i],sessions.Now<clickEnd[i]?1:0,dt*24);
            if(switches[i])switches[i].localRotation=clickRest[i]*(i==2?
                Quaternion.AngleAxis(wheel,Vector3.forward):Quaternion.AngleAxis(-7*click[i],Vector3.right));
        }
    }
}

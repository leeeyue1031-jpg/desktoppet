using UnityEngine;
using System.Runtime.InteropServices;
using M=PetActivityMode;
using Pad=UnityEngine.InputSystem.Gamepad;

public partial class DesktopInputActivity
{
    [Range(.05f,.5f)]public float deadzone=.20f;
    [StructLayout(LayoutKind.Sequential)]
    struct State {
        public uint packet;
        public ushort buttons;
        public byte lt,rt;
        public short lx,ly,rx,ry;
    }
    #if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
    [DllImport("xinput1_4.dll")]static extern uint XInputGetState(uint player,out State state);
    #endif
    bool connected,noXInput,padBackground;
    float scanAt;
    int controller=-1,buttons;
    Vector2 stickL,stickR;
    float triggerL,triggerR;
    string padInfo="未连接";
    Vector2 Dead(Vector2 v){
        float r=v.magnitude;
        return r<=deadzone?Vector2.zero:v.normalized*Mathf.InverseLerp(deadzone,1,r);
    }
    void PadInput(int mask,Vector2 l,Vector2 r,float lt,float rt){
        connected=true;
        buttons=mask;stickL=Dead(l);stickR=Dead(r);
        triggerL=Mathf.InverseLerp(.1f,1,lt);triggerR=Mathf.InverseLerp(.1f,1,rt);
        if(padEnabled && (buttons!=0 || stickL!=Vector2.zero || stickR!=Vector2.zero || triggerL>0 || triggerR>0)){
            sessions.Touch(M.Gamepad,padIdle);
            if(!Application.isFocused && !simulate)padBackground=true;
        }
    }
    void Disconnect(){
        connected=false;controller=-1;buttons=0;triggerL=triggerR=0;stickL=stickR=Vector2.zero;
        sessions.Stop(M.Gamepad);padInfo="未连接";
    }
    partial void GamepadState(){
        if(!padEnabled){Disconnect();return;}
        if(simulate)return;
        #if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
        if(!noXInput && (controller>=0 || sessions.Now>=scanAt)){
            try{
                int first=controller>=0?controller:0;
                int end=controller>=0?first+1:4;
                for(int i=first;i<end;i++){
                    if(XInputGetState((uint)i,out var s)!=0)continue;
                    controller=i;padInfo="XInput "+(i+1);
                    PadInput(s.buttons,new Vector2(s.lx,s.ly)/32767f,new Vector2(s.rx,s.ry)/32767f,s.lt/255f,s.rt/255f);
                    return;
                }
                if(controller>=0)Disconnect();
                scanAt=sessions.Now+1;
            }catch(System.DllNotFoundException){noXInput=true;}
        }
        #endif
        var p=Pad.current;
        if(p==null || !p.added || !p.enabled){if(connected)Disconnect();return;}
        padInfo="Unity Input System";
        int flags=(p.dpad.up.isPressed?1:0)|(p.dpad.down.isPressed?2:0)|(p.dpad.left.isPressed?4:0)|(p.dpad.right.isPressed?8:0)
            |(p.startButton.isPressed?16:0)|(p.selectButton.isPressed?32:0)
            |(p.leftStickButton.isPressed?64:0)|(p.rightStickButton.isPressed?128:0)
            |(p.leftShoulder.isPressed?256:0)|(p.rightShoulder.isPressed?512:0)
            |(p.buttonSouth.isPressed?4096:0)|(p.buttonEast.isPressed?8192:0)
            |(p.buttonWest.isPressed?16384:0)|(p.buttonNorth.isPressed?32768:0);
        PadInput(flags,p.leftStick.ReadValue(),p.rightStick.ReadValue(),p.leftTrigger.ReadValue(),p.rightTrigger.ReadValue());
    }
}

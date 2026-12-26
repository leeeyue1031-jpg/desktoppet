using System;
using UnityEngine;
using System.Runtime.InteropServices;
using Pen=UnityEngine.InputSystem.Pen;
using M=PetActivityMode;

public partial class DesktopInputActivity
{
    public string[] drawingApps={"Photoshop","krita","CLIPStudioPaint","sai","sai2","Illustrator"};
    public bool allowMouseDrawing=true;
    bool simulatedDrawing,tipDown,inDrawingApp,penAvailable;
    Vector2 nib;
    float pressure,appCheck;
    #if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
    [DllImport("user32.dll")]static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")]static extern uint GetWindowThreadProcessId(IntPtr h,out uint id);
    [StructLayout(LayoutKind.Sequential)]struct Bounds2D {public int left,top,right,bottom;}
    [DllImport("user32.dll")]static extern bool GetWindowRect(IntPtr h,out Bounds2D rect);
    IntPtr foreground;
    Bounds2D canvas;
    bool DrawingWindow(){
        var h=GetForegroundWindow();
        if(h!=foreground || sessions.Now>=appCheck){
            foreground=h;appCheck=sessions.Now+.5f;
            inDrawingApp=false;
            if(h==IntPtr.Zero || !GetWindowRect(h,out canvas))return false;
            GetWindowThreadProcessId(h,out var id);
            try{
                using(var p=System.Diagnostics.Process.GetProcessById((int)id)){
                    string name=p.ProcessName;
                    foreach(var app in drawingApps)if(string.Equals(name,app,StringComparison.OrdinalIgnoreCase)){inDrawingApp=true;break;}
                }
            }catch(ArgumentException){}catch(InvalidOperationException){}catch(System.ComponentModel.Win32Exception){}
        }
        return inDrawingApp;
    }
    #endif
    void PenInput(Vector2 uv,float force,bool down,bool fallback){
        if(!tabletEnabled)return;
        tipDown=down;simulatedDrawing=fallback;
        pressure=down&&!fallback?Mathf.Clamp01(force):0;
        nib=new Vector2(Mathf.Clamp01(uv.x),Mathf.Clamp01(uv.y));
        if(down)sessions.Touch(M.Tablet,tabletIdle);
    }
    partial void PenState(){
        if(!tabletEnabled){tipDown=false;return;}
        if(simulate){if(tipDown)sessions.Touch(M.Tablet,tabletIdle);return;}
        var p=Pen.current;
        penAvailable=p!=null && p.added && p.enabled;
        if(penAvailable && p.tip.isPressed && (Application.isFocused || p.canRunInBackground)){
            var pos=p.position.ReadValue();
            PenInput(new Vector2(pos.x/Screen.width,pos.y/Screen.height),p.pressure.ReadValue(),true,false);
            return;
        }
        #if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
        if(allowMouseDrawing && DrawingWindow() && Down(1)){
            var pos=DesktopPoint();
            PenInput(new Vector2(Mathf.InverseLerp(canvas.left,canvas.right,pos.x),Mathf.InverseLerp(canvas.bottom,canvas.top,-pos.y)),0,true,true);
            return;
        }
        #endif
        tipDown=false;pressure=0;
    }
}

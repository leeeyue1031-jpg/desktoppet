using UnityEngine;
using System;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Process=System.Diagnostics.Process;

// Reuses the legacy DesktopWindow colour-key approach, isolated to the creator player.
public partial class DesktopInputActivity {
    sealed class CompanionWindow : IDisposable {
        public int size=394;
        public bool top=true,over;
        public Vector2 pointer;
        public string command;
        public bool Active {get;private set;}
        public void Move(Vector2 delta,bool drag=false){
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
            if(!Active)return;
            x+=delta.x;y-=delta.y;
            Place(false,drag);
#endif
        }
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
        [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr h,int index);
        [DllImport("user32.dll")] static extern int SetWindowLong(IntPtr h,int index,int value);
        [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h,IntPtr after,int x,int y,int w,int height,uint flags);
        [DllImport("user32.dll")] static extern bool SetLayeredWindowAttributes(IntPtr h,uint color,byte alpha,uint flags);
        [DllImport("user32.dll")] static extern IntPtr WindowFromPoint(Cursor point);
        [DllImport("user32.dll")] static extern IntPtr MonitorFromPoint(Cursor point,int flags);
        [StructLayout(LayoutKind.Sequential)]struct Monitor {public int size;public Bounds2D rect,work;public int flags;}
        [DllImport("user32.dll")]static extern bool GetMonitorInfo(IntPtr m,ref Monitor monitor);
        IntPtr h;
        float x,y;
        int style,ex,placed;
        bool pinned,opened;
        Process tray;
        Task<string> message;
        Bounds2D Area(int px,int py){
            var m=new Monitor{size=Marshal.SizeOf<Monitor>()};
            GetMonitorInfo(MonitorFromPoint(new Cursor{x=px,y=py},2),ref m);
            return m.work;
        }
        void Place(bool refresh,bool drag=false){
            var a=Area((int)x+size/2,(int)y+size/2);
            if(!drag){x=Mathf.Clamp(x,a.left,a.right-size);y=Mathf.Clamp(y,a.top,a.bottom-size);}
            SetWindowPos(h,new IntPtr(top?-1:-2),(int)x,(int)y,size,size,refresh?0x30u:0x15u);
            pinned=top;placed=size;
        }
        void Home(){var a=Area(0,0);x=a.right-size-24;y=a.bottom-size-12;}
        void Restore(){
            if(!Active)return;
            Active=false;
            SetWindowLong(h,-20,ex);SetWindowLong(h,-16,style);
            var a=Area((int)x+size/2,(int)y+size/2);
            int w=Math.Min(980,a.right-a.left),height=Math.Min(740,a.bottom-a.top);
            SetWindowPos(h,new IntPtr(-2),(a.left+a.right-w)/2,(a.top+a.bottom-height)/2,w,height,0x30);
        }
        void Tray(){
            try{
                if(tray==null){
                    tray=Process.Start(new System.Diagnostics.ProcessStartInfo(System.IO.Path.Combine(Application.streamingAssetsPath,"PetTray.exe")){
                        UseShellExecute=false,CreateNoWindow=true,RedirectStandardInput=true,RedirectStandardOutput=true});
                    message=tray.StandardOutput.ReadLineAsync();
                }
                if(message!=null && message.IsCompleted){
                    command=message.Result;message=command==null?null:tray.StandardOutput.ReadLineAsync();
                    if(command=="home"){Home();Place(true);}
                }
            }catch(Exception){message=null;trayFailed=true;Debug.LogWarning("Tray unavailable");}
        }
        bool trayFailed;
#endif
        public void Tick(bool editing,Camera cam){
            command=null;
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
            if(h==IntPtr.Zero){
                using(var p=Process.GetCurrentProcess())h=p.MainWindowHandle;
                if(h==IntPtr.Zero)return;
                style=GetWindowLong(h,-16);ex=GetWindowLong(h,-20);
                size=Mathf.Clamp(PlayerPrefs.GetInt(Pref+"size",394),260,680);top=PlayerPrefs.GetInt(Pref+"top",1)>0;
                Home();x=PlayerPrefs.GetInt(Pref+"x",(int)x);y=PlayerPrefs.GetInt(Pref+"y",(int)y);
                Application.targetFrameRate=60;
            }
            // Unity can remember the last native overlay dimensions as the next launch size.
            // Only expand a small creator at startup. A saved pet retains its own window.
            if(editing){
                if(!opened && (Screen.width<960 || Screen.height<540)){
                    var area=Area((int)x+size/2,(int)y+size/2);
                    int w=Math.Min(1280,area.right-area.left-20);
                    int height=Math.Min(720,area.bottom-area.top-52);
                    if(w>0 && height>0)Screen.SetResolution(w,height,FullScreenMode.Windowed);
                }
                opened=true;
                Restore();
                return;
            }
            opened=true;
            if(!Active){
                SetWindowLong(h,-16,style&~0x00CF0000);
                SetWindowLong(h,-20,ex|0x08080000);
                Active=true;
                if(!SetLayeredWindowAttributes(h,0x00FF00FF,255,1)){Restore();return;}
                Place(true);
                Debug.Log("COMPANION_WINDOW layered noactivate");
            }
            if(placed!=size || pinned!=top){Place(true);Save();}
            cam.backgroundColor=Color.magenta;
            if(!trayFailed)Tray();
            if(GetCursorPos(out var c)){
                over=WindowFromPoint(c)==h;
                pointer=new Vector2(c.x-x,size-(c.y-y));
            }
#else
            pointer=Input.mousePosition;over=Application.isFocused && new Rect(0,0,Screen.width,Screen.height).Contains(pointer);
#endif
        }
        public void Save(){
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
            if(h==IntPtr.Zero || TypeTest || Smoke || CheckCreator || GameCheck)return;
            PlayerPrefs.SetInt(Pref+"size",size);PlayerPrefs.SetInt(Pref+"top",top?1:0);
            PlayerPrefs.SetInt(Pref+"x",(int)x);PlayerPrefs.SetInt(Pref+"y",(int)y);
#endif
        }
        public void Dispose()=>Dispose(false);
        public void Dispose(bool quitting){
            Save();
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
            if(tray!=null){try{tray.StandardInput.Close();}catch(Exception){}tray.Dispose();}
            if(!quitting)Restore();
#endif
        }
    }
    readonly CompanionWindow desktop=new();
    void WindowTick(){
        if(!creator||lab)return;
        desktop.Tick(creator.editing || PlayingGames,creator.previewCamera);
        if(desktop.command=="menu")settings=true;
        if(desktop.command=="edit")creator.Reopen(false);
        if(desktop.command=="exit")Application.Quit();
    }
}

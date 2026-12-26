using System;
using System.Windows.Forms;
using System.Drawing;
using System.Threading;

class PetTray {
    [STAThread] static void Main(){
        using(var menu=new ContextMenuStrip())
        using(var icon=new NotifyIcon()){
            menu.Items.Add("桌宠菜单",null,(o,e)=>Console.WriteLine("menu"));
            menu.Items.Add("移回主屏",null,(o,e)=>Console.WriteLine("home"));
            menu.Items.Add("重新捏宠",null,(o,e)=>Console.WriteLine("edit"));
            menu.Items.Add("退出桌宠",null,(o,e)=>Console.WriteLine("exit"));
            icon.Text="DesktopPet · 小伙伴";
            icon.Icon=SystemIcons.Information;
            icon.ContextMenuStrip=menu;
            icon.DoubleClick+=(o,e)=>Console.WriteLine("menu");
            icon.Visible=true;
            // The parent owns the input pipe. EOF also cleans up on an unexpected exit.
            bool done=false;
            var watcher=new Thread(()=>{Console.ReadLine();Volatile.Write(ref done,true);});
            watcher.IsBackground=true;
            watcher.Start();
            using(var timer=new System.Windows.Forms.Timer{Interval=250}){
                timer.Tick+=(o,e)=>{if(Volatile.Read(ref done))Application.ExitThread();};
                timer.Start();
                Application.Run();
            }
            icon.Visible=false;
        }
    }
}

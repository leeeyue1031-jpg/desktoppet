using System;
using System.Diagnostics;
using Windows.Media.Control;

// Windows Runtime bridge for Unity Mono. Never reads track metadata or artwork.
class PetMedia {
    static int Read(string[] names){
        bool open=false;
        foreach(var name in names) {
            var processes=Process.GetProcessesByName(name);
            if(processes.Length>0)open=true;
            foreach(var p in processes)p.Dispose();
        }
        if(!open)return 0;
        try{
            var request=GlobalSystemMediaTransportControlsSessionManager.RequestAsync().AsTask();
            if(!request.Wait(1500))return 1;
            bool known=false;
            foreach(var session in request.Result.GetSessions()){
                string id=session.SourceAppUserModelId??"";
                foreach(var name in names){
                    if(id.IndexOf(name,StringComparison.OrdinalIgnoreCase)<0)continue;
                    var info=session.GetPlaybackInfo();
                    if(info==null)continue;
                    var state=info.PlaybackStatus;
                    if(state==GlobalSystemMediaTransportControlsSessionPlaybackStatus.Playing)return 3;
                    if(state==GlobalSystemMediaTransportControlsSessionPlaybackStatus.Paused ||
                       state==GlobalSystemMediaTransportControlsSessionPlaybackStatus.Stopped)known=true;
                }
            }
            return known?2:1;
        }catch{return 1;}
    }
    static int Main(){
        string line;
        while((line=Console.ReadLine())!=null){
            try {Console.WriteLine(Read(line.Split(';')));}
            catch{Console.WriteLine(-1);}
        }
        return 0;
    }
}

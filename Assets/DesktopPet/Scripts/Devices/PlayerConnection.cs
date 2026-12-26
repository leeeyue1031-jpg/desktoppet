using UnityEngine;
using System.IO;
using System.Threading.Tasks;
using Process=System.Diagnostics.Process;

public partial class DesktopInputActivity
{
    public string[] musicPlayers={"cloudmusic","QQMusic","Spotify"};
    Process media;
    Task<string> response;
    float nextProbe,probeStarted;
    int playback;
    string audioInfo="未检测";
    void MediaLevel(int level){
        playback=level;wear=level>0;listening=level==3;
        audioInfo=level switch{0=>"未打开",1=>"播放器已打开 · 播放状态未知",2=>"GSMTC 暂停或停止",3=>"GSMTC 正在播放",_=>"媒体探针不可用"};
    }
    partial void AudioState(){
        if(!musicEnabled){MediaLevel(0);}
        if(!videos)playingVideo=false;
        if(!musicEnabled && !videos){if(media!=null)ReleaseAudio();MediaLevel(0);return;}
        if(simulate)return;
        #if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
        float now=Time.realtimeSinceStartup;
        try{
            if(response!=null){
                if(!response.IsCompleted){
                    if(now-probeStarted>4){ReleaseAudio();MediaLevel(-1);nextProbe=now+5;}
                    return;
                }
                var state=response.Result.Split('|');
                if(!int.TryParse(state[0],out var level))throw new IOException();
                playingVideo=videos && state.Length==2 && state[1]=="3";
                response=null;
                MediaLevel(musicEnabled?level:0);
            }
            if(now<nextProbe)return;
            if(media==null){
                var file=Path.Combine(Application.streamingAssetsPath,"PetMedia.exe");
                media=Process.Start(new System.Diagnostics.ProcessStartInfo(file){
                    CreateNoWindow=true,UseShellExecute=false,RedirectStandardInput=true,RedirectStandardOutput=true
                });
            }
            media.StandardInput.WriteLine((musicEnabled?string.Join(";",musicPlayers):"")+"|"+(videos?string.Join(";",videoApps):""));
            response=media.StandardOutput.ReadLineAsync();
            probeStarted=now;nextProbe=now+1.5f;
        }catch(System.Exception){ReleaseAudio();MediaLevel(-1);nextProbe=now+8;}
        #else
        MediaLevel(-1);
        #endif
    }
    partial void ReleaseAudio(){
        response=null;playingVideo=false;
        if(media!=null){
            try{media.StandardInput.Close();}catch(System.Exception){}
            media.Dispose();media=null;
        }
        nextProbe=0;
    }
}

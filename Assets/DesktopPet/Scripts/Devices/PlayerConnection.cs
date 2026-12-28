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
    bool readingBass;
    float nextBass, bass, baseline, lastBeat, lastSample;
    float swaySide=1;
    string bassInfo="";
    float MusicMotion(float now){
        if(!musicEnabled || !listening)return 0;
        if(simulate)return Mathf.Sin(now*5);
        return swaySide*bass*Mathf.Exp(-6*Mathf.Max(0,now-lastSample-.07f));
    }
    void BassSample(int value,float now){
        bassInfo=value<0?" · 低频不可用":" · 系统混音低频";
        if(value<0){bass=0;nextBass=now+3;return;}
        float amplitude=value*.001f;
        if(amplitude>baseline*1.35f+.025f && now-lastBeat>.22f){
            swaySide=-swaySide;
            lastBeat=now;
        }
        baseline=Mathf.Lerp(baseline,amplitude,.12f);
        bass=Mathf.Clamp01(amplitude+Mathf.Max(0,amplitude-baseline)*2);
        lastSample=now;
    }
    string audioInfo="未检测";
    void MediaLevel(int level){
        if(level!=3){bass=baseline=0;bassInfo="";}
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
                if(readingBass){
                    if(musicEnabled && listening)BassSample(level,now);
                }else{
                playingVideo=videos && state.Length==2 && state[1]=="3";
                MediaLevel(musicEnabled?level:0);
                }
                response=null;
            }
            readingBass=now<nextProbe;
            if(readingBass && (!musicEnabled || !listening || now<nextBass))return;
            if(media==null){
                var file=Path.Combine(Application.streamingAssetsPath,"PetMedia.exe");
                media=Process.Start(new System.Diagnostics.ProcessStartInfo(file){
                    CreateNoWindow=true,UseShellExecute=false,RedirectStandardInput=true,RedirectStandardOutput=true
                });
            }
            if(readingBass){
                media.StandardInput.WriteLine("?");
                nextBass=now+.04f;
            }else{
            media.StandardInput.WriteLine((musicEnabled?string.Join(";",musicPlayers):"")+"|"+(videos?string.Join(";",videoApps):"")+"|bass");
            nextProbe=now+1.5f;
            }
            response=media.StandardOutput.ReadLineAsync();
            probeStarted=now;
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

using UnityEngine;
using M=PetActivityMode;
using System.Collections.Generic;

[DefaultExecutionOrder(150)]
public partial class DesktopInputActivity : MonoBehaviour
{
    public ChestRules chestRules;
    public bool chestPreview;
    public PetPreview pet;
    public GameObject[] devices;
    public bool lab, simulate, keyboardEnabled=true, mouseEnabled=true, musicEnabled=true, padEnabled=true, tabletEnabled=true;
    [Min(.1f)] public float keyboardIdle=5, mouseIdle=4, padIdle=5, tabletIdle=6;
    public bool paused;
    public float speed=1;
    bool step, previousMode, suspended;
    PetCreatorUI creator;
    bool previousBackground;
    readonly ActivitySessions sessions=new();
    readonly Dictionary<string,Transform>[] parts=new Dictionary<string,Transform>[6];
    readonly PropMotion[] motion=new PropMotion[6];
    float dt;
    public M Mode=>sessions.Current;
    bool Active(M device)=>(Mode&device)!=0;
    Transform Part(int i,string key)=>parts[i].TryGetValue(key,out var t)?t:null;
    partial void InitKeys();
    partial void Keys();
    partial void Pointer();
    partial void AudioState();
    partial void GamepadState();
    partial void PenState();
    partial void Pose();
    partial void Panel();
    partial void ReleaseAudio();
    partial void ClearInput();
    partial void InitPose();
    partial void ReleasePose();
    bool listening, wear, buds;
    public static readonly bool Smoke=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"--companion-smoke")>=0;
    public static readonly bool CheckCreator=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"--creator-smoke")>=0;
    System.Collections.IEnumerator Start(){
        if(TypeTest){yield return RunTypeCheck();yield break;}StartDaily();BeginBag();if(chestPreview)BagPage(0);else if(dailyPreview)DailyOpen(0);else if(miniPreview)OpenGames();
        if(!creator || lab)yield break;
        if(GameCheck){yield return CheckWindow();yield break;}
        if(CheckCreator){
            simulate=true;
            yield return new WaitForSecondsRealtime(2f);
            Debug.Log($"CREATOR_SMOKE logical={Screen.width}x{Screen.height} editing={creator.editing}");
            Application.Quit(creator.editing && Screen.width>=900 && Screen.height>=480?0:1);
            yield break;
        }
        if(!Smoke)yield break;
        simulate=true;creator.editing=false;
        yield return new WaitForSecondsRealtime(1.5f);
        Debug.Log($"COMPANION_SMOKE logical={Screen.width}x{Screen.height} overlay={desktop.Active} props={Mode}");
        Perform("Celebrate");
        yield return new WaitForSecondsRealtime(1.4f);
        settings=true;
        yield return new WaitForSecondsRealtime(1.2f);
        Application.Quit(desktop.Active?0:1);
    }
    float reviewStep=1f/60;
    void Awake(){
        if(!pet || devices==null || devices.Length!=6){enabled=false;return;}
        creator=pet.GetComponent<PetCreatorUI>();
        if(lab){pet.expressionClock=0;pet.creatorMode=true;pet.labMode=5;}
        LoadPreferences();LoadCompanion();
        var roots=gameObject.scene.GetRootGameObjects();
        for(int i=0;i<6;i++){
            if(!devices[i]){Debug.LogError("Device reference missing: "+i);enabled=false;return;}
            if(!devices[i].scene.IsValid()){
                foreach(var root in roots)if(root.name==devices[i].name){devices[i]=root;break;}
            }
            if(!devices[i].scene.IsValid())devices[i]=Instantiate(devices[i]);
            var map=parts[i]=new Dictionary<string,Transform>();
            foreach(var t in devices[i].GetComponentsInChildren<Transform>(true))map[t.name]=t;
            motion[i]=new PropMotion(devices[i].transform);
        }
        // A manually attached preview controller must never show just because a pad is connected.
        foreach(var t in pet.GetComponentsInChildren<Transform>(true))
            if(t.name=="Gamepad")t.gameObject.SetActive(false);
        LoadTyping();InitKeys();
    }
    void OnEnable(){
        if(motion[0]!=null)InitPose();
        previousBackground=Application.runInBackground;Application.runInBackground=true;
    }
    bool quitting;
    void OnApplicationQuit()=>quitting=true;
    void OnDestroy(){pinShape?.Dispose();deck?.Dispose();if(gameFont)Destroy(gameFont);}
    void OnDisable(){
        SaveDaily();SaveBag();
        if(motion[0]==null)return;
        if(PlayingGames){
            // During unload the skinned children may have been destroyed before this camera.
            if(!quitting && pet && pet.isActiveAndEnabled && pet.meshes!=null && System.Array.TrueForAll(pet.meshes,m=>m))
                CloseGames();
            else {PlayingGames=false;EndGames();}
        }
        Application.runInBackground=previousBackground;
        if(pet && lab)pet.expressionClock=-1;
        SaveCompanion();ResetAll();ReleasePose();DisposeProps();desktop.Dispose(quitting);if(uiFont)Destroy(uiFont);
    }
    void ResetAll(){
        sessions.Stop((M)15);ClearInput();ReleaseAudio();
        wear=listening=tipDown=havePoint=false;
        Disconnect();MediaLevel(0);mouseTravel=Vector2.zero;
        System.Array.Clear(clickEnd,0,3);System.Array.Clear(click,0,3);
        foreach(var m in motion)m?.Hide();
        settings=false;playingVideo=false;
        book?.Hide();tv?.Hide();
    }
    void Update(){
        RestorePose();WindowTick();DailyFrame();BagClock();
        if(PlayingGames){GameUpdate();return;}
        if(creator && creator.editing){
            if(!suspended){ResetAll();manual=false;Perform("Idle");}
            suspended=true;return;
        }
        if(previousMode!=simulate || suspended){ResetAll();previousMode=simulate;suspended=false;}
        dt=paused?(step?reviewStep:0):Time.unscaledDeltaTime*speed;step=false;
        if(lab && pet.animator)pet.animator.speed=paused?0:speed;
        if(dt==0)return;
        if(lab && paused && pet.animator){pet.animator.speed=1;pet.animator.Update(dt);pet.animator.speed=0;}
        sessions.Advance(dt);
        if(lab)pet.expressionClock=sessions.Now;
        if(!keyboardEnabled)sessions.Stop(M.Keyboard);
        if(!mouseEnabled)sessions.Stop(M.Mouse);
        if(!padEnabled)sessions.Stop(M.Gamepad);
        if(!tabletEnabled)sessions.Stop(M.Tablet);
        Touch();
        if(typingPreview)SimTyping();
        if(!heldPet){PenState();GamepadState();Keys();Pointer();}
        AudioState();DetectPastime();Life();Count();
        motion[0].Show(Active(M.Keyboard),dt,tune?.appear??.125f);
        motion[1].Show(Active(M.Mouse),dt);
        motion[2].Show(Active(M.Gamepad),dt);
        motion[3].Show(musicEnabled && wear && !buds,dt);
        motion[4].Show(musicEnabled && wear && buds,dt);
        motion[5].Show(Active(M.Tablet),dt);
    }
    void LateUpdate(){ShadeHands();if(PlayingGames)GameLate();else if(!suspended){Pose();if(lab&&!typingPreview)LabCamera();TypeView();}ApplyCollection();}
    void OnGUI(){if(PlayingGames)DrawGames();else if(!suspended){if(typingPreview)TypingPanel();else Panel();TypeFeedback();CollectionHud();if(chestPreview && GUI.Button(new Rect(Screen.width*.45f,8,128,40),"宝箱"))BagPage(0);else if(dailyPreview && GUI.Button(new Rect(Screen.width*.45f,8,128,40),"日常手账"))DailyOpen(0);if(miniPreview && GUI.Button(new Rect(Screen.width*.45f,8,128,40),"小游戏"))OpenGames();}}
}

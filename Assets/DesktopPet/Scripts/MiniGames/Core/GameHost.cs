using UnityEngine;
using PetGames;

public partial class DesktopInputActivity {
    public MiniSettings miniSettings;
    public bool miniPreview;
    public bool PlayingGames {get;private set;}
    public void OpenGames(){
        if(PlayingGames || !pet || (creator && creator.editing))return;
        ResetAll();RestorePose();Perform("Idle");heldPet=draggingPet=oldLeft=oldRight=false;
        manual=false;settings=false;suspended=false;released=false;menuPage=0;
        PlayingGames=true;BeginGames();
    }
    public void CloseGames(){
        if(!PlayingGames)return;
        PlayingGames=false;EndGames();RestorePose();ResetAll();
        pet.expressionClock=lab?sessions.Now:-1;
        pet.Expression(null,null,0);
        if(pet.animator)pet.animator.speed=1;
        Perform("Idle");lastInput=sessions.Now;nextAction=lastInput+8;
        oldLeft=Down(1);oldRight=Down(2);
    }
    partial void BeginGames();
    partial void EndGames();
    partial void GameUpdate();
    partial void GameLate();
    partial void DrawGames();
}

using UnityEngine;

// A transient layer. Expressions are overrides on PetPreview, never edits to PetLook.
public partial class DesktopInputActivity {
    public enum Feeling { Calm, Happy, Curious, Sleepy, Bored, Surprised, Sad, Excited }
    public Feeling Mood {get;private set;}
    float moodEnd;
    void MoodFrom(string id){
        Feeling next=id switch {
            "PetReaction" or "Happy" or "Wave"=>Feeling.Happy,
            "Curious" or "Think" or "Read"=>Feeling.Curious,
            "Sleep" or "Yawn" or "Sleepy"=>Feeling.Sleepy,
            "Bored"=>Feeling.Bored,
            "PokeReaction" or "Surprised" or "PickedUp"=>Feeling.Surprised,
            "Sad" or "Cry"=>Feeling.Sad,
            "Excited" or "Celebrate" or "Dance"=>Feeling.Excited,
            _=>Feeling.Calm
        };
        if(next==Feeling.Calm)return;
        Mood=next;moodEnd=sessions.Now+Mathf.Min(duration+1.4f,12);
    }
    void MoodPose(){
        if(sessions.Now>=moodEnd)Mood=Feeling.Calm;
        if(!procedural)return;
        float energy=Mood switch{
            Feeling.Happy=>.67f,Feeling.Excited=>1,Feeling.Surprised=>.82f,
            Feeling.Sad=>-.88f,Feeling.Bored=>-.44f,Feeling.Sleepy=>-.69f,
            Feeling.Curious=>.35f,_=>listening?.45f:0};
        energy*=Mathf.Clamp01((moodEnd-sessions.Now)*3);
        float t=sessions.Now;
        joints[5].Add(0,0,-10*energy);joints[6].Add(0,0,10*energy);
        joints[4].Add(0,Mathf.Sin(t*5.2f)*energy*13,0);
        joints[3].Add(0,0,Mathf.Sin(t*2.5f)*energy);
    }
}

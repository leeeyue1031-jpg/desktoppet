using System;

[Flags]
public enum PetActivityMode { Idle=0, Keyboard=1, Mouse=2, Gamepad=4, Tablet=8 }

// Keeps deadlines only. A shortcut during an exclusive activity does not queue a keyboard.
public sealed class ActivitySessions
{
    public float Now { get; private set; }
    float keyboard, mouse, pad, pen, protect;
    PetActivityMode owner;
    public void Advance(float dt){ Now+=Math.Max(0,dt); }
    public void Stop(PetActivityMode device){
        if((device & PetActivityMode.Keyboard)!=0) keyboard=0;
        if((device & PetActivityMode.Mouse)!=0) mouse=0;
        if((device & PetActivityMode.Gamepad)!=0) pad=0;
        if((device & PetActivityMode.Tablet)!=0) pen=0;
        if((device & owner)!=0) protect=0;
    }
    public void Touch(PetActivityMode device,float seconds){
        float end=Now+Math.Max(.1f,seconds);
        if(device==PetActivityMode.Gamepad || device==PetActivityMode.Tablet){
            if(device!=owner && Now<protect)return;
            if(device==PetActivityMode.Gamepad)pad=end;else pen=end;
            if(device!=owner)protect=Now+.22f;
            owner=device;
        }else if(pen<=Now && pad<=Now){
            if(device==PetActivityMode.Keyboard) keyboard=end;
            if(device==PetActivityMode.Mouse) mouse=end;
        }
    }
    public PetActivityMode Current {
        get {
            if(owner==PetActivityMode.Tablet && pen>Now)return owner;
            if(pad>Now)return PetActivityMode.Gamepad;
            if(pen>Now)return PetActivityMode.Tablet;
            return (keyboard>Now?PetActivityMode.Keyboard:0)|(mouse>Now?PetActivityMode.Mouse:0);
        }
    }
}

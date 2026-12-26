using System;
using M=PetActivityMode;
class SessionCheck {
    static void Main(){
        var s=new ActivitySessions();
        Action<M> check=expected=>{if(s.Current!=expected)throw new Exception("state "+s.Current);};
        check(M.Idle);s.Touch(M.Keyboard,5);s.Touch(M.Mouse,2);check(M.Keyboard|M.Mouse);
        s.Advance(2);check(M.Keyboard);s.Advance(3);check(M.Idle);
        s.Touch(M.Gamepad,4);s.Touch(M.Tablet,5);check(M.Gamepad);s.Advance(.3f);
        s.Touch(M.Tablet,2);s.Touch(M.Keyboard,5);check(M.Tablet);s.Advance(2);check(M.Gamepad);
        s.Stop(M.Gamepad);check(M.Idle);s.Touch(M.Mouse,2);s.Touch(M.Gamepad,2);
        s.Stop(M.Gamepad);check(M.Mouse);Console.WriteLine("Session checks OK");
    }
}

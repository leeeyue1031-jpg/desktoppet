using NUnit.Framework;
using M=PetActivityMode;
using UnityEngine;
public class DeviceSessionTests {
    [Test] public void KeyboardDeadlineAndIndependentMouse(){
        var s=new ActivitySessions();
        s.Touch(M.Keyboard,5);s.Advance(4);s.Touch(M.Mouse,3);
        Assert.AreEqual(M.Keyboard|M.Mouse,s.Current);
        s.Advance(1);Assert.AreEqual(M.Mouse,s.Current);
        s.Advance(2);Assert.AreEqual(M.Idle,s.Current);
    }
    [Test] public void TabletShortcutDoesNotQueueKeyboard(){
        var s=new ActivitySessions();s.Touch(M.Tablet,3);s.Touch(M.Keyboard,5);
        Assert.AreEqual(M.Tablet,s.Current);s.Advance(3);Assert.AreEqual(M.Idle,s.Current);
    }
    [Test] public void PadDisconnectRestoresEligibleActivity(){
        var s=new ActivitySessions();s.Touch(M.Mouse,2);s.Touch(M.Gamepad,5);
        s.Touch(M.Keyboard,5);Assert.AreEqual(M.Gamepad,s.Current);
        s.Stop(M.Gamepad);Assert.AreEqual(M.Mouse,s.Current);
    }
    [Test] public void TwoTonesSurviveRoundTrip(){
        var l=new PetLook();l.accessories[3]="wreath";l.TintDecoration(3,"123456");l.SetTrim(3,"ABCDEF");
        var copy=JsonUtility.FromJson<PetLook>(JsonUtility.ToJson(l));
        Assert.IsTrue(copy.Valid());Assert.AreEqual("123456",copy.DecorationColor(3));Assert.AreEqual("ABCDEF",copy.Trim(3));
        Assert.AreEqual(0,PetLook.PaintRegion("Acc_hat_witch_Plum"));Assert.AreEqual(1,PetLook.PaintRegion("Acc_hat_witch_ribbon"));
        Assert.AreEqual(1,PetLook.PaintRegion("Acc_hat_wreath_Ivory"));Assert.AreEqual(-1,PetLook.PaintRegion("Acc_hat_wreath_Honey"));
        copy.SetTrim(3,"broken");Assert.IsFalse(copy.Valid());
    }
}

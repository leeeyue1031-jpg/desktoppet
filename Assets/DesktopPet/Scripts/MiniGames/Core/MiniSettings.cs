using UnityEngine;
namespace PetGames {
    public enum Game { Nine, Bomb, Water }
    public enum Mode { Fair, Daily, Trick }
    public enum Step { Shelf, Rules, Human, Think, Scheme, Reach, Act, Retreat, Over }
    public enum Move { SitIdle, Think, LookAround, Reach, Grab, Celebrate, Sad, Angry, Nervous, Guilty, Peek, Hide, CoverEyes, CoverEars, Relief, Laugh, Smug, Shocked, Cry, SlamTable, TurnAway, Beg, PretendSleep, PatReaction, ShakeWater, FlipBoard }
    public interface IPlayPreferences { float AttemptRate(Game game, float defaultRate); }
    public interface IParticipant { int Decide(Game game,int[] visibleBoard,int low,int high); }
    [CreateAssetMenu(menuName="DesktopPet/MiniGames")]
    public sealed class MiniSettings : ScriptableObject {
        [Range(0,1)] public float attemptRate=.25f;
        [Min(.5f)] public float interruptWindow=2;
        [Min(.2f)] public float thinking=.88f;
        [Min(.1f)] public float accusationCooldown=2.5f;
        [Range(1,499)] public int min=1;
        [Range(2,500)] public int max=100;
        public string caught="被你发现了……", excuse="我只是帮你摆正一下！", protest="我什么都没干呀！";
        public GameObject fish,paw;
        public AnimationClip[] clips=new AnimationClip[26];
        public AudioClip[] sounds=new AudioClip[6];
    }
}

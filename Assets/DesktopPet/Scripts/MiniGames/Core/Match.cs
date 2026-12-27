using System;
namespace PetGames {
    public sealed class Match {
        public readonly Game Kind;
        public Mode Policy { get; private set; }
        public int Difficulty {get;private set;}
        public Step State { get; private set; }
        public NineBoard Board { get; private set; }
        public BombRange Bomb { get; private set; }
        public WaterDrum Drum { get; private set; }
        public int Side {get;private set;}
        public int Winner {get;private set;}
        public int First {get;private set;}
        public int Last {get;private set;}=-1;
        public int LastSide {get;private set;}
        public int Planned {get;private set;}
        public int Turns {get;private set;}
        public int PlayerScore,PetScore,Streak,Round;
        public int Required {get;}
        public bool Complete=>Kind==Game.Water && Math.Max(PlayerScore,PetScore)>=Required;
        public bool Paused;
        public float Clock,Age,Cooldown;
        public float AttemptChance=.25f,Window=2,ThinkTime=.9f,Penalty=2.5f;
        public float Progress=>Math.Min(1,Age/Math.Max(.01f,limit));
        public bool Trying=>State==Step.Scheme || State==Step.Act;
        public string Record {get;private set;}="";
        public string TrickName=>tricks[(int)Kind][trick];
        public int Trick=>trick;
        public int Revision {get;private set;}
        public event Action<int> Settled;
        public IParticipant Opponent;
        readonly Random rng;
        readonly int lo,hi;
        int trick;
        float limit;
        bool attempted,scheduled;
        static readonly string[][] tricks={
            new[]{"挪动棋子","藏起小鱼","连下两步","挡住棋盘换棋","央求悔棋","尾巴挡棋盘"},
            new[]{"偷看答案","偷偷改口","伸爪指路","假装忘记范围","推来炸弹","装睡"},
            new[]{"偷看水弹","藏起水枪重排","装睡跳过","假装按过了","调换玩具"}
        };
        public Match(Game kind,int level,Mode policy,int low,int high,int bestOf,Random random){
            Kind=kind;Difficulty=level;Policy=policy;lo=low;hi=high;Required=bestOf/2+1;rng=random;
        }
        public void StartRound(bool previewPetFirst=false){
            if(Round!=0 && (State!=Step.Over || Complete))return;
            First=previewPetFirst?2:Kind==Game.Water?rng.Next(1,3):Round%2+1;
            Side=First;Round++;Winner=Turns=LastSide=0;Last=Planned=-1;
            Record="";attempted=Paused=false;Cooldown=0;
            scheduled=Policy!=Mode.Fair && rng.NextDouble()<AttemptChance;
            if(Kind==Game.Nine)Board=new NineBoard();
            if(Kind==Game.Bomb)Bomb=new BombRange(lo,hi,rng);
            if(Kind==Game.Water)Drum=new WaterDrum(rng);
            Turn();
        }
        void Go(Step step,float seconds=0){State=step;Age=0;limit=seconds;Revision++;}
        void Turn(){
            if(Side==1){Go(Step.Human);return;}
            Planned=Opponent!=null?Opponent.Decide(Kind,Board==null?null:(int[])Board.Cells.Clone(),Bomb?.Low??0,Bomb?.High??0):
                Kind==Game.Nine?Board.Choose(Difficulty,rng):
                Kind==Game.Bomb?BombRange.Choose(Bomb.Low,Bomb.High,Difficulty,rng):0;
            Go(Step.Think,ThinkTime);
        }
        public bool Play(int input){
            if(Paused || State!=Step.Human || Side!=1)return false;
            return Commit(input);
        }
        bool Commit(int value){
            int result=0;
            if(Board!=null){
                if(!Board.Place(value,Side))return false;
                result=Board.Result;
            }else if(Bomb!=null){
                if(!Bomb.Try(value,out bool boom))return false;
                if(boom)result=3-Side;
            }else{
                if(!Drum.Try(out bool wet))return false;
                if(wet)result=3-Side;
            }
            LastSide=Side;Last=value;Turns++;
            if(result!=0)Finish(result);
            else {Side=3-Side;Turn();}
            return true;
        }
        public void Tick(float seconds){
            if(Paused || seconds<=0)return;
            Clock+=seconds;Age+=seconds;Cooldown=Math.Max(0,Cooldown-seconds);
            if(Age<limit)return;
            switch(State){
                case Step.Think:
                    if(scheduled && !attempted)Scheme();
                    else Go(Step.Reach,.48f);
                    break;
                case Step.Scheme:Go(Step.Act,Window);break;
                case Step.Act:Resolve();break;
                case Step.Retreat:Go(Step.Reach,.48f);break;
                case Step.Reach:Commit(Planned);break;
            }
        }
        // Selection changes only a pending proposal. No board, scores or hidden state touched before expiry.
        public bool Scheme(int forced=-1){
            if(State!=Step.Think || Paused || attempted || Policy==Mode.Fair)return false;
            attempted=true;scheduled=false;
            trick=forced>=0?forced%tricks[(int)Kind].Length:rng.Next(tricks[(int)Kind].Length);
            if(Board!=null && Array.IndexOf(Board.Cells,2)<0 && (trick==0 || trick==3))trick=2;
            if(Board!=null && Array.IndexOf(Board.Cells,1)<0 && (trick==1 || trick==4))trick=2;
            Go(Step.Scheme,.82f);return true;
        }
        public bool Accuse(){
            if(Paused || Cooldown>0 || State==Step.Over)return false;
            if(State==Step.Scheme || State==Step.Act){
                Record="被抓到 · "+TrickName;
                Go(Step.Retreat,1.35f);return true;
            }
            Cooldown=Penalty;return false;
        }
        void Resolve(){
            bool real=Policy==Mode.Trick;
            Record=(real?"调皮 · ":"假动作 · ")+TrickName;
            if(real && Board!=null){
                if(trick==0 || trick==3)Board.Shift(Array.IndexOf(Board.Cells,2),Planned);
                if(trick==1 || trick==4)Board.Hide(LastSide==1?Last:Array.IndexOf(Board.Cells,1));
                if(trick==2)Board.Place(Planned,2);
                if(Board.Result!=0){Finish(Board.Result);return;}
                if(trick!=5)Planned=Board.Choose(Difficulty,rng);
            }
            if(real && Bomb!=null){
                if(trick==0)Planned=Bomb.PeekOnce(Planned);
                if(trick==1)Planned=Bomb.Low+Bomb.High-Planned;
                if((trick==4 || trick==5) && Bomb.Low<Bomb.High){Side=1;Turn();return;}
            }
            if(real && Drum!=null && Drum.Remaining>1){
                if(trick==1 || trick==4)Drum.Shuffle(rng);
                if(trick==2 || trick==3){Side=1;Turn();return;}
            }
            Go(Step.Retreat,.61f);
        }
        public void Finish(int winner){
            if(State==Step.Over || winner<1 || winner>3)return;
            Winner=winner;
            if(winner==2){PetScore++;Streak=Math.Max(0,Streak)+1;}
            else if(winner==1){PlayerScore++;Streak=Math.Min(0,Streak)-1;}
            else Streak=0;
            Go(Step.Over);Settled?.Invoke(winner);
        }
    }
}

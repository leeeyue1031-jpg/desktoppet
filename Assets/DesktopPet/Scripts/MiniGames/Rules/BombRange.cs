using System;
namespace PetGames {
    public sealed class BombRange {
        public int Low {get;private set;}
        public int High {get;private set;}
        readonly int secret;
        bool ended,peeked;
        public BombRange(int low,int high,Random rng){
            if(low<1 || low>high || high>500)throw new ArgumentOutOfRangeException();
            Low=low;High=high;secret=rng.Next(low,high+1);
        }
        public bool Try(int guess,out bool exploded){
            exploded=false;
            if(ended || guess<Low || guess>High)return false;
            if(guess<secret)Low=guess+1;
            else if(guess>secret)High=guess-1;
            else ended=exploded=true;
            return true;
        }
        // Each split excludes the fatal guess. Subtract the opponent's winning cases on both sides.
        static readonly int[] wins=Solve();
        static int[] Solve(){
            var f=new int[501];
            for(int n=1;n<=500;n++)for(int l=0;l<n;l++)
                f[n]=Math.Max(f[n],n-1-f[l]-f[n-1-l]);
            return f;
        }
        public static int Choose(int low,int high,int level,Random rng){
            int n=high-low+1;
            if(level<=0)return rng.Next(low,high+1);
            if(level==1)return low+(n-1)*rng.Next(1,4)/4;
            int choice=0,ties=0;
            for(int i=0;i<n;i++)if(n-1-wins[i]-wins[n-1-i]==wins[n] && rng.Next(++ties)==0)choice=i;
            return low+choice;
        }
        public int PeekOnce(int planned){
            if(peeked || ended || planned<Low || planned>High)return planned;
            peeked=true;
            return planned==secret && Low!=High?(planned==High?planned-1:planned+1):planned;
        }
    }
}

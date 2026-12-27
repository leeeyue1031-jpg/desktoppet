using System;
namespace PetGames {
    public sealed class NineBoard {
        public readonly int[] Cells=new int[9];
        public int Result {get;private set;}
        public int[] Line {get;private set;}
        static readonly int[][] Lines={
            new[]{0,1,2},new[]{3,4,5},new[]{6,7,8},new[]{0,3,6},new[]{1,4,7},
            new[]{2,5,8},new[]{0,4,8},new[]{2,4,6}};
        int Check(out int[] line){
            foreach(var l in Lines){
                int s=Cells[l[0]];
                if(s!=0 && s==Cells[l[1]] && s==Cells[l[2]]){line=l;return s;}
            }
            line=null;
            return Array.IndexOf(Cells,0)<0?3:0;
        }
        public bool Place(int i,int side){
            if(Result!=0 || (uint)i>=9 || Cells[i]!=0 || side<1 || side>2)return false;
            Cells[i]=side;Result=Check(out var line);Line=line;return true;
        }
        public bool Shift(int from,int to){
            if(Result!=0 || (uint)from>=9 || (uint)to>=9 || Cells[from]!=2 || Cells[to]!=0)return false;
            Cells[from]=0;return Place(to,2);
        }
        public bool Hide(int index){
            if(Result!=0 || (uint)index>=9 || Cells[index]!=1)return false;
            Cells[index]=0;return true;
        }
        int Search(int side,int depth,int alpha,int beta){
            int result=Check(out _);
            if(result!=0)return result==3?0:result==2?10-depth:depth-10;
            int value=side==2?-100:100;
            for(int i=0;i<9;i++){
                if(Cells[i]!=0)continue;
                Cells[i]=side;
                int score=Search(3-side,depth+1,alpha,beta);
                Cells[i]=0;
                if(side==2){value=Math.Max(value,score);alpha=Math.Max(alpha,value);}
                else{value=Math.Min(value,score);beta=Math.Min(beta,value);}
                if(alpha>=beta)break;
            }
            return value;
        }
        public int Choose(int level,Random rng){
            if(Result!=0)return -1;
            if(level==1){
                for(int s=2;s>=1;s--)for(int k=0;k<9;k++)if(Cells[k]==0){
                    Cells[k]=s;int result=Check(out _);Cells[k]=0;if(result==s)return k;
                }
                if(Cells[4]==0)return 4;
            }
            int pick=-1,count=0,best=-101;
            for(int i=0;i<9;i++)if(Cells[i]==0){
                Cells[i]=2;
                int score=level>=2?Search(1,1,-100,100):0;
                Cells[i]=0;
                if(score>best){pick=i;best=score;count=1;}
                else if(score==best && level<2 && rng.Next(++count)==0)pick=i;
            }
            return pick;
        }
    }
}

using PetGames;
using NUnit.Framework;
using System;
public class TableGameTests {
    readonly Random rng=new Random(13);
    [Test] public void AllWinningLinesAndDraw(){
        foreach(var line in new[]{"012","345","678","036","147","258","048","246"})for(int s=1;s<=2;s++){
            var b=new NineBoard();
            foreach(char x in line)Assert.IsTrue(b.Place(x-'0',s));
            Assert.AreEqual(s,b.Result);Assert.AreEqual(3,b.Line.Length);Assert.IsFalse(b.Place(0,1));
        }
        var draw=new NineBoard();
        int i=0;
        foreach(char s in "121122211")draw.Place(i++,s-'0');
        Assert.AreEqual(3,draw.Result);
    }
    int leaves;
    void Explore(NineBoard b,int side){
        if(b.Result!=0){Assert.AreNotEqual(1,b.Result);leaves++;return;}
        int pick=side==2?b.Choose(2,rng):-1;
        for(int i=0;i<9;i++){
            if(b.Cells[i]!=0 || side==2 && i!=pick)continue;
            var next=new NineBoard();Array.Copy(b.Cells,next.Cells,9);
            next.Place(i,side);Explore(next,3-side);
        }
    }
    [Test]public void NoHumanWinAgainstMinimax(){
        Explore(new NineBoard(),1);Explore(new NineBoard(),2);
        Assert.Greater(leaves,100);TestContext.WriteLine("terminal games "+leaves);
    }
    [Test]public void ShrinksAndNeverExcludesAnswer(){
        for(int k=0;k<500;k++){
            var b=new BombRange(1,500,rng);
            bool lost=false;
            for(int i=0;i<500 && !lost;i++){
                int length=b.High-b.Low+1;
                Assert.IsFalse(b.Try(b.High+1,out _));
                int x=BombRange.Choose(b.Low,b.High,k%3,rng);
                Assert.IsTrue(b.Try(x,out lost));
                Assert.IsFalse(b.Try(x,out _));
                if(!lost)Assert.IsTrue(b.Low<=b.High && b.High-b.Low+1<length);
            }
            Assert.IsTrue(lost);
        }
        var last=new BombRange(12,12,rng);
        Assert.IsTrue(last.Try(last.PeekOnce(12),out bool boom) && boom);
    }
    [Test]public void SixPositionsNoRepeatAndBothStarters(){
        int seen=0,first=0;
        for(int i=0;i<250;i++){
            var w=new Match(Game.Water,0,Mode.Fair,1,100,5,rng);w.StartRound();
            first|=1<<w.First;
            while(w.Winner==0){
                int previous=w.Side;
                if(previous==1){Assert.IsTrue(w.Play(0));Assert.IsFalse(w.Play(0));}
                else {w.Tick(3);w.Tick(3);}
                Assert.AreEqual(6-w.Turns,w.Drum.Remaining);
                if(w.Winner==0)Assert.AreEqual(3-previous,w.Side);
                else Assert.AreEqual(3-previous,w.Winner);
            }
            seen|=1<<w.Turns;
            Assert.IsFalse(w.Drum.Try(out _));
        }
        Assert.AreEqual(126,seen);Assert.AreEqual(6,first);
    }
    [Test]public void SeriesAndTurnRotation(){
        foreach(int best in new[]{1,3,5}){
            var m=new Match(Game.Water,1,Mode.Fair,1,100,best,rng);
            int events=0;m.Settled+=_=>events++;
            for(int i=1;i<=best/2+1;i++){
                m.StartRound();m.Finish(2);m.Finish(1);
                Assert.AreEqual(i,events);Assert.AreEqual(i,m.PetScore);
            }
            Assert.IsTrue(m.Complete);m.StartRound();Assert.AreEqual(Step.Over,m.State);
        }
        var b=new Match(Game.Nine,0,Mode.Fair,1,100,1,rng);
        b.StartRound();b.Finish(3);b.StartRound();Assert.AreEqual(2,b.First);
    }
    [Test]public void DelayedTrickAndAccusation(){
        foreach(Mode policy in Enum.GetValues(typeof(Mode)))foreach(bool catchIt in new[]{true,false}){
            var m=new Match(Game.Nine,1,policy,1,50,1,rng){AttemptChance=1};
            m.StartRound();Assert.IsFalse(m.Accuse());Assert.Greater(m.Cooldown,0);
            m.Tick(3);m.Play(4);
            Assert.AreEqual(policy!=Mode.Fair,m.Scheme(1));
            if(policy==Mode.Fair)continue;
            m.Tick(1);m.Paused=true;m.Tick(9);Assert.AreEqual(Step.Act,m.State);
            m.Paused=false;m.Tick(1.7f);
            Assert.AreEqual(1,m.Board.Cells[4]);if(catchIt)Assert.IsTrue(m.Accuse());
            if(!catchIt){
                m.Tick(.4f);
                Assert.AreEqual(policy==Mode.Trick?0:1,m.Board.Cells[4],"pre-commit center");
            }
            for(int i=0;i<4;i++)m.Tick(3);
            Assert.AreEqual(2,m.Turns);
            Assert.AreEqual(catchIt || policy==Mode.Daily?1:2,m.Board.Cells[4],"normal AI takes free center");
            Assert.AreEqual(Step.Human,m.State);
            m.Play(Array.IndexOf(m.Board.Cells,0));Assert.IsFalse(m.Scheme());
        }
    }
    [Test]public void EveryModeTerminates(){
        foreach(Game g in Enum.GetValues(typeof(Game)))foreach(Mode p in Enum.GetValues(typeof(Mode)))for(int k=0;k<120;k++){
            Match m=new Match(g,k%3,p,1,50,1,rng){AttemptChance=1};
            m.StartRound();
            for(int i=0;i<400 && m.Winner==0;i++){
                if(m.Side==1)m.Play(g==Game.Nine?Array.IndexOf(m.Board.Cells,0):g==Game.Bomb?(m.Bomb.Low+m.Bomb.High)/2:0);
                m.Tick(4);
            }
            Assert.Greater(m.Winner,0);
        }
    }
}

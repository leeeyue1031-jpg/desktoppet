using System;
namespace PetGames {
    public sealed class WaterDrum {
        public int Remaining {get;private set;}=6;
        int wetAt;
        bool ended;
        public WaterDrum(Random rng){Shuffle(rng);}
        public void Shuffle(Random rng){if(!ended)wetAt=rng.Next(1,Remaining+1);}
        public bool Try(out bool wet){
            wet=false;
            if(ended || Remaining==0)return false;
            wet=ended=Remaining--==wetAt;
            return true;
        }
    }
}

using System;
using System.Collections.Generic;

namespace DesktopPet.Core
{
    public enum PetActivity { Idle, Walk, Sleep, Play, Happy, Typing }

    [Serializable]
    public class PetData
    {
        public int version = 1;
        public string id = Guid.NewGuid().ToString("N");
        public int level = 1;
        public double experience, hunger = 80, mood = 80, energy = 80;
        public double study, affection, rest, coins = 20;
        public long savedUtc;
        public bool activityEnabled;
        public float volume = .4f;
        public List<VisitRecord> visits = new List<VisitRecord>();
    }

    [Serializable]
    public class GrowthRules
    {
        public double hungerPerHour = 3, moodPerHour = 2, energyPerHour = 4;
        public double idleXpPerHour = 12, coinsPerHour = 6, offlineHoursCap = 8;
        public double sleepEnergyPerHour = 30, xpPerCharacter = .8;
        public int baseLevelXp = 50;
    }

    public sealed class PetSimulation
    {
        public PetData Data { get; }
        public GrowthRules Rules { get; }
        public PetActivity Activity { get; set; }
        public string Personality => Data.study > Data.affection && Data.study > Data.rest ? "Scholar" : Data.affection > Data.rest ? "Friendly" : "Dreamer";
        public PetSimulation(PetData data, GrowthRules rules) { Data = data; Rules = rules; Normalize(); }
        static double Clamp(double v, double min, double max) => double.IsNaN(v) || double.IsInfinity(v) ? min : Math.Max(min, Math.Min(max, v));
        public void Normalize()
        {
            Data.level = Math.Max(1, Math.Min(1000, Data.level));
            Data.experience = Clamp(Data.experience, 0, 1000000);
            Data.hunger = Clamp(Data.hunger, 0, 100); Data.mood = Clamp(Data.mood, 0, 100); Data.energy = Clamp(Data.energy, 0, 100);
            Data.study = Clamp(Data.study, 0, 1000000); Data.affection = Clamp(Data.affection, 0, 1000000); Data.rest = Clamp(Data.rest, 0, 1000000);
            Data.coins = Clamp(Data.coins, 0, 1000000);
            Data.volume = (float)Clamp(Data.volume, 0, 1);
            if (Data.visits == null) Data.visits = new List<VisitRecord>();
        }
        public void AddExperience(double amount)
        {
            Data.experience += Clamp(amount, 0, 100000);
            while (Data.level < 1000 && Data.experience >= Rules.baseLevelXp * Data.level)
            { Data.experience -= Rules.baseLevelXp * Data.level; Data.level++; }
        }
        public void Tick(double seconds, bool offline = false)
        {
            double hours = Clamp(seconds / 3600, 0, Rules.offlineHoursCap);
            Data.hunger -= Rules.hungerPerHour * hours; Data.mood -= Rules.moodPerHour * hours;
            bool sleeping = offline || Activity == PetActivity.Sleep;
            Data.energy += (sleeping ? Rules.sleepEnergyPerHour : -Rules.energyPerHour) * hours;
            if (sleeping) Data.rest += hours;
            Data.coins += hours * Rules.coinsPerHour;
            AddExperience(hours * Rules.idleXpPerHour); Normalize();
        }
        public double SettleOffline(long now)
        {
            double seconds = Data.savedUtc <= 0 ? 0 : Math.Min(Math.Max(0, now - Data.savedUtc), Rules.offlineHoursCap * 3600);
            Tick(seconds, true); Data.savedUtc = now; return seconds;
        }
        public bool Feed()
        {
            if (Data.coins < 2 || Data.hunger >= 100) return false;
            Data.coins -= 2; Data.hunger = Math.Min(100, Data.hunger + 15); return true;
        }
        public void Interact() { Data.mood = Math.Min(100, Data.mood + 2); Data.affection += .2; }
        public void RewardPractice(int correct, double accuracy)
        {
            if (correct <= 0) return;
            accuracy = Clamp(accuracy, 0, 1);
            AddExperience(correct * accuracy * Rules.xpPerCharacter);
            Data.study += correct * accuracy / 20; Data.mood += 4; Data.energy -= 2; Normalize();
        }
    }
}

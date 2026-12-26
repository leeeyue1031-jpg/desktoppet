using System;
using System.IO;
using NUnit.Framework;
using DesktopPet.Core;
using DesktopPet.Data;
using DesktopPet.Mobile;

namespace DesktopPet.Tests
{
    public class PetTests
    {
        PetSimulation NewPet() => new PetSimulation(new PetData(), new GrowthRules());
        [Test] public void ExperienceCarriesAcrossLevels() { var p = NewPet(); p.AddExperience(160); Assert.AreEqual(3, p.Data.level); Assert.AreEqual(10, p.Data.experience); }
        [Test] public void OfflineIsCappedAndIdempotent()
        { var p = NewPet(); p.Data.savedUtc = 1000; Assert.AreEqual(28800, p.SettleOffline(100000)); double xp = p.Data.experience; Assert.AreEqual(0, p.SettleOffline(100000)); Assert.AreEqual(xp, p.Data.experience); }
        [Test] public void ClockRollbackDoesNotReward() { var p = NewPet(); p.Data.savedUtc = 100; Assert.AreEqual(0, p.SettleOffline(50)); }
        [Test] public void FeedingCostsCoinsAndCapsFood() { var p = NewPet(); p.Data.hunger = 99; Assert.IsTrue(p.Feed()); Assert.AreEqual(100, p.Data.hunger); Assert.AreEqual(18, p.Data.coins); Assert.IsFalse(p.Feed()); }
        [Test] public void RestRecoversEnergy() { var p = NewPet(); p.Data.energy = 10; p.Activity = PetActivity.Sleep; p.Tick(3600); Assert.AreEqual(40, p.Data.energy); }
        [Test] public void TypingRejectsIncompleteAndDuplicateRewards()
        { var p = NewPet(); var t = new TypingSession("hello"); Assert.IsFalse(t.Complete("hell", p)); Assert.IsTrue(t.Complete("hello", p)); double xp = p.Data.experience; Assert.IsFalse(t.Complete("hello", p)); Assert.AreEqual(xp, p.Data.experience); }
        [Test] public void AccuracyIncludesExtraCharacters()
        { var t = new TypingSession("cat"); t.Score("catx", out int c, out double a); Assert.AreEqual(3, c); Assert.AreEqual(.75, a); }
        [Test] public void UnicodeCombiningCharacterCountsOnce()
        { var t = new TypingSession("e\u0301"); t.Score("e\u0301", out int c, out double a); Assert.AreEqual(1, c); Assert.AreEqual(1, a); }
        [Test] public void VisitRequestIsIdempotentAndRejectsUnknownFriend()
        { var d = new PetData(); var f = new LocalFriendService(d); Assert.IsTrue(f.LeaveVisit("demo-luna", "one", 1)); Assert.IsFalse(f.LeaveVisit("demo-luna", "one", 1)); Assert.IsFalse(f.LeaveVisit("unknown", "two", 1)); Assert.AreEqual(1, d.visits.Count); }
        [Test] public void SaveRoundTripAndBackupRecovery()
        {
            string dir = Path.Combine(Path.GetTempPath(), "pet-test-" + Guid.NewGuid());
            try { var s = new SaveStore(dir); var d = new PetData { level = 7 }; Assert.IsTrue(s.Save(d)); d.level = 8; Assert.IsTrue(s.Save(d)); Assert.AreEqual(8, s.Load().level); File.WriteAllText(s.Path, "bad"); Assert.AreEqual(7, s.Load().level); }
            finally { if (Directory.Exists(dir)) Directory.Delete(dir, true); }
        }
        [Test] public void FutureVersionIsNeverOverwritten()
        {
            string dir = Path.Combine(Path.GetTempPath(), "pet-test-" + Guid.NewGuid());
            try { var s = new SaveStore(dir); s.Save(new PetData { version = 999 }); s.Load(); Assert.IsTrue(s.ReadOnly); Assert.IsFalse(s.Save(new PetData())); StringAssert.Contains("999", File.ReadAllText(s.Path)); }
            finally { if (Directory.Exists(dir)) Directory.Delete(dir, true); }
        }
    }
}

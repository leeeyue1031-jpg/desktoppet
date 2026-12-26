using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using DesktopPet.UI;
using DesktopPet.Core;

namespace DesktopPet.Tests
{
    public class RuntimeTests
    {
        string directory;
        [SetUp] public void IsolateSave()
        { directory = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "momo-play-" + System.Guid.NewGuid()); System.Environment.SetEnvironmentVariable("MOMO_TEST_SAVE_PATH", directory); }
        [TearDown] public void ClearOverride() { System.Environment.SetEnvironmentVariable("MOMO_TEST_SAVE_PATH", null); }
#if UNITY_EDITOR
        [UnityTest]
        public IEnumerator PreviewGeneratesHandsInPlayMode()
        {
            yield return UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(
                "Assets/DesktopPet/Scenes/GhostCatPreview.unity",new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            var preview = Object.FindFirstObjectByType<DesktopPet.Presentation.GhostCatPreview>();
            Assert.IsNotNull(preview);
            Assert.IsTrue(preview.Parts.HasFlag(DesktopPet.Presentation.AvatarParts.Hands));
            Vector3 before = preview.HandTipWorld(1);
            preview.pose.rightHandOffset = Vector3.up * .1f;
            yield return null;
            Assert.Greater(preview.HandTipWorld(1).y,before.y);
            Assert.That(Camera.allCamerasCount,Is.EqualTo(1));
        }
#endif
        [UnityTest] public IEnumerator SceneCreatesPetUiAndRespondsToInteraction()
        {
            yield return SceneManager.LoadSceneAsync("DesktopPet"); yield return null;
            var app = Object.FindFirstObjectByType<PetApp>(); Assert.IsNotNull(app); Assert.IsNotNull(app.View);
            Assert.Greater(Object.FindObjectsByType<Button>(FindObjectsSortMode.None).Length, 10);
            app.Interact(); Assert.AreEqual(PetActivity.Happy, app.Pet.Activity);
            app.Rest(); Assert.AreEqual(PetActivity.Sleep, app.Pet.Activity);
            yield return null;
            Assert.IsTrue(app.View.SleepAnimationAvailable);
            Assert.IsTrue(app.View.IsSleepAnimationVisible);
            Assert.That(app.View.SleepFrameIndex, Is.InRange(0, 6));
            yield return new WaitForSecondsRealtime(1.1f);
            Assert.That(app.View.SleepFrameIndex, Is.InRange(7, 13));
            app.Pet.Activity = PetActivity.Idle;
            yield return null;
            Assert.AreEqual(14, app.View.SleepFrameIndex);
            yield return new WaitForSecondsRealtime(1.8f);
            Assert.IsFalse(app.View.IsSleepAnimationVisible);
            Assert.AreEqual(-1, app.View.SleepFrameIndex);
            app.SetPaused(true); double xp = app.Pet.Data.experience;
            yield return new WaitForSecondsRealtime(.2f); Assert.AreEqual(xp, app.Pet.Data.experience);
            app.SetPaused(false); app.SetMobile(true); Assert.IsTrue(app.MobileMode);
            yield return null; Assert.Greater(app.View.transform.position.y, 2);
            app.SetMobile(false); yield return null;
        }
    }
}


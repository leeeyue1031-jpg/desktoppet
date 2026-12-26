using DesktopPet.Presentation;
using NUnit.Framework;
using UnityEngine;

namespace DesktopPet.Tests
{
    public class AppearanceTests
    {
        [Test]
        public void CreatorOffsetsRoundTripAndClampPerSlot()
        {
            var look = new PetLook();
            Assert.IsTrue(look.Valid());
            look.accessoryOffsets = new Vector2[0];
            Assert.AreEqual(Vector2.zero,look.Offset(0));
            Assert.IsTrue(look.Valid());
            look.Place(0,new Vector2(3,-5));
            look.Place(5,new Vector2(.25f,.5f));
            foreach (var badge in PetCatalog.Accessories[0])
            {
                look.accessories[0] = badge;
                var saved = JsonUtility.FromJson<PetLook>(JsonUtility.ToJson(look));
                Assert.IsTrue(saved.Valid());
                Assert.AreEqual(new Vector2(1,-1),saved.Offset(0));
                Assert.AreEqual(new Vector2(.25f,.5f),saved.Offset(5));
            }
            look.accessoryOffsets = new Vector2[2];
            Assert.IsFalse(look.Valid());
        }

        [Test]
        public void CreatorPaletteKeepsChannelsIndependent()
        {
            var look = new PetLook();
            look.SetCoatColor(1,"ABCDEF");
            Assert.IsTrue(look.customSecondary && !look.customMarking);
            look.SetCoatColor(2,"123456");
            look.SetCoatColor(0,"112233");
            Assert.AreEqual("ABCDEF",look.secondary);
            Assert.AreEqual("123456",look.marking);
            Assert.IsTrue(look.customMarking && look.customSecondary);
            PetCatalog.Coat(look,0);
            Assert.IsFalse(look.customMarking || look.customSecondary);
        }
        [Test]
        public void PartialLegacyDataKeepsDefaultsAndClamps()
        {
            var data = AppearanceData.FromJson("{\"version\":0,\"width\":99,\"ears\":100}");
            Assert.AreEqual(AppearanceData.CurrentVersion,data.version);
            Assert.AreEqual(AppearanceData.TypeId,data.roleTypeId);
            Assert.AreEqual(1.25f,data.width);
            Assert.AreEqual(1,data.eyeSpacing);
            Assert.AreEqual(EarStyle.Droop,data.ears);
            Assert.Throws<System.ArgumentException>(() => AppearanceData.FromJson("{\"version\":99}"));
        }

        [TestCase(.75f,.65f,EarStyle.Droop,TailStyle.Long)]
        [TestCase(1.3f,1.35f,EarStyle.Point,TailStyle.Curl)]
        [TestCase(1.3f,.65f,EarStyle.Round,TailStyle.None)]
        [TestCase(.75f,1.35f,EarStyle.None,TailStyle.None)]
        public void ExtremeProfilesGenerateFiniteGeometry(float fullness,float eyeSize,EarStyle ears,TailStyle tail)
        {
            var data = new AppearanceData { fullness = fullness, eyeSize = eyeSize, ears = ears, tail = tail };
            var geometry = new GhostCatGeometry(data);
            var mesh = geometry.Build();
            try
            {
                Assert.That(mesh.bounds.size.z,Is.GreaterThan(.2f));
                foreach (var vertex in mesh.vertices)
                    Assert.IsTrue(float.IsFinite(vertex.x) && float.IsFinite(vertex.y) && float.IsFinite(vertex.z));
                Assert.AreEqual(tail != TailStyle.None, geometry.Parts.HasFlag(AvatarParts.Tail));
                Assert.AreEqual(ears != EarStyle.None, geometry.Parts.HasFlag(AvatarParts.Ears));
            }
            finally { Object.DestroyImmediate(mesh); }
        }

        [Test]
        public void PreviewRebuildMovesHitSurfaceAndRetainsPose()
        {
            var material = new Material(Shader.Find("DesktopPet/Ghost Flat"));
            var host = new GameObject("Preview test");
            try
            {
                var preview = host.AddComponent<GhostCatPreview>();
                preview.flatMaterial = material;
                preview.pose = new AvatarPose { stretch = -.15f, lean = .12f };
                preview.Rebuild();
                var ray = new Ray(new Vector3(0,.50f,-4),Vector3.forward);
                Assert.IsTrue(preview.Hit(ray,out var first));
                var ground = preview.GroundWorld;
                preview.SetAppearance(new AppearanceData { depth = 1.25f, ears = EarStyle.None, tail = TailStyle.None });
                preview.Rebuild();
                Assert.IsTrue(preview.Hit(ray,out var second));
                Assert.Less(second.distance,first.distance);
                Assert.AreEqual(preview.GroundWorld,ground);
                Assert.AreEqual(AvatarParts.Paws | AvatarParts.Hands,preview.Parts);
                Assert.AreEqual(-.15f,preview.pose.stretch);
            }
            finally
            {
                Object.DestroyImmediate(host);
                Object.DestroyImmediate(material);
            }
        }

        [Test]
        public void HandCurvesAreDetachedAndCanBeAsymmetric()
        {
            var data = AppearanceData.FromJson("{\"version\":1}");
            Assert.IsTrue(data.hasHands);
            var copy = data.Validated();
            copy.independentHands = true;
            copy.rightHand.end = new Vector3(.08f,-.30f,-.15f);
            Assert.AreNotEqual(data.rightHand.end,copy.rightHand.end);
            var model = new GhostCatGeometry(copy);
            Assert.AreNotEqual(model.HandPoint(-1,1).y,model.HandPoint(1,1).y);
            var left = model.BuildHand(-1);
            var right = model.BuildHand(1);
            try
            {
                Assert.That(left.vertexCount,Is.GreaterThan(100));
                Assert.That(right.bounds.size.y,Is.GreaterThan(left.bounds.size.y));
            }
            finally { Object.DestroyImmediate(left); Object.DestroyImmediate(right); }
        }

        [Test]
        public void ReshapingUpdatesAnchorsAndPoseLeavesAppearanceIntact()
        {
            var look = new AppearanceData();
            var before = new GhostCatGeometry(look);
            look.width = 1.25f;
            look.depth = 1.25f;
            var after = new GhostCatGeometry(look);
            Assert.Greater(after.Eye(1).x,before.Eye(1).x);
            Assert.Greater(after.Paw(1).x,before.Paw(1).x);
            Assert.Less(after.Keyboard.z,before.Keyboard.z);
            var pose = new AvatarPose { stretch = -.2f, lean = .2f };
            var eye = after.Eye(1);
            Assert.Less(pose.Transform(eye,after.Height).y,eye.y);
            Assert.AreEqual(eye,after.Eye(1));
            Assert.AreEqual(1.25f,look.width);
        }
    }
}




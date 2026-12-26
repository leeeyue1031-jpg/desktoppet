using System.IO;
using DesktopPet.Presentation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace DesktopPet.Editor
{
    public static class GhostCatPreviewCapture
    {
        const string Root = "Assets/DesktopPet";
        const string ScenePath = Root + "/Scenes/GhostCatPreview.unity";
        const string Output = "Docs/Validation/Phase1";

        public static void Create()
        {
            Directory.CreateDirectory(Root + "/Configs/Appearances");
            var material = new Material(Shader.Find("DesktopPet/Ghost Flat"));
            var existingMaterial = AssetDatabase.LoadAssetAtPath<Material>(Root + "/Art/Materials/GhostFlat.mat");
            if (existingMaterial) { Object.DestroyImmediate(material); material = existingMaterial; }
            else AssetDatabase.CreateAsset(material, Root + "/Art/Materials/GhostFlat.mat");
            var cream = Template("Momo",new AppearanceData());
            var lilac = Template("Lilac",new AppearanceData
            {
                width = .87f, height = 1.15f, fullness = .79f, ears = EarStyle.Point, tail = TailStyle.Long,
                body = new Color(.77f,.72f,.94f), accent = new Color(.64f,.56f,.82f),
                eyes = EyeStyle.Narrow, eyeSpacing = 1.12f, hairPartId = "tuft",
                mark = MarkStyle.Heart, markColor = new Color(.91f,.54f,.70f), mouth = MouthStyle.Smile
            });
            var mint = Template("Mint",new AppearanceData
            {
                height = .85f, width = 1.12f, fullness = 1.24f, ears = EarStyle.Round, tail = TailStyle.None,
                body = new Color(.74f,.90f,.82f), accent = new Color(.48f,.73f,.64f),
                eyes = EyeStyle.Round, eyeSize = 1.25f, eyeSpacing = .83f, heterochromia = true,
                hairPartId = "none", mark = MarkStyle.Stripes, markColor = new Color(.46f,.70f,.60f), mouth = MouthStyle.Dot
            });
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var camera = new GameObject("Preview Camera").AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(.15f,.19f,.25f);
            camera.orthographic = true;
            camera.orthographicSize = .79f;
            camera.transform.position = new Vector3(0,.56f,-4.25f);
            var model = new GameObject("Ghost Cat").AddComponent<GhostCatPreview>();
            model.flatMaterial = material;
            model.template = cream;
            EditorSceneManager.SaveScene(scene,ScenePath);
            AssetDatabase.SaveAssets();

            Directory.CreateDirectory(Output);
            Capture(camera,model,"momo-orthographic");
            camera.orthographic = false;
            camera.fieldOfView = 22;
            camera.transform.position = new Vector3(0,.56f,-.79f / Mathf.Tan(11 * Mathf.Deg2Rad));
            Capture(camera,model,"momo-perspective-22");
            camera.orthographic = true;
            camera.transform.position = new Vector3(0,.56f,-4.25f);
            model.transform.rotation = Quaternion.Euler(0,12,0);
            model.pose = new AvatarPose { lean = .12f, stretch = -.14f };
            Capture(camera,model,"momo-posed");
            model.pose = default;
            model.transform.rotation = Quaternion.identity;
            CaptureVariant(camera,material,lilac,"lilac",4);
            CaptureVariant(camera,material,mint,"mint",8);
        }

        public static void Verify()
        {
            var scene = EditorSceneManager.OpenScene(ScenePath);
            var model = Object.FindFirstObjectByType<GhostCatPreview>();
            var camera = Object.FindFirstObjectByType<Camera>();
            if (!scene.IsValid() || !model || !camera || !model.template || !model.flatMaterial || !model.flatMaterial.shader.isSupported)
                throw new System.InvalidOperationException("Persisted preview scene has missing bindings.");
            Directory.CreateDirectory(Output);
            Capture(camera,model,"momo-front");
            model.transform.rotation = Quaternion.Euler(0,90,0);
            Capture(camera,model,"momo-side");
            model.transform.rotation = Quaternion.Euler(0,15,0);
            Capture(camera,model,"momo-turned");
            model.transform.rotation = Quaternion.identity;
            model.pose = new AvatarPose { stretch = -.16f, lean = .13f };
            Capture(camera,model,"momo-squash");
            model.pose = new AvatarPose { stretch = .18f, lean = -.12f, leftHandOffset = Vector3.up * .10f };
            Capture(camera,model,"momo-stretch");
            model.pose = default;
            var data = model.ActiveAppearance;
            data.fullness = .75f;
            CaptureCustom(camera,model,data,"momo-slim");
            data.fullness = 1.3f;
            CaptureCustom(camera,model,data,"momo-full");
            data.ears = EarStyle.Point; data.eyeSize = 1.35f; data.mark = MarkStyle.Heart;
            CaptureCustom(camera,model,data,"momo-custom");
            model.useCustomAppearance = false;
            var lilac = AssetDatabase.LoadAssetAtPath<PetAppearance>(Root + "/Configs/Appearances/Lilac.asset");
            var mint = AssetDatabase.LoadAssetAtPath<PetAppearance>(Root + "/Configs/Appearances/Mint.asset");
            CaptureVariant(camera,model.flatMaterial,lilac,"lilac-front",4);
            CaptureVariant(camera,model.flatMaterial,mint,"mint-front",8);
            Debug.Log("Verified persisted pet preview scene and captured ten images.");
        }

        static void CaptureCustom(Camera camera,GhostCatPreview model,AppearanceData data,string name)
        {
            model.SetAppearance(data);
            Capture(camera,model,name);
        }

        static void CaptureVariant(Camera camera, Material material, PetAppearance template, string name, float x)
        {
            var variant = new GameObject(name).AddComponent<GhostCatPreview>();
            variant.transform.position = Vector3.right * x;
            variant.flatMaterial = material;
            variant.template = template;
            variant.SetAppearance(template.CreateAppearance());
            Debug.Log($"Capture {name}: {variant.customAppearance.ears}, {variant.customAppearance.body}");
            camera.transform.position = new Vector3(x,.56f,-4.25f);
            Capture(camera,variant,name);
        }

        static PetAppearance Template(string name, AppearanceData data)
        {
            string path = Root + "/Configs/Appearances/" + name + ".asset";
            var template = AssetDatabase.LoadAssetAtPath<PetAppearance>(path);
            if (template) return template;
            template = ScriptableObject.CreateInstance<PetAppearance>();
            template.SetAppearance(data);
            AssetDatabase.CreateAsset(template,path);
            return template;
        }

        internal static void Capture(Camera camera, GhostCatPreview model, string name)
        {
            model.Rebuild();
            var old = RenderTexture.active;
            var target = new RenderTexture(640,640,24) { antiAliasing = 4 };
            var resolved = new RenderTexture(640,640,0);
            target.Create();
            resolved.Create();
            var pixels = new Texture2D(640,640,TextureFormat.RGB24,false);
            try
            {
                camera.targetTexture = target;
                camera.Render();
                Graphics.Blit(target,resolved);
                RenderTexture.active = resolved;
                pixels.ReadPixels(new Rect(0,0,640,640),0,0);
                File.WriteAllBytes(Path.Combine(Output,name + ".png"),pixels.EncodeToPNG());
            }
            finally
            {
                camera.targetTexture = null;
                RenderTexture.active = old;
                Object.DestroyImmediate(target);
                Object.DestroyImmediate(resolved);
                Object.DestroyImmediate(pixels);
            }
        }
    }
}






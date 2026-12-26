using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;
using DesktopPet.UI;
using DesktopPet.Data;

namespace DesktopPet.Editor
{
    public static class PrototypeBuilder
    {
        public const string ScenePath = "Assets/DesktopPet/Scenes/DesktopPet.unity";
        [MenuItem("Desktop Pet/Create missing prototype assets")]
        public static void Setup()
        {
            Directory.CreateDirectory("Assets/DesktopPet/Scenes"); Directory.CreateDirectory("Assets/DesktopPet/Resources"); Directory.CreateDirectory("Assets/DesktopPet/Prefabs");
            AssetDatabase.Refresh();
            SleepSpriteImporter.Configure();
            var config = AssetDatabase.LoadAssetAtPath<GrowthConfig>("Assets/DesktopPet/Resources/GrowthConfig.asset");
            if (!config) { config = ScriptableObject.CreateInstance<GrowthConfig>(); AssetDatabase.CreateAsset(config, "Assets/DesktopPet/Resources/GrowthConfig.asset"); }
            if (!File.Exists(ScenePath))
            {
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                var go = new GameObject("Desktop Pet - App"); go.AddComponent<PetApp>().config = config;
                PrefabUtility.SaveAsPrefabAsset(go, "Assets/DesktopPet/Prefabs/PetApp.prefab");
                EditorSceneManager.SaveScene(scene, ScenePath);
            }
            // 明确按用户要求切换 Built-In；原配置已在 Docs/OriginalSettings 保存。
            GraphicsSettings.defaultRenderPipeline = null;
            PlayerSettings.runInBackground = true;
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.defaultScreenWidth = 960; PlayerSettings.defaultScreenHeight = 720;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.useFlipModelSwapchain = false;
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.StandaloneWindows64, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.StandaloneWindows64, new[] { GraphicsDeviceType.Direct3D11 });
            PlayerSettings.companyName = "DesktopPetPrototype"; PlayerSettings.productName = "Momo Desktop Pet";
            PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android, "com.desktopet.momo.prototype");
            var scenes = new System.Collections.Generic.List<EditorBuildSettingsScene>();
            scenes.Add(new EditorBuildSettingsScene(ScenePath, true));
            foreach (var item in EditorBuildSettings.scenes) if (item.path != ScenePath && File.Exists(item.path)) scenes.Add(item);
            EditorBuildSettings.scenes = scenes.ToArray(); AssetDatabase.SaveAssets();
            Debug.Log("DESKTOP_PET_SETUP_OK");
        }
        [MenuItem("Desktop Pet/Build Windows prototype")]
        public static void BuildWindows()
        {
            Setup(); Directory.CreateDirectory("Builds/Windows");
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = new[] { ScenePath }, locationPathName = "Builds/Windows/Momo.exe", target = BuildTarget.StandaloneWindows64, options = BuildOptions.Development });
            if (report.summary.result != BuildResult.Succeeded) throw new Exception("Windows build failed: " + report.summary.result);
            Debug.Log("DESKTOP_PET_WINDOWS_BUILD_OK");
        }
        [MenuItem("Desktop Pet/Build Android prototype")]
        public static void BuildAndroid()
        {
            Setup(); Directory.CreateDirectory("Builds/Android");
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = new[] { ScenePath }, locationPathName = "Builds/Android/Momo.apk", target = BuildTarget.Android, options = BuildOptions.Development });
            if (report.summary.result != BuildResult.Succeeded) throw new Exception("Android build failed: " + report.summary.result);
            Debug.Log("DESKTOP_PET_ANDROID_BUILD_OK");
        }
    }
}

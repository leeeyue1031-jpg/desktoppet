using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using System;
using System.IO;

public static class CompanionBuild {
    [MenuItem("Desktop Pet/Build Companion Win64")]
    public static void Windows(){
        string[] scenes={"Assets/DesktopPet/Scenes/PetCreator.unity","Assets/DesktopPet/Scenes/AnimationLibraryLab.unity","Assets/DesktopPet/Scenes/InputInteractionLab.unity",MiniGamesPreview.Path};
        foreach(var s in scenes)if(!AssetDatabase.LoadAssetAtPath<SceneAsset>(s))throw new FileNotFoundException(s);
        var report=BuildPipeline.BuildPlayer(scenes,"Builds/Companion/DesktopPet.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
        Debug.Log($"COMPANION_BUILD {report.summary.result} bytes={report.summary.totalSize} warnings={report.summary.totalWarnings} errors={report.summary.totalErrors}");
        if(report.summary.result!=BuildResult.Succeeded)throw new Exception("Failed Companion build");
    }
}

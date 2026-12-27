using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
public static class DailyFeaturesPreview {
    public const string Path="Assets/DesktopPet/Scenes/DailyFeaturesPreview.unity";
    [MenuItem("DesktopPet/Open Daily Features Preview")]
    public static void Open(){
        if(EditorApplication.isPlayingOrWillChangePlaymode || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
        EditorSceneManager.OpenScene(Path);
        Selection.activeObject=Object.FindFirstObjectByType<DesktopInputActivity>();
        if(SceneView.lastActiveSceneView)SceneView.lastActiveSceneView.LookAt(new Vector3(0,1,.6f),Quaternion.Euler(25,180,0),2.1f,true);
    }
}

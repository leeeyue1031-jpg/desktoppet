using UnityEditor;
using UnityEngine;
[CustomEditor(typeof(TypingProfile))]
public class TypingInspector:Editor {
 public override void OnInspectorGUI(){
  DrawDefaultInspector();
  if(GUILayout.Button("保存到工程 · 退出播放仍保留")){
   EditorUtility.SetDirty(target);AssetDatabase.SaveAssetIfDirty(target);
  }
 }
 [MenuItem("DesktopPet/Typing Settings")]
 public static void SelectProfile(){Selection.activeObject=AssetDatabase.LoadAssetAtPath<TypingProfile>("Assets/DesktopPet/Configs/Typing/Typing.asset");}
 [MenuItem("DesktopPet/Open Typing Preview")]
 public static void Open(){if(EditorApplication.isPlayingOrWillChangePlaymode||!UnityEditor.SceneManagement.EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/DesktopPet/Scenes/TypingPreview.unity");SelectProfile();}
}

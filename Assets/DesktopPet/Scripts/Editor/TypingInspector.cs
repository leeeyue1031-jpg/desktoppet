using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[CustomEditor(typeof(TypingProfile))]
public sealed class TypingInspector : Editor
{
    internal const string DefaultPath = "Assets/DesktopPet/Configs/Typing/Typing.asset";
    internal const string ScenePath = "Assets/DesktopPet/Scenes/TypingPreview.unity";
    bool extra, saved;

    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        var values = serializedObject.FindProperty("settings");
        EditorGUILayout.LabelField("打字视角  /  正交构图", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox("在打字预览中点击播放，再试一次左爪或右爪。滑块会实时改变画面。保存会更新当前工程资产。", MessageType.Info);
        EditorGUI.BeginChangeCheck();
        // Use serialized data and the actual Range attributes, including prefab-specific overrides.
        foreach (var field in new[] {"yaw","pitch","face","compensate","size","center","tilt","height","front","offset","scale","depth"})
            EditorGUILayout.PropertyField(values.FindPropertyRelative(field));
        extra = EditorGUILayout.Foldout(extra,"敲击节奏、隐私和键帽材质", true);
        if (extra)
        {
            foreach (var field in new[] {"lift","strike","hold","returnMs","rise","bounce","body","appear","idle"})
                EditorGUILayout.PropertyField(values.FindPropertyRelative(field));
            void Toggle(string field, string title) =>
                EditorGUILayout.PropertyField(values.FindPropertyRelative(field), new GUIContent(title));
            Toggle("privacy","隐私模式");
            Toggle("letters","显示字母");
            using (new EditorGUI.DisabledScope(values.FindPropertyRelative("privacy").boolValue))
            {
                Toggle("glow","高亮按键");
                Toggle("sink","键帽下沉");
                Toggle("bubble","按键气泡");
                Toggle("precise","精确追踪");
            }
            Toggle("mini","迷你键盘");
            Toggle("effects","打字特效");
            Toggle("sound","打字音效");
            Toggle("hide","自动收起");
            EditorGUILayout.PropertyField(serializedObject.FindProperty("keyMaterial"),new GUIContent("键帽材质"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("ink"),new GUIContent("字母着色器"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("left"),new GUIContent("左爪虚拟键码"),true);
        }
        if (EditorGUI.EndChangeCheck()) saved = false;
        serializedObject.ApplyModifiedProperties();
        EditorGUILayout.Space();
        if (GUILayout.Button("保存到工程 · 退出播放仍保留",GUILayout.Height(34)))
            saved = SaveProfile((TypingProfile)target);
        if (saved) EditorGUILayout.HelpBox("已保存到 " + AssetDatabase.GetAssetPath(target),MessageType.Info);
    }

    internal static bool SaveProfile(TypingProfile asset)
    {
        EditorUtility.SetDirty(asset);
        AssetDatabase.SaveAssetIfDirty(asset);
        return !EditorUtility.IsDirty(asset);
    }

    [MenuItem("DesktopPet/Typing Settings")]
    public static void SelectProfile()
    {
        Selection.activeObject = AssetDatabase.LoadAssetAtPath<TypingProfile>(DefaultPath);
        EditorGUIUtility.PingObject(Selection.activeObject);
    }

    [MenuItem("DesktopPet/Open Typing Preview")]
    public static void Open()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        EditorSceneManager.OpenScene(ScenePath);
        SelectProfile();
    }
}

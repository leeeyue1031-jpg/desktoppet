using PetGames;
using UnityEditor;
using UnityEngine;
using System;

[CustomEditor(typeof(MiniSettings))]
public class MiniSettingsInspector : Editor {
    public override void OnInspectorGUI(){
        serializedObject.Update();
        DrawPropertiesExcluding(serializedObject,"m_Script","clips","sounds");
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("动作替换",EditorStyles.boldLabel);
        EditorGUILayout.HelpBox("拖入适配当前宠物骨架的 Generic 动画。空位使用原骨架和程序姿态。",MessageType.Info);
        var clips=serializedObject.FindProperty("clips");
        string[] labels="坐着 思考 张望 伸手 抓取 庆祝 难过 生气 紧张 心虚 偷看 藏物 捂眼 捂耳 放松 大笑 得意 震惊 哭泣 拍桌 转身 请求 装睡 摸头 甩水 掀棋盘".Split();
        if(clips.arraySize<labels.Length)clips.arraySize=labels.Length;
        for(int i=0;i<labels.Length;i++)
            EditorGUILayout.PropertyField(clips.GetArrayElementAtIndex(i),new GUIContent(labels[i]+" · "+(Move)i));
        EditorGUILayout.PropertyField(serializedObject.FindProperty("sounds"),new GUIContent("短音效"),true);
        serializedObject.ApplyModifiedProperties();
    }
}

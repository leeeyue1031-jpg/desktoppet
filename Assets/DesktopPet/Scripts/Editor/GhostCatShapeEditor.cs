using DesktopPet.Presentation;
using UnityEditor;
using UnityEngine;

namespace DesktopPet.Editor
{
    [CustomEditor(typeof(GhostCatPreview))]
    public sealed class GhostCatShapeEditor : UnityEditor.Editor
    {
        enum Part { Width, Depth, LeftHand, RightHand }
        Part part;
        bool handles;
        static readonly float[] stations = { .25f,.65f,.85f };

        public override void OnInspectorGUI()
        {
            var preview = (GhostCatPreview)target;
            if (DrawDefaultInspector()) Refresh(preview);
            EditorGUILayout.Space();
            if (GUILayout.Button("Copy Template for Editing"))
                Commit(preview,preview.template ? preview.template.CreateAppearance() : new AppearanceData());
            if (GUILayout.Button("Reset to Built-in Defaults")) Commit(preview,new AppearanceData());
            if (GUILayout.Button("Save as New Template"))
            {
                var path = EditorUtility.SaveFilePanelInProject("Save as New Template","Custom Momo","asset",
                    "Choose an asset path for a new template.","Assets/DesktopPet/Configs");
                if (!string.IsNullOrEmpty(path))
                {
                    var asset = CreateInstance<PetAppearance>();
                    asset.SetAppearance(preview.ActiveAppearance);
                    AssetDatabase.CreateAsset(asset,AssetDatabase.GenerateUniqueAssetPath(path));
                    AssetDatabase.SaveAssets();
                    EditorGUIUtility.PingObject(asset);
                }
            }
            handles = EditorGUILayout.Toggle("Show Shape Handles",handles);
            if (!handles) { SceneView.RepaintAll(); return; }
            part = (Part)EditorGUILayout.EnumPopup("Shape Part",part);
            if (GUILayout.Button("Front")) Frame(preview,Quaternion.identity);
            if (GUILayout.Button("Side")) Frame(preview,Quaternion.Euler(0,90,0));
            if (GUILayout.Button("Back")) Frame(preview,Quaternion.Euler(0,180,0));
            EditorGUILayout.HelpBox("Handles edit the rest shape. Zero the pose for precise alignment. Extreme combinations may affect future animation contacts.",MessageType.Info);
            SceneView.RepaintAll();
        }

        static void Frame(GhostCatPreview preview, Quaternion rotation)
        {
            var view = SceneView.lastActiveSceneView;
            if (view) view.LookAt(preview.transform.position + Vector3.up * .52f,rotation,.95f,true);
        }

        static void Refresh(GhostCatPreview preview)
        {
            preview.Rebuild();
            EditorApplication.QueuePlayerLoopUpdate();
            SceneView.RepaintAll();
        }

        static void Commit(GhostCatPreview preview, AppearanceData data)
        {
            Undo.RecordObject(preview,"Edit Pet Rest Shape");
            preview.SetAppearance(data);
            EditorUtility.SetDirty(preview);
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(preview.gameObject.scene);
            Refresh(preview);
        }

        void OnSceneGUI()
        {
            if (!handles) return;
            var preview = (GhostCatPreview)target;
            var data = preview.ActiveAppearance;
            var shape = new GhostCatGeometry(data);
            using (new Handles.DrawingScope(Color.cyan,preview.transform.localToWorldMatrix))
            {
                if (part == Part.Width || part == Part.Depth) DrawProfile(preview,data,shape,part == Part.Depth);
                else if (data.hasHands) DrawHand(preview,data,shape,part == Part.RightHand ? 1 : -1);
            }
        }

        static void DrawProfile(GhostCatPreview preview, AppearanceData data, GhostCatGeometry shape,bool depth)
        {
            var line = new Vector3[49];
            for (int i = 0; i < line.Length; i++) line[i] = shape.ProfilePoint(i / 48f,depth);
            Handles.DrawAAPolyLine(3,line);
            float[] values = depth ? new[] { data.lowerDepth,data.cheekDepth,data.crownDepth }
                : new[] { data.lowerProfile,data.cheekProfile,data.crownProfile };
            for (int i = 0; i < stations.Length; i++)
            {
                Vector3 point = shape.ProfilePoint(stations[i],depth);
                Vector3 direction = depth ? Vector3.back : Vector3.right;
                EditorGUI.BeginChangeCheck();
                Vector3 moved = Handles.Slider(point,direction,.045f,Handles.DotHandleCap,0);
                if (!EditorGUI.EndChangeCheck()) continue;
                float multiplier = 1;
                for (int j = 0; j < stations.Length; j++)
                    multiplier += values[j] * GhostCatGeometry.ProfileWeight(stations[i],stations[j]);
                values[i] += Vector3.Dot(moved-point,direction) * multiplier / Vector3.Dot(point,direction);
                if (depth) { data.lowerDepth = values[0]; data.cheekDepth = values[1]; data.crownDepth = values[2]; }
                else { data.lowerProfile = values[0]; data.cheekProfile = values[1]; data.crownProfile = values[2]; }
                Commit(preview,data);
                break;
            }
        }

        static void DrawHand(GhostCatPreview preview, AppearanceData data, GhostCatGeometry shape,int side)
        {
            ShapeCurve curve = side > 0 && data.independentHands ? data.rightHand : data.leftHand;
            Vector3 root = shape.HandRoot(side);
            Vector3 first = root + shape.HandFrame(side,curve.first);
            Vector3 second = root + shape.HandFrame(side,curve.second);
            Vector3 end = root + shape.HandFrame(side,curve.end);
            Handles.DrawBezier(root,end,first,second,Color.cyan,null,3);
            Handles.DrawDottedLine(root,first,4);
            Handles.DrawDottedLine(end,second,4);
            EditorGUI.BeginChangeCheck();
            first = Handles.PositionHandle(first,Quaternion.identity);
            second = Handles.PositionHandle(second,Quaternion.identity);
            end = Handles.PositionHandle(end,Quaternion.identity);
            float section = Handles.ScaleValueHandle(curve.section,shape.HandPoint(side,.55f),
                Quaternion.identity,.065f,Handles.CubeHandleCap,.05f);
            if (!EditorGUI.EndChangeCheck()) return;
            curve.first = shape.InverseHandFrame(side,first-root);
            curve.second = shape.InverseHandFrame(side,second-root);
            curve.end = shape.InverseHandFrame(side,end-root);
            curve.section = section;
            Commit(preview,data);
        }
    }
}

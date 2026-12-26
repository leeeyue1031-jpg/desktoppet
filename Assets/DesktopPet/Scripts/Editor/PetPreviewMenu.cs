using System.IO;
using DesktopPet.Presentation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DesktopPet.Editor
{
    [InitializeOnLoad]
    public static class PetPreviewMenu
    {
        const string Root = "Assets/DesktopPet";
        const string Preview = Root + "/Scenes/GhostCatPreview.unity";

        static PetPreviewMenu()
        {
            EditorSceneManager.sceneOpened += (scene, _) =>
            {
                if (scene.path == Preview) EditorApplication.delayCall += Refresh;
            };
            Undo.undoRedoPerformed += Refresh;
            EditorApplication.delayCall += Refresh;
        }

        [MenuItem("DesktopPet/Open Pet Preview")]
        public static void OpenPreview()
        {
            if (!Open(Preview)) return;
            Refresh();
            var pet = Object.FindFirstObjectByType<GhostCatPreview>();
            if (!pet) return;
            Selection.activeGameObject = pet.gameObject;
            SceneView view = EditorWindow.GetWindow<SceneView>();
            view.LookAt(pet.transform.position + Vector3.up * .54f,Quaternion.identity,.95f,true);
            view.Focus();
        }

        [MenuItem("DesktopPet/Open Main Scene")]
        public static void OpenMain() => Open(Root + "/Scenes/DesktopPet.unity");

        static bool Open(string path)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return false;
            if (SceneManager.GetActiveScene().path == path) return true;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return false;
            EditorSceneManager.OpenScene(path);
            return true;
        }

        public static void Refresh()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || SceneManager.GetActiveScene().path != Preview) return;
            foreach (var pet in Object.FindObjectsByType<GhostCatPreview>(FindObjectsSortMode.None)) pet.Rebuild();
            EditorApplication.QueuePlayerLoopUpdate();
            SceneView.RepaintAll();
        }

        [MenuItem("DesktopPet/Validate Project")]
        public static void Validate()
        {
            var pet = Object.FindFirstObjectByType<GhostCatPreview>();
            if (!pet || !Camera.allCamerasCount.Equals(1) || !pet.flatMaterial || !pet.flatMaterial.shader.isSupported || !pet.template)
            { Debug.LogError("Open Pet Preview and check the Camera, Ghost Cat, material and template."); return; }
            pet.Rebuild();
            Debug.Log("Pet Preview: camera, shader, template and generated geometry validated.",pet);
        }

        [MenuItem("DesktopPet/Capture Preview")]
        public static void Capture()
        {
            var pet = Object.FindFirstObjectByType<GhostCatPreview>();
            var camera = Object.FindFirstObjectByType<Camera>();
            if (!pet || !camera) { Debug.LogWarning("Open Pet Preview before capturing."); return; }
            Directory.CreateDirectory("Docs/Validation/Phase1");
            GhostCatPreviewCapture.Capture(camera,pet,"editor-preview");
        }
    }
}

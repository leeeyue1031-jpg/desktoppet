using System;
using System.Collections;
using System.IO;
using UnityEngine;

namespace DesktopPet.UI
{
    // 只有显式命令行参数才运行；用于独立 Player 渲染检查。
    public sealed class RuntimeSmoke : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Begin()
        {
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "--pet-smoke") >= 0)
                new GameObject("Runtime smoke").AddComponent<RuntimeSmoke>();
        }
        IEnumerator Start()
        {
            yield return new WaitForSecondsRealtime(3);
            var app = FindFirstObjectByType<PetApp>();
            if (app == null) { Debug.LogError("PET_SMOKE_FAILED_NO_APP"); Application.Quit(2); yield break; }
            app.PanelOpen = true;
            app.Rest();
            yield return new WaitForSecondsRealtime(1.2f);
            string output = Path.GetFullPath(Path.Combine(Application.dataPath, "../smoke.png"));
            Capture(app, 960, 720, output);
            app.SetMobile(true);
            var scaler = app.GetComponentInChildren<UnityEngine.UI.CanvasScaler>();
            scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ConstantPixelSize; scaler.scaleFactor = 1;
            yield return new WaitForSecondsRealtime(.5f);
            Capture(app, 480, 900, Path.Combine(Path.GetDirectoryName(output), "smoke-phone.png"));
            Debug.Log("PET_SMOKE_APP_READY " + app.Pet.Activity + " " + app.Desktop.Status);
            yield return new WaitForSecondsRealtime(2);
            Application.Quit();
        }
        static void Capture(PetApp app, int width, int height, string output)
        {
            // 隐藏窗口可能不提交交换链；主动渲染到纹理，只验证 Unity 内容，不宣称验证桌面合成。
            var canvas = app.GetComponentInChildren<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = app.Camera; canvas.planeDistance = 1;
            var target = new RenderTexture(width, height, 24);
            app.Camera.targetTexture = target;
            Canvas.ForceUpdateCanvases(); app.Camera.Render();
            var previous = RenderTexture.active; RenderTexture.active = target;
            var capture = new Texture2D(width, height, TextureFormat.RGB24, false);
            capture.ReadPixels(new Rect(0, 0, width, height), 0, 0); capture.Apply();
            File.WriteAllBytes(output, capture.EncodeToPNG());
            RenderTexture.active = previous; app.Camera.targetTexture = null;
            Destroy(capture); target.Release(); Destroy(target);
        }
    }
}

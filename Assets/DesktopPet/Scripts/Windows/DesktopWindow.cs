using System;
using System.Runtime.InteropServices;
using UnityEngine;
using DesktopPet.UI;
using DesktopPet.Core;

namespace DesktopPet.Windows
{
    public sealed class DesktopWindow : MonoBehaviour
    {
        PetApp app;
        public string Status { get; private set; } = "Editor / mobile: regular window";
        public void Initialize(PetApp owner) { app = owner; }
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
        IntPtr window;
        int oldStyle, oldEx;
        uint previousInput;
        float nextPoll;
        bool transparent;
        bool stylesChanged, quitting;
        [StructLayout(LayoutKind.Sequential)] struct Point { public int x, y; }
        [StructLayout(LayoutKind.Sequential)] struct LastInput { public uint size, time; }
        [DllImport("user32.dll")] static extern IntPtr GetActiveWindow();
        [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
        [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr h, int index);
        [DllImport("user32.dll", SetLastError = true)] static extern int SetWindowLong(IntPtr h, int index, int value);
        [DllImport("user32.dll", SetLastError = true)] static extern bool SetWindowPos(IntPtr h, IntPtr after, int x, int y, int w, int height, uint flags);
        [DllImport("user32.dll", SetLastError = true)] static extern bool SetLayeredWindowAttributes(IntPtr h, uint key, byte alpha, uint flags);
        [DllImport("user32.dll")] static extern bool GetCursorPos(out Point point);
        [DllImport("user32.dll")] static extern bool ScreenToClient(IntPtr h, ref Point point);
        [DllImport("user32.dll")] static extern bool GetLastInputInfo(ref LastInput input);
        System.Collections.IEnumerator Start()
        {
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "--pet-preview") >= 0) { Status = "Window preview (native overlay bypassed)"; yield break; }
            // 仅独立 Windows Player 修改自身窗口，绝不修改 Unity 编辑器窗口。
            yield return null; yield return null;
            try
            {
                window = GetActiveWindow(); if (window == IntPtr.Zero) throw new InvalidOperationException("Player window unavailable");
                Debug.Log("PET_NATIVE_WINDOW_FOUND");
                oldStyle = GetWindowLong(window, -16); oldEx = GetWindowLong(window, -20);
                if (!IsWindowVisible(window)) throw new InvalidOperationException("Hidden player: use visible launch to validate overlay");
                stylesChanged = true;
                SetWindowLong(window, -16, oldStyle & ~0x00CF0000);
                SetWindowLong(window, -20, oldEx | 0x00080000);
                // 色键方案不依赖交换链 alpha，Built-In + D3D11；洋红仅用于透明背景。
                if (!SetLayeredWindowAttributes(window, 0x00FF00FF, 255, 1)) throw new InvalidOperationException("Layered window failed");
                Debug.Log("PET_NATIVE_TRANSPARENCY_CONFIGURED");
                if (!SetWindowPos(window, new IntPtr(-1), 0, 0, Display.main.systemWidth, Display.main.systemHeight, 0x0030)) throw new InvalidOperationException("Topmost failed");
                app.Camera.backgroundColor = Color.magenta; transparent = true; app.PanelOpen = false;
                Status = "Desktop mode | right-click pet: menu | Esc: menu";
                Debug.Log("PET_NATIVE_READY");
            }
            catch (Exception e) { Status = "Desktop fallback: " + e.Message; Restore(); Debug.LogWarning(Status); }
        }
        void Update()
        {
            if (app == null) return;
            if (transparent && GetCursorPos(out Point point) && ScreenToClient(window, ref point))
            {
                var screen = new Vector2(point.x, Screen.height - point.y);
                Vector3 world = app.Camera.ScreenToWorldPoint(screen); world.z = 0;
                var ui = GetComponent<PetInterface>();
                bool hit = app.View.Hit(world) || (ui != null && ui.ContainsScreenPoint(screen));
                int style = GetWindowLong(window, -20);
                int desired = hit ? style & ~0x20 : style | 0x20;
                if (style != desired) SetWindowLong(window, -20, desired);
            }
            if (Time.unscaledTime < nextPoll) return; nextPoll = Time.unscaledTime + .1f;
            if (!app.Pet.Data.activityEnabled || app.Paused) { previousInput = 0; return; }
            // 只读取“最后一次输入事件”的时间戳，无法得到按键、文字或密码。
            var activity = new LastInput { size = (uint)Marshal.SizeOf<LastInput>() };
            if (GetLastInputInfo(ref activity))
            {
                if (previousInput != 0 && previousInput != activity.time) app.Feedback(PetActivity.Typing, .35f);
                previousInput = activity.time;
            }
        }
        void Restore()
        {
            if (window == IntPtr.Zero || !stylesChanged) return;
            SetWindowLong(window, -16, oldStyle); SetWindowLong(window, -20, oldEx);
            SetWindowPos(window, new IntPtr(-2), 80, 80, 960, 720, 0x0020);
            transparent = false; stylesChanged = false; if (app != null) { app.Camera.backgroundColor = new Color(.08f, .12f, .19f); app.PanelOpen = true; }
        }
        void OnApplicationQuit() { quitting = true; }
        void OnDestroy() { if (!quitting) Restore(); }
#endif
    }
}

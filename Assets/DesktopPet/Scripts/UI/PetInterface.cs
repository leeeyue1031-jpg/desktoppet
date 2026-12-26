using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using DesktopPet.Mobile;
using DesktopPet.Core;

namespace DesktopPet.UI
{
    public sealed class PetInterface : MonoBehaviour
    {
        PetApp app;
        Canvas canvas;
        GameObject panel;
        RectTransform panelRect;
        Text stats, status, prompt, score, history;
        InputField input;
        Font font;
        TypingSession session;
        float started, refresh;
        bool timing;
        int lesson;
        string[] lessons = { "Small steps make a happy pet.", "Practice a little every day.", "My pet loves a quiet afternoon." };
        public static bool PointerOverPanel { get; private set; }
        public bool ContainsScreenPoint(Vector2 point) => panel && panel.activeSelf && RectTransformUtility.RectangleContainsScreenPoint(panelRect, point);
        public void Initialize(PetApp owner)
        {
            app = owner; font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            var root = new GameObject("Pet UI", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            root.transform.SetParent(transform); canvas = root.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = root.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(480, 900); scaler.matchWidthOrHeight = .5f;
            var events = new GameObject("Pet EventSystem", typeof(EventSystem), typeof(StandaloneInputModule)); events.transform.SetParent(transform);
            panel = new GameObject("Control panel", typeof(RectTransform), typeof(Image)); panel.transform.SetParent(root.transform, false);
            panelRect = panel.GetComponent<RectTransform>(); panelRect.anchorMin = panelRect.anchorMax = new Vector2(.5f, 0); panelRect.pivot = new Vector2(.5f, 0);
            panelRect.sizeDelta = new Vector2(450, 610); panelRect.anchoredPosition = new Vector2(0, 12);
            panel.GetComponent<Image>().color = new Color(.1f, .16f, .24f, .98f);
            Label("MOMO / little daily companion", 22, 12, 422, 34, 21);
            stats = Label("", 22, 52, 410, 75, 17);
            Button("Feed (2 coins)", 22, 133, 130, () => { if (!app.Paused) app.Message = app.Pet.Feed() ? "Yum!" : "Full or not enough coins"; });
            Button("Pet", 160, 133, 125, app.Interact); Button("Rest", 293, 133, 135, app.Rest);
            Button("Pause / resume", 22, 174, 195, () => app.SetPaused(!app.Paused));
            Button("PC / phone preview", 225, 174, 203, () => app.SetMobile(!app.MobileMode));
            prompt = Label("", 22, 224, 410, 55, 18);
            var field = new GameObject("Practice input", typeof(RectTransform), typeof(Image), typeof(InputField)); field.transform.SetParent(panel.transform, false); Place(field, 22, 282, 406, 44);
            field.GetComponent<Image>().color = new Color(.92f, .95f, 1);
            input = field.GetComponent<InputField>();
            var text = Label("", 10, 5, 386, 34, 18, field.transform); text.color = new Color(.1f, .13f, .2f); input.textComponent = text;
            input.lineType = InputField.LineType.SingleLine; input.characterLimit = 160; input.shouldHideMobileInput = false;
            input.onValueChanged.AddListener(OnInput);
            score = Label("", 22, 332, 410, 30, 15);
            Button("Finish practice", 22, 368, 195, Finish);
            Button("Next text", 225, 368, 203, NewLesson);
            Button("Visit Mochi (local)", 22, 411, 195, () => Visit("demo-mochi"));
            Button("Visit Luna (local)", 225, 411, 203, () => Visit("demo-luna"));
            history = Label("Local simulation - no network", 22, 453, 406, 32, 13);
            if (app.Friends.History.Count > 0)
            {
                var last = app.Friends.History[app.Friends.History.Count - 1];
                history.text = $"LOCAL: last visit {last.friendId.Replace("demo-", "")} | {app.Friends.History.Count} saved visits";
            }
            Button("Input feedback: toggle", 22, 492, 240, () => { app.Pet.Data.activityEnabled = !app.Pet.Data.activityEnabled; app.Saves.Save(app.Pet.Data); });
            Button("Volume", 270, 492, 75, () => { app.Pet.Data.volume = app.Pet.Data.volume >= .9f ? 0 : app.Pet.Data.volume + .2f; });
            Button("Quit", 353, 492, 75, () => { app.Saves.Save(app.Pet.Data); Application.Quit(); });
            status = Label("", 22, 536, 406, 65, 13);
            NewLesson();
        }
        Text Label(string value, float x, float y, float w, float h, int size, Transform parent = null)
        {
            var go = new GameObject("Label", typeof(RectTransform), typeof(Text)); go.transform.SetParent(parent ? parent : panel.transform, false); Place(go, x, y, w, h);
            var t = go.GetComponent<Text>(); t.font = font; t.text = value; t.fontSize = size; t.color = new Color(.88f, .94f, 1); t.raycastTarget = false; return t;
        }
        static void Place(GameObject go, float x, float y, float w, float h)
        { var r = go.GetComponent<RectTransform>(); r.anchorMin = r.anchorMax = new Vector2(0, 1); r.pivot = new Vector2(0, 1); r.anchoredPosition = new Vector2(x, -y); r.sizeDelta = new Vector2(w, h); }
        void Button(string title, float x, float y, float w, UnityEngine.Events.UnityAction action)
        {
            var go = new GameObject(title, typeof(RectTransform), typeof(Image), typeof(Button)); go.transform.SetParent(panel.transform, false); Place(go, x, y, w, 34);
            go.GetComponent<Image>().color = new Color(.2f, .36f, .48f); go.GetComponent<Button>().onClick.AddListener(action);
            var label = Label(title, 3, 3, w - 6, 28, 14, go.transform); label.alignment = TextAnchor.MiddleCenter;
        }
        void NewLesson()
        {
            session = new TypingSession(lessons[lesson++ % lessons.Length]); timing = false; input.text = "";
            prompt.text = "TYPE & GROW\n" + session.Target; score.text = "Accuracy 0% | 0 effective characters";
        }
        void OnInput(string value)
        {
            if (session == null || session.Claimed) return;
            if (!timing && value.Length > 0) { timing = true; started = Time.unscaledTime; }
            session.Score(value, out int correct, out double accuracy);
            score.text = $"Accuracy {accuracy:P0} | {correct} chars | {(timing ? Time.unscaledTime - started : 0):F1}s";
            app.Feedback(PetActivity.Typing, .5f);
        }
        void Finish()
        {
            if (app.Paused) { app.Message = "Resume before claiming practice"; return; }
            if (session.Complete(input.text, app.Pet))
            { app.Message = $"Practice complete in {Time.unscaledTime - started:F1}s. Growth earned!"; app.Feedback(PetActivity.Happy, 2); app.Saves.Save(app.Pet.Data); input.DeactivateInputField(); }
            else app.Message = session.Claimed ? "Already rewarded. Choose Next text." : "Match the entire text to finish.";
        }
        void Visit(string friend)
        {
            app.Friends.LeaveVisit(friend, Guid.NewGuid().ToString("N"), app.Now); app.Saves.Save(app.Pet.Data);
            history.text = $"LOCAL: picnic with {friend.Replace("demo-", "")} | {app.Friends.History.Count} saved visits";
            app.Message = "Friend is offline. Visit recorded on this device only.";
        }
        void Update()
        {
            if (app == null) return;
            panel.SetActive(app.PanelOpen); PointerOverPanel = ContainsScreenPoint(Input.mousePosition);
            // 手机安全区以屏幕像素换算到 Canvas，避开刘海与系统导航区。
            panelRect.anchorMin = panelRect.anchorMax = new Vector2(app.MobileMode ? .5f : 1, 0);
            panelRect.pivot = new Vector2(app.MobileMode ? .5f : 1, 0);
            panelRect.anchoredPosition = new Vector2(app.MobileMode ? 0 : -12, 12 + Screen.safeArea.yMin / canvas.scaleFactor);
            var scaler = canvas.GetComponent<CanvasScaler>(); scaler.matchWidthOrHeight = app.MobileMode ? 0 : 1;
            if (Time.unscaledTime < refresh) return; refresh = Time.unscaledTime + .25f;
            var d = app.Pet.Data;
            stats.text = $"Lv {d.level}  XP {d.experience:F0}/{app.Pet.Rules.baseLevelXp * d.level}  Coins {d.coins:F0}  {app.Pet.Personality}\nFood {d.hunger:F0}  Mood {d.mood:F0}  Energy {d.energy:F0}\n{(app.Paused ? "PAUSED" : app.Pet.Activity.ToString())}  |  {(app.MobileMode ? "Phone practice" : "Desktop companion")}";
            status.text = $"{app.Message}\nInput feedback {(d.activityEnabled ? "ON" : "OFF")} | Volume {d.volume:P0} | {app.Saves.Status}\n{app.Desktop.Status}";
        }
        void OnDestroy() { PointerOverPanel = false; }
    }
}

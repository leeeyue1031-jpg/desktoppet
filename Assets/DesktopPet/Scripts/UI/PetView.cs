using UnityEngine;
using DesktopPet.Core;
using System;
using System.Linq;

namespace DesktopPet.UI
{
    public sealed class PetView : MonoBehaviour
    {
        SpriteRenderer body, leftEye, rightEye, leftPaw, rightPaw;
        Sprite sprite;
        Texture2D texture;
        readonly System.Collections.Generic.List<SpriteRenderer> parts = new System.Collections.Generic.List<SpriteRenderer>();
        SpriteRenderer sleepRenderer;
        Sprite[] sleepFrames = Array.Empty<Sprite>();
        PetActivity activity;
        PetActivity previousActivity;
        SleepVisualPhase sleepPhase;
        float sleepFrameClock;
        int sleepFrameIndex;
        bool sleepVisualVisible;
        const float SleepFrameSeconds = 0.14f;

        enum SleepVisualPhase { None, Preparing, Looping, Waking }

        public PetActivity Activity { get => activity; set => activity = value; }
        public bool SleepAnimationAvailable => sleepFrames.Length == 26;
        public bool IsSleepAnimationVisible => sleepVisualVisible;
        public int SleepFrameIndex => sleepVisualVisible ? sleepFrameIndex : -1;
        SpriteRenderer Part(string name, Vector2 position, Vector2 scale, Color color, int order)
        {
            var go = new GameObject(name); go.transform.SetParent(transform, false);
            go.transform.localPosition = position; go.transform.localScale = scale;
            var renderer = go.AddComponent<SpriteRenderer>(); renderer.sprite = sprite; renderer.color = color; renderer.sortingOrder = order; parts.Add(renderer); return renderer;
        }
        void Awake()
        {
            texture = new Texture2D(64, 64, TextureFormat.RGBA32, false); texture.filterMode = FilterMode.Bilinear;
            for (int y = 0; y < 64; y++) for (int x = 0; x < 64; x++)
            { float d = Vector2.Distance(new Vector2(x + .5f, y + .5f), new Vector2(32, 32)); texture.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01(32 - d))); }
            texture.Apply(); sprite = Sprite.Create(texture, new Rect(0, 0, 64, 64), Vector2.one * .5f, 64);
            Color cream = new Color(1, .79f, .51f); Color dark = new Color(.16f, .13f, .2f);
            Part("Ear L", new Vector2(-.47f, .58f), new Vector2(.44f, .7f), cream, 0);
            Part("Ear R", new Vector2(.47f, .58f), new Vector2(.44f, .7f), cream, 0);
            body = Part("Body", Vector2.zero, new Vector2(1.5f, 1.35f), cream, 1);
            leftEye = Part("Eye L", new Vector2(-.26f, .13f), new Vector2(.12f, .17f), dark, 2);
            rightEye = Part("Eye R", new Vector2(.26f, .13f), new Vector2(.12f, .17f), dark, 2);
            Part("Nose", new Vector2(0, -.04f), new Vector2(.13f, .09f), new Color(.8f, .37f, .39f), 2);
            Part("Cheek L", new Vector2(-.45f, -.06f), new Vector2(.19f, .1f), new Color(1, .49f, .49f), 2);
            Part("Cheek R", new Vector2(.45f, -.06f), new Vector2(.19f, .1f), new Color(1, .49f, .49f), 2);
            leftPaw = Part("Paw L", new Vector2(-.4f, -.6f), new Vector2(.42f, .27f), cream, 3);
            rightPaw = Part("Paw R", new Vector2(.4f, -.6f), new Vector2(.42f, .27f), cream, 3);
            var sleepObject = new GameObject("Sleep Animation");
            sleepObject.transform.SetParent(transform, false);
            sleepRenderer = sleepObject.AddComponent<SpriteRenderer>();
            sleepRenderer.sortingOrder = 10;
            sleepRenderer.enabled = false;
            sleepFrames = Resources.LoadAll<Sprite>("Sleep")
                .OrderBy(frame => ParseFrameNumber(frame.name)).ToArray();
            if (sleepFrames.Length != 26)
            {
                Debug.LogWarning($"Sleep animation expected 26 frames, found {sleepFrames.Length}. Procedural sleep fallback will be used.");
                sleepFrames = Array.Empty<Sprite>();
            }
            previousActivity = activity;
        }

        static int ParseFrameNumber(string value)
        {
            string digits = new string(value.Where(char.IsDigit).ToArray());
            return int.TryParse(digits, out int result) ? result : int.MaxValue;
        }
        public bool Hit(Vector3 world)
        {
            if (sleepVisualVisible)
            {
                Vector2 local = transform.InverseTransformPoint(world);
                return Mathf.Abs(local.x) < 1.1f && local.y > -.65f && local.y < .55f;
            }
            // 与程序生成的圆形 Sprite 对齐，避免透明包围盒挡住桌面操作。
            foreach (var part in parts) { Vector2 local = part.transform.InverseTransformPoint(world); if (local.sqrMagnitude < .25f) return true; }
            return false;
        }
        void Update()
        {
            UpdateSleepAnimation();
            if (sleepVisualVisible) return;

            float t = Time.unscaledTime; bool sleep = Activity == PetActivity.Sleep;
            float bounce = Activity == PetActivity.Happy || Activity == PetActivity.Play ? Mathf.Abs(Mathf.Sin(t * 8)) * .14f : Mathf.Sin(t * 2) * .025f;
            body.transform.localScale = new Vector3(1.5f, (sleep ? 1.05f : 1.35f) + bounce, 1);
            float eyeHeight = sleep || Mathf.Sin(t * .6f) > .995f ? .025f : .17f;
            leftEye.transform.localScale = rightEye.transform.localScale = new Vector3(.12f, eyeHeight, 1);
            float paw = Activity == PetActivity.Typing ? Mathf.Sin(t * 24) * .16f : Activity == PetActivity.Walk ? Mathf.Sin(t * 9) * .08f : 0;
            leftPaw.transform.localPosition = new Vector3(-.4f, -.6f + paw, 0);
            rightPaw.transform.localPosition = new Vector3(.4f, -.6f - paw, 0);
        }

        void UpdateSleepAnimation()
        {
            if (sleepFrames.Length == 0) return;

            if (activity == PetActivity.Sleep && previousActivity != PetActivity.Sleep)
                BeginSleepPhase(SleepVisualPhase.Preparing, 0);
            else if (activity != PetActivity.Sleep && previousActivity == PetActivity.Sleep && sleepPhase != SleepVisualPhase.None)
                BeginSleepPhase(SleepVisualPhase.Waking, 14);

            previousActivity = activity;
            if (sleepPhase == SleepVisualPhase.None) return;

            sleepFrameClock += Time.unscaledDeltaTime;
            while (sleepFrameClock >= SleepFrameSeconds)
            {
                sleepFrameClock -= SleepFrameSeconds;
                AdvanceSleepFrame();
            }
        }

        void BeginSleepPhase(SleepVisualPhase phase, int firstFrame)
        {
            sleepPhase = phase;
            sleepFrameIndex = firstFrame;
            sleepFrameClock = 0;
            SetSleepVisual(true);
            sleepRenderer.sprite = sleepFrames[sleepFrameIndex];
        }

        void AdvanceSleepFrame()
        {
            switch (sleepPhase)
            {
                case SleepVisualPhase.Preparing:
                    if (sleepFrameIndex < 6) sleepFrameIndex++;
                    else { sleepPhase = SleepVisualPhase.Looping; sleepFrameIndex = 7; }
                    break;
                case SleepVisualPhase.Looping:
                    sleepFrameIndex = sleepFrameIndex >= 13 ? 7 : sleepFrameIndex + 1;
                    break;
                case SleepVisualPhase.Waking:
                    if (sleepFrameIndex < 25) sleepFrameIndex++;
                    else { sleepPhase = SleepVisualPhase.None; SetSleepVisual(false); return; }
                    break;
            }
            sleepRenderer.sprite = sleepFrames[sleepFrameIndex];
        }

        void SetSleepVisual(bool visible)
        {
            if (sleepVisualVisible == visible) return;
            sleepVisualVisible = visible;
            sleepRenderer.enabled = visible;
            foreach (var part in parts) part.enabled = !visible;
        }
        void OnDestroy() { if (sprite) Destroy(sprite); if (texture) Destroy(texture); }
    }
}

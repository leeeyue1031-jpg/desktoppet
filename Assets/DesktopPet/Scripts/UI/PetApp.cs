using System;
using UnityEngine;
using DesktopPet.Core;
using DesktopPet.Data;
using DesktopPet.Mobile;

namespace DesktopPet.UI
{
    public sealed class PetApp : MonoBehaviour
    {
        public GrowthConfig config;
        public PetSimulation Pet { get; private set; }
        public PetView View { get; private set; }
        public SaveStore Saves { get; private set; }
        public IFriendService Friends { get; private set; }
        public bool Paused { get; private set; }
        public bool PanelOpen { get; set; } = true;
        public bool MobileMode { get; private set; }
        public Camera Camera { get; private set; }
        public string Message { get; set; }
        public Windows.DesktopWindow Desktop { get; private set; }
        float nextAction, feedbackUntil, nextSave, interactionAt;
        bool dragging, moved;
        Vector3 offset, down;
        int direction = 1;
        AudioSource audioSource;
        AudioClip note;
        public long Now => DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        void Awake()
        {
            Application.targetFrameRate = 30; Application.runInBackground = true;
            MobileMode = Application.isMobilePlatform;
            string saveDirectory = Application.persistentDataPath;
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "--pet-smoke") >= 0)
                saveDirectory = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "momo-smoke-" + Guid.NewGuid().ToString("N"));
#if UNITY_EDITOR
            saveDirectory = Environment.GetEnvironmentVariable("MOMO_TEST_SAVE_PATH") ?? saveDirectory;
#endif
            Saves = new SaveStore(saveDirectory); Pet = new PetSimulation(Saves.Load(), config ? config.rules : new GrowthRules());
            double offline = Pet.SettleOffline(Now);
            Message = "Welcome home! Offline rest: " + (offline / 60).ToString("F0") + " min";
            Friends = new LocalFriendService(Pet.Data);
            var cam = new GameObject("Pet Camera"); Camera = cam.AddComponent<Camera>(); cam.tag = "MainCamera";
            Camera.orthographic = true; Camera.orthographicSize = 5; Camera.transform.position = new Vector3(0, 0, -10);
            Camera.clearFlags = CameraClearFlags.SolidColor; Camera.backgroundColor = new Color(.08f, .12f, .19f);
            cam.AddComponent<AudioListener>();
            View = new GameObject("Momo - procedural pet").AddComponent<PetView>(); View.transform.position = new Vector3(0, MobileMode ? 2.7f : 0, 0);
            Desktop = gameObject.AddComponent<Windows.DesktopWindow>(); Desktop.Initialize(this);
            var ui = gameObject.AddComponent<PetInterface>(); ui.Initialize(this);
            audioSource = gameObject.AddComponent<AudioSource>();
            note = AudioClip.Create("Original interaction tone", 4410, 1, 44100, false);
            float[] samples = new float[4410]; for (int i = 0; i < samples.Length; i++) samples[i] = Mathf.Sin(i * 2 * Mathf.PI * 660 / 44100) * .1f * (1f - (float)i / samples.Length);
            note.SetData(samples, 0); audioSource.clip = note;
            nextSave = Time.unscaledTime + 30;
        }
        public void Feedback(PetActivity activity, float seconds = 1)
        { if (Paused) return; Pet.Activity = activity; feedbackUntil = Time.unscaledTime + seconds; }
        public void Interact()
        {
            if (Paused || Time.unscaledTime < interactionAt) return;
            interactionAt = Time.unscaledTime + 1; Pet.Interact(); Feedback(PetActivity.Happy); audioSource.volume = Pet.Data.volume; audioSource.Play();
        }
        public void SetPaused(bool pause) { Paused = pause; if (pause) Pet.Activity = PetActivity.Idle; }
        public void SetMobile(bool mobile)
        { MobileMode = mobile; View.transform.position = new Vector3(0, mobile ? 2.7f : 0, 0); PanelOpen = true; }
        public void Rest() { if (!Paused) { Feedback(PetActivity.Sleep, 20); Message = "Resting for 20 seconds"; } }
        void Update()
        {
            float now = Time.unscaledTime;
            if (!Paused)
            {
                Pet.Tick(Time.unscaledDeltaTime);
                if (now >= feedbackUntil && now >= nextAction)
                {
                    nextAction = now + UnityEngine.Random.Range(4f, 8f);
                    float choice = UnityEngine.Random.value;
                    // 成长倾向改变自主行为权重，视觉资源以后可按同一性格键替换。
                    Pet.Activity = Pet.Data.energy < 25 || (Pet.Personality == "Dreamer" && choice < .35f)
                        ? PetActivity.Sleep : Pet.Personality == "Friendly" && choice < .45f
                        ? PetActivity.Play : Pet.Personality == "Scholar" && choice < .35f
                        ? PetActivity.Typing : (PetActivity)UnityEngine.Random.Range(0, 4);
                    direction = UnityEngine.Random.value > .5f ? 1 : -1;
                }
                if (Pet.Activity == PetActivity.Walk && !dragging && !MobileMode)
                {
                    View.transform.position += Vector3.right * direction * Time.unscaledDeltaTime * .3f;
                    float edge = Camera.orthographicSize * Camera.aspect - 1;
                    if (Mathf.Abs(View.transform.position.x) > edge) direction *= -1;
                    ClampPet();
                }
            }
            View.Activity = Pet.Activity;
            if (Input.GetKeyDown(KeyCode.Escape)) PanelOpen = !PanelOpen;
            HandlePointer();
            if (now >= nextSave) { Saves.Save(Pet.Data); nextSave = now + 30; }
        }
        void HandlePointer()
        {
            if (MobileMode) return;
            Vector3 world = Camera.ScreenToWorldPoint(Input.mousePosition); world.z = 0;
            if (Input.GetMouseButtonDown(1) && View.Hit(world)) PanelOpen = !PanelOpen;
            if (Input.GetMouseButtonDown(0) && View.Hit(world) && !PetInterface.PointerOverPanel)
            { dragging = true; moved = false; down = world; offset = View.transform.position - world; }
            if (dragging && Input.GetMouseButton(0))
            { moved |= (world - down).sqrMagnitude > .015f; View.transform.position = world + offset; ClampPet(); }
            if (dragging && !Input.GetMouseButton(0)) { dragging = false; if (!moved) Interact(); }
        }
        void ClampPet()
        {
            var p = View.transform.position; float edge = Mathf.Max(.1f, Camera.orthographicSize * Camera.aspect - 1);
            p.x = Mathf.Clamp(p.x, -edge, edge); p.y = Mathf.Clamp(p.y, -3.9f, 3.9f); View.transform.position = p;
        }
        void OnApplicationPause(bool pause) { if (Pet == null) return; if (pause) Saves.Save(Pet.Data); else { Pet.SettleOffline(Now); } }
        void OnApplicationQuit() { if (Pet != null) Saves.Save(Pet.Data); }
        void OnDestroy() { if (note) Destroy(note); }
    }
}

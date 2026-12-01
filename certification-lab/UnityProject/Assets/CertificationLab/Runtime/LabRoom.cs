using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR;

namespace CertificationLab
{
    public sealed class LabRoom : MonoBehaviour
    {
        public enum Room { Gameplay, Art, XR, Industry }
        public Room room;
        public Camera viewpoint;
        public Transform avatar;
        public Rigidbody avatarBody;
        public RoundSettings roundSettings;
        public GameObject objectToInspect;
        public ParticleSystem effect;
        public AudioSource cue;
        public Light keyLight;
        public Shader gradeShader;
        public TextAsset sourceParts;
        public GameObject pickupPrefab;
        public Animator artworkAnimator;
        public UnityEngine.Playables.PlayableDirector sequence;
        public UnityEngine.Events.UnityEvent onPickup = new UnityEngine.Events.UnityEvent();
        static int roomsVisited;
        const string HighScoreKey = "CertificationLab.Score";
        static readonly ProfilerMarker PhysicsStep = new ProfilerMarker("CertificationLab.FixedStep");
        readonly RoundRules round = new RoundRules();
        readonly PartCatalog catalog = new PartCatalog();
        readonly Queue<GameObject> inactive = new Queue<GameObject>();
        readonly List<GameObject> active = new List<GameObject>();
        Vector3 move;
        int selected;
        GameObject held;
        bool busy;
        float progress;
        bool grading;
        Material gradeMaterial;
        string notice = "";
        string partJson;

        void Awake()
        {
            roomsVisited++;
            if (room == Room.Industry && sourceParts != null)
            {
                partJson = sourceParts.text;
                ReadParts();
            }
            if (room == Room.Art)
            {
                var shader = gradeShader;
                if (shader != null) gradeMaterial = new Material(shader);
            }
        }

        void OnDestroy()
        {
            if (gradeMaterial != null) Destroy(gradeMaterial);
        }

        void Update()
        {
            if (avatar == null) return;
            move = ReadMovement();
            if (room != Room.XR) return;
            if (held != null) held.transform.position = viewpoint.transform.position + viewpoint.transform.forward * 1.7f;
        }

        Vector3 ReadMovement()
        {
            if (room == Room.XR)
            {
                var device = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
                if (device.TryGetFeatureValue(CommonUsages.primary2DAxis, out Vector2 axis))
                    return new Vector3(RoundRules.DeadZone(axis.x, .2f), 0, RoundRules.DeadZone(axis.y, .2f));
            }
            return new Vector3(Input.GetAxisRaw("Horizontal"), 0, Input.GetAxisRaw("Vertical"));
        }

        void FixedUpdate()
        {
            if (avatarBody == null || busy) return;
            if (room == Room.Gameplay && round.Phase != RoundPhase.Running) return;
            using (PhysicsStep.Auto())
            {
                float speed = roundSettings != null ? roundSettings.moveSpeed : 4;
                Vector3 displacement = Vector3.ClampMagnitude(move, 1) * (speed * Time.fixedDeltaTime);
                avatarBody.MovePosition(avatarBody.position + displacement);
            }
        }

        void OnGUI()
        {
            var bounds = new Rect(10, 10, Mathf.Max(120, Mathf.Min(560, Screen.width - 20)), Screen.height - 20);
            GUILayout.BeginArea(bounds, GUI.skin.box);
            GUILayout.Label("Unity Certification Lab · " + room + " · session room visits " + roomsVisited);
            if (busy)
            {
                GUILayout.Label("Loading " + (progress * 100).ToString("0") + "%");
            }
            else
            {
                GUILayout.BeginHorizontal();
                foreach (Room destination in Enum.GetValues(typeof(Room)))
                {
                    if (GUILayout.Button(destination.ToString()) && destination != room && !busy)
                        StartCoroutine(OpenRoom(destination));
                }
                GUILayout.EndHorizontal();
                if (room == Room.Gameplay) GameplayControls();
                if (room == Room.Art) ArtControls();
                if (room == Room.XR) XRControls();
                if (room == Room.Industry) IndustryControls();
            }
            GUILayout.Label(notice);
            GUILayout.EndArea();
        }

        IEnumerator OpenRoom(Room destination)
        {
            string scene = "Lab_" + destination;
            if (!Application.CanStreamedLevelBeLoaded(scene))
            {
                notice = "Scene is unavailable. Generate the lab scenes before building.";
                yield break;
            }
            busy = true;
            AsyncOperation loading = SceneManager.LoadSceneAsync(scene);
            if (loading == null)
            {
                busy = false;
                notice = "Scene load could not start.";
                yield break;
            }
            while (!loading.isDone)
            {
                progress = loading.progress;
                yield return null;
            }
        }

        void GameplayControls()
        {
            GUILayout.Label(round.Phase + " · score " + round.Score + " · local best " + PlayerPrefs.GetInt(HighScoreKey));
            GUILayout.Label("Move with WASD or arrows. Touch every target.");
            if (round.Phase == RoundPhase.Ready && GUILayout.Button("Start round"))
            {
                if (avatarBody == null || pickupPrefab == null || roundSettings == null ||
                    roundSettings.spawnPoints == null || roundSettings.spawnPoints.Length == 0)
                {
                    notice = "Assign an avatar, pickup prefab and at least one spawn point.";
                    return;
                }
                if (!round.Start()) return;
                notice = "";
                avatarBody.position = new Vector3(0, .55f, 0);
                foreach (Vector3 position in roundSettings.spawnPoints) Spawn(position);
            }
            if (round.Phase == RoundPhase.Complete && GUILayout.Button("Reset")) round.Reset();
        }

        void Spawn(Vector3 position)
        {
            var token = inactive.Count > 0 ? inactive.Dequeue() : Instantiate(pickupPrefab);
            token.transform.position = position;
            token.GetComponent<LabPickup>().Owner = this;
            active.Add(token);
            token.SetActive(true);
        }

        public void Collect(GameObject token, Rigidbody other)
        {
            if (other != avatarBody || !active.Contains(token) || !round.ScorePoint()) return;
            active.Remove(token);
            token.SetActive(false);
            inactive.Enqueue(token);
            onPickup.Invoke();
            if (active.Count > 0) return;
            round.Finish();
            PlayerPrefs.SetInt(HighScoreKey, Mathf.Max(round.Score, PlayerPrefs.GetInt(HighScoreKey)));
            PlayerPrefs.Save();
        }

        void ArtControls()
        {
            if (GUILayout.Button("Switch perspective / orthographic")) viewpoint.orthographic = !viewpoint.orthographic;
            if (GUILayout.Button("Switch key light")) keyLight.enabled = !keyLight.enabled;
            if (GUILayout.Button("Toggle grade comparison")) grading = !grading;
            if (GUILayout.Button("Play particle and audio cue")) { effect.Play(true); cue.Play(); }
            if (GUILayout.Button("Play camera Timeline")) { sequence.time = 0; sequence.Play(); }
            if (artworkAnimator != null) artworkAnimator.SetFloat("Speed", GUILayout.HorizontalSlider(artworkAnimator.GetFloat("Speed"), 0, 1));
            GUILayout.Label("Compare the LOD, animation and materials in the Inspector and Game view.");
        }

        // Built-in pipeline image effect. The generated scenes specify no SRP asset.
        public void RenderGrade(RenderTexture source, RenderTexture destination)
        {
            if (grading && gradeMaterial != null) Graphics.Blit(source, destination, gradeMaterial);
            else Graphics.Blit(source, destination);
        }

        void XRControls()
        {
            var head = InputDevices.GetDeviceAtXRNode(XRNode.Head);
            bool tracked = head.TryGetFeatureValue(CommonUsages.isTracked, out bool isTracked) && isTracked;
            GUILayout.Label(tracked ? "XR head tracking detected" : "Desktop interaction mode. Headset runtime requires platform setup.");
            if (GUILayout.Button("Move to marked safe location")) avatarBody.position = new Vector3(2, .55f, 2);
            if (GUILayout.Button("Snap turn 30°")) viewpoint.transform.RotateAround(avatar.position, Vector3.up, 30);
            if (GUILayout.Button(held != null ? "Release prop" : "Grab prop"))
            {
                if (held != null)
                {
                    held.GetComponent<Rigidbody>().isKinematic = false;
                    held = null;
                }
                else
                {
                    held = objectToInspect;
                    held.GetComponent<Rigidbody>().isKinematic = true;
                }
            }
            if (GUILayout.Button("Play spatial cue")) cue.Play();
        }

        void ReadParts()
        {
            try
            {
                catalog.Replace(JsonUtility.FromJson<PartDocument>(partJson));
                string previous = PlayerPrefs.GetString("CertificationLab.Part", "");
                selected = 0;
                for (int i = 0; i < catalog.Entries.Count; i++) if (catalog.Entries[i].id == previous) selected = i;
                ApplyPart();
                notice = "Catalog accepted.";
            }
            catch (ArgumentException ex) { notice = ex.Message; }
        }

        void ApplyPart()
        {
            if (catalog.Entries.Count == 0) return;
            var part = catalog.Entries[selected];
            var renderer = objectToInspect.GetComponent<Renderer>();
            var values = new MaterialPropertyBlock();
            renderer.GetPropertyBlock(values);
            values.SetColor("_Color", Color.HSVToRGB(.55f + (selected % 7) * .05f, .6f, .95f));
            renderer.SetPropertyBlock(values);
            objectToInspect.transform.localScale = Vector3.one * Mathf.Clamp(Mathf.Pow(part.massKg, 1f / 3f), .5f, 2f);
        }

        void IndustryControls()
        {
            if (catalog.Entries.Count > 0)
            {
                int choice = GUILayout.SelectionGrid(selected, new List<Part>(catalog.Entries).ConvertAll(p => p.id).ToArray(), 3);
                if (choice != selected)
                {
                    selected = choice;
                    ApplyPart();
                    PlayerPrefs.SetString("CertificationLab.Part", catalog.Entries[selected].id);
                    PlayerPrefs.Save();
                }
                GUILayout.Label(catalog.Entries[selected].Display);
            }
            partJson = GUILayout.TextArea(partJson ?? "");
            if (GUILayout.Button("Validate and apply catalog")) ReadParts();
            if (GUILayout.Button("Rotate inspected part")) objectToInspect.transform.Rotate(0, 30, 0);
        }
    }
}

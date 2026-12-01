using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using UnityEngine.Timeline;
using UnityEngine.UI;

namespace CertificationLab
{
    public static class CertificationWorkshop
    {
        const string Root = "Assets/CertificationLabGenerated";
        static string At(string file) => Root + "/" + file;
        static Material blue;
        static Material orange;
        static Material floor;
        static AudioClip pulse;
        static GameObject token;
        static GameObject variant;
        static Sprite icon;
        static RuntimeAnimatorController controller;
        static TextAsset parts;

        [MenuItem("Certification Lab/Generate practice scenes")]
        public static void Generate()
        {
            if (AssetDatabase.IsValidFolder(Root)) throw new InvalidOperationException("Generated assets already exist. Use a fresh copy to regenerate.");
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            AssetDatabase.CreateFolder("Assets", "CertificationLabGenerated");
            var shader = Shader.Find("Standard");
            if (UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline != null || shader == null) throw new InvalidOperationException("Use a Built-in Render Pipeline Unity project.");
            blue = CreateMaterial("Blue", shader, new Color(.08f, .65f, .9f), .45f);
            orange = CreateMaterial("Orange", shader, new Color(1, .35f, .08f), .24f);
            floor = CreateMaterial("Floor", shader, new Color(.13f, .17f, .22f), .15f);
            pulse = CreatePulse();
            icon = CreateIcon();
            controller = CreateAnimator();
            parts = ImportFixtures();

            var paths = new System.Collections.Generic.List<string>();
            foreach (LabRoom.Room room in Enum.GetValues(typeof(LabRoom.Room)))
            {
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                if (type == LabRoom.Room.Gameplay) CreatePrefabs();
                Populate(room);
                string path = At("Lab_" + room + ".unity");
                if (!EditorSceneManager.SaveScene(scene, path)) throw new InvalidOperationException("Could not save " + path);
                paths.Add(path);
            }
            var previous = EditorBuildSettings.scenes.Where(s => !paths.Contains(s.path)).ToArray();
            EditorBuildSettings.scenes = paths.Select(p => new EditorBuildSettingsScene(p, true)).Concat(previous).ToArray();
            AssetDatabase.SaveAssets();
            EditorSceneManager.OpenScene(paths[0], OpenSceneMode.Single);
            Debug.Log("Certification Lab generated four scenes and registered their build paths.");
        }

        static Material CreateMaterial(string name, Shader shader, Color color, float smoothness)
        {
            var material = new Material(shader) { color = color };
            material.SetFloat("_Glossiness", smoothness);
            AssetDatabase.CreateAsset(material, At(name + ".mat"));
            return material;
        }

        static GameObject Shape(string name, PrimitiveType type, Vector3 position, Vector3 scale, Material material)
        {
            var obj = GameObject.CreatePrimitive(type);
            obj.name = name;
            obj.transform.position = position;
            obj.transform.localScale = scale;
            obj.GetComponent<Renderer>().sharedMaterial = material;
            return obj;
        }

        static void CreatePrefabs()
        {
            var source = Shape("Pickup", PrimitiveType.Sphere, Vector3.zero, Vector3.one * .75f, blue);
            source.GetComponent<Collider>().isTrigger = true;
            source.AddComponent<LabPickup>();
            token = PrefabUtility.SaveAsPrefabAsset(source, At("Pickup.prefab"));
            UnityEngine.Object.DestroyImmediate(source);

            var instance = (GameObject)PrefabUtility.InstantiatePrefab(token);
            instance.GetComponent<Renderer>().sharedMaterial = orange;
            PrefabUtility.RecordPrefabInstancePropertyModifications(instance.GetComponent<Renderer>());
            variant = PrefabUtility.SaveAsPrefabAsset(instance, At("PickupOrange.prefab"));
            UnityEngine.Object.DestroyImmediate(instance);

            var group = new GameObject("NestedAsset");
            var nested = (GameObject)PrefabUtility.InstantiatePrefab(variant);
            nested.transform.SetParent(group.transform, false);
            PrefabUtility.SaveAsPrefabAsset(group, At("NestedAsset.prefab"));
            UnityEngine.Object.DestroyImmediate(group);
        }

        static void Populate(LabRoom.Room type)
        {
            var lab = new GameObject("Lab runtime").AddComponent<LabRoom>();
            lab.room = type;
            var camera = new GameObject("View camera").AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(.05f,.08f,.13f);
            camera.transform.position = new Vector3(7, 7, -8);
            camera.transform.LookAt(new Vector3(0, .7f, 2));
            camera.orthographicSize = 6;
            camera.nearClipPlane = .08f;
            camera.gameObject.AddComponent<AudioListener>();
            lab.viewpoint = camera;
            var main = new GameObject("Directional key light").AddComponent<Light>();
            main.type = LightType.Directional;
            main.lightmapBakeType = LightmapBakeType.Realtime;
            main.transform.rotation = Quaternion.Euler(45, -30, 0);
            main.intensity = 1.2f;
            main.shadows = LightShadows.Soft;
            lab.keyLight = main;
            var sound = new GameObject("Audio cue").AddComponent<AudioSource>();
            sound.transform.position = new Vector3(1, 1.5f, 3);
            sound.clip = pulse;
            sound.playOnAwake = false;
            sound.spatialBlend = type == LabRoom.Room.XR ? 1 : 0;
            sound.minDistance = .8f;
            sound.maxDistance = 12;
            lab.cue = sound;
            Shape("Workshop ground", PrimitiveType.Cube, new Vector3(0,-.15f,2), new Vector3(12,.3f,12), floor);
            Shape("Back wall", PrimitiveType.Cube, new Vector3(0,1.5f,7), new Vector3(12,3,.25f), floor);
            if (type == LabRoom.Room.Gameplay || type == LabRoom.Room.XR)
            {
                var player = Shape("Practice avatar", PrimitiveType.Capsule, new Vector3(0,.55f,0),
                    new Vector3(.55f,.55f,.55f), blue);
                lab.avatar = player.transform;
                lab.avatarBody = player.AddComponent<Rigidbody>();
                lab.avatarBody.isKinematic = true;
                lab.avatarBody.interpolation = RigidbodyInterpolation.Interpolate;
                lab.avatarBody.constraints = RigidbodyConstraints.FreezeRotation;
            }
            if (type == LabRoom.Room.Gameplay)
            {
                lab.pickupPrefab = token;
                lab.roundSettings = RoundSettings.CreateDefault();
                AssetDatabase.CreateAsset(lab.roundSettings, At("PracticeRound.asset"));
                UnityEditor.Events.UnityEventTools.AddPersistentListener(lab.onPickup, sound.Play);
            }
            if (type == LabRoom.Room.Art) AddArt(lab);
            if (type == LabRoom.Room.XR)
            {
                lab.objectToInspect = Shape("Practice grab prop", PrimitiveType.Cube, new Vector3(0,1,2), Vector3.one * .75f, orange);
                lab.objectToInspect.AddComponent<Rigidbody>();
                Shape("Marked teleport pad", PrimitiveType.Cylinder, new Vector3(2,.06f,2), new Vector3(1,.05f,1), blue);
                AddWorldUi(lab);
            }
            if (type == LabRoom.Room.Industry)
            {
                var imported = AssetDatabase.LoadAssetAtPath<GameObject>(At("Mount.obj"));
                if (imported == null) throw new InvalidOperationException("Practice OBJ did not import.");
                var part = (GameObject)PrefabUtility.InstantiatePrefab(imported);
                part.transform.position = new Vector3(0,1.2f,2);
                lab.objectToInspect = part.GetComponentInChildren<MeshRenderer>().gameObject;
                lab.objectToInspect.GetComponent<Renderer>().sharedMaterial = blue;
                lab.sourceParts = parts;
            }
        }

        static void AddArt(LabRoom lab)
        {
            var grouping = new GameObject("Distance detail");
            grouping.transform.position = new Vector3(-2, 1.2f, 2);
            var high = Shape("Detailed silhouette", PrimitiveType.Sphere, grouping.transform.position, Vector3.one * 1.4f, blue);
            var low = Shape("Simplified silhouette", PrimitiveType.Cube, grouping.transform.position, Vector3.one * 1.4f, blue);
            high.transform.SetParent(grouping.transform, true);
            low.transform.SetParent(grouping.transform, true);
            var lod = grouping.AddComponent<LODGroup>();
            lod.SetLODs(new[] { new LOD(.24f,new Renderer[]{high.GetComponent<Renderer>()}),
                new LOD(.04f,new Renderer[]{low.GetComponent<Renderer>()}) });
            lod.RecalculateBounds();

            var display = Shape("Animated display", PrimitiveType.Cube, new Vector3(1, 1.3f, 2), Vector3.one, orange);
            lab.artworkAnimator = display.AddComponent<Animator>();
            lab.artworkAnimator.runtimeAnimatorController = controller;

            lab.effect = new GameObject("Budgeted particles").AddComponent<ParticleSystem>();
            lab.effect.transform.position = new Vector3(3, .8f, 3);
            var system = lab.effect.main;
            system.playOnAwake = false;
            system.loop = false;
            system.duration = 2;
            system.maxParticles = 128;
            system.startLifetime = .65f;
            system.startSize = .08f;
            system.startSpeed = 2f;
            system.startColor = new Color(.5f,.85f,1);
            var renderer = lab.effect.GetComponent<ParticleSystemRenderer>();
            var particleShader = Shader.Find("Particles/Standard Unlit");
            if (particleShader != null)
            {
                var particleMaterial = new Material(particleShader);
                AssetDatabase.CreateAsset(particleMaterial, At("Particles.mat"));
                renderer.sharedMaterial = particleMaterial;
            }
            var emission = lab.effect.emission;
            emission.rateOverTime = 45;
            lab.viewpoint.gameObject.AddComponent<LabGradeCamera>().room = lab;
            lab.gradeShader = Shader.Find("Hidden/CertificationLab/Grade");
            lab.sequence = CreateTimeline(lab.viewpoint);

            var terrain = new TerrainData { heightmapResolution = 33, size = new Vector3(5,2,6) };
            var heights = new float[33,33];
            for (int z = 0; z < 33; z++) for (int x = 0; x < 33; x++)
                heights[z,x] = Mathf.Sin(x * .09f) * Mathf.Sin(z * .09f) * .35f;
            terrain.SetHeights(0, 0, heights);
            AssetDatabase.CreateAsset(terrain, At("PracticeTerrain.asset"));
            Terrain.CreateTerrainGameObject(terrain).transform.position = new Vector3(5,0,1);

            var grid = new GameObject("Sprite tile grid", typeof(Grid));
            grid.transform.position = new Vector3(-3,.01f,-3);
            grid.transform.rotation = Quaternion.Euler(90,0,0);
            var mapObject = new GameObject("Tilemap", typeof(Tilemap), typeof(TilemapRenderer));
            mapObject.transform.SetParent(grid.transform, false);
            var tile = ScriptableObject.CreateInstance<Tile>();
            tile.sprite = icon;
            tile.color = new Color(.70f,.92f,1);
            AssetDatabase.CreateAsset(tile, At("FloorTile.asset"));
            var map = mapObject.GetComponent<Tilemap>();
            for (int x = 0; x < 4; x++) for (int y = 0; y < 2; y++)
                if ((x+y)%2 == 0) map.SetTile(new Vector3Int(x,y,0),tile);
            var fill = new GameObject("Point fill / baking comparison").AddComponent<Light>();
            fill.type = LightType.Point;
            fill.range = 5;
            fill.intensity = 1.3f;
            fill.transform.position = new Vector3(1, 2.2f, 3);
            var probes = new GameObject("Probe grid").AddComponent<LightProbeGroup>();
            probes.probePositions = new[] {
                new Vector3(-3, .3f, 0), new Vector3(3,.3f,0), new Vector3(-3,.3f,5), new Vector3(3,.3f,5),
                new Vector3(-3,2.5f,0), new Vector3(3,2.5f,0), new Vector3(-3,2.5f,5), new Vector3(3,2.5f,5) };
            var reflection = new GameObject("Baked reflection comparison").AddComponent<ReflectionProbe>();
            reflection.transform.position = new Vector3(0, 1.5f, 2);
            reflection.size = new Vector3(8, 4, 8);
            reflection.mode = UnityEngine.Rendering.ReflectionProbeMode.Baked;
        }

        static AudioClip CreatePulse()
        {
            const int rate = 22050;
            const int frames = 3308;
            using (var writer = new BinaryWriter(File.Create(At("Cue.wav"))))
            {
                writer.Write(new byte[]{82,73,70,70}); writer.Write(36 + frames * 2);
                writer.Write(new byte[]{87,65,86,69,102,109,116,32});
                writer.Write(16); writer.Write((short)1); writer.Write((short)1);
                writer.Write(rate); writer.Write(rate * 2); writer.Write((short)2); writer.Write((short)16);
                writer.Write(new byte[]{100,97,116,97}); writer.Write(frames * 2);
                for (int i = 0; i < frames; i++)
                {
                    double envelope = Math.Min(1,i/100.0) * Math.Pow(1-i/(double)frames,2);
                    writer.Write((short)(10000 * envelope * Math.Sin(i * (2 * Math.PI * 520 / rate))));
                }
            }
            var path = At("Cue.wav");
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            var importer = (AudioImporter)AssetImporter.GetAtPath(path);
            importer.forceToMono = true;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<AudioClip>(path);
        }

        static Sprite CreateIcon()
        {
            var image = new Texture2D(32,32,TextureFormat.RGBA32,false);
            for (int y = 0; y < 32; y++) for (int x = 0; x < 32; x++)
            {
                bool border = x < 4 || x > 27 || y < 4 || y > 27;
                image.SetPixel(x,y,border ? new Color(.12f,.58f,.8f) : new Color(.05f,.12f,.24f,1));
            }
            image.Apply();
            string path = At("ControlPanel.png");
            File.WriteAllBytes(path,image.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(image);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spriteBorder = new Vector4(4,4,4,4);
            importer.mipmapEnabled = false;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        static TextAsset ImportFixtures()
        {
            string obj = At("Mount.obj");
            File.WriteAllText(obj, "o Mount\nv -0.5 0 -0.5\nv 0.5 0 -0.5\nv 0.5 0 0.5\nv -0.5 0 0.5\nv 0 1 0\nf 1 2 5\nf 2 3 5\nf 3 4 5\nf 4 1 5\nf 4 3 2 1\n");
            AssetDatabase.ImportAsset(obj, ImportAssetOptions.ForceSynchronousImport);
            var importer = (ModelImporter)AssetImporter.GetAtPath(obj);
            importer.globalScale = 1;
            importer.isReadable = false;
            importer.meshCompression = ModelImporterMeshCompression.Low;
            importer.SaveAndReimport();
            string data = At("parts.json");
            File.WriteAllText(data, "{\"parts\":[{\"id\":\"A-01\",\"label\":\"Mount\",\"massKg\":1.2},{\"id\":\"B-02\",\"label\":\"Cover\",\"massKg\":0.4}]}");
            AssetDatabase.ImportAsset(data, ImportAssetOptions.ForceSynchronousImport);
            return AssetDatabase.LoadAssetAtPath<TextAsset>(data);
        }

        static RuntimeAnimatorController CreateAnimator()
        {
            var idle = CreateClip("Idle", "localPosition.y", 1.3f, 1.35f);
            var move = CreateClip("Motion", "localPosition.y", 1.3f, 2.2f);
            var asset = AnimatorController.CreateAnimatorControllerAtPath(At("Display.controller"));
            asset.AddParameter("Speed", AnimatorControllerParameterType.Float);
            var machine = asset.layers[0].stateMachine;
            var node = machine.AddState("Blend");
            machine.defaultState = node;
            var blend = new BlendTree { name = "Motion by speed", blendType = BlendTreeType.Simple1D,
                blendParameter = "Speed", useAutomaticThresholds = false };
            AssetDatabase.AddObjectToAsset(blend, asset);
            blend.AddChild(idle, 0);
            blend.AddChild(move, 1);
            node.motion = blend;
            var rest = machine.AddState("Idle");
            rest.motion = idle;
            var start = rest.AddTransition(node);
            start.hasExitTime = false;
            start.AddCondition(AnimatorConditionMode.Greater,.1f,"Speed");
            var stop = node.AddTransition(rest);
            stop.hasExitTime = false;
            stop.AddCondition(AnimatorConditionMode.Less,.05f,"Speed");
            return asset;
        }

        static AnimationClip CreateClip(string name, string path, float start, float middle)
        {
            var clip = new AnimationClip { name = name };
            var curve = new AnimationCurve(new Keyframe(0,start),new Keyframe(1.5f,middle),new Keyframe(3,start));
            clip.SetCurve("",typeof(Transform),path,curve);
            var settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = name != "CameraDolly";
            AnimationUtility.SetAnimationClipSettings(clip,settings);
            AssetDatabase.CreateAsset(clip,At(name + ".anim"));
            return clip;
        }

        static PlayableDirector CreateTimeline(Camera camera)
        {
            var target = camera.gameObject.AddComponent<Animator>();
            var clip = CreateClip("CameraDolly","localPosition.x",camera.transform.localPosition.x,4.5f);
            var timeline = ScriptableObject.CreateInstance<TimelineAsset>();
            AssetDatabase.CreateAsset(timeline,At("CameraSequence.playable"));
            var track = timeline.CreateTrack<AnimationTrack>(null,"Camera dolly");
            track.trackOffset = TrackOffset.ApplySceneOffsets;
            var entry = track.CreateClip(clip);
            entry.start = 0;
            entry.duration = 3;
            var director = new GameObject("Camera Timeline").AddComponent<PlayableDirector>();
            director.playableAsset = timeline;
            director.playOnAwake = false;
            director.extrapolationMode = DirectorWrapMode.None;
            director.SetGenericBinding(track,target);
            return director;
        }

        static void AddWorldUi(LabRoom room)
        {
            new GameObject("Desktop UI input", typeof(EventSystem), typeof(StandaloneInputModule));
            var canvas = new GameObject("World canvas",typeof(RectTransform),typeof(Canvas),typeof(GraphicRaycaster));
            canvas.GetComponent<Canvas>().renderMode = RenderMode.WorldSpace;
            canvas.GetComponent<Canvas>().worldCamera = room.viewpoint;
            canvas.transform.position = new Vector3(0,2.1f,4);
            canvas.transform.rotation = room.viewpoint.transform.rotation;
            canvas.transform.localScale = Vector3.one * .01f;
            canvas.GetComponent<RectTransform>().sizeDelta = new Vector2(200,60);
            var prop = new GameObject("Cue control",typeof(RectTransform),typeof(CanvasRenderer),typeof(Image),typeof(Button));
            prop.transform.SetParent(canvas.transform,false);
            var rect = prop.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0,0);
            rect.anchorMax = new Vector2(1,1);
            rect.offsetMin = Vector2.zero; rect.offsetMax = Vector2.zero;
            var image = prop.GetComponent<Image>();
            image.sprite = icon;
            image.type = Image.Type.Sliced;
            prop.GetComponent<Button>().targetGraphic = image;
            UnityEditor.Events.UnityEventTools.AddPersistentListener(prop.GetComponent<Button>().onClick,room.cue.Play);
            var caption = new GameObject("Label",typeof(RectTransform),typeof(CanvasRenderer),typeof(Text));
            caption.transform.SetParent(prop.transform,false);
            var captionRect = caption.GetComponent<RectTransform>();
            captionRect.anchorMin = Vector2.zero; captionRect.anchorMax = Vector2.one;
            captionRect.offsetMin = Vector2.zero; captionRect.offsetMax = Vector2.zero;
            var text = caption.GetComponent<Text>();
            text.text = "Play spatial cue";
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.color = Color.white;
            text.alignment = TextAnchor.MiddleCenter;
            text.raycastTarget = false;
        }

        [MenuItem("Certification Lab/Build active target")]
        public static void Build()
        {
            var scenes = EditorBuildSettings.scenes.Where(s => s.enabled && s.path.StartsWith(Root + "/")).Select(s => s.path).ToArray();
            if (scenes.Length != 4) throw new InvalidOperationException("Generate all four scenes first.");
            var target = EditorUserBuildSettings.activeBuildTarget;
            string filename;
            switch (target)
            {
                case BuildTarget.WebGL: filename = "Web"; break;
                case BuildTarget.StandaloneWindows64: filename = "Lab.exe"; break;
                case BuildTarget.StandaloneOSX: filename = "Lab.app"; break;
                case BuildTarget.StandaloneLinux64: filename = "Lab.x86_64"; break;
                case BuildTarget.Android: filename = "Lab.apk"; break;
                default: throw new InvalidOperationException("Use WebGL, a desktop target, or Android.");
            }
            string dir = Path.GetFullPath("Builds/" + target);
            Directory.CreateDirectory(dir);
            var options = new BuildPlayerOptions { scenes=scenes, locationPathName=Path.Combine(dir,filename),
                target=target, options=BuildOptions.Development };
            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
                throw new InvalidOperationException("Unity build " + report.summary.result);
            File.WriteAllText(Path.Combine(dir,"build-receipt.json"),JsonUtility.ToJson(new BuildReceipt {
                editor=Application.unityVersion, target=target.ToString(), bytes=report.summary.totalSize.ToString(),
                artifact=filename, smokeTest="PENDING_TARGET_PLAYTEST"
            },true));
        }

        [Serializable]
        sealed class BuildReceipt { public string editor, target, bytes, artifact, smokeTest; }
    }
}

using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace CertificationLab
{
    public static class WorkshopChecks
    {
        [MenuItem("Certification Lab/Verify generated assets and logic")]
        public static void Verify()
        {
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            CheckRules();
            CheckCatalog();
            CheckGeneratedAssets();
            Debug.Log("Certification Lab validation passed: round rules, import rollback, prefab inheritance and scene bindings. Run Play Mode and target build checks separately.");
        }

        static void Expect(bool result, string detail)
        {
            if (!result) throw new InvalidOperationException(detail);
        }

        static void CheckRules()
        {
            var rules = new RoundRules();
            int notifications = 0;
            rules.Changed += () => notifications++;
            Expect(!rules.ScorePoint(), "Ready state accepted a point.");
            Expect(rules.Start() && !rules.Start(), "Repeated start was not rejected.");
            Expect(rules.ScorePoint() && rules.Finish(), "Round did not finish.");
            Expect(!rules.ScorePoint() && rules.Score == 1, "Finished round score changed.");
            Expect(rules.Reset() && rules.Score == 0 && notifications == 4, "Reset or callback count is incorrect.");
            Expect(RoundRules.DeadZone(.19f,.2f) == 0 && RoundRules.DeadZone(-1,.2f) == -1, "Dead zone endpoints failed.");
        }

        static void CheckCatalog()
        {
            var catalog = new PartCatalog();
            var part = new Part { id = "A", label = "Mount", massKg = 1 };
            catalog.Replace(new PartDocument { parts = new[] { part } });
            part.label = "Mutated input";
            Expect(catalog.Entries[0].label == "Mount", "Catalog retained a mutable input reference.");
            try
            {
                catalog.Replace(new PartDocument { parts = new[] { part, part } });
                throw new InvalidOperationException("Duplicate part ID was accepted.");
            }
            catch (ArgumentException)
            {
                Expect(catalog.Entries[0].label == "Mount", "Rejected import replaced valid data.");
            }
        }

        static void CheckGeneratedAssets()
        {
            const string root = "Assets/CertificationLabGenerated/";
            Expect(PrefabUtility.GetPrefabAssetType(AssetDatabase.LoadAssetAtPath<GameObject>(root + "PickupOrange.prefab"))
                   == PrefabAssetType.Variant, "Pickup variant is missing.");
            var prior = EditorSceneManager.GetSceneManagerSetup();
            try
            {
                foreach (LabRoom.Room id in Enum.GetValues(typeof(LabRoom.Room)))
                {
                    var scene = EditorSceneManager.OpenScene(root + "Lab_" + id + ".unity", OpenSceneMode.Single);
                    var room = scene.GetRootGameObjects().Select(rootObject => rootObject.GetComponent<LabRoom>())
                        .Single(component => component != null);
                    Expect(room.room == id && room.viewpoint != null && room.cue != null, $"{id} bindings are incomplete.");
                    if (id == LabRoom.Room.Gameplay) Expect(room.pickupPrefab != null && room.avatarBody != null && room.roundSettings != null && room.roundSettings.spawnPoints.Length == 3, "Gameplay assembly is incomplete.");
                    if (id == LabRoom.Room.Art) Expect(room.sequence != null && room.gradeShader != null && room.artworkAnimator != null, "Art assembly is incomplete.");
                    if (id == LabRoom.Room.XR) Expect(room.objectToInspect != null && room.avatarBody != null, "XR desktop exercise is incomplete.");
                    if (id == LabRoom.Room.Industry) Expect(room.sourceParts != null && room.objectToInspect != null, "Industry assembly is incomplete.");
                }
            }
            finally
            {
                if (prior.Length > 0 && prior.All(scene => !string.IsNullOrEmpty(scene.path)))
                    EditorSceneManager.RestoreSceneManagerSetup(prior);
            }
        }
    }
}

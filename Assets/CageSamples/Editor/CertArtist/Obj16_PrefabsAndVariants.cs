// UCU Artist objective 1.6 — Create, modify and utilize Prefabs. Also covers Prefab Variants (adjacent, useful).
// Status: NOT_RUN. Editor-only menu. Has not been compiled in a Unity Editor.
#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace CageSamples.CertArtist
{
    // Builds a base greybox prefab from a Cube, then a Prefab Variant that overrides the scale
    // and adds a Point light. Variants keep the base link: a change on the base prefab flows
    // to the variant unless that property was overridden.
    public static class Obj16_PrefabsAndVariants
    {
        const string Folder = "Assets/CageSamples/CertArtist/Generated";

        [MenuItem("CAGE/Cert Artist/1.6 Create Prefab And Variant")]
        static void Create()
        {
            EnsureFolder(Folder);
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = "CertArtist_Crate";
            go.transform.position = Vector3.zero;
            var basePath = Folder + "/CertArtist_Crate.prefab";
            var basePrefab = PrefabUtility.SaveAsPrefabAsset(go, basePath);
            Object.DestroyImmediate(go);

            var variantPath = Folder + "/CertArtist_Crate_LitVariant.prefab";
            var variantAsset = PrefabUtility.CreateVariant(basePrefab, variantPath);
            var variantRoot = (GameObject)PrefabUtility.InstantiatePrefab(variantAsset);
            variantRoot.name = "CertArtist_Crate_LitVariant";
            variantRoot.transform.localScale = new Vector3(1f, 2f, 1f); // override
            var lightGo = new GameObject("Accent");
            lightGo.transform.SetParent(variantRoot.transform, false);
            lightGo.transform.localPosition = new Vector3(0f, 1.2f, 0f);
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Point;
            light.range = 4f;
            PrefabUtility.ApplyPrefabInstance(variantRoot, InteractionMode.AutomatedAction);
            Object.DestroyImmediate(variantRoot);

            Debug.Log($"1.6 wrote base prefab {basePath} and variant {variantPath}. Instantiate the variant into a scene to utilize it; edit the base to see which properties still inherit.");
        }

        static void EnsureFolder(string path)
        {
            var parts = path.Split('/');
            var cur = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                var next = cur + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next)) AssetDatabase.CreateFolder(cur, parts[i]);
                cur = next;
            }
        }
    }
}
#endif

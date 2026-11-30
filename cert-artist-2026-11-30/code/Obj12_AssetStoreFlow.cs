// UCU Artist objective 1.2 (deeper drill) — Official Package Manager > My Assets flow, then configure.
// Status: NOT_RUN. Editor-only. Does not download, purchase, or sign in.
// Official: https://docs.unity3d.com/6000.2/Documentation/Manual/upm-ui-import.html
#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace CageSamples.CertArtist
{
    // Logs the official free Editor path for a .unitypackage already in My Assets, then audits
    // a selected imported folder for the configure work (scale, magenta shaders, textures).
    public static class Obj12_AssetStoreFlow
    {
        [MenuItem("CAGE/Cert Artist/1.2 Drill Asset Store Flow And Audit")]
        static void Run()
        {
            Debug.Log(
                "1.2 official flow (do this in the Editor while signed into your own Unity ID — CAGE will not sign in):\n" +
                "1. Window > Package Manager, context = My Assets (packages acquired with that Unity ID).\n" +
                "2. Select the package. Download if needed, then Import #.# to project.\n" +
                "3. In the Import window, clear items you do not want, then Import. Files land under Assets/.\n" +
                "4. Complete-project packages can override Project Settings; the dialog offers Import or Switch Project (a temporary project).\n" +
                "5. UPM-format Asset Store packages use a different install path than .unitypackage.\n" +
                "6. After import: check Model Importer scale and materials (1.1), extract textures if they stayed embedded, and fix magenta materials (shader / pipeline mismatch, 3.1 and 3.4).");

            var path = AssetDatabase.GetAssetPath(Selection.activeObject);
            if (string.IsNullOrEmpty(path) || !AssetDatabase.IsValidFolder(path))
            {
                Debug.LogWarning("Optional: select an already-imported Assets folder to audit. Nothing was downloaded.");
                return;
            }

            int models = 0, magenta = 0, textures = 0, mats = 0;
            foreach (var guid in AssetDatabase.FindAssets("t:Object", new[] { path }))
            {
                var p = AssetDatabase.GUIDToAssetPath(guid);
                var importer = AssetImporter.GetAtPath(p);
                if (importer is ModelImporter) models++;
                if (importer is TextureImporter) textures++;
                var mat = AssetDatabase.LoadAssetAtPath<Material>(p);
                if (mat)
                {
                    mats++;
                    if (mat.shader == null || mat.shader.name == "Hidden/InternalErrorShader") magenta++;
                }
            }
            Debug.Log("1.2 audit of " + path + ": models=" + models + ", textures=" + textures + ", materials=" + mats + ", magenta-or-missing-shader=" + magenta + ". If magenta > 0, the package likely targeted a different render pipeline.");
        }
    }
}
#endif

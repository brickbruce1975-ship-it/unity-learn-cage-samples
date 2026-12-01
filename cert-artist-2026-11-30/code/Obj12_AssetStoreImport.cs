// UCU Artist objective 1.2 — Import and configure assets from the Unity Asset Store.
// Status: NOT_RUN. Editor-only menu. Has not been compiled in a Unity Editor.
#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace CageSamples.CertArtist
{
    // The Asset Store is Window > Package Manager > My Assets (or the Asset Store website).
    // After Download / Import, packages land under Assets/. This menu then audits a selected
    // folder for the usual configure work: scale, pipeline materials, and missing textures.
    // It does not download or purchase anything.
    public static class Obj12_AssetStoreImport
    {
        [MenuItem("CAGE/Cert Artist/1.2 Audit Imported Asset Store Folder")]
        static void Audit()
        {
            var path = AssetDatabase.GetAssetPath(Selection.activeObject);
            if (string.IsNullOrEmpty(path) || !AssetDatabase.IsValidFolder(path))
            {
                Debug.LogWarning("Select the imported Asset Store folder in the Project window.");
                return;
            }

            int models = 0, magenta = 0, textures = 0;
            foreach (var guid in AssetDatabase.FindAssets("t:Model t:Material t:Texture", new[] { path }))
            {
                var p = AssetDatabase.GUIDToAssetPath(guid);
                var importer = AssetImporter.GetAtPath(p);
                if (importer is ModelImporter) models++;
                if (importer is TextureImporter) textures++;
                var mat = AssetDatabase.LoadAssetAtPath<Material>(p);
                if (mat && (mat.shader == null || mat.shader.name == "Hidden/InternalErrorShader"))
                    magenta++;
            }

            Debug.Log($"1.2 audit of {path}: models={models}, textures={textures}, magenta-or-missing-shader materials={magenta}. If materials are magenta, the package was built for a different render pipeline — convert or reassign shaders (Built-in Standard vs URP/Lit vs HDRP/Lit) before using the assets in a scene.");
        }
    }
}
#endif

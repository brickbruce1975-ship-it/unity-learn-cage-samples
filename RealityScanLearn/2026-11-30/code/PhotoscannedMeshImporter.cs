// CAGE RealityScan / photogrammetry importer drill for Unity 6 HDRP.
// Status: NOT_RUN in a Unity Editor. COMPILED_AGAINST_STUBS only on this box.
// Orbit is paused and muted; this script does not edit The Orbit.
//
// Applies import settings for a photoscanned FBX/OBJ (and a same-folder LOD
// set named *_LOD0/_LOD1/... or exported by generate_realityscan_cli.py):
//   - scale and units (1 unit = 1 metre)
//   - LOD Group
//   - texture max size and compression
//   - HDRP Lit material setup
//
// Official / study sources:
//   Unity Manual Model tab (scale, Convert Units): Unity 6 FBX importer docs
//   RealityScan model-tools export of FBX/OBJ
//   RealityCapture 1.2.2 -> Unreal "Convert Scene Unit" lesson (scale cousin)
#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

namespace CageSamples.RealityScan
{
    public static class PhotoscannedMeshImporter
    {
        // Proposed Orbit budgets. Keep in sync with code/budgets.json.
        // These are not measured from the paused Orbit project.
        public const int Lod0Tris = 40000;
        public const int TextureMaxLod0 = 2048;
        public const int TextureMaxLod1 = 1024;
        public const int TextureMaxLod2 = 512;
        public const int TextureMaxLod3 = 256;

        static readonly float[] LodScreenHeights = { 0.6f, 0.3f, 0.1f, 0.03f };

        [MenuItem("CAGE/RealityScan/Apply Photoscan Import Settings")]
        public static void ApplyFromSelection()
        {
            var path = AssetDatabase.GetAssetPath(Selection.activeObject);
            if (string.IsNullOrEmpty(path))
            {
                Debug.LogWarning("Select a photoscanned FBX or OBJ in the Project window.");
                return;
            }
            Apply(path);
        }

        public static void Apply(string assetPath)
        {
            var importer = AssetImporter.GetAtPath(assetPath) as ModelImporter;
            if (importer == null)
            {
                Debug.LogWarning("Select an FBX or OBJ. Got: " + assetPath);
                return;
            }

            ApplyModelScaleAndUnits(importer);
            importer.SaveAndReimport();

            var textureFolder = Path.GetDirectoryName(assetPath).Replace('\\', '/');
            ApplyTextureSettings(textureFolder, TextureMaxLod0);

            var material = CreateHdrpLitMaterial(assetPath, textureFolder);
            var root = CreateLodGroupPrefab(assetPath, material);
            if (root != null)
                Debug.Log("Photoscan import settings applied on " + assetPath + ". Prefab/LOD Group ready at " + root + ". Status remains NOT_RUN until this runs in a Unity Editor.");
        }

        // Unity physics and HDRP lighting expect 1 unit = 1 metre.
        // RealityScan / RealityCapture exports embed scale when the UI preset is used;
        // Convert Units (useFileUnits) plus file scale is the Unity-side counterpart
        // of the Unreal "Convert Scene Unit" step in the RC 1.2.2 export tutorial.
        public static void ApplyModelScaleAndUnits(ModelImporter importer)
        {
            importer.globalScale = 1f;
            importer.useFileScale = true;
            importer.useFileUnits = true;
            importer.meshCompression = ModelImporterMeshCompression.Off;
            importer.isReadable = false;
            importer.importBlendShapes = false;
            importer.importVisibility = false;
            importer.importCameras = false;
            importer.importLights = false;
            importer.importNormals = ModelImporterNormals.Import;
            importer.importTangents = ModelImporterTangents.CalculateMikk;
            importer.materialImportMode = ModelImporterMaterialImportMode.ImportViaMaterialDescription;
            importer.materialLocation = ModelImporterMaterialLocation.External;
            importer.materialName = ModelImporterMaterialName.BasedOnTextureName;
        }

        public static int TextureMaxForLod(int lodIndex)
        {
            if (lodIndex <= 0) return TextureMaxLod0;
            if (lodIndex == 1) return TextureMaxLod1;
            if (lodIndex == 2) return TextureMaxLod2;
            return TextureMaxLod3;
        }

        public static void ApplyTextureSettings(string folder, int defaultMaxSize)
        {
            if (string.IsNullOrEmpty(folder) || !AssetDatabase.IsValidFolder(folder))
                return;

            var guids = AssetDatabase.FindAssets("t:Texture", new[] { folder });
            foreach (var guid in guids)
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var tex = AssetImporter.GetAtPath(path) as TextureImporter;
                if (tex == null)
                    continue;

                int lod = GuessLodIndex(path);
                int maxSize = TextureMaxForLod(lod < 0 ? 0 : lod);
                if (defaultMaxSize > 0 && lod < 0)
                    maxSize = defaultMaxSize;

                bool isNormal = IsNormalMapName(path);
                bool isMask = IsMaskMapName(path);

                tex.maxTextureSize = maxSize;
                tex.mipmapEnabled = true;
                tex.streamingMipmaps = true;
                tex.textureCompression = TextureImporterCompression.Compressed;
                tex.sRGBTexture = !isNormal && !isMask;
                tex.textureType = isNormal ? TextureImporterType.NormalMap : TextureImporterType.Default;
                tex.alphaIsTransparency = !isNormal && !isMask;
                tex.SaveAndReimport();
            }
        }

        // HDRP/Lit property names as used by the HDRP Lit shader.
        public static Material CreateHdrpLitMaterial(string modelPath, string textureFolder)
        {
            var shader = Shader.Find("HDRP/Lit");
            if (shader == null)
            {
                Debug.LogWarning("Shader.Find(\"HDRP/Lit\") returned null. This box has no HDRP install; the Editor path is NOT_RUN.");
                shader = Shader.Find("HDRP/Lit"); // still assign whatever the stub returns
            }

            var mat = new Material(shader);
            mat.name = Path.GetFileNameWithoutExtension(modelPath) + "_HDRPLit";
            mat.SetColor("_BaseColor", Color.white);
            mat.SetFloat("_Metallic", 0f);
            mat.SetFloat("_Smoothness", 0.3f); // photoscans are usually rough, not chrome

            AssignIfFound(mat, "_BaseColorMap", textureFolder, new[] { "albedo", "diffuse", "basecolor", "base_color", "color", "_d", "diff" }, srgb: true);
            AssignIfFound(mat, "_NormalMap", textureFolder, new[] { "normal", "nrm", "_n", "norm" }, srgb: false);
            AssignIfFound(mat, "_MaskMap", textureFolder, new[] { "mask", "orm", "mra", "arm" }, srgb: false);

            var matPath = Path.GetDirectoryName(modelPath).Replace('\\', '/') + "/" + mat.name + ".mat";
            AssetDatabase.CreateAsset(mat, matPath);
            AssetDatabase.SaveAssets();
            return mat;
        }

        public static string CreateLodGroupPrefab(string modelPath, Material material)
        {
            var folder = Path.GetDirectoryName(modelPath).Replace('\\', '/');
            var lodMeshes = FindLodMeshes(modelPath, folder);
            if (lodMeshes.Count == 0)
                lodMeshes.Add(new LodMesh { Path = modelPath, LodIndex = 0 });

            var root = new GameObject(Path.GetFileNameWithoutExtension(modelPath) + "_LODGroup");
            var group = root.AddComponent<LODGroup>();
            var lods = new LOD[lodMeshes.Count];

            for (int i = 0; i < lodMeshes.Count; i++)
            {
                var entry = lodMeshes[i];
                var child = new GameObject("LOD" + entry.LodIndex);
                child.transform.SetParent(root.transform, false);
                var filter = child.AddComponent<MeshFilter>();
                var renderer = child.AddComponent<MeshRenderer>();
                // The imported mesh is assigned in the Unity Editor. Stubs cannot load it.
                filter.sharedMesh = null;
                if (material != null)
                    renderer.sharedMaterial = material;
                float height = entry.LodIndex < LodScreenHeights.Length
                    ? LodScreenHeights[entry.LodIndex]
                    : 0.01f;
                lods[i] = new LOD(height, new Renderer[] { renderer });
            }

            group.SetLODs(lods);
            group.RecalculateBounds();

            var prefabPath = folder + "/" + root.name + ".prefab";
            PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
            return prefabPath;
        }

        struct LodMesh
        {
            public string Path;
            public int LodIndex;
        }

        static List<LodMesh> FindLodMeshes(string selectedPath, string folder)
        {
            var result = new List<LodMesh>();
            var stem = StripLodSuffix(Path.GetFileNameWithoutExtension(selectedPath));
            var guids = AssetDatabase.FindAssets("t:Model", new[] { folder });
            foreach (var guid in guids)
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var name = Path.GetFileNameWithoutExtension(path);
                if (!name.StartsWith(stem))
                    continue;
                int lod = GuessLodIndex(name);
                if (lod < 0 && path != selectedPath)
                    continue;
                if (lod < 0)
                    lod = 0;
                result.Add(new LodMesh { Path = path, LodIndex = lod });
            }
            result.Sort((a, b) => a.LodIndex.CompareTo(b.LodIndex));
            return result;
        }

        public static int GuessLodIndex(string pathOrName)
        {
            var m = Regex.Match(pathOrName, @"LOD[_\- ]?(\d+)", RegexOptions.IgnoreCase);
            if (m.Success)
                return int.Parse(m.Groups[1].Value);
            return -1;
        }

        static string StripLodSuffix(string name)
        {
            return Regex.Replace(name, @"[_\- ]?LOD[_\- ]?\d+$", "", RegexOptions.IgnoreCase);
        }

        static bool IsNormalMapName(string path)
        {
            var n = Path.GetFileNameWithoutExtension(path).ToLowerInvariant();
            return n.Contains("normal") || n.Contains("_nrm") || n.EndsWith("_n") || n.Contains("norm");
        }

        static bool IsMaskMapName(string path)
        {
            var n = Path.GetFileNameWithoutExtension(path).ToLowerInvariant();
            return n.Contains("mask") || n.Contains("_orm") || n.Contains("_mra") || n.Contains("_arm");
        }

        static void AssignIfFound(Material mat, string property, string folder, string[] needles, bool srgb)
        {
            var guids = AssetDatabase.FindAssets("t:Texture", new[] { folder });
            foreach (var guid in guids)
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var n = Path.GetFileNameWithoutExtension(path).ToLowerInvariant();
                foreach (var needle in needles)
                {
                    if (n.Contains(needle))
                    {
                        var tex = AssetDatabase.LoadAssetAtPath<Texture>(path);
                        if (tex != null)
                            mat.SetTexture(property, tex);
                        return;
                    }
                }
            }
        }
    }
}
#endif

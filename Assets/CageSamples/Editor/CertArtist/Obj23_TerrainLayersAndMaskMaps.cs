// UCU Artist objective 2.3 (deeper drill) — Terrain Layers, mask-map channels, and alphamap (Paint Texture) weights.
// Status: NOT_RUN. Editor-only. Has not been compiled in a Unity Editor.
// Official: https://docs.unity3d.com/6000.2/Documentation/Manual/class-TerrainLayer.html
#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace CageSamples.CertArtist
{
    // Creates two TerrainLayers with a packed mask map (R metallic, G AO, B height, A smoothness
    // — the Unity 6 Manual table for URP/HDRP TerrainLit), assigns Channel Remapping, then
    // paints alphamap weights: layer 0 (grass) in the valleys, layer 1 (dirt) on the peaks.
    // Paint Texture in the Terrain Inspector does the same alphamap work with a brush.
    // The mask map is shader data on the layer asset; painting does not write into it.
    public static class Obj23_TerrainLayersAndMaskMaps
    {
        const string Folder = "Assets/CageSamples/CertArtist/Generated";

        [MenuItem("CAGE/Cert Artist/2.3 Drill Terrain Layers And Mask Maps")]
        static void Create()
        {
            EnsureFolder(Folder);

            // Packed mask: R metallic, G AO, B height, A smoothness (Manual Terrain Layers, URP/HDRP TerrainLit).
            // Check the Inspector on your Editor if a map was authored to a different layout; use Channel Remapping.
            var grassMask = PackedMask("Grass_Mask", metallic: 0.02f, ao: 1f, height: 0.2f, smoothness: 0.25f);
            var dirtMask = PackedMask("Dirt_Mask", metallic: 0.05f, ao: 0.85f, height: 0.55f, smoothness: 0.15f);

            var grass = NewLayer("Drill_Grass", new Color(0.32f, 0.48f, 0.18f), grassMask);
            var dirt = NewLayer("Drill_Dirt", new Color(0.38f, 0.26f, 0.14f), dirtMask);

            var data = new TerrainData
            {
                heightmapResolution = 129,
                alphamapResolution = 128,
                size = new Vector3(60f, 12f, 60f)
            };
            var n = data.heightmapResolution;
            var heights = new float[n, n];
            for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float u = (x / (float)(n - 1)) * 2f - 1f;
                float v = (y / (float)(n - 1)) * 2f - 1f;
                heights[y, x] = Mathf.Exp(-(u * u + v * v) * 2f) * 0.55f;
            }
            data.SetHeights(0, 0, heights);
            data.terrainLayers = new[] { grass, dirt }; // first layer is the base and would fill the tile

            int aw = data.alphamapWidth, ah = data.alphamapHeight;
            var splat = new float[ah, aw, 2];
            for (int y = 0; y < ah; y++)
            for (int x = 0; x < aw; x++)
            {
                int hx = x * (n - 1) / Mathf.Max(1, aw - 1);
                int hy = y * (n - 1) / Mathf.Max(1, ah - 1);
                float h = data.GetHeight(hx, hy) / data.size.y;
                splat[y, x, 0] = 1f - h; // grass in the valleys
                splat[y, x, 1] = h;      // dirt on the peaks — the Paint Texture / splat weight
            }
            data.SetAlphamaps(0, 0, splat);

            var dataPath = Folder + "/CertArtist_TerrainDrill.asset";
            AssetDatabase.CreateAsset(data, dataPath);
            var go = Terrain.CreateTerrainGameObject(data);
            go.name = "CertArtist_TerrainDrill";
            Debug.Log("2.3 drill: two TerrainLayers with packed mask maps (R metallic, G AO, B height, A smoothness per the Unity 6 Manual), plus an alphamap blend. In the Editor: Paint Texture paints these weights; edit mask maps on the layer asset, not with the paint brush. URP/Built-in: prefer at most four layers per tile for a single cheap pass; HDRP: at most eight render.");
        }

        static TerrainLayer NewLayer(string name, Color diffuse, Texture2D mask)
        {
            var layer = new TerrainLayer
            {
                diffuseTexture = Solid(name + "_Diffuse", diffuse),
                maskMapTexture = mask,
                metallic = 0f,
                smoothness = 0.2f,
                specular = new Color(0.2f, 0.2f, 0.2f),
                tileSize = new Vector2(8f, 8f),
                // Channel remapping: min already 0, max 1 — shown so the Inspector heading is obvious.
                maskMapRemapMin = Vector4.zero,
                maskMapRemapMax = Vector4.one
            };
            AssetDatabase.CreateAsset(layer, Folder + "/" + name + ".terrainlayer");
            return layer;
        }

        static Texture2D PackedMask(string name, float metallic, float ao, float height, float smoothness)
        {
            var t = new Texture2D(4, 4, TextureFormat.RGBA32, false);
            var c = new Color(metallic, ao, height, smoothness);
            var px = new Color[16];
            for (int i = 0; i < px.Length; i++) px[i] = c;
            t.SetPixels(px);
            t.Apply();
            AssetDatabase.CreateAsset(t, Folder + "/" + name + ".asset");
            return t;
        }

        static Texture2D Solid(string name, Color c)
        {
            var t = new Texture2D(4, 4, TextureFormat.RGBA32, false);
            var px = new Color[16];
            for (int i = 0; i < px.Length; i++) px[i] = c;
            t.SetPixels(px);
            t.Apply();
            AssetDatabase.CreateAsset(t, Folder + "/" + name + ".asset");
            return t;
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

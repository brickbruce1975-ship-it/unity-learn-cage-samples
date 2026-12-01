// UCU Artist objective 2.3 — Create and edit a landscape with materials utilizing the Terrain tool including mask maps, texture painting, and diffuse properties.
// Status: NOT_RUN. Editor-only menu. Has not been compiled in a Unity Editor.
#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace CageSamples.CertArtist
{
    // Creates a Terrain with a raised mid-hill (heightmap), two TerrainLayers (diffuse + optional
    // mask map), and a painted splatmap that blends them. This is the same work as the Terrain
    // tool's Paint Terrain / Paint Texture brushes, done from script so the steps are readable.
    // Assign two Texture2Ds in the dialog, or let it run with solid-color placeholders.
    public static class Obj23_TerrainLandscape
    {
        const string Folder = "Assets/CageSamples/CertArtist/Generated";

        [MenuItem("CAGE/Cert Artist/2.3 Create Terrain With Layers")]
        static void Create()
        {
            EnsureFolder(Folder);
            var data = new TerrainData
            {
                heightmapResolution = 129,
                alphamapResolution = 128,
                size = new Vector3(60f, 12f, 60f)
            };

            var heights = new float[data.heightmapResolution, data.heightmapResolution];
            int n = data.heightmapResolution;
            for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float u = (x / (float)(n - 1)) * 2f - 1f;
                float v = (y / (float)(n - 1)) * 2f - 1f;
                heights[y, x] = Mathf.Exp(-(u * u + v * v) * 2f) * 0.55f; // a soft hill
            }
            data.SetHeights(0, 0, heights);

            var grass = Layer("Terrain_Grass", new Color(0.35f, 0.5f, 0.22f), null);
            var dirt = Layer("Terrain_Dirt", new Color(0.35f, 0.25f, 0.16f), null);
            data.terrainLayers = new[] { grass, dirt };

            // Paint: grass everywhere, dirt on the upper slopes (the "texture painting" step).
            int aw = data.alphamapWidth, ah = data.alphamapHeight;
            var splat = new float[ah, aw, 2];
            for (int y = 0; y < ah; y++)
            for (int x = 0; x < aw; x++)
            {
                float h = data.GetHeight(x * (n - 1) / Mathf.Max(1, aw - 1), y * (n - 1) / Mathf.Max(1, ah - 1)) / data.size.y;
                splat[y, x, 0] = 1f - h;
                splat[y, x, 1] = h;
            }
            data.SetAlphamaps(0, 0, splat);

            var dataPath = Folder + "/CertArtist_Terrain.asset";
            AssetDatabase.CreateAsset(data, dataPath);
            var go = Terrain.CreateTerrainGameObject(data);
            go.name = "CertArtist_Terrain";
            Debug.Log("2.3 created a terrain with a heightmap hill, two TerrainLayers (diffuse colors stand in for albedo textures; hook a mask map on the layer's maskMapTexture), and a painted splat blend. In the Terrain tool: Paint Terrain > Paint Texture, and inspect layer diffuse / mask map slots.");
        }

        static TerrainLayer Layer(string name, Color diffuse, Texture2D mask)
        {
            var layer = new TerrainLayer
            {
                diffuseTexture = Solid(name + "_Diffuse", diffuse),
                maskMapTexture = mask,                 // mask map: typically metallic / AO / height / smoothness packed
                tileSize = new Vector2(8f, 8f)
            };
            AssetDatabase.CreateAsset(layer, Folder + "/" + name + ".terrainlayer");
            return layer;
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

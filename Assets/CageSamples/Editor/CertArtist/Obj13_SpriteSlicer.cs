// UCU Artist objective 1.3 — Slice spritesheets for use in a 2D scene including the default Sprite Editor and 9-slicing.
// Status: NOT_RUN. Editor-only menu. Has not been compiled in a Unity Editor.
#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace CageSamples.CertArtist
{
    // Select a Texture2D in the Project window. The menu sets Sprite (2D and UI) import,
    // slices a regular grid, and writes 9-slice borders on each cell (left, bottom, right, top).
    // In a scene, a SpriteRenderer or uGUI Image with Image Type = Sliced uses those borders
    // so the corners stay sharp when the sprite is stretched.
    public static class Obj13_SpriteSlicer
    {
        const int Cell = 64;
        const int Border = 16;

        [MenuItem("CAGE/Cert Artist/1.3 Slice Spritesheet and 9-Slice")]
        static void Slice()
        {
            var path = AssetDatabase.GetAssetPath(Selection.activeObject);
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
            {
                Debug.LogWarning("Select a texture / spritesheet in the Project window.");
                return;
            }

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Multiple;
            importer.filterMode = FilterMode.Bilinear;
            importer.mipmapEnabled = false;

            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (texture == null) { Debug.LogWarning("Could not load Texture2D."); return; }

            var metas = new List<SpriteMetaData>();
            int cols = Mathf.Max(1, texture.width / Cell);
            int rows = Mathf.Max(1, texture.height / Cell);
            for (int y = 0; y < rows; y++)
            for (int x = 0; x < cols; x++)
            {
                metas.Add(new SpriteMetaData
                {
                    name = $"{texture.name}_{x}_{y}",
                    rect = new Rect(x * Cell, y * Cell, Cell, Cell),
                    alignment = (int)SpriteAlignment.Center,
                    pivot = new Vector2(0.5f, 0.5f),
                    // 9-slice border: L, B, R, T in pixels. The centre of the cell stretches; the edges do not.
                    border = new Vector4(Border, Border, Border, Border)
                });
            }

            importer.spritesheet = metas.ToArray();
            EditorUtility.SetDirty(importer);
            importer.SaveAndReimport();
            Debug.Log($"1.3 sliced {path} into {metas.Count} sprites ({cols}x{rows} of {Cell}px) with 9-slice borders of {Border}px.");
        }
    }
}
#endif

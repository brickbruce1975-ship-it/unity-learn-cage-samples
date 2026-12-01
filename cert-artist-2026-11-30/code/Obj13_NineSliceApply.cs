// UCU Artist objective 1.3 (deeper drill) — Full Rect mesh type, Sprite Editor borders, Draw Mode Sliced/Tiled, uGUI Sliced.
// Status: NOT_RUN. Editor-only. Has not been compiled in a Unity Editor.
// Official: https://docs.unity3d.com/6000.2/Documentation/Manual/sprite/9-slice/set-sprite-9slicing.html
//           https://docs.unity3d.com/6000.2/Documentation/Manual/sprite/9-slice/9-slice-sprite.html
#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace CageSamples.CertArtist
{
    // Select a texture in the Project window. Sets Sprite import, Mesh Type = Full Rect (required
    // for 9-slicing; Tight can break it), writes L/B/R/T borders, then drops a SpriteRenderer
    // in Sliced draw mode and a uGUI Image in Sliced type into the scene.
    // Transform scale does not apply 9-slicing; the Sprite Renderer Size (or Rect tool) does.
    public static class Obj13_NineSliceApply
    {
        const int Border = 16;

        [MenuItem("CAGE/Cert Artist/1.3 Drill Apply 9-Slice In Scene")]
        static void Apply()
        {
            var path = AssetDatabase.GetAssetPath(Selection.activeObject);
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
            {
                Debug.LogWarning("Select a texture in the Project window.");
                return;
            }

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spriteMeshType = SpriteMeshType.FullRect; // official setup step; Tight may break 9-slice
            importer.spriteBorder = new Vector4(Border, Border, Border, Border); // L, B, R, T in pixels
            importer.mipmapEnabled = false;
            EditorUtility.SetDirty(importer);
            importer.SaveAndReimport();

            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite == null) { Debug.LogWarning("Reimport did not produce a Sprite."); return; }

            var srGo = new GameObject("CertArtist_NineSlice_Renderer");
            var sr = srGo.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.drawMode = SpriteDrawMode.Sliced; // corners fixed; edges and centre stretch
            sr.size = new Vector2(4f, 2.5f);     // 9-slice size; do not use Transform scale for this

            var canvasGo = new GameObject("CertArtist_NineSlice_Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var panel = new GameObject("SlicedPanel", typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(canvasGo.transform, false);
            var rt = panel.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(400, 240);
            var image = panel.GetComponent<Image>();
            image.sprite = sprite;
            image.type = Image.Type.Sliced;
            image.fillCenter = true;

            Debug.Log("1.3 drill: Mesh Type Full Rect, borders " + Border + "px, SpriteRenderer Draw Mode Sliced (size used, not Transform scale), and a uGUI Image Type Sliced. Tiled draw mode would repeat the edges and centre instead of stretching them. For a 2D collider, enable Auto Tiling on BoxCollider2D or PolygonCollider2D.");
        }
    }
}
#endif

// Adjacent (not an official OD item): uGUI canvas + a 9-sliced Image (ties to objective 1.3).
// Status: NOT_RUN. Has not been compiled in a Unity Editor.
using UnityEngine;
using UnityEngine.UI;

namespace CageSamples.CertArtist
{
    // Builds a Screen Space Overlay canvas with a 9-sliced panel Image. The sprite must have
    // borders set in the Sprite Editor (see Obj13_SpriteSlicer). Image.Type.Sliced uses them.
    public class Adj_UI : MonoBehaviour
    {
        [SerializeField] Sprite slicedPanel;
        [ContextMenu("CAGE/Build Sliced Panel Canvas")]
        public void Build()
        {
            var canvasGo = new GameObject("CertArtist_Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.transform.SetParent(transform, false);
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);

            var panel = new GameObject("Panel", typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(canvasGo.transform, false);
            var rt = panel.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(400, 240);
            var image = panel.GetComponent<Image>();
            image.sprite = slicedPanel;
            image.type = Image.Type.Sliced;                // uses the sprite's 9-slice border
            image.color = new Color(0.15f, 0.15f, 0.18f, 0.92f);
            Debug.Log("Adj UI: Screen Space Overlay canvas with a Sliced panel Image. Assign a 9-sliced sprite on slicedPanel.");
        }

        void Start() { if (transform.childCount == 0) Build(); }
    }
}

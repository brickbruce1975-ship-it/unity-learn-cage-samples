// UCU Artist objective 3.2 — Identify basic lighting including shadows, light settings, and light shapes such as directional, area, spot, and point.
// Status: NOT_RUN. Has not been compiled in a Unity Editor.
using UnityEngine;

namespace CageSamples.CertArtist
{
    // Spawns the four exam light shapes as children and sets the Inspector fields you should
    // be able to name: type, color, intensity, range, spot angle, shadow mode, and bounce.
    // In Unity 6, the old LightType.Area name is a Rectangle (area) light.
    public class Obj32_LightingSetup : MonoBehaviour
    {
        [ContextMenu("CAGE/Build Four Light Shapes")]
        public void Build()
        {
            ClearChildren();
            var sun = Light("Directional", LightType.Directional, new Vector3(0f, 8f, 0f), new Vector3(50f, -30f, 0f));
            sun.light.intensity = 1.2f;
            sun.light.shadows = LightShadows.Soft;         // directional usually carries the key shadows
            sun.light.shadowStrength = 0.85f;

            var point = Light("Point", LightType.Point, new Vector3(2f, 2f, 0f), Vector3.zero);
            point.light.range = 6f;
            point.light.intensity = 2f;
            point.light.shadows = LightShadows.Soft;

            var spot = Light("Spot", LightType.Spot, new Vector3(-2f, 3f, -2f), new Vector3(45f, 30f, 0f));
            spot.light.range = 10f;
            spot.light.spotAngle = 40f;
            spot.light.innerSpotAngle = 20f;
            spot.light.intensity = 3f;
            spot.light.shadows = LightShadows.Soft;

            var area = Light("Area_Rectangle", LightType.Rectangle, new Vector3(0f, 3f, 2f), new Vector3(90f, 0f, 0f));
            area.light.areaSize = new Vector2(2f, 1f);     // only meaningful on area / rectangle lights
            area.light.intensity = 4f;
            // Area lights are often baked; realtime area support depends on the pipeline.
            area.light.lightmapBakeType = LightmapBakeType.Mixed;
            Debug.Log("3.2 built directional, point, spot, and rectangle (area) lights with shadows and shape-specific settings (range, spot angle, area size).");
        }

        (GameObject go, Light light) Light(string name, LightType type, Vector3 pos, Vector3 euler)
        {
            var go = new GameObject(name);
            go.transform.SetParent(transform, false);
            go.transform.localPosition = pos;
            go.transform.localEulerAngles = euler;
            var l = go.AddComponent<Light>();
            l.type = type;
            l.color = Color.white;
            return (go, l);
        }

        void ClearChildren()
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                var c = transform.GetChild(i).gameObject;
                if (Application.isPlaying) Object.Destroy(c);
                else Object.DestroyImmediate(c);
            }
        }

        void Start() { Build(); }
    }
}

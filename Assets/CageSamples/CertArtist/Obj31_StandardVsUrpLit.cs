// UCU Artist objective 3.1 (deeper drill) — Built-in Standard Shader versus URP/Lit property names.
// Status: NOT_RUN. Has not been compiled in a Unity Editor.
// Official: https://docs.unity3d.com/6000.2/Documentation/Manual/StandardShaderMaterialParameters.html
//           https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@17.0/manual/lit-shader.html
using UnityEngine;

namespace CageSamples.CertArtist
{
    // Logs the official Inspector pairing and, when a shader is present, builds a matching
    // opaque + transparent material. In a URP project Shader.Find("Standard") is often null
    // (that is the magenta-material lesson). In Built-in, URP/Lit is often null.
    public class Obj31_StandardVsUrpLit : MonoBehaviour
    {
        [ContextMenu("CAGE/Log Standard vs URP/Lit Map")]
        public void LogAndTryBuild()
        {
            Debug.Log(
                "3.1 Standard vs URP/Lit (Inspector names):\n" +
                "Shader: Standard / Standard (Specular setup)  <->  Universal Render Pipeline/Lit (Workflow Mode Metallic or Specular)\n" +
                "Albedo: Albedo (_Color, _MainTex)  <->  Base Map / Base Color (_BaseColor, _BaseMap)\n" +
                "Specular: Specular (_SpecColor)  <->  Specular Map (Workflow Mode = Specular)\n" +
                "Metallic: Metallic (_Metallic)  <->  Metallic Map (_Metallic) (Workflow Mode = Metallic)\n" +
                "Smoothness: Smoothness (_Glossiness); source Metallic/Specular alpha or Albedo alpha  <->  Smoothness; source Metallic Alpha or Albedo Alpha\n" +
                "Normal: Normal Map (_BumpMap, _BumpScale)  <->  Normal Map (picker + intensity; commonly _BumpMap)\n" +
                "Transparency: Rendering Mode Opaque / Cutout / Transparent / Fade  <->  Surface Type Opaque or Transparent + Blending Mode (Alpha, Premultiply, Additive, Multiply); Cutout ~ Alpha Clipping; Transparent keeps highlights; Fade also fades highlights (URP Preserve Specular Lighting is the closest 'keep highlights' toggle)\n" +
                "A Standard material is magenta on URP/HDRP. Do not paste these values into The Orbit (HDRP, paused).");

            TryStandard();
            TryUrpLit();
        }

        static void TryStandard()
        {
            var shader = Shader.Find("Standard");
            if (shader == null)
            {
                Debug.Log("Standard shader not found in this project (likely URP or HDRP). That is expected — study the names anyway.");
                return;
            }
            var mat = new Material(shader);
            mat.SetColor("_Color", new Color(0.7f, 0.5f, 0.3f));
            mat.SetFloat("_Metallic", 0.1f);
            mat.SetFloat("_Glossiness", 0.5f);
            Debug.Log("Built a Built-in Standard material (metallic workflow) with albedo, metallic, smoothness.");
        }

        static void TryUrpLit()
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
            {
                Debug.Log("URP/Lit not found in this project (likely Built-in or HDRP).");
                return;
            }
            var mat = new Material(shader);
            mat.SetColor("_BaseColor", new Color(0.7f, 0.5f, 0.3f));
            mat.SetFloat("_Metallic", 0.1f);
            mat.SetFloat("_Smoothness", 0.5f);
            Debug.Log("Built a URP/Lit material with Base Color, metallic, smoothness. For glass, set Surface Type Transparent and a Blending Mode; do not assume Standard Fade == URP Alpha.");
        }

        void Start() { LogAndTryBuild(); }
    }
}

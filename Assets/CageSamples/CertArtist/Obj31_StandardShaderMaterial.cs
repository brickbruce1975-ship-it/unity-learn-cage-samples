// UCU Artist objective 3.1 — Modify materials using the Standard Shader and editing properties including specular, transparency, normal, and albedo.
// Status: NOT_RUN. Has not been compiled in a Unity Editor.
using UnityEngine;

namespace CageSamples.CertArtist
{
    // Builds two Built-in Standard materials: an opaque specular surface and a transparent
    // (fade) surface. Albedo, specular/smoothness, and a normal map slot are set in code the
    // same way you would in the Inspector. Creative Core teaches URP/Lit — the property names
    // differ; this file uses the exam's Standard Shader (Built-in). On URP/HDRP, Shader.Find
    // ("Standard") may be missing; the script logs that and stops.
    public class Obj31_StandardShaderMaterial : MonoBehaviour
    {
        [SerializeField] Texture2D albedoMap;
        [SerializeField] Texture2D normalMap;
        [SerializeField] Color albedo = new Color(0.75f, 0.55f, 0.35f);
        [SerializeField] Color specular = new Color(0.2f, 0.2f, 0.2f);
        [SerializeField] float smoothness = 0.6f;
        [SerializeField] float transparentAlpha = 0.45f;

        [ContextMenu("CAGE/Apply Standard Shader Materials")]
        public void Apply()
        {
            var shader = Shader.Find("Standard");
            if (shader == null)
            {
                Debug.LogWarning("3.1: Shader 'Standard' was not found. This project is probably URP or HDRP. The exam still names the Built-in Standard Shader (albedo, specular, transparency, normal). Use URP/Lit or HDRP/Lit in-engine, but study the Standard property names.");
                return;
            }

            var opaque = new Material(shader) { name = "CertArtist_Standard_Opaque" };
            opaque.SetColor("_Color", albedo);             // albedo
            if (albedoMap) opaque.SetTexture("_MainTex", albedoMap);
            opaque.EnableKeyword("_SPECGLOSSMAP");         // specular setup (not metallic)
            opaque.SetColor("_SpecColor", specular);
            opaque.SetFloat("_Glossiness", smoothness);
            if (normalMap)
            {
                opaque.EnableKeyword("_NORMALMAP");
                opaque.SetTexture("_BumpMap", normalMap);
                opaque.SetFloat("_BumpScale", 1f);
            }

            var fade = new Material(shader) { name = "CertArtist_Standard_Fade" };
            fade.CopyPropertiesFromMaterial(opaque);
            // Standard rendering mode 2 = Fade (transparent, no physically based refraction).
            fade.SetFloat("_Mode", 2f);
            fade.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            fade.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            fade.SetInt("_ZWrite", 0);
            fade.DisableKeyword("_ALPHATEST_ON");
            fade.EnableKeyword("_ALPHABLEND_ON");
            fade.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            fade.renderQueue = 3000;
            var c = albedo;
            c.a = transparentAlpha;
            fade.SetColor("_Color", c);

            var rend = GetComponent<Renderer>();
            if (rend) rend.sharedMaterial = opaque;
            Debug.Log("3.1 applied Built-in Standard materials: albedo, specular, smoothness, optional normal, and a Fade transparency variant.");
        }

        void Start() { Apply(); }
    }
}

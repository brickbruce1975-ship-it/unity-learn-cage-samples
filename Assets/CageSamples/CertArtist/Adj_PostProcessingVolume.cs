// Adjacent (not an official OD item): lighting / Creative Core post-processing volume setup.
// Status: NOT_RUN. Has not been compiled in a Unity Editor. Uses UnityEngine.Rendering Volume (URP or HDRP).
using UnityEngine;
using UnityEngine.Rendering;

namespace CageSamples.CertArtist
{
    // Adds a global Volume and tries to attach Bloom + Color Adjustments. Override types live in
    // URP or HDRP assemblies; this script looks them up by name so it still compiles if only
    // UnityEngine.Rendering is present. In the Editor, prefer adding the overrides on a Volume
    // profile one at a time and checking a still (see cc.night-grade-on-a-named-volume).
    [RequireComponent(typeof(Volume))]
    public class Adj_PostProcessingVolume : MonoBehaviour
    {
        [ContextMenu("CAGE/Configure Post-Processing Volume")]
        public void Configure()
        {
            var volume = GetComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = 10f;
            if (volume.profile == null) volume.profile = ScriptableObject.CreateInstance<VolumeProfile>();
            TryAdd(volume.profile, "UnityEngine.Rendering.Universal.Bloom, Unity.RenderPipelines.Universal.Runtime");
            TryAdd(volume.profile, "UnityEngine.Rendering.Universal.ColorAdjustments, Unity.RenderPipelines.Universal.Runtime");
            TryAdd(volume.profile, "UnityEngine.Rendering.HighDefinition.Bloom, Unity.RenderPipelines.HighDefinition.Runtime");
            TryAdd(volume.profile, "UnityEngine.Rendering.HighDefinition.ColorAdjustments, Unity.RenderPipelines.HighDefinition.Runtime");
            Debug.Log("Adj post-processing: global Volume ready. Open the profile and enable Bloom / Color Adjustments (or the HDRP equivalents) one at a time.");
        }

        static void TryAdd(VolumeProfile profile, string typeName)
        {
            var t = System.Type.GetType(typeName);
            if (t == null || !typeof(VolumeComponent).IsAssignableFrom(t)) return;
            if (profile.components.Exists(c => c && c.GetType() == t)) return;
            var comp = (VolumeComponent)ScriptableObject.CreateInstance(t);
            comp.hideFlags = HideFlags.HideInInspector | HideFlags.HideInHierarchy;
            comp.active = true;
            profile.components.Add(comp);
        }

        void Start() { Configure(); }
    }
}

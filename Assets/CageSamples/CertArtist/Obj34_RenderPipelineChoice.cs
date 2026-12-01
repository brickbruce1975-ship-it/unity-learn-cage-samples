// UCU Artist objective 3.4 — Given a scenario, determine the appropriate rendering pipeline that should be used.
// Status: NOT_RUN. Has not been compiled in a Unity Editor.
using UnityEngine;
using UnityEngine.Rendering;

namespace CageSamples.CertArtist
{
    // Detects the active pipeline and logs a short decision guide. The exam asks you to pick
    // Built-in, URP, or HDRP for a scenario — not to migrate a project from script.
    public class Obj34_RenderPipelineChoice : MonoBehaviour
    {
        [ContextMenu("CAGE/Log Render Pipeline Choice")]
        public void LogChoice()
        {
            var pipe = GraphicsSettings.defaultRenderPipeline != null
                ? GraphicsSettings.defaultRenderPipeline
                : GraphicsSettings.currentRenderPipeline;
            string name = pipe == null ? "Built-in Render Pipeline" : pipe.GetType().Name;
            string active;
            if (pipe == null) active = "Built-in";
            else if (name.Contains("Universal")) active = "URP";
            else if (name.Contains("HDRender") || name.Contains("HighDefinition")) active = "HDRP";
            else active = name;

            Debug.Log(
                "3.4 active pipeline: " + active + " (" + name + ").\n" +
                "Choose Built-in for older or very simple projects, and when a course or asset pack is written for the Standard Shader.\n" +
                "Choose URP for mobile, 2D, cross-platform, or most current Unity Learn creative work (Creative Core uses URP/Lit).\n" +
                "Choose HDRP for high-end desktop/console, cinematic lighting, and projects that already committed to HDRP (The Orbit is HDRP — do not paste URP values into it).\n" +
                "Materials and post-processing must match the chosen pipeline; a Standard Shader material turns magenta on URP/HDRP.");
        }

        void Start() { LogChoice(); }
    }
}

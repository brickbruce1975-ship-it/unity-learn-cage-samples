// Lessons: u6.urp-taa-stpp-lens-flares, ul.render-pipeline-default, sg.shader-graph-check-pipeline-first. Status: NOT_RUN. URP only (not The Orbit's HDRP).
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
namespace CageSamples.URP
{
    [RequireComponent(typeof(Camera))]
    public class UrpCameraQuality : MonoBehaviour
    {
        void Start()
        {
            var asset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
            if (!asset) { Debug.LogWarning("Not URP - this sample's settings do not apply (check the pipeline first)"); enabled = false; return; }
            var d = GetComponent<Camera>().GetUniversalAdditionalCameraData();
            d.antialiasing = AntialiasingMode.TemporalAntiAliasing;   // TAA per camera; STP is the URP asset upscaling filter
            d.renderPostProcessing = true;                           // screen-space lens flares are a Volume override
            asset.upscalingFilter = UpscalingFilterSelection.STP;
            Debug.Log($"URP camera TAA on, upscaling {asset.upscalingFilter}");
        }
    }
}

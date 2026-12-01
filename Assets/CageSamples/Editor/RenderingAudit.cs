// Lessons: eng.graphics-jobs-on-metal-unverified, eng.hdrp-lit-dots-instancing-unverified, eng.dynamic-batching-is-deprecated,
// artopt.lod-atlases-mips-and-baked-statics, maya.fbx-roundtrip-lods-and-maps, ul.draw-call-budget. Status: NOT_RUN. Read-only report; changes nothing.
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
namespace CageSamples.EditorTools
{
    static class RenderingAudit
    {
        [MenuItem("CAGE/Rendering audit (read-only)")]
        static void Audit()
        {
            var tgt = EditorUserBuildSettings.activeBuildTarget;
            Debug.Log($"graphicsJobs={PlayerSettings.graphicsJobs} mode={PlayerSettings.graphicsJobMode} target={tgt} (Metal modes unverified: A/B before changing)");
            Debug.Log($"SRP Batcher={GraphicsSettings.useScriptableRenderPipelineBatching} (keep on; per-material instancing only works with it off; prefer GPU Resident Drawer)");
            int noLod = 0, noMip = 0;
            foreach (var g in AssetDatabase.FindAssets("t:Model"))
            {
                var p = AssetDatabase.GUIDToAssetPath(g); var go = AssetDatabase.LoadAssetAtPath<GameObject>(p);
                if (go && !go.GetComponentInChildren<LODGroup>()) noLod++;
            }
            foreach (var g in AssetDatabase.FindAssets("t:Texture2D"))
            {
                var ti = AssetImporter.GetAtPath(AssetDatabase.GUIDToAssetPath(g)) as TextureImporter;
                if (ti && ti.textureType == TextureImporterType.Default && !ti.mipmapEnabled) noMip++;
            }
            Debug.Log($"models without LODGroup={noLod} textures without mips={noMip}. Confirm DOTS instancing in the Frame Debugger (Hybrid Batch Group) before claiming GPU-driven draws.");
        }
    }
    // Overlay (u6.editor-overlays-and-piercing-menu): a Scene-view panel for the audit.
    [UnityEditor.Overlays.Overlay(typeof(SceneView), "CAGE audit")]
    class AuditOverlay : UnityEditor.Overlays.IMGUIOverlay
    {
        public override void OnGUI() { if (GUILayout.Button("Rendering audit")) EditorApplication.ExecuteMenuItem("CAGE/Rendering audit (read-only)"); }
    }
}

// Lessons: ue.play-mode-vs-saved-config, ue.pin-editor-version. Status: NOT_RUN.
using UnityEditor;
using UnityEngine;
namespace CageSamples.EditorTools
{
    [InitializeOnLoad]
    static class PlayModeEditGuard
    {
        static PlayModeEditGuard()
        {
            EditorApplication.playModeStateChanged += s =>
            {
                if (s == PlayModeStateChange.ExitingPlayMode) Debug.LogWarning("Leaving Play mode: Inspector changes made while playing are discarded. Re-apply the keepers, then save the scene or prefab.");
                if (s == PlayModeStateChange.EnteredEditMode) Debug.Log($"Editor {Application.unityVersion} (pin this version in ProjectVersion.txt before copying settings).");
            };
        }
    }
}

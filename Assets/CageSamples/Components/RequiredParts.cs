// Lessons: ue.scripts-are-components, ul.review.config-before-logic. Status: NOT_RUN.
using UnityEngine;
namespace CageSamples.Components
{
    // Required siblings are declared, and missing Inspector references fail visibly instead of null-referencing later.
    [RequireComponent(typeof(Rigidbody), typeof(AudioSource))]
    public class RequiredParts : MonoBehaviour
    {
        [SerializeField] Transform target;
        [SerializeField] string requiredTag = "Player";
        void OnValidate() { if (!target) Debug.LogWarning($"{name}: target is not assigned (config, not logic)", this); }
        void Awake()
        {
            if (!target) { Debug.LogError($"{name}: missing target - disabling", this); enabled = false; return; }
            try { gameObject.CompareTag(requiredTag); } catch (UnityException) { Debug.LogError($"Tag '{requiredTag}' is not defined in Tags and Layers", this); }
        }
    }
}

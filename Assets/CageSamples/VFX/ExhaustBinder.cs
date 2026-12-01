// Lessons: eng.vfx-exhaust-lit-quad-not-cpu-particles, vfx.graph-sdf-fog-and-decals. Status: NOT_RUN. Needs a .vfx authored in the Editor
// (Output Particle Lit Quad, Alpha blend, soft particles, no emission) exposing SpawnRate and Velocity.
using UnityEngine;
using UnityEngine.VFX;
namespace CageSamples.VFX
{
    [RequireComponent(typeof(VisualEffect))]
    public class ExhaustBinder : MonoBehaviour
    {
        static readonly int Rate = Shader.PropertyToID("SpawnRate"), Vel = Shader.PropertyToID("Velocity");
        [SerializeField] Rigidbody source; VisualEffect _vfx;
        void Awake() { _vfx = GetComponent<VisualEffect>(); }
        void Update()
        {
            if (!source) return;
            float s = source.linearVelocity.magnitude;
            if (_vfx.HasFloat(Rate)) _vfx.SetFloat(Rate, Mathf.Lerp(5f, 60f, s / 40f));
            if (_vfx.HasVector3(Vel)) _vfx.SetVector3(Vel, -transform.forward * (1f + s * 0.05f));
        }
    }
}

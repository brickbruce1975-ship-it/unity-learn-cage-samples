// Adjacent (not an official OD item): Particle System burst / loop setup (Creative Core VFX).
// Status: NOT_RUN. Has not been compiled in a Unity Editor.
using UnityEngine;

namespace CageSamples.CertArtist
{
    [RequireComponent(typeof(ParticleSystem))]
    public class Adj_Particles : MonoBehaviour
    {
        [ContextMenu("CAGE/Configure Particle Burst")]
        public void Configure()
        {
            var ps = GetComponent<ParticleSystem>();
            var main = ps.main;
            main.duration = 1.5f;
            main.loop = false;
            main.startLifetime = 0.8f;
            main.startSpeed = 3f;
            main.startSize = 0.15f;
            main.maxParticles = 64;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            var emission = ps.emission;
            emission.enabled = true;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 24) });
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 15f;
            Debug.Log("Adj particles: a one-shot cone burst. Hook Play() to the same gameplay event that should show the effect.");
        }

        void Start() { Configure(); }
    }
}

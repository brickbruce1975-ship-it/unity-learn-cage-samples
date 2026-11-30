// Lessons: veh.wheelcolliders-com-and-ground-check, phys.rigidbody-modes-and-cheap-colliders. Status: NOT_RUN.
using UnityEngine;
namespace CageSamples.Vehicles
{
    [RequireComponent(typeof(Rigidbody))]
    public class WheelCarSetup : MonoBehaviour
    {
        [SerializeField] WheelCollider[] wheels; [SerializeField] Vector3 centerOfMass = new Vector3(0f, -0.4f, 0.1f); [SerializeField] float motorTorque = 400f;
        Rigidbody _rb;
        void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _rb.centerOfMass = centerOfMass;                                   // low COM keeps it from rolling
            _rb.interpolation = RigidbodyInterpolation.Interpolate;            // smooth visuals, simulation unchanged
            _rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic; // fast body: no tunnelling
        }
        public bool Grounded() { foreach (var w in wheels) if (w.isGrounded) return true; return false; }
        void FixedUpdate() { var k = UnityEngine.InputSystem.Keyboard.current; float t = k == null ? 0f : (k.wKey.isPressed ? 1f : 0f) - (k.sKey.isPressed ? 1f : 0f); if (!Grounded()) return; foreach (var w in wheels) w.motorTorque = t * motorTorque; }
    }
}

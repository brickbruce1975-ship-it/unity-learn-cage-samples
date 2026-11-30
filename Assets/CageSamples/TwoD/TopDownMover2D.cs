// Lessons: ue.2d-stack-is-separate, gd.3d-then-optional-2d-prototype (2D half). Status: NOT_RUN.
using UnityEngine;
using UnityEngine.InputSystem;
namespace CageSamples.TwoD
{
    // 2D uses its own physics (Rigidbody2D), its own camera setup (orthographic) and sprites; nothing here transfers to an HDRP 3D ride.
    [RequireComponent(typeof(Rigidbody2D))]
    public class TopDownMover2D : MonoBehaviour
    {
        [SerializeField] float speed = 5f;
        Rigidbody2D _rb; Vector2 _in;
        void Awake() { _rb = GetComponent<Rigidbody2D>(); _rb.gravityScale = 0f; _rb.interpolation = RigidbodyInterpolation2D.Interpolate; }
        void Update() { var k = Keyboard.current; if (k == null) return; _in = new Vector2((k.dKey.isPressed ? 1 : 0) - (k.aKey.isPressed ? 1 : 0), (k.wKey.isPressed ? 1 : 0) - (k.sKey.isPressed ? 1 : 0)).normalized; }
        void FixedUpdate() { _rb.MovePosition(_rb.position + _in * speed * Time.fixedDeltaTime); }
    }
}

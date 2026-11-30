// Lessons: ul.oop-pillars-refactor, ul.review.override-keep-base. Status: NOT_RUN (not compiled on a machine with Unity).
using UnityEngine;
namespace CageSamples.OOP
{
    // Abstraction + inheritance: shared engine hook lives on the abstract parent.
    public abstract class Vehicle : MonoBehaviour
    {
        float _speed;
        // Encapsulation: illegal values are rejected in the setter.
        public float Speed { get => _speed; protected set => _speed = Mathf.Max(0f, value); }
        protected virtual void Awake() { Speed = 0f; }
        public abstract void Move(float throttle);
        public virtual string StatusText() => $"{name} speed {Speed:0.0}";
    }
    public class Car : Vehicle
    {
        [SerializeField] float accel = 8f;
        // Polymorphism: each child moves its own way; motion is scaled by Time.deltaTime (jp.delta-time-motion).
        public override void Move(float throttle) { Speed += throttle * accel * Time.deltaTime; transform.Translate(Vector3.forward * Speed * Time.deltaTime); }
    }
    public class ThrusterCraft : Vehicle
    {
        float _lift;
        public float Lift { get => _lift; set => _lift = Mathf.Clamp(value, 0f, 20f); }
        // ul.review.override-keep-base: keep the base call unless dropping it is intended.
        protected override void Awake() { base.Awake(); Lift = 2f; }
        public override void Move(float throttle) { Speed += throttle * 12f * Time.deltaTime; transform.Translate(new Vector3(0f, Lift, Speed) * Time.deltaTime); }
        public override string StatusText() => base.StatusText() + $" lift {Lift:0.0}";
    }
}

// Lessons: jp.basic-gameplay-loop, jp.gameplay-mechanics-isolation, jp.sound-effects-and-particles, ul.greybox-first, gd.3d-then-optional-2d-prototype,
// gd.plan-before-polish, ul.review.build-then-expose-flaw. Status: NOT_RUN.
using System;
using UnityEngine;
namespace CageSamples.Gameplay
{
    // Greybox first: primitives only. Spawn -> move -> hit -> clear miss. Mechanics (powerup, difficulty) are separate, switchable components.
    public class GreyboxLoop : MonoBehaviour
    {
        public static event Action<int> Scored;   // sound/particles subscribe to the same event that changes state
        public static event Action Missed;
        [SerializeField] float spawnEvery = 1.5f, fallSpeed = 4f, missY = -1f;
        public float SpeedMultiplier { get; set; } = 1f;
        float _next; int _score;
        void Update()
        {
            if (Time.time >= _next) { _next = Time.time + spawnEvery; var c = GameObject.CreatePrimitive(PrimitiveType.Cube); c.transform.position = new Vector3(UnityEngine.Random.Range(-4f, 4f), 8f, 0f); c.AddComponent<Faller>().loop = this; }
        }
        public float Fall => fallSpeed * SpeedMultiplier;
        public float MissY => missY;
        public void Hit(GameObject g) { _score++; Scored?.Invoke(_score); Destroy(g); }
        public void Miss(GameObject g) { Missed?.Invoke(); Destroy(g); }
    }
    public class Faller : MonoBehaviour
    {
        public GreyboxLoop loop;
        void Update() { transform.Translate(Vector3.down * loop.Fall * Time.deltaTime); if (transform.position.y < loop.MissY) loop.Miss(gameObject); }
        void OnMouseDown() { loop.Hit(gameObject); }
    }
    // Isolated mechanic: remove the component and difficulty is gone; nothing else changes.
    [RequireComponent(typeof(GreyboxLoop))]
    public class DifficultyRamp : MonoBehaviour
    {
        [SerializeField] float perScore = 0.05f;
        void OnEnable() { GreyboxLoop.Scored += Ramp; }
        void OnDisable() { GreyboxLoop.Scored -= Ramp; }
        void Ramp(int s) { GetComponent<GreyboxLoop>().SpeedMultiplier = 1f + s * perScore; }
    }
    public class FeedbackFx : MonoBehaviour
    {
        [SerializeField] AudioSource hitSound; [SerializeField] ParticleSystem hitBurst;
        void OnEnable() { GreyboxLoop.Scored += Fx; }
        void OnDisable() { GreyboxLoop.Scored -= Fx; }
        void Fx(int _) { if (hitSound) hitSound.Play(); if (hitBurst) hitBurst.Play(); }
    }
}

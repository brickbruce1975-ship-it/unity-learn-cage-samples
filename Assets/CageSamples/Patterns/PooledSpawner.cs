// Lessons: dp.observer-events-and-pooling, dp.patterns-state-factory-command-mvc, prof.fix-hot-per-frame-loops. Status: NOT_RUN.
using System;
using UnityEngine;
using UnityEngine.Pool;
namespace CageSamples.Patterns
{
    public class PooledSpawner : MonoBehaviour
    {
        public static event Action<GameObject> Spawned;   // observer: listeners never poll
        [SerializeField] GameObject prefab;
        ObjectPool<GameObject> _pool;
        void Awake() { _pool = new ObjectPool<GameObject>(() => Instantiate(prefab), g => g.SetActive(true), g => g.SetActive(false), Destroy, true, 16, 128); }
        public GameObject Get() { var g = _pool.Get(); Spawned?.Invoke(g); return g; }
        public void Release(GameObject g) => _pool.Release(g);
    }
    // Command: actions as objects so they can be queued, replayed or undone.
    public interface ICommand { void Do(); void Undo(); }
    public sealed class MoveCommand : ICommand
    {
        readonly Transform _t; readonly Vector3 _d;
        public MoveCommand(Transform t, Vector3 d) { _t = t; _d = d; }
        public void Do() => _t.position += _d; public void Undo() => _t.position -= _d;
    }
}

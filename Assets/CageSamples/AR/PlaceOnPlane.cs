// Lessons: ul.ar-foundations, ul.review.runtime-content-lookup, ul.review.reset-helpers, ar.submissions-need-device-recordings. Status: NOT_RUN (needs a phone).
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
namespace CageSamples.AR
{
    // Plane mode: touch ray hits a detected plane, content spawns there, then plane detection and plane visuals are switched off (reset helpers).
    [RequireComponent(typeof(ARRaycastManager), typeof(ARPlaneManager))]
    public class PlaceOnPlane : MonoBehaviour
    {
        [SerializeField] GameObject prefab;
        static readonly List<ARRaycastHit> Hits = new List<ARRaycastHit>();
        ARRaycastManager _ray; ARPlaneManager _planes; GameObject _spawned;
        void Awake() { _ray = GetComponent<ARRaycastManager>(); _planes = GetComponent<ARPlaneManager>(); }
        void Update()
        {
            if (_spawned || Touchscreen.current == null || !Touchscreen.current.primaryTouch.press.wasPressedThisFrame) return;
            var pos = Touchscreen.current.primaryTouch.position.ReadValue();
            if (!_ray.Raycast(pos, Hits, TrackableType.PlaneWithinPolygon)) return;
            _spawned = Instantiate(prefab, Hits[0].pose.position, Hits[0].pose.rotation);
            _planes.enabled = false;
            foreach (var p in _planes.trackables) p.gameObject.SetActive(false);
        }
        // Runtime content lookup: anything spawned later is found when needed, never cached in Start.
        public static T FindSpawned<T>() where T : Object => Object.FindAnyObjectByType<T>();
    }
}

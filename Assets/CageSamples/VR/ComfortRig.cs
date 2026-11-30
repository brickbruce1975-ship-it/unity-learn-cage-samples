// Lessons: vr.basics-do-not-map-to-desktop-ride, ul.vr-comfort, ul.measure-on-target-device. Status: NOT_RUN (no headset).
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;
namespace CageSamples.VR
{
    // Fade in from black on load, snap turn (comfort default) or smooth turn (option), using the core XR input API (no toolkit dependency).
    public class ComfortRig : MonoBehaviour
    {
        public enum TurnStyle { Snap, Smooth }
        [SerializeField] TurnStyle turn = TurnStyle.Snap;
        [SerializeField] float snapDegrees = 45f, smoothDegreesPerSec = 90f, fadeSeconds = 0.6f;
        [SerializeField] CanvasGroup blackout;   // full-screen black UI in front of the head camera
        bool _armed = true;
        IEnumerator Start() { if (!blackout) yield break; blackout.alpha = 1f; for (float t = 0; t < fadeSeconds; t += Time.unscaledDeltaTime) { blackout.alpha = 1f - t / fadeSeconds; yield return null; } blackout.alpha = 0f; }
        void Update()
        {
            var devs = new List<InputDevice>();
            InputDevices.GetDevicesWithCharacteristics(InputDeviceCharacteristics.Controller | InputDeviceCharacteristics.Right, devs);
            if (devs.Count == 0 || !devs[0].TryGetFeatureValue(CommonUsages.primary2DAxis, out Vector2 stick)) return;
            if (turn == TurnStyle.Smooth) { transform.Rotate(0f, stick.x * smoothDegreesPerSec * Time.deltaTime, 0f); return; }
            if (Mathf.Abs(stick.x) < 0.2f) _armed = true;
            else if (_armed && Mathf.Abs(stick.x) > 0.7f) { _armed = false; transform.Rotate(0f, Mathf.Sign(stick.x) * snapDegrees, 0f); }
        }
    }
}

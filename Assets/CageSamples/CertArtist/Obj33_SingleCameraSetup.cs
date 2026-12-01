// UCU Artist objective 3.3 — Utilize single camera set up including isometric vs. standard, camera component, background, culling masks, clipping planes, field of view (FOV).
// Status: NOT_RUN. Has not been compiled in a Unity Editor.
using UnityEngine;

namespace CageSamples.CertArtist
{
    // Configures the Camera component on this object as either a standard perspective shot
    // or an isometric (orthographic) shot. The Inspector fields the exam names are all here:
    // projection, FOV or ortho size, clip planes, background / clear flags, and culling mask.
    [RequireComponent(typeof(Camera))]
    public class Obj33_SingleCameraSetup : MonoBehaviour
    {
        public enum Rig { StandardPerspective, IsometricOrthographic }
        [SerializeField] Rig rig = Rig.StandardPerspective;
        [SerializeField] float fieldOfView = 60f;
        [SerializeField] float isometricSize = 8f;
        [SerializeField] float nearClip = 0.3f;
        [SerializeField] float farClip = 1000f;
        [SerializeField] Color background = new Color(0.2f, 0.3f, 0.4f);
        [SerializeField] LayerMask cullingMask = ~0;

        [ContextMenu("CAGE/Apply Single Camera Setup")]
        public void Apply()
        {
            var cam = GetComponent<Camera>();
            cam.nearClipPlane = nearClip;                  // clipping planes
            cam.farClipPlane = farClip;
            cam.cullingMask = cullingMask;                 // which layers the camera draws
            cam.clearFlags = CameraClearFlags.SolidColor;  // background
            cam.backgroundColor = background;
            cam.depth = 0;                                 // single camera: this is the only depth
            if (rig == Rig.StandardPerspective)
            {
                cam.orthographic = false;
                cam.fieldOfView = fieldOfView;             // vertical FOV in degrees
                transform.localEulerAngles = new Vector3(20f, -30f, 0f);
            }
            else
            {
                // Isometric in Unity is usually an orthographic camera rotated 30/35° on X and 45° on Y.
                cam.orthographic = true;
                cam.orthographicSize = isometricSize;
                transform.localEulerAngles = new Vector3(30f, 45f, 0f);
            }
            Debug.Log($"3.3 {rig}: ortho={cam.orthographic} fov={cam.fieldOfView} size={cam.orthographicSize} clip={cam.nearClipPlane}/{cam.farClipPlane} mask={cam.cullingMask} bg={cam.backgroundColor}");
        }

        void Start() { Apply(); }
    }
}

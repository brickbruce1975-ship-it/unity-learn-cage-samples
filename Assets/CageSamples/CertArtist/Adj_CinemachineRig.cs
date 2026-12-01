// Adjacent (not an official OD item): a Cinemachine follow rig on top of a single Main Camera.
// Status: NOT_RUN. Has not been compiled in a Unity Editor. Requires Cinemachine 3 (in the samples project).
// Official objective 3.3 is a single Camera component; this file is extra practice, not an OD requirement.
using UnityEngine;
using Unity.Cinemachine;

namespace CageSamples.CertArtist
{
    // The official exam talks about one Camera component. In production you often keep that
    // Main Camera and let a Cinemachine Brain + virtual camera drive it. This builds a follow
    // / look-at rig around a target. Do not use this to rewrite The Orbit's ride camera.
    public class Adj_CinemachineRig : MonoBehaviour
    {
        [SerializeField] Transform followTarget;
        [SerializeField] Vector3 followOffset = new Vector3(0f, 3f, -8f);

        [ContextMenu("CAGE/Build Cinemachine Follow Rig")]
        public void Build()
        {
            var cam = Camera.main;
            if (cam == null)
            {
                Debug.LogWarning("No Main Camera in the scene.");
                return;
            }
            if (cam.GetComponent<CinemachineBrain>() == null)
                cam.gameObject.AddComponent<CinemachineBrain>();

            var vcamGo = new GameObject("CM_Follow");
            vcamGo.transform.SetParent(transform, false);
            var vcam = vcamGo.AddComponent<CinemachineCamera>();
            vcam.Priority = 10;
            if (followTarget)
            {
                vcam.Follow = followTarget;
                vcam.LookAt = followTarget;
            }
            var transposer = vcamGo.AddComponent<CinemachineFollow>();
            transposer.FollowOffset = followOffset;
            Debug.Log("Adj Cinemachine: Brain on Main Camera, virtual camera following the target. Exam objective 3.3 is still the Camera component itself (FOV, clip, culling, isometric vs standard).");
        }

        void Start() { Build(); }
    }
}

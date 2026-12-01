// Lessons: cine.brain-and-virtual-cameras, cine.dolly-cart-and-track, cine.blend-shots-on-timeline, interact.cinemachine-follow-and-orbit-cameras,
// tl.sequence-on-timeline-and-record, cc.camera-readability. Status: NOT_RUN. Cinemachine 3 + Timeline (not installed in The Orbit; no packages added there).
using UnityEngine;
using UnityEngine.Playables;
using Unity.Cinemachine;
namespace CageSamples.Cameras
{
    // The Main Camera carries a CinemachineBrain. Beats are virtual cameras switched by priority; the Brain blends them.
    public class CameraBeats : MonoBehaviour
    {
        [SerializeField] CinemachineCamera follow, wide, dolly;
        [SerializeField] CinemachineSplineDolly dollyBody;   // dolly along a SplineContainer track
        [SerializeField] PlayableDirector teaserTimeline;   // optional: Cinemachine Track on a Timeline does the cuts instead
        [SerializeField] float dollySpeed = 0.05f;
        public void Beat(string name)
        {
            follow.Priority = name == "follow" ? 20 : 0;
            wide.Priority = name == "wide" ? 20 : 0;
            dolly.Priority = name == "dolly" ? 20 : 0;
        }
        void Update() { if (dollyBody && dolly.Priority > 0) dollyBody.CameraPosition += dollySpeed * Time.deltaTime; }
        public void PlayTeaser() { if (teaserTimeline) teaserTimeline.Play(); }
    }
}

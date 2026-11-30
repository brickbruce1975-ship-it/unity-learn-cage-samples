// Lessons: anim.animator-states-blends-and-events, cc.animation-and-vfx-not-invented. Status: NOT_RUN.
using UnityEngine;
namespace CageSamples.Animation
{
    [RequireComponent(typeof(Animator))]
    public class AnimatorDriver : MonoBehaviour
    {
        static readonly int SpeedHash = Animator.StringToHash("Speed");   // blend tree parameter
        static readonly int JumpHash = Animator.StringToHash("Jump");     // trigger into a state
        Animator _a; [SerializeField] AudioSource footstep;
        void Awake() { _a = GetComponent<Animator>(); }
        public void SetSpeed(float s) { _a.SetFloat(SpeedHash, s, 0.1f, Time.deltaTime); }
        public void Jump() { _a.SetTrigger(JumpHash); }
        // Animation Event named "Footstep" on the walk clip calls this.
        public void Footstep() { if (footstep) footstep.Play(); }
    }
}

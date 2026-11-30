// UCU Artist objective 2.1 — Utilize Transform tools and the Transform component in the Inspector.
// Status: NOT_RUN. Has not been compiled in a Unity Editor.
using UnityEngine;

namespace CageSamples.CertArtist
{
    // The W/E/R/T tools in the Scene view (Move, Rotate, Scale, Rect) edit the same data as the
    // Transform component: localPosition, localEulerAngles, localScale, and the parent.
    // This helper shows the difference between local and world, and how a parent changes world position
    // without changing localPosition.
    public class Obj21_TransformTools : MonoBehaviour
    {
        [SerializeField] Vector3 localMove = new Vector3(0f, 1f, 0f);
        [SerializeField] Vector3 localEuler = new Vector3(0f, 45f, 0f);
        [SerializeField] Vector3 localScale = Vector3.one;

        [ContextMenu("CAGE/Apply Inspector-Style Local Transform")]
        public void ApplyLocal()
        {
            transform.localPosition = localMove;
            transform.localEulerAngles = localEuler;
            transform.localScale = localScale;
            Debug.Log($"{name} local pos={transform.localPosition} world pos={transform.position} local euler={transform.localEulerAngles} world euler={transform.eulerAngles} scale={transform.localScale}. A parented object keeps local values; world values change with the parent.");
        }

        void Start() { ApplyLocal(); }
    }
}

// Lessons: u6.splines-for-path-placement. Status: NOT_RUN. Uses the Unity Splines package for dressing; never a replacement for a ride's own path code.
using UnityEngine;
using UnityEngine.Splines;
namespace CageSamples.Splines
{
    public class PlaceAlongSpline : MonoBehaviour
    {
        [SerializeField] SplineContainer path; [SerializeField] GameObject prop; [SerializeField] int count = 20; [SerializeField] float sideOffset = 3f;
        [ContextMenu("Place")]
        public void Place()
        {
            for (int i = 0; i < count; i++)
            {
                float t = (i + 0.5f) / count;
                path.Evaluate(t, out var pos, out var tan, out var up);
                Vector3 side = Vector3.Cross(((Vector3)tan).normalized, ((Vector3)up).normalized);
                Instantiate(prop, (Vector3)pos + side * sideOffset, Quaternion.LookRotation((Vector3)tan, (Vector3)up), transform);
            }
        }
    }
}

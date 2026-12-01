using UnityEngine;

namespace CertificationLab
{
    public sealed class LabPickup : MonoBehaviour
    {
        public LabRoom Owner { get; set; }
        void OnTriggerEnter(Collider other)
        {
            if (Owner != null) Owner.Collect(gameObject, other.attachedRigidbody);
        }
    }
}

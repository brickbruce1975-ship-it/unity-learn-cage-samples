using UnityEngine;

namespace CertificationLab
{
    [RequireComponent(typeof(Camera))]
    public sealed class LabGradeCamera : MonoBehaviour
    {
        public LabRoom room;

        void OnRenderImage(RenderTexture source, RenderTexture destination)
        {
            if (room == null) Graphics.Blit(source, destination);
            else room.RenderGrade(source, destination);
        }
    }
}

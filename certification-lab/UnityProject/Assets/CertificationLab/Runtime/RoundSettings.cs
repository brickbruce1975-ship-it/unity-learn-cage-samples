using UnityEngine;

namespace CertificationLab
{
    public sealed class RoundSettings : ScriptableObject
    {
        [Min(.1f)] public float moveSpeed = 4;
        public Vector3[] spawnPoints;

        public static RoundSettings CreateDefault()
        {
            var settings = CreateInstance<RoundSettings>();
            settings.spawnPoints = new[] {
                new Vector3(-2,.45f,3), new Vector3(0,.45f,3), new Vector3(2,.45f,3)
            };
            return settings;
        }
    }
}

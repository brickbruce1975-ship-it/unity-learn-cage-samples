using System;
using System.Collections.Generic;
using System.Globalization;

namespace CertificationLab
{
    public enum RoundPhase { Ready, Running, Complete }

    public sealed class RoundRules
    {
        public RoundPhase Phase { get; private set; }
        public int Score { get; private set; }
        public event Action Changed;

        public bool Start()
        {
            if (Phase != RoundPhase.Ready) return false;
            Phase = RoundPhase.Running;
            Changed?.Invoke();
            return true;
        }

        public bool ScorePoint()
        {
            if (Phase != RoundPhase.Running || Score == int.MaxValue) return false;
            Score++;
            Changed?.Invoke();
            return true;
        }

        public bool Finish()
        {
            if (Phase != RoundPhase.Running) return false;
            Phase = RoundPhase.Complete;
            Changed?.Invoke();
            return true;
        }

        public bool Reset()
        {
            if (Phase != RoundPhase.Complete) return false;
            Phase = RoundPhase.Ready;
            Score = 0;
            Changed?.Invoke();
            return true;
        }

        public static float DeadZone(float value, float threshold)
        {
            if (float.IsNaN(value) || float.IsInfinity(value) || float.IsNaN(threshold) ||
                threshold < 0 || threshold >= 1) throw new ArgumentOutOfRangeException();
            float magnitude = Math.Min(1, Math.Abs(value));
            return magnitude <= threshold ? 0 : Math.Sign(value) * (magnitude - threshold) / (1 - threshold);
        }
    }

    [Serializable]
    public sealed class Part
    {
        public string id;
        public string label;
        public float massKg;

        public string Display => label + " · " + massKg.ToString("0.###", CultureInfo.InvariantCulture) + " kg";
    }

    [Serializable]
    public sealed class PartDocument { public Part[] parts; }

    public sealed class PartCatalog
    {
        public IReadOnlyList<Part> Entries { get; private set; } = Array.Empty<Part>();

        public void Replace(PartDocument source)
        {
            if (source?.parts == null || source.parts.Length == 0)
                throw new ArgumentException("At least one part is required.");
            var ids = new HashSet<string>(StringComparer.Ordinal);
            var copy = new List<Part>();
            foreach (var part in source.parts)
            {
                if (part == null || string.IsNullOrWhiteSpace(part.id) || string.IsNullOrWhiteSpace(part.label) ||
                    float.IsNaN(part.massKg) || float.IsInfinity(part.massKg) || part.massKg <= 0)
                    throw new ArgumentException("Provide an ID, name and positive mass in kg.");
                string id = part.id.Trim();
                if (!ids.Add(id)) throw new ArgumentException("Duplicate part ID: " + id);
                copy.Add(new Part { id = id, label = part.label.Trim(), massKg = part.massKg });
            }
            Entries = copy.AsReadOnly();
        }
    }
}

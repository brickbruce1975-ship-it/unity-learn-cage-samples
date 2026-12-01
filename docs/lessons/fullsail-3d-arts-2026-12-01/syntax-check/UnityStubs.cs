// Minimal API stubs so mcs can type-check MeshLodTexelAudit.cs.
// These are NOT the Unity Engine. A successful compile is COMPILED_AGAINST_STUBS,
// never COMPILED_AGAINST_UNITY. Do not ship this file into a real Unity project
// as a replacement for the engine.
using System;
using System.Collections.Generic;

namespace UnityEngine
{
    public class Object {
        public string name;
        public static implicit operator bool(Object o) { return o != null; }
    }
    public class Component : Object {
        public GameObject gameObject;
        public Transform transform;
        public T GetComponent<T>() where T : class { return null; }
        public T GetComponentInParent<T>() where T : class { return null; }
    }
    public class Behaviour : Component { public bool enabled = true; }
    public class MonoBehaviour : Behaviour {}
    public class GameObject : Object {
        public Transform transform;
        public T GetComponent<T>() where T : class { return null; }
        public T GetComponentInParent<T>() where T : class { return null; }
        public static T[] FindObjectsByType<T>(FindObjectsSortMode sort) where T : class { return new T[0]; }
    }
    public class Transform : Component {}
    public enum FindObjectsSortMode { None, InstanceID }
    public struct Vector2 { public float x, y; public Vector2(float x, float y) { this.x = x; this.y = y; } }
    public struct Vector3 {
        public float x, y, z;
        public Vector3(float x, float y, float z) { this.x = x; this.y = y; this.z = z; }
        public static Vector3 operator -(Vector3 a, Vector3 b) { return new Vector3(a.x - b.x, a.y - b.y, a.z - b.z); }
    }
    public class Mesh : Object {
        public Vector3[] vertices;
        public int[] triangles;
        public Vector2[] uv;
    }
    public class MeshFilter : Component { public Mesh sharedMesh; public Mesh mesh; }
    public class Renderer : Component {
        public Material sharedMaterial;
        public Material[] sharedMaterials;
    }
    public class MeshRenderer : Renderer {}
    public class Texture : Object { public int width; public int height; }
    public class Texture2D : Texture {}
    public class Material : Object {
        public Texture GetTexture(string name) { return null; }
        public bool HasProperty(string name) { return false; }
    }
    public class LODGroup : Component {
        public LOD[] GetLODs() { return new LOD[0]; }
    }
    public struct LOD {
        public float screenRelativeHeight;
        public Renderer[] renderers;
    }
    public static class Mathf {
        public static float Sqrt(float v) { return (float)Math.Sqrt(v); }
        public static float Abs(float v) { return Math.Abs(v); }
        public static float Max(float a, float b) { return Math.Max(a, b); }
        public static float Min(float a, float b) { return Math.Min(a, b); }
    }
    public static class Debug {
        public static void Log(object m) {}
        public static void LogWarning(object m) {}
    }
}

namespace UnityEditor
{
    public class MenuItem : Attribute {
        public MenuItem(string path) {}
        public MenuItem(string path, bool validate) {}
    }
    public static class EditorUtility {
        public static void DisplayDialog(string t, string m, string ok) {}
    }
}

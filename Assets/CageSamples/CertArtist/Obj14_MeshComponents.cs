// UCU Artist objective 1.4 — Identify mesh components including vertices, polygon faces and edges.
// Status: NOT_RUN. Has not been compiled in a Unity Editor.
using UnityEngine;

namespace CageSamples.CertArtist
{
    // Drop on a GameObject that has a MeshFilter. On play (or via the context menu) it logs
    // vertex count, triangle/face count, and a derived edge count. Unity stores triangles
    // (three indices per face); a shared edge is an unordered pair of vertex indices.
    public class Obj14_MeshComponents : MonoBehaviour
    {
        [ContextMenu("CAGE/Log Mesh Components")]
        public void LogComponents()
        {
            var filter = GetComponent<MeshFilter>();
            var mesh = filter ? filter.sharedMesh : null;
            if (mesh == null)
            {
                Debug.LogWarning("No MeshFilter with a mesh on " + name);
                return;
            }

            int verts = mesh.vertexCount;
            int tris = mesh.triangles.Length / 3;          // polygon faces as triangles
            int indexEdges = mesh.triangles.Length;        // 3 edges listed per face, many shared
            // Unique edges: each triangle has 3 edges; in a closed manifold most edges are shared by 2 faces,
            // so uniqueEdges is about (tris * 3) / 2. Submeshes, hard edges and splits raise the vertex count.
            int uniqueEdges = UniqueEdgeCount(mesh.triangles);
            Debug.Log($"{name} mesh '{mesh.name}': vertices={verts}, triangle faces={tris}, unique edges={uniqueEdges} (indexed edge listings={indexEdges}).");
        }

        static int UniqueEdgeCount(int[] triangles)
        {
            var set = new System.Collections.Generic.HashSet<long>();
            for (int i = 0; i < triangles.Length; i += 3)
            {
                Add(set, triangles[i], triangles[i + 1]);
                Add(set, triangles[i + 1], triangles[i + 2]);
                Add(set, triangles[i + 2], triangles[i]);
            }
            return set.Count;
        }

        static void Add(System.Collections.Generic.HashSet<long> set, int a, int b)
        {
            if (a > b) { var t = a; a = b; b = t; }
            set.Add(((long)a << 32) | (uint)b);
        }

        void Start() { LogComponents(); }
    }
}

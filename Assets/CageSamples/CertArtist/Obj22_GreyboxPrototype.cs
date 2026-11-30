// UCU Artist objective 2.2 — Create prototype scenes using Unity primitives and/or low poly meshes utilizing white box/grey box techniques.
// Status: NOT_RUN. Has not been compiled in a Unity Editor.
using UnityEngine;

namespace CageSamples.CertArtist
{
    // Builds a tiny greybox (placeholder volumes, no final art) from Unity primitives:
    // a floor plane, a few wall cubes, and a start marker. White-box / grey-box means
    // block the space and test the path first; swap in authored meshes later.
    public class Obj22_GreyboxPrototype : MonoBehaviour
    {
        [SerializeField] Material grey;
        [ContextMenu("CAGE/Build Greybox Room")]
        public void Build()
        {
            ClearChildren();
            Prim(PrimitiveType.Plane, "Floor", new Vector3(0f, 0f, 0f), new Vector3(2f, 1f, 2f));
            Prim(PrimitiveType.Cube, "Wall_N", new Vector3(0f, 1.5f, 10f), new Vector3(20f, 3f, 0.3f));
            Prim(PrimitiveType.Cube, "Wall_S", new Vector3(0f, 1.5f, -10f), new Vector3(20f, 3f, 0.3f));
            Prim(PrimitiveType.Cube, "Wall_E", new Vector3(10f, 1.5f, 0f), new Vector3(0.3f, 3f, 20f));
            Prim(PrimitiveType.Cube, "Wall_W", new Vector3(-10f, 1.5f, 0f), new Vector3(0.3f, 3f, 20f));
            Prim(PrimitiveType.Cylinder, "StartMarker", new Vector3(0f, 0.5f, -6f), new Vector3(0.6f, 0.5f, 0.6f));
            Debug.Log("2.2 greybox room built from primitives. Play the scene and walk the path before replacing any cube with a finished mesh.");
        }

        void Prim(PrimitiveType type, string name, Vector3 pos, Vector3 scale)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(transform, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            if (grey) go.GetComponent<Renderer>().sharedMaterial = grey;
        }

        void ClearChildren()
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                var c = transform.GetChild(i).gameObject;
                if (Application.isPlaying) Object.Destroy(c);
                else Object.DestroyImmediate(c);
            }
        }

        void Start() { Build(); }
    }
}

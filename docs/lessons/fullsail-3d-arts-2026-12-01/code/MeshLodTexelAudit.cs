// Editor-style audit for mesh triangle budgets, LODGroup presence, missing
// materials/textures, and a rough texel-density estimate from mesh UVs.
//
// COMPILED_AGAINST_STUBS only in this packet. NOT_RUN in a Unity Editor and
// not compiled against a real Unity engine. Do not treat a stub compile as
// proof that Orbit meshes were inspected.
#if UNITY_EDITOR
using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;

public static class MeshLodTexelAudit
{
    public const int DefaultTriangleBudget = 20000;
    public const int ReportedOrbitTubeDressTriangles = 115000;
    public const float DefaultMinPxPerWorldUnit = 256f;
    public const float DefaultMaxPxPerWorldUnit = 1024f;

    public struct Row
    {
        public string name;
        public int triangles;
        public bool overBudget;
        public bool hasLodGroup;
        public bool missingMaterialOrTexture;
        public bool missingUvs;
        public float meanPxPerWorldUnit;
        public string flags;
    }

    [MenuItem("CAGE/Full Sail 3D Arts/Audit Meshes (LOD + Texel)")]
    public static void MenuAudit()
    {
        var rows = AuditScene(DefaultTriangleBudget, 2048, DefaultMinPxPerWorldUnit, DefaultMaxPxPerWorldUnit);
        var sb = new StringBuilder();
        sb.AppendLine("MeshLodTexelAudit (NOT_RUN in a real Editor until James opens this in Unity).");
        sb.AppendLine("Triangle budget " + DefaultTriangleBudget + ". " + rows.Count + " MeshFilters.");
        foreach (var r in rows)
        {
            sb.AppendLine(r.name + " tris=" + r.triangles + " lod=" + r.hasLodGroup + " flags=" + r.flags);
        }
        Debug.Log(sb.ToString());
        EditorUtility.DisplayDialog("Mesh LOD / Texel audit", sb.ToString(), "OK");
    }

    public static List<Row> AuditScene(int budget, int texturePx, float minPx, float maxPx)
    {
        var filters = GameObject.FindObjectsByType<MeshFilter>(FindObjectsSortMode.None);
        var rows = new List<Row>();
        if (filters == null) return rows;
        for (int i = 0; i < filters.Length; i++)
        {
            var filter = filters[i];
            if (filter == null) continue;
            rows.Add(Inspect(filter, budget, texturePx, minPx, maxPx));
        }
        return rows;
    }

    public static Row Inspect(MeshFilter filter, int budget, int texturePx, float minPx, float maxPx)
    {
        var row = new Row();
        row.name = filter.gameObject != null ? filter.gameObject.name : "(unnamed)";
        var mesh = filter.sharedMesh != null ? filter.sharedMesh : filter.mesh;
        var flags = new List<string>();
        if (mesh == null || mesh.triangles == null)
        {
            flags.Add("no_mesh");
            row.flags = string.Join(",", flags);
            return row;
        }
        row.triangles = mesh.triangles.Length / 3;
        row.overBudget = row.triangles > budget;
        if (row.overBudget) flags.Add("over_budget");
        if (row.triangles >= ReportedOrbitTubeDressTriangles) flags.Add("at_or_above_reported_orbit_tubedress_115k");

        var lod = filter.GetComponent<LODGroup>();
        if (lod == null) lod = filter.GetComponentInParent<LODGroup>();
        row.hasLodGroup = lod != null;
        if (!row.hasLodGroup && row.overBudget) flags.Add("missing_lod_group");

        var renderer = filter.GetComponent<Renderer>();
        Texture tex = null;
        if (renderer == null || renderer.sharedMaterial == null)
        {
            row.missingMaterialOrTexture = true;
            flags.Add("missing_material");
        }
        else
        {
            var mat = renderer.sharedMaterial;
            tex = mat.GetTexture("_BaseMap");
            if (tex == null) tex = mat.GetTexture("_MainTex");
            if (tex == null)
            {
                row.missingMaterialOrTexture = true;
                flags.Add("missing_texture");
            }
        }

        if (mesh.uv == null || mesh.uv.Length == 0)
        {
            row.missingUvs = true;
            flags.Add("missing_uvs");
        }
        else if (mesh.vertices != null && mesh.triangles.Length >= 3)
        {
            int px = texturePx;
            if (tex != null && tex.width > 0) px = tex.width;
            float sum = 0f;
            int samples = 0;
            var tris = mesh.triangles;
            var verts = mesh.vertices;
            var uvs = mesh.uv;
            for (int t = 0; t + 2 < tris.Length; t += 3)
            {
                int ia = tris[t], ib = tris[t + 1], ic = tris[t + 2];
                if (ia >= verts.Length || ib >= verts.Length || ic >= verts.Length) continue;
                if (ia >= uvs.Length || ib >= uvs.Length || ic >= uvs.Length) continue;
                float world = TriangleArea(verts[ia], verts[ib], verts[ic]);
                float uv = UvArea(uvs[ia], uvs[ib], uvs[ic]);
                if (world <= 0f || uv <= 0f) continue;
                sum += (px * Mathf.Sqrt(uv)) / Mathf.Sqrt(world);
                samples++;
            }
            if (samples > 0)
            {
                row.meanPxPerWorldUnit = sum / samples;
                if (row.meanPxPerWorldUnit < minPx || row.meanPxPerWorldUnit > maxPx)
                    flags.Add("density_out_of_range");
            }
            else flags.Add("no_usable_uv_density");
        }
        row.flags = string.Join(",", flags);
        return row;
    }

    public static float TriangleArea(Vector3 a, Vector3 b, Vector3 c)
    {
        var ab = b - a;
        var ac = c - a;
        float cx = ab.y * ac.z - ab.z * ac.y;
        float cy = ab.z * ac.x - ab.x * ac.z;
        float cz = ab.x * ac.y - ab.y * ac.x;
        return 0.5f * Mathf.Sqrt(cx * cx + cy * cy + cz * cz);
    }

    public static float UvArea(Vector2 a, Vector2 b, Vector2 c)
    {
        float ax = b.x - a.x, ay = b.y - a.y;
        float bx = c.x - a.x, by = c.y - a.y;
        return 0.5f * Mathf.Abs(ax * by - ay * bx);
    }
}
#endif

using System;
using UnityEngine;

[ExecuteAlways]
public sealed class JalanBerkelok : MonoBehaviour
{
    [Tooltip("Geser titik anak pada sumbu lokal X dan Z. Urutkan dari awal ke akhir.")]
    public Transform points;
    [Range(0, .4f)] public float drift = .17f;
    [HideInInspector] public Transform[] anchors;
    [HideInInspector] public MeshFilter[] strips;

    Vector2[] knots;
    Mesh[] meshes;

    void OnEnable()
    {
        if (points != null) Refresh();
    }

#if UNITY_EDITOR
    void Update()
    {
        if (!Application.isPlaying && points != null) Refresh();
    }

    void OnDrawGizmos()
    {
        if (!points || knots == null) return;
        Gizmos.color = Color.yellow;
        foreach (Transform point in points) Gizmos.DrawWireSphere(point.position, .42f);
    }
#endif

    void OnDestroy()
    {
        if (meshes == null) return;
        foreach (var mesh in meshes)
        {
            if (Application.isPlaying) Destroy(mesh);
            else DestroyImmediate(mesh);
        }
    }

    Vector2 Knot(int i)
    {
        Vector3 p = transform.InverseTransformPoint(points.GetChild(i).position);
        return new Vector2(p.x, p.z);
    }

    public void Refresh()
    {
        int count = points.childCount;
        bool changed = knots == null || knots.Length != count;
        for (int i = 0; !changed && i < count; i++)
            changed = knots[i] != Knot(i);
        if (!changed) return;

        knots = new Vector2[count];
        for (int i = 0; i < count; i++) knots[i] = Knot(i);
        Array.Sort(knots, (a, b) => a.y.CompareTo(b.y));
        foreach (var anchor in anchors)
        {
            if (!anchor) continue;
            float z = transform.InverseTransformPoint(anchor.position).z;
            anchor.SetPositionAndRotation(World(new Vector3(0, 0, z)), Facing(z));
        }
        meshes ??= new Mesh[strips.Length];
        for (int i = 0; i < strips.Length; i++)
        {
            if (!strips[i]) continue;
            meshes[i] ??= new Mesh { name = strips[i].name, hideFlags = HideFlags.DontSave };
            BendStrip(strips[i], meshes[i]);
        }
    }

    // Half-cosine spans meet with a common forward tangent at each bend.
    float Center(float z, out float slope)
    {
        slope = 0;
        if (knots.Length == 0) return 0;
        if (z <= knots[0].y) return knots[0].x;
        for (int i = 1; i < knots.Length; i++)
        {
            Vector2 end = knots[i];
            if (z > end.y) continue;
            Vector2 start = knots[i - 1];
            float span = Mathf.Max(.01f, end.y - start.y);
            float angle = (z - start.y) * Mathf.PI / span;
            float amplitude = .5f * (end.x - start.x);
            slope = amplitude * Mathf.PI * Mathf.Sin(angle) / span;
            return start.x + amplitude * (1 - Mathf.Cos(angle));
        }
        return knots[knots.Length - 1].x;
    }

    public float Heading(float z)
    {
        Center(z, out float slope);
        return Mathf.Atan(slope);
    }

    public Quaternion Facing(float z) =>
        transform.rotation * Quaternion.Euler(0, Heading(z) * Mathf.Rad2Deg, 0);

    public Vector3 World(Vector3 road)
    {
        float center = Center(road.z, out float slope);
        float offset = road.x / Mathf.Sqrt(1 + slope * slope);
        return transform.TransformPoint(center + offset, road.y, road.z - offset * slope);
    }

    // Project a scene object onto the road normal. Lane offsets are at most 5 m.
    public Vector3 Coordinates(Transform item)
    {
        Vector3 p = transform.InverseTransformPoint(item.position);
        float lo = p.z - 6, hi = p.z + 6;
        for (int i = 0; i < 17; i++)
        {
            float mid = (lo + hi) * .5f;
            float dx = p.x - Center(mid, out float slope);
            if (dx * slope + p.z - mid > 0) lo = mid;
            else hi = mid;
        }
        float z = (lo + hi) * .5f;
        float lateral = p.x - Center(z, out float gradient);
        return new Vector3(lateral * Mathf.Sqrt(1 + gradient * gradient), p.y, z);
    }

    void BendStrip(MeshFilter filter, Mesh mesh)
    {
        Transform strip = filter.transform;
        int segments = Mathf.Max(2, Mathf.CeilToInt(strip.localScale.z * 3));
        var vertices = new Vector3[(segments + 1) * 8];
        var triangles = new int[segments * 24];
        for (int i = 0; i <= segments; i++)
        {
            float z = (float)i / segments - .5f;
            for (int side = 0; side < 4; side++)
            {
                float x = side == 0 || side == 3 ? -.5f : .5f;
                float y = side < 2 ? .5f : -.5f;
                Vector3 local = transform.InverseTransformPoint(strip.TransformPoint(x, y, z));
                Vector3 vertex = strip.InverseTransformPoint(World(local));
                int index = i * 8 + side * 2;
                vertices[index] = vertices[i * 8 + (side * 2 + 7) % 8] = vertex;
                if (i == segments) continue;
                int t = i * 24 + side * 6;
                triangles[t] = index;
                triangles[t + 1] = index + 8;
                triangles[t + 2] = index + 1;
                triangles[t + 3] = index + 1;
                triangles[t + 4] = index + 8;
                triangles[t + 5] = index + 9;
            }
        }
        mesh.Clear();
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        filter.sharedMesh = mesh;
    }
}

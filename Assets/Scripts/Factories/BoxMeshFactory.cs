using System.Collections.Generic;
using UnityEngine;

namespace GravityShift
{
    // The level is built from stretched cubes, and a stretched cube stretches its texture too.
    // This gives each cube size a unit-cube mesh whose UVs are measured in metres, so textures keep the same scale on every face.
    public static class BoxMeshFactory
    {
        static readonly Dictionary<Vector3Int, Mesh> cache = new Dictionary<Vector3Int, Mesh>();

        public static Mesh Get(Vector3 size, float tileMeters = 2f)
        {
            var key = new Vector3Int(Mathf.RoundToInt(size.x * 100f), Mathf.RoundToInt(size.y * 100f), Mathf.RoundToInt(size.z * 100f));
            Mesh mesh;
            if (cache.TryGetValue(key, out mesh) && mesh != null) return mesh;
            mesh = Build(size, tileMeters);
            mesh.name = "Box_" + key.x + "x" + key.y + "x" + key.z;
            cache[key] = mesh;
            return mesh;
        }

        static Mesh Build(Vector3 size, float tile)
        {
            var vertices = new List<Vector3>();
            var normals = new List<Vector3>();
            var uvs = new List<Vector2>();
            var triangles = new List<int>();

            AddFace(vertices, normals, uvs, triangles, Vector3.right, Vector3.forward, Vector3.up, size, tile);
            AddFace(vertices, normals, uvs, triangles, Vector3.left, Vector3.back, Vector3.up, size, tile);
            AddFace(vertices, normals, uvs, triangles, Vector3.up, Vector3.right, Vector3.forward, size, tile);
            AddFace(vertices, normals, uvs, triangles, Vector3.down, Vector3.left, Vector3.forward, size, tile);
            AddFace(vertices, normals, uvs, triangles, Vector3.forward, Vector3.left, Vector3.up, size, tile);
            AddFace(vertices, normals, uvs, triangles, Vector3.back, Vector3.right, Vector3.up, size, tile);

            var mesh = new Mesh();
            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            return mesh;
        }

        static void AddFace(List<Vector3> v, List<Vector3> n, List<Vector2> uv, List<int> t,
                            Vector3 normal, Vector3 right, Vector3 up, Vector3 size, float tile)
        {
            float w = Vector3.Scale(right, size).magnitude / tile;
            float h = Vector3.Scale(up, size).magnitude / tile;
            int i = v.Count;
            Vector3 c = normal * 0.5f;
            v.Add(c - right * 0.5f - up * 0.5f); uv.Add(new Vector2(0, 0));
            v.Add(c + right * 0.5f - up * 0.5f); uv.Add(new Vector2(w, 0));
            v.Add(c - right * 0.5f + up * 0.5f); uv.Add(new Vector2(0, h));
            v.Add(c + right * 0.5f + up * 0.5f); uv.Add(new Vector2(w, h));
            for (int k = 0; k < 4; k++) n.Add(normal);

            // Unity front faces are clockwise seen from outside; pick the winding that matches this face's orientation
            bool flip = Vector3.Dot(Vector3.Cross(right, up), normal) > 0f;
            if (!flip) { t.Add(i); t.Add(i + 2); t.Add(i + 1); t.Add(i + 2); t.Add(i + 3); t.Add(i + 1); }
            else       { t.Add(i); t.Add(i + 1); t.Add(i + 2); t.Add(i + 2); t.Add(i + 1); t.Add(i + 3); }
        }
    }
}

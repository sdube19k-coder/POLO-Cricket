using System.Collections.Generic;
using UnityEngine;

namespace Polo.Cricket
{
    /// <summary>Batch spectators by animation phase and colour. No per-person Update calls.</summary>
    public sealed class StandCrowd : MonoBehaviour
    {
        public Vector3 Focus { get; private set; }
        readonly Transform[] groups = new Transform[4];
        readonly List<Object> owned = new List<Object>();
        readonly List<Vector3> vertices = new List<Vector3>();
        readonly List<int> triangles = new List<int>();

        public void Build(Vector3 centre, Vector3 forward, Vector3 side)
        {
            Focus = centre + side * 32 + Vector3.up * 3.1f;
            Color[] shirts = { new Color(.13f,.56f,.96f), new Color(1,.48f,.12f),
                new Color(.12f,.82f,.67f), new Color(.92f,.9f,.8f) };
            for (int phase = 0; phase < groups.Length; phase++)
            {
                var group = new GameObject("Supporters " + phase).transform;
                groups[phase] = group;
                group.SetParent(transform, false);
                group.position = centre;
                group.rotation = Quaternion.LookRotation(forward);
                for (int row = 0; row < 3; row++)
                for (int seat = -17; seat < 18; seat++)
                {
                    if ((seat + 20 + row) % 4 != phase) continue;
                    Vector3 torso = new Vector3(31.8f + 1.9f * row, 1.52f + row, seat * .56f);
                    Box(torso, new Vector3(.31f,.82f,.4f));
                    Box(torso + Vector3.up * .55f, Vector3.one * .27f);
                    if ((seat + 18) % 7 == 0)
                    {
                        Box(torso + new Vector3(-.2f,.7f,.2f), new Vector3(.025f,1.8f,.025f));
                        Box(torso + new Vector3(-.2f,1.4f,.53f), new Vector3(.035f,.4f,.66f));
                    }
                }
                var mesh = new Mesh { name = "Stand section" };
                mesh.SetVertices(vertices);
                mesh.SetTriangles(triangles, 0);
                mesh.RecalculateNormals();
                group.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
                var material = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = shirts[phase] };
                group.gameObject.AddComponent<MeshRenderer>().sharedMaterial = material;
                owned.Add(mesh);
                owned.Add(material);
                vertices.Clear();
                triangles.Clear();
            }
        }

        void Box(Vector3 centre, Vector3 size)
        {
            for (int axis = 0; axis < 3; axis++)
            for (int sign = -1; sign <= 1; sign += 2)
            {
                Vector3 normal = Vector3.zero, tangent = Vector3.zero;
                normal[axis] = sign;
                tangent[(axis + 1) % 3] = 1;
                Vector3 up = Vector3.Cross(normal, tangent);
                int start = vertices.Count;
                foreach (var corner in new[] { -tangent-up, tangent-up, tangent+up, -tangent+up })
                    vertices.Add(centre + Vector3.Scale(size, normal + corner) * .5f);
                triangles.AddRange(new[] { start,start+1,start+2,start,start+2,start+3 });
            }
        }

        public void React(int runs, float seconds)
        {
            for (int i = 0; i < groups.Length; i++)
            {
                float t = Mathf.Max(0, seconds - i * .04f);
                float jump = runs == 4 ? .45f : runs > 0 ? .14f : 0;
                float lift = runs == 0 ? -.18f * Mathf.Sin(Mathf.Clamp01(t) * Mathf.PI) :
                    jump * Mathf.Abs(Mathf.Sin(t * 10)) * Mathf.Exp(-t);
                Vector3 position = groups[i].position;
                position.y = Focus.y - 3.1f + lift;
                groups[i].position = position;
            }
        }

        void OnDestroy()
        {
            foreach (var item in owned) Destroy(item);
        }
    }
}

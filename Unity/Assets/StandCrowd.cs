using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Polo.Cricket
{
    /// <summary>Four shared cheering phases. Each section is a single mesh with
    /// vertex colours and an arm pose, so its cost stays independent of bone count.</summary>
    public sealed class StandCrowd : MonoBehaviour
    {
        public Vector3 Focus { get; private set; }
        readonly MeshRenderer[] groups = new MeshRenderer[4];
        readonly List<Object> owned = new List<Object>();
        readonly List<Vector3> vertices = new List<Vector3>();
        readonly List<Vector3> cheer = new List<Vector3>();
        readonly List<Color32> colours = new List<Color32>();
        readonly List<int> triangles = new List<int>();
        readonly System.Random random = new System.Random(73);
        static readonly Color32 Navy = new Color32(19,34,58,255);
        static readonly Color32 White = new Color32(252,242,219,255);
        static readonly Color32[] Shirts = { new Color32(28,95,196,255), new Color32(252,91,41,255),
            new Color32(11,181,161,255), White, new Color32(248,176,41,255), Navy };
        static readonly Color32[] Skin = { new Color32(177,97,54,255), new Color32(116,63,40,255),
            new Color32(224,151,99,255), new Color32(206,128,77,255) };
        static readonly Vector3 Up = Vector3.up, Front = Vector3.left, Across = Vector3.forward;
        float baseY;
        MaterialPropertyBlock motion;

        public void Build(Vector3 centre, Vector3 forward, Vector3 side)
        {
            // Unity requires native rendering resources to be created after AddComponent.
            motion = new MaterialPropertyBlock();
            centre -= side * .44f + Up * .26f;
            baseY = centre.y;
            Focus = centre + side * 33 + Up * 3.15f;
            var shader = Resources.Load<Shader>("Supporters");
            var material = new Material(shader);
            owned.Add(material);
            for (int phase = 0; phase < groups.Length; phase++)
            {
                var group = new GameObject("Terrace " + phase).transform;
                group.SetParent(transform, false);
                group.position = centre;
                group.rotation = Quaternion.LookRotation(forward);
                for (int row = 0; row < 6; row++)
                for (int seat = -16; seat <= 16; seat++)
                {
                    if ((seat + 20 + row) % 4 != phase || Mathf.Abs(seat) == 9) continue;
                    float angle = (seat + .35f * (row%2)) * .0187f;
                    float radius = 31.54f + .86f * row;
                    float rise = 1.04f + row*.53f + (float)random.NextDouble()*.12f;
                    var feet = new Vector3(radius*Mathf.Cos(angle), rise, radius*Mathf.Sin(angle));
                    Fan(feet, row, seat);
                }
                var mesh = new Mesh { name = "Home supporters", indexFormat = IndexFormat.UInt32 };
                mesh.SetVertices(vertices);
                mesh.SetTriangles(triangles, 0);
                mesh.SetColors(colours);
                mesh.SetUVs(1,cheer);
                mesh.RecalculateNormals();
                var bounds = mesh.bounds;
                bounds.Expand(2);
                mesh.bounds = bounds;
                group.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
                groups[phase] = group.gameObject.AddComponent<MeshRenderer>();
                groups[phase].sharedMaterial = material;
                groups[phase].shadowCastingMode = ShadowCastingMode.Off;
                owned.Add(mesh);
                vertices.Clear(); triangles.Clear(); cheer.Clear(); colours.Clear();
            }
        }

        void Fan(Vector3 feet, int row, int seat)
        {
            Color32 skin = Skin[random.Next(Skin.Length)];
            Color32 shirt = Shirts[random.Next(Shirts.Length)];
            Color32 accent = shirt.r > 225 ? Navy : White;
            float height = .87f + .21f*(float)random.NextDouble();
            var neck = feet + Up * height;
            var head = neck + Up * .144f;
            var hip = feet + Up*.39f;
            float build = .84f + .21f*(float)random.NextDouble();
            var chest = neck-Up*.12f;
            Tube(hip,chest,.137f*build,.179f*build,shirt);
            Tube(chest,neck,.179f*build,.092f,shirt);
            Tube(neck-Up*.012f,neck+Up*.075f,.074f,.058f,skin);
            Tube(chest-Up*.067f,chest-Up*.034f,.181f*build,.183f*build,accent);
            float energy = .61f + .46f*(float)random.NextDouble();
            Tube(neck-Up*.023f,neck,.12f,.094f,accent);
            Oval(head, new Vector3(.111f,.146f,.106f),skin);
            Oval(head+Up*.084f-Front*.012f,new Vector3(.117f,.082f,.115f),Navy);
            if (random.Next(3)==0)
            {
                Oval(head+Up*.107f,new Vector3(.123f,.085f,.124f),shirt);
                Oval(head+Up*.076f+Front*.105f,new Vector3(.087f,.012f,.109f),accent);
            }
            Oval(head+Front*.109f-Up*.014f,new Vector3(.023f,.025f,.019f),skin);
            Oval(head+Front*.105f-Up*.055f,new Vector3(.009f,.009f,.038f),Navy);
            for (int s=-1; s<=1; s+=2)
            {
                Vector3 outwards = Across*s;
                Oval(head+Front*.101f+Up*.022f+outwards*.042f,new Vector3(.009f,.012f,.009f),Navy);
                Vector3 knee = hip + outwards*.095f + Front*.32f;
                Tube(hip+outwards*.08f,knee,.084f,.074f,Navy);
                Tube(knee,knee-Up*.36f,.068f,.044f,Navy);
                Oval(knee-Up*.36f+Front*.05f,new Vector3(.13f,.047f,.057f),accent);
                Vector3 shoulder = neck + outwards*(.15f*build) - Up*.104f;
                Vector3 elbow = shoulder + outwards*.052f + Front*.145f - Up*.235f;
                Vector3 hand = elbow + Front*.18f + Up*.14f - outwards*.135f;
                // Both spans interpolate the same elbow and wrist offsets.
                Vector3 lift = (Up*.446f - Front*.035f)*energy;
                Vector3 reach = (Up*.58f + outwards*.185f - Front*.245f)*energy;
                Oval(shoulder,new Vector3(.084f,.084f,.083f),shirt);
                Oval(elbow,new Vector3(.055f,.056f,.055f),skin,lift);
                Tube(shoulder,elbow,.076f,.054f,shirt,default,lift);
                Tube(elbow,hand,.05f,.037f,skin,lift,reach);
                Oval(hand,new Vector3(.049f,.066f,.049f),skin,reach);
                if (s == 1 && row%2 == 1 && (seat+row)%6 == 0)
                {
                    Vector3 pole = hand+Up*.89f;
                    Tube(hand,pole,.011f,.011f,White,reach,reach);
                    for(int stripe=0;stripe<3;stripe++)
                    {
                        Vector3 a=pole-Up*(.105f*stripe);
                        Vector3 b=a+Across*.56f+Front*.06f;
                        int n=vertices.Count;
                        foreach(var p in new[]{a,b,b-Up*.108f,a-Up*.108f})
                            Vertex(p,stripe==1?White:shirt,reach);
                        triangles.AddRange(new[]{n,n+1,n+2,n,n+2,n+3});
                    }
                }
            }
        }

        void Vertex(Vector3 point, Color32 tint, Vector3 offset)
        {
            vertices.Add(point);
            colours.Add(tint);
            cheer.Add(offset);
        }

        void Tube(Vector3 a, Vector3 b, float radiusA, float radiusB, Color32 color,
                  Vector3 raiseA=default, Vector3 raiseB=default)
        {
            Vector3 axis=(b-a).normalized;
            Vector3 u=Vector3.Cross(axis,Across).normalized, v=Vector3.Cross(axis,u);
            // Orient each end ring midway through the lift so a sleeve never
            // turns edge-on at the cheering peak.
            if ((raiseB-raiseA).sqrMagnitude > .001f)
            {
                axis=(b-a+(raiseB-raiseA)*.52f).normalized;
                u=Vector3.Cross(axis,Across).normalized;
                v=Vector3.Cross(axis,u);
            }
            int first=vertices.Count;
            for(int i=0;i<8;i++)
            {
                float t=i*Mathf.PI/4;
                Vector3 r=u*Mathf.Cos(t)+v*Mathf.Sin(t);
                Vertex(a+r*radiusA,color,raiseA);
                Vertex(b+r*radiusB,color,raiseB);
                int x=first+2*i, y=first+2*((i+1)%8);
                triangles.AddRange(new[]{x,y,x+1,y,y+1,x+1});
            }
        }

        void Oval(Vector3 centre, Vector3 radius, Color32 color, Vector3 offset=default)
        {
            int start=vertices.Count;
            for(int ring=0;ring<=4;ring++)
            for(int i=0;i<8;i++)
            {
                float a=i*Mathf.PI/4, b=(ring-2)*Mathf.PI/4;
                var unit=new Vector3(Mathf.Cos(a)*Mathf.Cos(b),Mathf.Sin(b),Mathf.Sin(a)*Mathf.Cos(b));
                Vertex(centre+Vector3.Scale(radius,unit),color,offset);
                if(ring==0) continue;
                int x=start+ring*8+i, y=start+ring*8+(i+1)%8;
                triangles.AddRange(new[]{x-8,x,y,y,y-8,x-8});
            }
        }

        public void React(int runs, float seconds)
        {
            for(int i=0;i<groups.Length;i++)
            {
                float t=Mathf.Max(0,seconds-i*.045f);
                float enthusiasm=runs>=4?1:runs>0?.48f:0;
                float raise=Mathf.SmoothStep(0,1,t*5)*Mathf.Exp(-t*.58f)*enthusiasm;
                motion.SetFloat("_Cheer",raise*(1+.1f*Mathf.Sin(t*17)));
                groups[i].SetPropertyBlock(motion);
                var position=groups[i].transform.position;
                position.y=baseY+(runs==0 ? -.11f*Mathf.Sin(Mathf.Clamp01(t)*Mathf.PI) :
                    .18f*raise*Mathf.Abs(Mathf.Sin(t*10)));
                groups[i].transform.position=position;
            }
        }

        void OnDestroy()
        {
            foreach(var item in owned) Destroy(item);
        }
    }
}

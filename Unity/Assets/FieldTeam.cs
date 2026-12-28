using UnityEngine;
using System.Collections.Generic;

namespace Polo.Cricket
{
    /// <summary>Pitch-local metres. One reusable vertex buffer for the entire fielding side
    /// and both runners. All poses derive from the delivery clock, including on replay.</summary>
   public sealed class FieldTeam : MonoBehaviour
    {
        static readonly Vector3 U=Vector3.up, F=Vector3.forward, R=Vector3.right;
        static readonly Vector3[] Stations = {
            new Vector3(-4,0,8), new Vector3(8,0,3), new Vector3(-8,0,-1),
            new Vector3(5,0,20), new Vector3(17,0,16), new Vector3(-19,0,10),
            new Vector3(-13,0,21), new Vector3(11,0,-6), new Vector3(1,0,31),
            new Vector3(0,0,-4.4f)
        };
        static readonly Color32 Red=new Color32(249,67,24,255), Navy=new Color32(16,32,64,255),
            Blue=new Color32(30,93,248,255), Skin=new Color32(172,94,57,255),
            White=new Color32(247,245,218,255), Gold=new Color32(255,192,48,255);
        readonly List<Vector3> points=new List<Vector3>(16000);
        readonly List<Color32> colors=new List<Color32>(16000);
        readonly List<int> indices=new List<int>(90000);
        Mesh mesh;
        Material material;
        bool building, hadRunners;
        static readonly Vector3[] Ring = new Vector3[8];

        public void Init(Vector3 ground,Vector3 forward)
        {
            transform.SetPositionAndRotation(ground,Quaternion.LookRotation(forward));
            mesh=new Mesh { name="Field XI" };
            mesh.MarkDynamic();
            gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            material=new Material(Resources.Load<Shader>("Supporters"));
            gameObject.AddComponent<MeshRenderer>().sharedMaterial=material;
            for(int i=0;i<8;i++) Ring[i]=new Vector3(Mathf.Cos(i*Mathf.PI/4),Mathf.Sin(i*Mathf.PI/4),0);
        }

        void OnDestroy() { Destroy(mesh); Destroy(material); }

        // Four rings form a rounded limb. Only positions change during a delivery.
        void Limb(Vector3 a,Vector3 b,float radius,Color32 color)
        {
            Vector3 axis=(b-a).normalized;
            Vector3 x=Vector3.Cross(axis,Mathf.Abs(axis.z)>.9f?R:F).normalized*radius;
            Vector3 y=Vector3.Cross(axis,x);
            for(int j=0;j<4;j++)
            {
                Vector3 centre=j==0?a-axis*radius*.7f:j==1?a:j==2?b:b+axis*radius*.7f;
                float scale=j==0||j==3?.05f:1;
                int start=points.Count;
                for(int i=0;i<8;i++)
                {
                    points.Add(centre+(x*Ring[i].x+y*Ring[i].y)*scale);
                    if(!building) continue;
                    colors.Add(color);
                    if(j==0) continue;
                    int m=start+i,n=start+(i+1)%8;
                    indices.Add(m-8); indices.Add(n-8); indices.Add(m);
                    indices.Add(n-8); indices.Add(n); indices.Add(m);
                }
            }
        }

        void Player(Vector3 foot,Vector3 facing,float stride,float crouch,float dive,
                    bool runner,bool keeper,float reach,Vector3 hands)
        {
            Vector3 front=Vector3.ProjectOnPlane(facing,U).normalized;
            Vector3 right=Vector3.Cross(U,front);
            Color32 shirt=runner?Blue:Red;
            Vector3 hip=foot+U*(.89f-.27f*crouch-.62f*dive+.055f*Mathf.Abs(stride));
            Vector3 spine=Vector3.Slerp(U,front,.12f+.24f*crouch+.68f*dive);
            Vector3 shoulder=hip+spine*.51f;
            Vector3 head=shoulder+spine*.235f;
            Limb(hip,hip+spine*.15f,.162f,Navy);
            Limb(hip+spine*.14f,shoulder,.19f,shirt);
            Limb(head-spine*.064f,head+spine*.055f,.12f,Skin);
            Limb(head+U*.064f,head+U*.085f,.134f,runner?Navy:shirt);
            Limb(head+U*.071f+front*.16f-right*.104f,head+U*.071f+front*.16f+right*.104f,.023f,Gold);
            for(int s=-1;s<=1;s+=2)
            {
                float step=s*stride;
                Vector3 lateral=right*s;
                Vector3 ankle=foot+lateral*(.14f+.14f*crouch)+front*(step*.43f-dive*.81f)
                    +U*(.095f+.21f*Mathf.Max(0,-step)+.2f*dive);
                Vector3 knee=(hip+lateral*.11f+ankle)*.5f+front*(.105f+.2f*crouch);
                Limb(hip+lateral*.093f,knee,.099f,Navy);
                Limb(knee,ankle,.077f,runner?White:Navy);
                Limb(ankle,ankle+front*.155f,.072f,White);
                Vector3 upper=shoulder+lateral*.195f;
                Vector3 elbow=upper-U*.285f+front*(-step*.26f+.2f*crouch);
                Vector3 glove=elbow+front*.22f-U*(.15f+step*.21f);
                glove=Vector3.Lerp(glove,hands+lateral*.075f,reach);
                elbow=Vector3.Lerp(elbow,(upper+glove)*.5f+lateral*.07f-U*.056f,reach);
                Limb(upper,elbow,.078f,shirt);
                Limb(elbow,glove,.056f,Skin);
                Limb(glove,glove+front*.046f,keeper?.112f:.069f,runner||keeper?White:Skin);
                if(runner && s==1) Limb(glove-U*.16f,glove-U*.47f-front*.44f,.053f,Gold);
            }
        }

        static float Ease(float t) => Mathf.SmoothStep(0,1,t);
        static Vector3 Ground(Vector3 p) => new Vector3(p.x,0,p.z);

        public Vector3 Pose(QuickOver game,Vector3 world)
        {
            float t=(float)game.Frame-84;
            bool running=game.Running, caught=game.Caught;
            Vector3 ball=transform.InverseTransformPoint(world);
            var delivery=game.Ball;
            Vector3 origin=new Vector3((float)delivery.Line,.26f+(float)delivery.Height,(float)delivery.Depth);
            int slot=(int)delivery.Shot;
            int active=game.Edge?9:slot+(running && game.Deep?3:0);
            float pickup=caught?35:game.Deep?39:27;
            var flight=new DriveFlight(pickup/35,game.Deep?2:1,game.Timing,delivery);
            Vector3 stop=origin+new Vector3((float)flight.Side,(float)flight.Vertical,(float)flight.Forward);
            if(caught) stop=game.Edge?new Vector3(1.2f,.73f,-3.9f):Stations[slot]+R*2.55f+U*.62f;
            Vector3 wicket=new Vector3(0,.55f,-1.87f);
            float collect=Ease((t-pickup)/7);
            float send=Mathf.Clamp01((t-pickup-7)/((float)game.ReturnFrame-84-pickup-7));
            Vector3 release=Ground(stop)+U*1.39f;
            if(caught)
            {
                float u=Mathf.Clamp01(t/pickup);
                ball=Vector3.Lerp(origin,stop,u)+U*(game.Edge?1.3f:5.4f)*u*(1-u);
            }
            else if(running)
            {
                var shot=new DriveFlight(Mathf.Min(t,pickup)/35,game.Deep?2:1,game.Timing,delivery);
                ball=origin+new Vector3((float)shot.Side,(float)shot.Vertical,(float)shot.Forward);
                if(t>=pickup) ball=Vector3.Lerp(Vector3.Lerp(stop,release,collect),wicket,send)+U*3*send*(1-send);
            }
            else if(game.Missed && !game.Wicket)
            {
                ball=Vector3.Lerp(origin,new Vector3(.32f,.65f,-3.9f),Mathf.Clamp01(t/12));
            }

            points.Clear();
            building=mesh.vertexCount==0 || hadRunners!=running;
            hadRunners=running;
            if(building) { mesh.Clear(); colors.Clear(); indices.Clear(); }
            for(int i=0;i<Stations.Length;i++)
            {
                Vector3 p=Stations[i], face=-p, hands=ball;
                float stride=0, crouch=i==9?.92f:.24f, dive=0, reach=0;
                if((running||caught) && i==active)
                {
                    Vector3 direction=(Ground(stop)-p).normalized;
                    float chase=Ease(t/pickup);
                    // Absorb the landing after the hands close around the ball.
                    float land=caught?Ease((t-pickup)/10):0;
                    float stretch=Ease((t-pickup+13)/13);
                    dive=caught?stretch:0;
                    reach=stretch;
                    crouch=caught?0:stretch*(1-collect);
                    face=direction;
                    p=Vector3.Lerp(p,Ground(stop)-direction*(caught?1.13f:.65f),chase);
                    stride=Mathf.Sin(t*.51f)*Mathf.Sin(chase*Mathf.PI);
                    p-=U*.085f*land;
                    if(caught) ball-=U*.36f*land;
                    hands=running?Vector3.Lerp(stop,release,collect):stop-U*.36f*land;
                }
                else if(i==9 && running)
                {
                    p=Vector3.Lerp(p,wicket-U*.55f-F*.55f,Ease(t/30));
                    hands=wicket;
                    reach=Ease((t-18)/13);
                }
                else if(i==9 && game.Missed && !game.Wicket)
                {
                    reach=Ease(t/12);
                }
                else if(t>0 && !game.Missed && i!=9)
                {
                    Vector3 delta=Ground(ball)-p;
                    float move=Ease(t/32);
                    p+=Vector3.ClampMagnitude(delta,3)*move*.65f;
                    stride=Mathf.Sin(t*.52f)*Mathf.Sin(move*Mathf.PI);
                    face=delta;
                }
                Player(p,face,stride,crouch,dive,false,i==9,reach,hands);
            }
            // Keep the non-striker visible at the far crease between deliveries.
            for(int i=0;i<(running?2:1);i++)
            {
                float progress=running?(float)game.Crossing(game.Frame):0;
                float z=Mathf.Lerp(-1.12f,19.72f,i==0?1-progress:progress);
                float dir=(i==0?-1:1)*(game.SecondCall.HasValue && game.Frame>=game.Turn?-1:1);
                float stride=progress>0 && progress<1 && !game.RunOut?Mathf.Sin(t*1.04f):0;
                Player(F*z+R*(i==0?1.12f:-1.12f),F*dir,stride,0,0,true,false,0,ball);
            }
            mesh.SetVertices(points);
            if(building) { mesh.SetColors(colors); mesh.SetTriangles(indices,0); }
            mesh.RecalculateNormals();
            return transform.TransformPoint(ball);
        }
    }
}

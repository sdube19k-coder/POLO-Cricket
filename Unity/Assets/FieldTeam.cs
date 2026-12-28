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
        readonly List<Vector3> points=new List<Vector3>(39000);
        readonly List<Color32> colors=new List<Color32>(39000);
        readonly List<int> indices=new List<int>(196000);
        Mesh mesh;
        Material material;
        bool building, hadRunners, readyPose;


        public void Init(Vector3 ground,Vector3 forward)
        {
            transform.SetPositionAndRotation(ground,Quaternion.LookRotation(forward));
            mesh=new Mesh { name="Field XI" };
            mesh.MarkDynamic();
            gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            material=new Material(Resources.Load<Shader>("FieldKit"));
            gameObject.AddComponent<MeshRenderer>().sharedMaterial=material;
            PrepareSurface();
        }

        void OnDestroy() { Destroy(mesh); Destroy(material); }

        // Each part uses the same unit surface. Normals are transformed by the
        // inverse scale so the fabric lights correctly even on a flattened chest.
        static readonly Vector3[] Surface = new Vector3[56];
        readonly List<Vector3> normals = new List<Vector3>(37000);
        static void PrepareSurface()
        {
            for(int j=0;j<7;j++)
            for(int i=0;i<8;i++)
            {
                float a=i*Mathf.PI/4, b=(j-3)*Mathf.PI/6;
                Surface[j*8+i]=new Vector3(Mathf.Cos(a)*Mathf.Cos(b),Mathf.Sin(b),Mathf.Sin(a)*Mathf.Cos(b));
            }
        }

        void Form(Vector3 centre,Vector3 up,Vector3 right,float width,float height,float depth,Color32 tint)
        {
            Vector3 z=Vector3.Cross(right,up).normalized;
            Vector3 x=Vector3.Cross(up,z);
            Vector3 nx=x/width,ny=up/height,nz=z/depth;
            x*=width; up*=height; z*=depth;
            int start=points.Count;
            for(int k=0;k<Surface.Length;k++)
            {
                Vector3 v=Surface[k];
                points.Add(centre+x*v.x+up*v.y+z*v.z);
                normals.Add((nx*v.x+ny*v.y+nz*v.z).normalized);
                if(!building) continue;
                colors.Add(tint);
                if(k<8) continue;
                int m=start+k,n=(k%8==7)?m-7:m+1;
                indices.Add(m-8); indices.Add(m); indices.Add(n);
                indices.Add(n); indices.Add(n-8); indices.Add(m-8);
            }
        }

        void Limb(Vector3 a,Vector3 b,float radius,Color32 color)
        {
            Vector3 axis=(b-a).normalized;
            Form((a+b)*.5f,axis,Mathf.Abs(axis.x)>.91f?F:R,radius,
                Vector3.Distance(a,b)*.5f+radius*.83f,radius,color);
        }

        // Analytic two-link IK, pole selects the forward knee or trailing elbow.
        static Vector3 Joint(Vector3 a,Vector3 b,Vector3 pole,float length)
        {
            Vector3 delta=b-a;
            float bend=Mathf.Sqrt(Mathf.Max(0,length*length-.25f*delta.sqrMagnitude));
            return (a+b)*.5f+Vector3.ProjectOnPlane(pole,delta).normalized*bend;
        }

        static readonly Color32 Trim=new Color32(255,144,32,255), Dark=new Color32(35,23,24,255),
            Sole=new Color32(48,63,86,255), Cord=new Color32(142,158,179,255);

        void Player(Vector3 foot,Vector3 facing,float phase,float speed,float crouch,float dive,
                    bool runner,bool keeper,float reach,Vector3 hands,float closing=0,float landing=0)
        {
            Vector3 front=Vector3.ProjectOnPlane(facing,U).normalized;
            Vector3 right=Vector3.Cross(U,front);
            Color32 shirt=runner?Blue:Red;
            float swing=Mathf.Sin(phase)*speed;
            float bounce=.055f*speed*Mathf.Abs(Mathf.Sin(phase));
            // Fold at the hips for a low pickup before reaching with the hands.
            float low=reach*(1-dive)*Mathf.Clamp01((.56f-hands.y)/.44f);
            Vector3 hip=foot+U*Mathf.Lerp(.91f-.31f*crouch+bounce-.11f*low,.27f,dive);
            Vector3 spine=Vector3.Slerp(U,front,Mathf.Lerp(.09f+.29f*crouch+.13f*speed+.46f*low,.91f,dive));
            Vector3 across=Quaternion.AngleAxis(-swing*17+landing*20,spine)*right;
            Vector3 shoulder=hip+spine*.512f;
            Vector3 neck=shoulder+spine*.09f;
            Vector3 head=neck+U*.143f+front*.056f;
            Form(hip,spine,right,.179f,.135f,.128f,Navy);
            Form(hip+spine*.18f,spine,across,.172f,.216f,.12f,shirt);
            Form(hip+spine*.38f,spine,across,.224f,.233f,.14f,shirt);
            Form(hip+spine*.085f,spine,across,.174f,.036f,.126f,Navy);
            Limb(neck-spine*.084f,head,.078f,Skin);
            Form(neck-spine*.038f,spine,across,.115f,.038f,.106f,Navy);
            Form(head,U,right,.101f,.136f,.112f,Skin);
            Form(head-U*.067f+front*.03f,U,right,.094f,.072f,.094f,Dark);
            Form(head+front*.108f-U*.015f,U,right,.022f,.034f,.026f,Skin);
            Form(head+U*.066f,U,right,.117f,.099f,.135f,keeper||runner?Navy:shirt);
            Form(head+U*.05f+front*.122f,U,right,.115f,.014f,.094f,Navy);
            Form(head+U*.094f+front*.122f,U,right,.023f,.026f,.009f,Gold);
            if(keeper)
            {
                // Wraparound grille and padded ears.
                for(int j=0;j<3;j++)
                {
                    Vector3 mid=head+front*.151f-U*(.025f+j*.04f);
                    Limb(mid-right*.111f,mid+right*.111f,.006f,Cord);
                }
            }
            for(int s=-1;s<=1;s+=2)
            {
                Vector3 lateral=right*s;
                Form(head+lateral*.041f+front*.104f+U*.014f,U,right,.017f,.009f,.008f,Dark);
                Form(head+lateral*.098f,U,right,.024f,.04f,.03f,keeper?Navy:Skin);
                if(keeper) Limb(head+lateral*.108f+front*.05f,head+lateral*.108f+front*.15f-U*.106f,.009f,Cord);

                // The support foot sweeps back while the recovering heel rises.
                float step=s*swing;
                float lift=Mathf.Max(0,s*Mathf.Cos(phase))*speed;
                Vector3 socket=hip+lateral*.094f;
                Vector3 ankle=foot+lateral*(.135f+.145f*crouch)+front*(step*.388f-.08f*crouch)
                    +U*(.098f+lift*.29f);
                ankle=Vector3.Lerp(ankle,hip-front*.824f+lateral*.165f+U*(.16f*s-.024f+landing*.055f),dive);
                ankle.y=Mathf.Max(ankle.y,.098f+.18f*dive);
                Vector3 knee=Joint(socket,ankle,front+lateral*.23f,.45f);
                knee=Vector3.Lerp(knee,hip-front*.424f+lateral*.142f+U*.045f,dive);
                Limb(socket,knee,.107f,Navy);
                Limb(socket+lateral*.096f,knee+lateral*.081f,.014f,Trim);
                Limb(knee,ankle,.083f,Navy);
                if(keeper||runner)
                {
                    Limb(knee+front*.067f,ankle+front*.068f,.085f,White);
                    Limb(knee+front*.142f,ankle+front*.142f,.017f,Cord);
                    Limb(knee+front*.087f-U*.052f,knee+front*.087f+U*.036f,.09f,White);
                }
                Vector3 toe=ankle+Vector3.Slerp(front,-U,.55f*lift+.84f*dive)*.16f;
                toe.y=Mathf.Max(.095f,toe.y);
                Limb(ankle,toe,.073f,White);
                Limb(ankle-U*.055f,toe-U*.055f,.037f,Sole);
                Limb(ankle+lateral*.06f,toe+lateral*.044f,.014f,Trim);

                Vector3 upper=shoulder+across*s*.19f;
                Limb(upper+front*.03f,upper-across*s*.119f+spine*.042f,.04f,Trim);
                Vector3 glove=upper-U*(.55f-.24f*speed)+front*(.122f-step*.42f+.16f*crouch);
                glove=Vector3.Lerp(glove,hands+lateral*(.179f-.11f*closing)-front*.027f,reach);
                /* Keep the wrist inside the two-link reach even before the ball arrives. */
                glove=upper+Vector3.ClampMagnitude(glove-upper,.67f);
                Vector3 elbow=Joint(upper,glove,lateral*.52f-U*.75f-front,.336f);
                Vector3 cuff=Vector3.Lerp(upper,elbow,.72f);
                Limb(upper,cuff,.086f,shirt);
                Limb(cuff,elbow,.064f,Skin);
                Limb(cuff,Vector3.Lerp(cuff,elbow,.32f),.073f,Navy);
                Limb(elbow,glove,.057f,Skin);
                Limb(Vector3.Lerp(elbow,glove,.72f),glove,.061f,keeper?Gold:Navy);
                Form(glove,U,right,keeper?.076f:.049f,keeper?.091f:.061f,.055f,runner||keeper?White:Skin);
                if(keeper)
                {
                    for(int digit=-1;digit<=1;digit++)
                    {
                        Vector3 finger=glove+lateral*.035f*digit;
                        Limb(finger,finger+front*.085f+U*.05f,.025f,White);
                    }
                    Limb(glove-U*.045f,glove-U*.06f+front*.088f,.032f,Navy);
                }
                if(runner && s==1) Limb(glove-U*.07f,glove-U*.47f-front*.44f,.053f,Gold);
            }
        }
        static float Ease(float t) => Mathf.SmoothStep(0,1,t);
        static Vector3 Ground(Vector3 p) => new Vector3(p.x,0,p.z);

        public Vector3 Pose(QuickOver game,Vector3 world)
        {
            float t=(float)game.Frame-84;
            // The ready stance is constant during the run-up. Keep its uploaded mesh.
            if(t<0 && readyPose) return world;
            readyPose=t<0;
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
                // Solve the launch velocity from both endpoints and flight duration.
                float u=Mathf.Clamp01(t/pickup);
                float duration=pickup/48f;
                ball=Vector3.Lerp(origin,stop,u)+U*(4.905f*duration*duration)*u*(1-u);
            }
            else if(running)
            {
                var shot=new DriveFlight(Mathf.Min(t,pickup)/35,game.Deep?2:1,game.Timing,delivery);
                ball=origin+new Vector3((float)shot.Side,(float)shot.Vertical,(float)shot.Forward);
                if(t>=pickup) ball=Vector3.Lerp(Vector3.Lerp(stop,release,collect),wicket,send)+U*(4.905f*Mathf.Pow(((float)game.ReturnFrame-84-pickup-7)/35,2))*send*(1-send);
            }
            else if(game.Missed && !game.Wicket)
            {
                ball=Vector3.Lerp(origin,new Vector3(.32f,.65f,-3.9f),Mathf.Clamp01(t/12));
            }

            points.Clear(); normals.Clear();
            building=mesh.vertexCount==0 || hadRunners!=running;
            hadRunners=running;
            if(building) { mesh.Clear(); colors.Clear(); indices.Clear(); }
            for(int i=0;i<Stations.Length;i++)
            {
                Vector3 p=Stations[i], face=-p, hands=ball;
                float phase=0, speed=0, close=0, land=0, crouch=i==9?.92f:.24f, dive=0, reach=0;
                if((running||caught) && i==active)
                {
                    Vector3 direction=(Ground(stop)-p).normalized;
                    float u=Mathf.Clamp01(t/pickup);
                    // Accelerate off the mark and brake for a ground pickup.
                    // Horizontal velocity stays constant between take-off and contact.
                    const float launch=13f/35;
                    float chase=caught?(u<launch?.5f*u*u/launch:u-.5f*launch)/(1-.5f*launch):Ease(u);
                    float stretch=Ease((t-pickup+12)/12);
                    float flightTime=Mathf.Clamp((t-13)/48,0,27f/48);
                    land=caught?Ease((t-39)/9):0;
                    dive=caught?Ease((t-10)/23):0;
                    float load=Ease(t/10)*(1-Ease((t-10)/5));
                    crouch=caught?.62f*load:stretch*(1-collect);
                    reach=caught?Ease((t-15)/18):stretch;
                    close=Ease((t-pickup+5)/5);
                    Vector3 target=Ground(stop)-direction*(caught?1.10f:.58f);
                    float distance=Vector3.Distance(target,p);
                    phase=chase*distance*2.5f;
                    speed=Mathf.Sin(u*Mathf.PI)*(1-dive);
                    face=Vector3.Slerp(-p.normalized,direction,Ease(t/8));
                    p=Vector3.Lerp(p,target,chase);
                    if(caught)
                    {
                        // Take-off, free flight, then dissipate momentum along the turf.
                        const float hang=27f/48;
                        float vertical=(.21f-.73f+4.905f*hang*hang)/hang;
                        float height=.73f+vertical*flightTime-4.905f*flightTime*flightTime;
                        float rest=Mathf.Lerp(.91f-.31f*crouch+.055f*speed*Mathf.Abs(Mathf.Sin(phase)),.27f,dive);
                        p+=U*((height-rest)*Ease((t-10)/3));
                        // Constant friction slows the horizontal slide to rest.
                        float skid=Mathf.Clamp01((t-35)/14);
                        Vector3 slide=direction*(.29f*skid*(2-skid));
                        p+=slide;
                        ball+=slide-U*((stop.y-.235f)*Ease((t-35)/8));
                        hands=Vector3.Lerp(stop,ball,close);
                    }
                    else
                    {
                        // Gather low, rotate toward the keeper and release overarm.
                        face=Vector3.Slerp(face,Ground(wicket-stop).normalized,collect);
                        hands=Vector3.Lerp(stop,release,collect);
                        reach*=1-Ease((t-pickup-7)/9);
                    }
                }
                else if(i==9 && running)
                {
                    p=Vector3.Lerp(p,wicket-U*.55f-F*.55f,Ease(t/30));
                    phase=Ease(t/30)*5;
                    speed=.68f*Mathf.Sin(Mathf.Clamp01(t/30)*Mathf.PI);
                    close=Ease((send-.75f)*4);
                    hands=wicket;
                    reach=Ease((t-18)/13);
                }
                else if(i==9 && game.Missed && !game.Wicket)
                {
                    reach=Ease(t/12); close=reach;
                }
                else if(t>0 && !game.Missed && i!=9)
                {
                    Vector3 delta=Ground(ball)-p;
                    float move=Ease((t-i%4)/(30+i%5));
                    p+=Vector3.ClampMagnitude(delta,3)*move*.65f;
                    phase=move*4.9f+i*2.4f;
                    speed=.83f*Mathf.Sin(move*Mathf.PI);
                    face=delta;
                }
                Player(p,face,phase,speed,crouch,dive,false,i==9,reach,hands,close,land);
            }
            // Keep the non-striker visible at the far crease between deliveries.
            for(int i=0;i<(running?2:1);i++)
            {
                float progress=running?(float)game.Crossing(game.Frame):0;
                float z=Mathf.Lerp(-1.12f,19.72f,i==0?1-progress:progress);
                float dir=(i==0?-1:1)*(game.SecondCall.HasValue && game.Frame>=game.Turn?-1:1);
                float stride=game.RunOut?0:Ease(Mathf.Min(progress,1-progress)*12);
                Player(F*z+R*(i==0?1.12f:-1.12f),F*dir,progress*40,stride,0,0,true,false,0,ball);
            }
            mesh.SetVertices(points);
            if(building) { mesh.SetColors(colors); mesh.SetTriangles(indices,0); }
            mesh.SetNormals(normals);
            return transform.TransformPoint(ball);
        }
    }
}

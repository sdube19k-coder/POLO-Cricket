using System;

namespace Polo.Cricket
{
    /// <summary>Simulate once on contact at 100 Hz. Both the renderer and replay
    /// sample this immutable play, so a missed render frame cannot skip a catch.</summary>
    public sealed class FieldPlay
    {
        public readonly struct Point
        {
            public readonly double X,Y,Z;
            public Point(double x,double y,double z) { X=x; Y=y; Z=z; }
            public double Distance(Point b)
            {
                double x=X-b.X,z=Z-b.Z;
                return Math.Sqrt(x*x+z*z);
            }
        }

        public static readonly Point[] Positions = {
            new Point(-3.3,0,8), new Point(8,0,3.8), new Point(-8,0,-.6),
            new Point(4,0,20), new Point(17,0,16), new Point(-19,0,10),
            new Point(-13,0,21), new Point(11,0,-6), new Point(1,0,31),
            new Point(0,0,-4.4)
        };
        const double Dt=.01, Floor=.048;
        readonly Point[] path=new Point[701];
        int end;
        // Cover players move toward the original flight until a deflection is visible.
        // Use the same position for the reach test and the first frame of the new pursuit.
        public Point CoverStart(Point station,int i)
        {
            double distance=station.Distance(ContactPoint);
            double step=Math.Min(.62*Travel(i,attemptTick*Dt),distance*.55);
            double k=step/Math.Max(.001,distance);
            return new Point(station.X+(ContactPoint.X-station.X)*k,0,station.Z+(ContactPoint.Z-station.Z)*k);
        }
        public double TouchSeconds => attemptTick*Dt;
        public int Attempt { get; private set; } = -1;
        public int Collector { get; private set; } = -1;
        public int Boundary { get; private set; }
        public bool Dropped { get; private set; }
        public bool Caught => Attempt>=0 && !Dropped;
        public bool Dive { get; private set; }
        public Point ContactPoint { get; private set; }
        public Point Pickup => path[end];
        public double AttemptFrame { get; private set; }
        public double PickupFrame { get; private set; }
        public double ReturnFrame { get; private set; }
        public double Delay(int i) => (i==9?.065:.12)+.018*(i%4);
        int attemptTick;
        static double Clamp(double x,double min,double max) => Math.Min(max,Math.Max(min,x));

        // Players start from rest, then sprint at their own top speed.
        public double Travel(int i,double time)
        {
            double t=Math.Max(0,time-Delay(i));
            double speed=7.9-.32*(i%3);
            double accel=Math.Min(t,speed/12);
            return 6*accel*accel+speed*(t-accel);
        }

        public FieldPlay(Delivery pitch,double timing,Point[] positions=null)
        {
            var field=positions??Positions;
            double gap=Math.Abs(timing);
            bool loft=gap>6, edge=loft && timing>0;
            double angle=pitch.Shot==Stroke.Cover?.74:pitch.Shot==Stroke.Pull?-1.24:.05;
            angle+=timing*.038;
            if(loft) angle=edge?Math.PI-.25+(gap-7)*.53:angle+(gap-7)*.44;
            double speed=gap<=1.65?38:gap<=3?45:loft?(edge?6.2:11.6):Math.Max(9,34-gap*4.3);
            double vy=gap<=1.65?12:loft?3.65+(pitch.Pace-80)*.022+(gap-7)*.51:gap<=3?1.55:.48;
            double vx=speed*Math.Sin(angle),vz=speed*Math.Cos(angle);
            path[0]=new Point(pitch.Line,.26+pitch.Height,pitch.Depth);
            bool bounced=false;
            double best=-100;
            int deadline=0;
            for(int tick=1;tick<path.Length;tick++)
            {
                var prev=path[tick-1];
                double y=prev.Y+vy*Dt-4.905*Dt*Dt;
                vy-=9.81*Dt;
                if(y<=Floor)
                {
                    bounced=true;
                    y=Floor;
                    double friction=vy<-.6?.89:Math.Max(0,1-3*Dt/Math.Max(.001,Math.Sqrt(vx*vx+vz*vz)));
                    vx*=friction; vz*=friction;
                    vy=vy<-.6?-vy*.42:0;
                }
                Point ball=new Point(prev.X+vx*Dt,y,prev.Z+vz*Dt);
                path[tick]=ball;
                end=tick;
                bool rope=ball.Distance(new Point(0,0,9.38))>=29;
                double time=tick*Dt;
                if(!rope && y<1.91 && (!bounced || y<.84))
                {
                    for(int i=0;i<field.Length;i++)
                    {
                        if(Dropped && i==Attempt) continue; // Committed to the dive. Cover must gather.
                        double ready=Dropped?time-TouchSeconds:time;
                        if(ready<Delay(i)) continue;
                        // A full-length dive extends horizontal reach only below shoulder height.
                        double reach=bounced?.58:y<1.04?1.12:.52;
                        double spare=Travel(i,ready)+reach-ball.Distance(Dropped?CoverStart(field[i],i):field[i]);
                        if(spare<0 || spare<=best) continue;
                        if(bounced)
                        {
                            if(deadline==0) Collector=i;
                            break;
                        }
                        if(deadline==0) deadline=tick+10;
                        best=spare; Attempt=i; attemptTick=tick;
                        Dive=y<1.04 && spare<.93;
                    }
                }
                if(Collector>=0) break;
                if(deadline>0 && (tick>=deadline || bounced || rope))
                {
                    // A grazing touch leaves too little time to close the hands.
                    end=attemptTick;
                    ContactPoint=path[end];
                    AttemptFrame=Clamp(18+attemptTick*.22,26,36);
                    Dropped=best<(.19+speed*.018+(Dive?.14:0)-(Attempt==9?.1:0));
                    if(!Dropped) break;
                    // Continue from the actual deflection. Another player can gather it.
                    tick=end; best=-100; deadline=0; bounced=true;
                    vx=vx*.32+1.9; vz*=.39; vy=.62;
                    continue;
                }
                if(rope) { Boundary=bounced?4:6; break; }
            }
            double throwDistance=Pickup.Distance(new Point(0,0,-1.87));
            PickupFrame=Caught?AttemptFrame:Boundary>0?Math.Min(63,end*.60):
                Clamp(16+end*.145,Dropped?AttemptFrame+13:22,Dropped?50:44);
            ReturnFrame=84+Clamp(PickupFrame+11.5+throwDistance*.69,45,63);
        }

        public double Seconds(double frame)
        {
            if(Attempt>=0 && frame<=AttemptFrame) return Dt*attemptTick*frame/AttemptFrame;
            double start=Dropped?AttemptFrame:0;
            double sample=Dropped?attemptTick:0;
            return Dt*(sample+(end-sample)*Clamp((frame-start)/Math.Max(.001,PickupFrame-start),0,1));
        }

        public Point Sample(double frame)
        {
            double tick=Clamp(Seconds(frame)/Dt,0,end);
            int a=(int)tick;
            Point p=path[a],q=path[Math.Min(end,a+1)];
            double u=tick-a;
            return new Point(p.X+(q.X-p.X)*u,p.Y+(q.Y-p.Y)*u,p.Z+(q.Z-p.Z)*u);
        }
    }
}

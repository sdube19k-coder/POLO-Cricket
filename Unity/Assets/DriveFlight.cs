using System;

namespace Polo.Cricket
{
    /// <summary>Closed-form flight relative to the selected contact point.
    /// A lofted hit crosses the rope in the air. Fours land and skid first.</summary>
    public readonly struct DriveFlight
    {
        public readonly double Forward, Side, Vertical;
        const double G = 9.81;

        public DriveFlight(double time, int runs, double timing, Delivery delivery)
        {
            double t = Math.Max(0,time);
            double ground = -.212-delivery.Height;
            if (runs == 0)
            {
                double velocity = (17-delivery.Depth)*delivery.Pace/45;
                double duration = (84-delivery.BounceFrame)/delivery.Pace;
                double up = -ground/duration-G*duration*.5;
                double travel = delivery.Shot == Stroke.Drive ? Math.Min(1.84,t*velocity) : t*velocity;
                Forward = -travel;
                Side = travel*delivery.Line/17;
                Vertical = Math.Max(ground, up*t-G*t*t*.5);
                return;
            }
            double angle = delivery.Shot == Stroke.Cover ? .74 : delivery.Shot == Stroke.Pull ? -1.24 : .05;
            angle += timing*.009;
            double speed = runs == 6 ? 38 : runs == 4 ? 42 : runs == 2 ? 19 : 11;
            double rise = runs == 6 ? 12 : runs == 4 ? 1.6 : .48;
            // End the follow camera at the stands instead of flying through them.
            double boundary = 9.38*Math.Cos(angle) +
                Math.Sqrt(29*29 - Math.Pow(9.38*Math.Sin(angle),2));
            double distance = 0, y = 0;
            while (true)
            {
                double landing = (rise+Math.Sqrt(rise*rise+2*G*(y-ground)))/G;
                double dt = Math.Min(t,landing);
                dt = Math.Min(dt,(boundary+1.2-distance)/speed);
                distance += dt*speed;
                y += rise*dt-G*dt*dt*.5;
                if (dt >= t || distance >= boundary+1.2-1e-6) break;
                t -= dt;
                y = ground;
                rise = (G*dt-rise)*.48;
                speed *= .9;
                if (rise < .32)
                {
                    t = Math.Min(t,speed/3);
                    distance = Math.Min(boundary+1.2,distance+speed*t-1.5*t*t);
                    break;
                }
            }
            Forward = distance*Math.Cos(angle);
            Side = distance*Math.Sin(angle);
            Vertical = y;
        }
    }
}

using System;

namespace Polo.Cricket
{
    /// <summary>Closed-form post-contact trajectory in pitch space, in metres and seconds.
    /// Sampling absolute time makes slow motion and replays deterministic.</summary>
    public readonly struct DriveFlight
    {
        public readonly double Forward, Side, Vertical;
        const double Gravity = 9.81, Ground = -.212;

        public DriveFlight(double time, int runs, double timing)
        {
            double t = Math.Max(0, time);
            if (runs == 0)
            {
                // The middle stump stops the missed delivery.
                t = Math.Min(t, 1.85 / 22.67);
                Forward = -22.67 * t;
                Side = 0;
                Vertical = .26 * t - .5 * Gravity * t * t;
                return;
            }

            // Effective bat speed at the sweet spot falls for glancing hits.
            double bat = 11.5 - Math.Abs(timing) * .64;
            double speed = ((bat + 22.67) * 1.47 / (1 + .156 / 1.18) - 22.67)
                           * (runs == 4 ? 1 : runs == 2 ? .72 : .45);
            double y = 0, distance = 0, rise = -.23;
            while (true)
            {
                double landing = (rise + Math.Sqrt(rise * rise + 2 * Gravity * (y - Ground))) / Gravity;
                if (t <= landing)
                {
                    distance += speed * t;
                    y += rise * t - .5 * Gravity * t * t;
                    break;
                }
                distance += speed * landing;
                t -= landing;
                rise = (Gravity * landing - rise) * .53;
                speed *= .89;
                y = Ground;
                if (rise >= .30) continue;
                t = Math.Min(t, speed / 2.1);
                distance += speed * t - 1.05 * t * t;
                break;
            }
            Forward = distance;
            Side = distance * (timing > 0 ? -.046 : .046);
            Vertical = y;
        }
    }
}

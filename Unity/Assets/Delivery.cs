using System;

namespace Polo.Cricket
{
    public enum Stroke { Drive, Cover, Pull }

    /// <summary>Pitch coordinates are relative to the original straight-drive contact.
    /// The offsets are evaluated from the three Blender blade poses at frame 84.</summary>
    public readonly struct Delivery
    {
        public readonly Stroke Shot;
        public readonly double Pace, BounceFrame, Line, Depth, Height;
        public string Name => Shot == Stroke.Cover ? "Cover drive" : Shot == Stroke.Pull ? "Pull shot" : "Straight drive";
        public string Length => Shot == Stroke.Pull ? "Short" : BounceFrame >= 73 ? "Full" : "Good";
        public string LineName => Shot == Stroke.Cover ? "Outside off" : Shot == Stroke.Pull ? "Body" : "Middle";
        public int Speed => (int)Math.Round((17-Depth) * Pace * 3.6 / 45);

        public Delivery(Stroke shot, double pace, double bounce)
        {
            Shot = shot;
            Pace = pace;
            BounceFrame = bounce;
            Line = shot == Stroke.Pull ? -.069341 : shot == Stroke.Cover ? .254397 : 0;
            Depth = shot == Stroke.Pull ? .081866 : shot == Stroke.Cover ? -.118593 : 0;
            Height = shot == Stroke.Pull ? .847525 : shot == Stroke.Cover ? .046353 : 0;
        }

        // Each over contains two of every line, in shuffled order. The same
        // delivery data drives the incoming arc, stroke, timing cue and replay.
        public static Delivery[] Plan(int count, bool varied, int seed)
        {
            var rng = new Random(seed);
            var plan = new Delivery[count];
            for (int first = 0; first < count; first += 6)
            {
                int[] order = { 0, 1, 2, 0, 1, 2 };
                if (varied)
                    for (int i = 5; i > 0; i--)
                    {
                        int j = rng.Next(i+1);
                        int swap = order[j]; order[j] = order[i]; order[i] = swap;
                    }
                for (int i = 0; i < 6; i++)
                {
                    Stroke shot = varied ? (Stroke)order[i] : Stroke.Drive;
                    double bounce = shot == Stroke.Pull ? rng.Next(61,66) : rng.Next(69,76);
                    plan[first+i] = varied ? new Delivery(shot, rng.Next(70,94), bounce)
                                           : new Delivery(shot,78,73);
                }
            }
            return plan;
        }

        public void Incoming(double frame, out double side, out double forward, out double vertical)
        {
            double progress = (frame-39)/45;
            side = Line * progress;
            forward = 17 + (Depth-17)*progress;
            bool rising = frame >= BounceFrame;
            double a = rising ? BounceFrame : 39, b = rising ? 84 : BounceFrame;
            double from = rising ? -.212 : 1.99, to = rising ? Height : -.212;
            double t = (frame-a) / Pace, duration = (b-a) / Pace;
            vertical = from+(to-from)*t/duration+4.905*t*(duration-t);
        }
    }
}

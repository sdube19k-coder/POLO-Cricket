using System;

namespace Polo.Cricket
{
    /// <summary>One delivery clock in source frames. Independent of render rate and character art.</summary>
    public sealed class QuickOver
    {
        public const double Contact = 84, Bounce = 73, End = 154;
        public const double FramesPerSecond = 78; // 1.3x the original 60 Hz take.
        double Ready => Ball.BounceFrame-4;
        readonly Delivery[] plan;
        public Delivery Ball { get; private set; }
        public bool Wicket => Missed && Ball.Shot == Stroke.Drive;
        public int Sixes { get; private set; }
        public string History { get; private set; } = "";
        readonly int limit;
        public int Target { get; }
        public int Limit => limit;
        public double Pace => Ball.Pace;
        public double? TapFrame => tap;
        public double Timing => (tap ?? Ball.BounceFrame) - Ball.BounceFrame;
        public bool Won => Target > 0 && Runs >= Target;
        bool InningsClosed => Balls >= limit || Won || Wickets >= 10;
        public QuickOver LastDelivery { get; private set; }
        double? tap;

        public QuickOver(int overs = 1, int target = 0, bool varied = false, int? seed = null)
        {
            if (overs < 1 || overs > 20 || target < 0)
                throw new ArgumentOutOfRangeException();
            limit = overs * 6;
            Target = target;
            plan = Delivery.Plan(limit,varied,seed ?? Environment.TickCount);
            Ball = plan[0];
        }

        // A replay owns a separate clock. It cannot resolve a ball or mutate the score.
        public QuickOver Replay()
        {
            if (LastDelivery == null) return null;
            var copy = (QuickOver)LastDelivery.MemberwiseClone();
            copy.Frame = 32;
            return copy;
        }

        public void SeekReplay(double frame)
        {
            Frame = Math.Max(1, Math.Min(End, frame));
        }
        public double Frame { get; private set; } = 1;
        public int Balls { get; private set; }
        public int Runs { get; private set; }
        public int Wickets { get; private set; }
        public int LastRuns { get; private set; }
        public string Feedback { get; private set; } = "";
        public bool Finished => InningsClosed && Frame >= End;
        public bool CanSwing => Frame >= 39 && Frame < Contact && !tap.HasValue;
        public bool Missed => Frame >= Contact && LastRuns == 0;

        public void Swing()
        {
            if (CanSwing) tap = Frame;
        }

        public double BatFrame
        {
            get
            {
                // Ease into the loaded pose. A successful input reaches contact
                // on the ball clock even when the player's timing is marginal.
                if (Frame < Ready)
                {
                    double t = Frame / Ready;
                    return Frame + 0.14 * Ready * t * t * (1 - t);
                }
                if (!tap.HasValue)
                {
                    double back = Math.Max(0, (Frame - 99) / (End - 99));
                    return Ready - (Ready - 1) * back * back * (3 - 2 * back);
                }
                double error = tap.Value - Ball.BounceFrame;
                double start = Math.Max(Ready, tap.Value);
                double hit = Math.Abs(error) <= 6 ? Contact : Contact + Math.Max(-7, error * .55);
                if (Frame <= start) return Ready;
                if (Frame >= hit) return Math.Min(167, Contact + (Frame - hit) * 83 / (End - hit));
                double u = (Frame - start) / (hit - start);
                return Ready + (Contact - Ready) * u * u * (2 - u);
            }
        }

        public void Advance(double seconds)
        {
            if (!(seconds > 0) || double.IsInfinity(seconds) || Finished) return;
            double remaining = seconds;
            while (remaining > 0 && !Finished)
            {
                double before = Frame;
                double step = Math.Min(remaining * Pace, End - before);
                Frame += step;
                remaining -= step / Pace;
                if (before < Contact && Frame >= Contact) Resolve();
                if (Frame >= End && !InningsClosed)
                {
                    Frame = 1;
                    Ball = plan[Balls];
                    tap = null;
                    LastRuns = 0;
                    Feedback = "";
                }
            }
        }

        void Resolve()
        {
            double error = (tap ?? double.PositiveInfinity) - Ball.BounceFrame;
            double gap = Math.Abs(error);
            LastRuns = gap <= 1.65 ? 6 : gap <= 3 ? 4 : gap <= 4.5 ? 2 : gap <= 6 ? 1 : 0;
            Feedback = !tap.HasValue ? "Bowled" : gap > 6 ?
                (error < 0 ? "Too early" : "Too late") :
                LastRuns == 6 ? "SIX!" : LastRuns == 4 ? "FOUR!" : "On the bat";
            Balls++;
            Runs += LastRuns;
            if (LastRuns == 6) Sixes++;
            if (Wicket) Wickets++;
            if (Missed && !Wicket && !tap.HasValue) Feedback = "Left alone";
            History = (Balls % 6 == 1 ? "" : History + "   ") + (Wicket ? "W" : LastRuns.ToString());
            LastDelivery = (QuickOver)MemberwiseClone();
            LastDelivery.LastDelivery = null;
        }
    }
}

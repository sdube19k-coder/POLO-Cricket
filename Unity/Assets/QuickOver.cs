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
        public bool Wicket => RunOut || Caught || (Missed && Ball.Shot == Stroke.Drive);
        public Scorebook Players { get; private set; } = new Scorebook();
        public FieldSetting Field { get; private set; } = new FieldSetting();
        public FieldSetting PreviousField { get; private set; }
        public double Shift
        {
            get
            {
                double t=Math.Max(0,Math.Min(1,(Frame-1)/36));
                return PreviousField==null ? 1 : t*t*(3-2*t);
            }
        }
        public FieldPlay.Point Station(int i) => Shift>=1 ? Field.Spots[i] :
            FieldSetting.Blend(PreviousField.Spots[i],Field.Spots[i],Shift);

        // Store results without parsing the printable scorecard during rendering.
        public string[] Over { get; private set; } = new string[6];
        public FieldPlay Play { get; private set; }
        public bool Caught => Frame>=Contact && Play!=null && Play.Caught;
        public bool Edge => Caught && Play.Attempt==9;
        public bool Dropped => Frame>=Contact && Play!=null && Play.Dropped && Frame>=Contact+Play.AttemptFrame;
        public bool Running => Frame>=Contact && Play!=null && !Caught && Play.Boundary==0;
        public bool Deep => ReturnFrame>=140;
        public double ReturnFrame => Play?.ReturnFrame ?? 144;
        public double Decision => Caught?Contact+Play.AttemptFrame:Running?ReturnFrame:Contact;
        public double? SecondCall { get; private set; }
        public double Turn => Math.Max(112,SecondCall ?? 112);
        public bool CanRun => Running && !SecondCall.HasValue && Frame<120 && (Target==0 || Runs+1<Target);
        public bool RunOut => SecondCall.HasValue && Frame>=ReturnFrame && Turn+28>ReturnFrame;
        // Keep runners, throw, ball and broadcast camera on one continuous clock.
        // If no shot was committed at the bounce, ease the remaining approach
        // into one out-and-back window. The ball never reverses or repeats.
        const double Turnaround = 10, Tail = 30;
        bool Extended => guided || !tap.HasValue || tap.Value>Ball.BounceFrame+1e-7;
        // The first pass and reflected pass always fit inside five real seconds.
        // Render between source frames. A 25-frame single now takes 2.5 seconds.
        readonly bool guided;
        public const double SelectionSeconds=5;
        public double MeterRate => guided ? (Ball.BounceFrame-1+Tail)/SelectionSeconds : Pace;
        public double TimeLeft => Math.Max(0,(Frame<Ball.BounceFrame ?
            Ball.BounceFrame-Frame+Tail : (Contact-Frame)*Tail/(Contact-Ball.BounceFrame))/MeterRate);
        public double ClockRate => Frame>=Contact ? FieldRate :
            Extended && Frame>=Ball.BounceFrame && Frame<Contact ?
                MeterRate*(Contact-Ball.BounceFrame)/Tail : MeterRate;
        double FieldRate => guided ? (Running ? 10 : Caught ? 24 : 36) :
            (Running ? 35 : Caught ? 48 : Pace);

        double Cursor
        {
            get
            {
                double delta=(tap??Frame)-Ball.BounceFrame;
                return delta<=0 ? delta : delta*Tail/(Contact-Ball.BounceFrame);
            }
        }
        public bool Returning => Cursor>Turnaround;
        public double Marker => Returning ? 2*Turnaround-Cursor : Cursor;
        // Ease into each sprint and brake at the crease without moving scoring deadlines.
        static double Sprint(double t)
        {
            t=Math.Max(0,Math.Min(1,t));
            const double ramp=.15;
            if(t<ramp) return t*t/(2*ramp*(1-ramp));
            if(t>1-ramp) return 1-(1-t)*(1-t)/(2*ramp*(1-ramp));
            return (t-ramp*.5)/(1-ramp);
        }
        public double Crossing(double frame)
        {
            double first = Sprint((frame-87)/25);
            if (!SecondCall.HasValue || frame<Turn) return first;
            return 1-Sprint((Math.Min(frame,ReturnFrame)-Turn)/28);
        }
        public int Sixes { get; private set; }
        public string History { get; private set; } = "";
        readonly int limit;
        public int Target { get; }
        public int Limit => limit;
        public double Pace => Ball.Pace;
        public double? TapFrame => tap;
        public Stroke? Choice { get; private set; }
        public Stroke StrokeToPlay => Choice ?? Ball.Shot;
        public bool WrongShot => Choice.HasValue && Choice.Value!=Ball.Shot;
        public bool CanChoose => Frame<Contact && !tap.HasValue;
        double? selectedAt;
        // Choosing alone plays a controlled ground stroke. A separate timing
        // tap overrides the assist, with a chance to hit a boundary.
        public double Timing => tap.HasValue ? Marker : Choice.HasValue ? 3.75 : 0;
        public void Choose(Stroke shot)
        {
            if(!CanChoose) return;
            if(!Choice.HasValue) selectedAt=Frame;
            Choice=shot;
        }
        public bool Won => Target > 0 && Runs >= Target;
        bool InningsClosed => Balls >= limit || Won || Wickets >= 10;
        public QuickOver LastDelivery { get; private set; }
        double? tap;

        public QuickOver(int overs = 1, int target = 0, bool varied = false, int? seed = null, bool guided = false)
        {
            if (overs < 1 || overs > 20 || target < 0)
                throw new ArgumentOutOfRangeException();
            this.guided=guided;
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
        public int BowlerWickets { get; private set; }
        public int LastRuns { get; private set; }
        public string Feedback { get; private set; } = "";
        public bool Finished => InningsClosed && Frame >= End;
        public bool CanSwing => Frame >= 39 && Frame < Contact && !tap.HasValue;
        public bool Missed => Frame >= Contact && !Running && LastRuns == 0;

        public void Swing()
        {
            if (CanSwing) tap = Frame;
            else if (CanRun) SecondCall = Frame;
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
                if (!tap.HasValue && !Choice.HasValue)
                {
                    double back = Math.Max(0, (Frame - 99) / (End - 99));
                    return Ready - (Ready - 1) * back * back * (3 - 2 * back);
                }
                double error = Timing;
                double start = Math.Max(Ready, selectedAt ?? tap.Value);
                double hit = Math.Abs(error) <= 8 ? Contact : Contact + Math.Max(-7, error * .55);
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
                // Split large time steps at contact and the throw so scoring is frame-rate independent.
                double rate = ClockRate;
                double stop = before<Ball.BounceFrame ? Ball.BounceFrame : before<Contact ? Contact : Running && before<ReturnFrame ? ReturnFrame :
                    Caught && before<Decision ? Decision : End;
                double step = Math.Min(remaining * rate, stop - before);
                Frame += step;
                remaining -= step / rate;
                if (Frame>=stop && stop>=Contact && stop!=End)
                {
                    if(stop==Contact && !WrongShot && (tap.HasValue || Choice.HasValue) && Math.Abs(Timing)<=8)
                        Play=new FieldPlay(Ball,Timing,Field.Spots);
                    if(stop==Decision) Resolve();
                }
                if (Frame >= End && !InningsClosed)
                {
                    Players=Players.Next(LastRuns,Balls%6==0);
                    if(Balls%6==0) Over=new string[6];
                    PreviousField=Field;
                    Field=new FieldSetting(Field,this);
                    Frame = 1;
                    Ball = plan[Balls];
                    tap = null;
                    selectedAt = null;
                    Choice = null;
                    Play = null;
                    SecondCall = null;
                    LastRuns = 0;
                    Feedback = "";
                }
            }
        }

        void Resolve()
        {
            double error = tap.HasValue ? Timing : double.PositiveInfinity;
            double gap = Math.Abs(error);
            LastRuns = Running ? (SecondCall.HasValue && !RunOut ? 2 : 1) : (Play?.Boundary ?? 0);
            Feedback = !tap.HasValue ? "Bowled" : gap > 6 ?
                (error < 0 ? "Too early" : "Too late") :
                LastRuns == 6 ? "SIX!" : LastRuns == 4 ? "FOUR!" : "On the bat";
            Balls++;
            Runs += LastRuns;
            if (LastRuns == 6) Sixes++;
            if (Wicket) Wickets++;
            if (Wicket && !RunOut) BowlerWickets++;
            if(WrongShot) Feedback="Wrong shot";
            if(Choice.HasValue && !tap.HasValue && !WrongShot) Feedback="On the bat";
            if (Caught) Feedback = Edge ? "Caught behind" : "Caught";
            if (Running) Feedback = RunOut ? "Run out" : "Safe";
            if (Missed && !Wicket && !tap.HasValue && !Choice.HasValue) Feedback = "Left alone";
            Players=Players.Record(LastRuns,Wicket?(RunOut?"Run out":Caught?Feedback:"Bowled"):null);
            Over = Balls%6==1 ? new string[6] : (string[])Over.Clone();
            Over[(Balls-1)%6]=RunOut?"1+W":Wicket?"W":LastRuns.ToString();
            History = (Balls % 6 == 1 ? "" : History + "   ") + Over[(Balls-1)%6];
            LastDelivery = (QuickOver)MemberwiseClone();
            LastDelivery.LastDelivery = null;
        }
    }
}

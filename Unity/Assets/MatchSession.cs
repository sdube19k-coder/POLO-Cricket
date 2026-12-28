namespace Polo.Cricket
{
    public enum Mode { Quick, Chase, Challenge }
    public enum ScreenState { Home, Playing, Paused, Replay, Result, Crowd }

    /// <summary>Navigation owns the match clock. Inspecting a replay or crowd freezes play.</summary>
    public sealed class MatchSession
    {
        public ScreenState Screen { get; private set; }
        public Mode Mode { get; private set; }
        public QuickOver Game { get; private set; } = new QuickOver();
        public QuickOver View => Screen == ScreenState.Replay ? replay : Game;
        public double CrowdTime { get; private set; }
        QuickOver replay;
        ScreenState returnTo;

        public int Overs { get; private set; } = 1;
        public int ChaseTarget => Overs*12;

        public void SelectOvers(int value)
        {
            if(value!=1 && value!=3 && value!=5 && value!=10 && value!=20)
                throw new System.ArgumentOutOfRangeException(nameof(value));
            Overs=value;
        }

        public void Start(Mode mode, int? seed = null)
        {
            Mode = mode;
            Game = new QuickOver(mode == Mode.Challenge ? 3 : Overs, mode == Mode.Chase ? ChaseTarget : 0, true, seed, guided:true);
            Screen = ScreenState.Playing;
        }

        public void Home() => Screen = ScreenState.Home;

        public void Back()
        {
            switch (Screen)
            {
                case ScreenState.Playing: Screen = ScreenState.Paused; break;
                case ScreenState.Paused: Screen = ScreenState.Playing; break;
                case ScreenState.Result: Home(); break;
                case ScreenState.Crowd:
                case ScreenState.Replay: Screen = returnTo; break;
            }
        }

        public void Inspect(bool crowd)
        {
            if (Screen != ScreenState.Playing && Screen != ScreenState.Paused &&
                Screen != ScreenState.Result) return;
            if (!crowd && (replay = Game.Replay()) == null) return;
            returnTo = Screen;
            CrowdTime = 0;
            Screen = crowd ? ScreenState.Crowd : ScreenState.Replay;
        }

        public void Advance(double seconds, bool swing)
        {
            if (seconds < 0 || double.IsInfinity(seconds) || double.IsNaN(seconds)) return;
            if (Screen == ScreenState.Crowd) CrowdTime += seconds;
            if (Screen == ScreenState.Replay)
            {
                replay.SeekReplay(replay.Frame + seconds * replay.ClockRate * .5);
                if (replay.Frame >= QuickOver.End) Back();
            }
            else if (Screen == ScreenState.Playing)
            {
                Game.Advance(seconds);
                if (swing) Game.Swing();
                if (Game.Finished) Screen = ScreenState.Result;
            }
        }
    }
}

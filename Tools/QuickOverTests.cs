using System;
using Polo.Cricket;

class QuickOverTests
{
    static void Check(bool ok)
    {
        if (!ok) throw new Exception("Quick over invariant failed");
    }

    static void Main()
    {
        foreach (int fps in new[] { 30, 60, 120 })
        {
            var game = new QuickOver();
            int deliveries = 0;
            for (int tick = 0; tick < fps * 15 && !game.Finished; tick++)
            {
                if (game.CanSwing && game.Frame >= 72)
                {
                    game.Swing();
                    deliveries++;
                }
                game.Advance(1.0 / fps);
            }
            Check(deliveries == 6 && game.Finished && game.Runs == 24 && game.Wickets == 0);
            Console.WriteLine("Perfect over at {0} FPS passed", fps);
        }
        foreach (int frame in new[] { 38, 51, 66, 67, 69, 71, 73, 75, 77, 79, 80, 83 })
        {
            var game = new QuickOver();
            game.Advance((frame - 1) / 78.0);
            game.Swing();
            game.Advance((84.01 - frame) / 78.0);
            int gap = Math.Abs(frame - 73);
            Check(game.Runs == (gap <= 2 ? 4 : gap <= 4 ? 2 : gap <= 6 ? 1 : 0));
            Check(game.Balls == 1 && game.Wickets == (gap > 6 ? 1 : 0));
            if (!game.Missed) Check(Math.Abs(game.BatFrame - 84) < .02);
        }
        var session = new MatchSession();
        session.Start(Mode.Chase);
        session.Back();
        session.Advance(10, true);
        Check(session.Game.Frame == 1);
        session.Back();
        for (int i = 0; i < 3; i++)
        {
            session.Advance((73 - session.Game.Frame) / session.Game.Pace, true);
            session.Advance(.22, true);
            double frozen = session.Game.Frame;
            session.Inspect(false);
            Check(session.Screen == ScreenState.Replay && session.View.Frame == 32);
            session.Advance(4, false);
            Check(session.Game.Frame == frozen && session.Game.Balls == i + 1);
            session.Inspect(true);
            session.Advance(8, true);
            session.Back();
            Check(session.Game.Frame == frozen);
            session.Advance(.93, false);
        }
        Check(session.Game.Won && session.Screen == ScreenState.Result && session.Game.Balls == 3);
        session.Back();
        Check(session.Screen == ScreenState.Home);
        session.Start(Mode.Challenge);
        session.Advance(100, false);
        Check(session.Game.Wickets == 10 && session.Game.Finished);
        session.Start(Mode.Challenge);
        for (int i = 0; i < 18; i++)
        {
            session.Advance((73 - session.Game.Frame) / session.Game.Pace, true);
            session.Advance(1.15, false);
        }
        Check(session.Game.Finished && session.Game.Runs == 72);
        foreach (int score in new[] { 0, 1, 2, 4 })
        {
            double previous = 0;
            for (int i = 0; i < 1200; i++)
            {
                var shot = new DriveFlight(i / 480.0, score, 0);
                Check(shot.Vertical >= -.212001 && Math.Abs(shot.Forward) >= previous);
                previous = Math.Abs(shot.Forward);
            }
        }
        Console.WriteLine("Pause, replay, crowd, chase, challenge, all out and flight passed");
        var idle = new QuickOver();
        idle.Advance(20);
        idle.Advance(20);
        Check(idle.Finished && idle.Wickets == 6 && idle.Runs == 0);
        Console.WriteLine("Timing windows, contact, no input and over completion passed");
    }
}

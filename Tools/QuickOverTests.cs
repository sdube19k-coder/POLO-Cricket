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
        var idle = new QuickOver();
        idle.Advance(20);
        idle.Advance(20);
        Check(idle.Finished && idle.Wickets == 6 && idle.Runs == 0);
        Console.WriteLine("Timing windows, contact, no input and over completion passed");
    }
}

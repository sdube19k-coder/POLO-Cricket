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
        for (int seed = 0; seed < 100; seed++)
        {
            var game = new QuickOver(1,0,true,seed);
            int deliveries = 0;
            for (int tick = 0; tick < fps * 15 && !game.Finished; tick++)
            {
                if (game.CanSwing && game.Frame >= game.Ball.BounceFrame-1.5)
                {
                    game.Swing();
                    deliveries++;
                }
                game.Advance(1.0 / fps);
            }
            Check(deliveries == 6 && game.Finished && game.Runs == 36 && game.Sixes == 6 && game.Wickets == 0);
            if (seed==99) Console.WriteLine("100 perfect overs at {0} FPS passed", fps);
        }
        foreach (int frame in new[] { 38, 51, 66, 67, 69, 70, 71, 72, 73, 75, 77, 79, 80, 83 })
        {
            var game = new QuickOver();
            game.Advance((frame - 1) / 78.0);
            game.Swing();
            game.Advance((84.01 - frame) / 78.0);
            if(game.Play!=null && !game.Caught && !game.Running)
                Check(Math.Abs(game.BatFrame-84)<.02);
            while(game.Balls==0) game.Advance(1.0/120);
            Check(game.Balls==1 && game.Runs==game.LastRuns);
            Check(game.Wickets==(game.Wicket?1:0));
        }

        // Move the same fielder relative to the same flight. A late fingertip
        // deflection must continue from the touch rather than reset to the bat.
        var pitch=new Delivery(Stroke.Drive,71,73);
        var shifted=(FieldPlay.Point[])FieldPlay.Positions.Clone();
        shifted[0]=new FieldPlay.Point(-18,0,12);
        var clean=new FieldPlay(pitch,-7.25);
        var untouched=new FieldPlay(pitch,-7.25,shifted);
        var drop=new FieldPlay(pitch,-7.5);
        Check(clean.Caught && clean.Dive && !untouched.Caught);
        Check(drop.Dropped && drop.Collector>=0 && drop.Collector!=drop.Attempt);
        Check(drop.Sample(drop.AttemptFrame).Distance(drop.ContactPoint)<.001);
        Check(drop.Sample(drop.AttemptFrame+3).Distance(drop.ContactPoint)>.01);
        foreach(int fps in new[]{30,60,120})
        foreach(double offset in new[]{-7.25,6.6,-7.5,4,5})
        foreach(int call in new[]{95,118})
        {
            var g=new QuickOver();
            g.Advance((72+offset)/78.0);
            g.Swing();
            while(g.Balls==0 && g.Frame<150)
            {
                g.Advance(1.0/fps);
                if(g.CanRun && g.Frame>=call) g.Swing();
            }
            Check(g.Balls==1);
            if(g.Caught) Check(g.Wickets==1 && g.Runs==0);
            if(g.Running)
            {
                Check(g.SecondCall.HasValue);
                bool safe=g.Turn+28<=g.ReturnFrame;
                Check(g.Runs==(safe?2:1) && g.Wickets==(safe?0:1));
                Check(g.BowlerWickets==0);
            }
            var replay=g.Replay();
            replay.SeekReplay(149);
            Check(replay.RunOut==g.RunOut && replay.SecondCall==g.SecondCall && replay.Play==g.Play);
        }
        Console.WriteLine("Interception, deflection, recovery and run-out decisions passed");
        // Sweep shot directions and launch speeds. Every ball must have a
        // reachable outcome, and the replay must end on the same contact point.
        int count=0;
        foreach(var ball in Delivery.Plan(24,true,127))
        for(int k=-80;k<=80;k++)
        {
            var play=new FieldPlay(ball,k/10.0);
            Check(play.Caught || play.Collector>=0 || play.Boundary>0);
            Check(play.Sample(0).Distance(new FieldPlay.Point(ball.Line,0,ball.Depth))<.0001);
            Check(play.Sample(play.PickupFrame).Distance(play.Pickup)<.0001);
            if(play.Boundary>0) Check(play.Pickup.Distance(new FieldPlay.Point(0,0,9.38))>=29);
            if(play.Dropped) Check(play.Attempt!=play.Collector && play.AttemptFrame<play.PickupFrame);
            count++;
        }
        Console.WriteLine("{0} launch and replay checks passed",count);
        // The same opening shot should produce a different ring when defending
        // a small target. Previous delivery snapshots must keep their layout.
        foreach(int target in new[]{0,12,24})
        {
            var innings=new QuickOver(1,target,true,73);
            var original=innings.Field;
            innings.Advance((innings.Ball.BounceFrame-1)/innings.Pace);
            innings.Swing();
            innings.Advance((154.01-innings.Frame)/innings.Pace);
            Check(innings.Field.Focus=="COVER" && innings.Runs==6);
            Check(innings.Field.Tactic==(target==0?"STANDARD":target==12?"STOP SINGLES":"DEEP FIELD"));
            Check(innings.Station(1).Distance(original.Spots[1])<.001);
            Check(innings.Replay().Field==original && innings.Over[0]=="6");
            innings.Advance(38/innings.Pace);
            Check(innings.Shift==1 && innings.Station(1).Distance(original.Spots[1])>.3);
        }
        var attack=new QuickOver();
        attack.Advance((153.01+30-(84-attack.Ball.BounceFrame))/attack.Pace);
        Check(attack.Field.Tactic=="ATTACK" && attack.Over[0]=="W");
        for(int seed=0;seed<100;seed++)
        {
            var innings=new QuickOver(3,0,true,seed);
            for(int n=0;n<18;n++)
            {
                if(n%6==0) Check(innings.Over[0]==null);
                if(n>0 && n%6==0) Check(innings.Replay().Over[5]=="6");
                for(int j=0;j<9;j++)
                {
                    var spot=innings.Field.Spots[j];
                    Check(spot.Distance(new FieldPlay.Point(0,0,9.38))<=27.301);
                    if(n>0) Check(spot.Distance(innings.PreviousField.Spots[j])<=3.401);
                }
                innings.Advance((innings.Ball.BounceFrame-innings.Frame)/innings.Pace);
                innings.Swing();
                innings.Advance((154.01-innings.Frame)/innings.Pace);
            }
        }
        Console.WriteLine("Field rotation, pressure, replay and 1,800 layouts passed");
        var opening=new Scorebook();
        var single=opening.Record(1,null);
        Check(single.Next(1,false).Striker.Name=="Vikas Mogli");
        Check(single.Next(1,true).Striker.Name=="Turesh Maina");
        Check(single.Next(1,true).Current.Name!=opening.Current.Name);
        Check(opening.Record(2,null).Next(2,false).Striker.Name=="Turesh Maina");
        var lost=opening.Record(1,"Run out");
        Check(lost.Current.Wickets==0 && lost.Striker.Runs==1);
        Check(lost.Next(1,false).Striker.Name=="Rohan Shetty");
        var caught=opening.Record(0,"Caught");
        Check(caught.Current.Wickets==1 && caught.Next(0,true).Partner.Name=="Rohan Shetty");
        Check(opening.Striker.Balls==0 && single.Striker.Balls==1);
        for(int seed=0;seed<24;seed++)
        foreach(int fps in new[]{30,60,120})
        {
            var g=new QuickOver(2,0,true,seed);
            for(int i=0;i<12;i++)
            {
                while(!g.Returning || g.Marker>1.6) g.Advance(1.0/fps);
                Check(g.CanSwing && Math.Abs(g.Marker)<=1.65);
                g.Swing();
                double locked=g.Timing;
                g.Swing();
                Check(g.Timing==locked);
                while(g.Balls==i) g.Advance(1.0/fps);
                Check(g.LastRuns==6 && g.Players.Striker.Balls==i%6+1);
                Check(g.Players.Current.Balls==i%6+1);
                Check(g.Players.Current.Runs==6*(i%6+1));
                if(i<11) while(g.Frame>=84) g.Advance(1.0/fps);
                if(i==5)
                {
                    Check(g.Players.Striker.Name=="Vikas Mogli" && g.Players.Current.Balls==0);
                    Check(g.Replay().Players.Striker.Name=="Turesh Maina");
                }
            }
            Check(g.Players.Striker.Runs==36 && g.Players.Partner.Runs==36);
        }
        Console.WriteLine("Player changes, over-end singles, run-outs, snapshots and 864 return sweeps passed");
        foreach(int length in new[]{1,3,5,10,20})
        {
            var selection=new MatchSession();
            selection.SelectOvers(length);
            selection.Start(Mode.Quick,73);
            Check(selection.Game.Limit==length*6 && selection.Game.Target==0);
            selection.Start(Mode.Chase,73);
            Check(selection.Game.Limit==length*6 && selection.Game.Target==length*12);
            selection.Start(Mode.Challenge,73);
            Check(selection.Game.Limit==18);
        }
        foreach(int fps in new[]{30,60,120})
        for(int seed=0;seed<24;seed++)
        {
            var guided=new MatchSession();
            guided.Start(Mode.Quick,seed);
            var game=guided.Game;
            game.Choose(game.Ball.Shot);
            for(int tick=0;tick<5*fps-1;tick++) guided.Advance(1.0/fps,false);
            Check(game.CanChoose && game.Frame<84 && game.TimeLeft<.035);
            guided.Advance(1.0/fps+.00001,false);
            Check(game.Frame>=84 && !game.CanChoose && game.Play!=null);
            Check(game.ClockRate==(game.Running ? 10 : game.Caught ? 24 : 36));
            if(game.Running)
            {
                for(int tick=0;tick<2*fps;tick++) guided.Advance(1.0/fps,false);
                Check(game.Frame>103.99 && game.Frame<104.01 && game.CanRun);
                Check(game.Crossing(87)==0 && game.Crossing(112)==1);
                Check(game.Crossing(88)<.04 && game.Crossing(111)>.96);
            }
            guided.Start(Mode.Quick,seed);
            game=guided.Game;
            game.Choose(game.Ball.Shot==Stroke.Pull?Stroke.Cover:Stroke.Pull);
            guided.Advance(5.01,false);
            Check(game.WrongShot && game.Missed && game.Runs==0);
        }
        Console.WriteLine("Five second window, shot choice, assisted and mismatched swings passed");
        var session = new MatchSession();
        session.Start(Mode.Chase);
        session.Back();
        session.Advance(10, true);
        Check(session.Game.Frame == 1);
        session.Back();
        for (int i = 0; i < 2; i++)
        {
            session.Advance((session.Game.Ball.BounceFrame - session.Game.Frame) / session.Game.MeterRate, true);
            session.Advance(session.Game.TimeLeft+.01, false);
            double frozen = session.Game.Frame;
            session.Inspect(false);
            Check(session.Screen == ScreenState.Replay && session.View.Frame == 32);
            session.Advance(16, false);
            Check(session.Game.Frame == frozen && session.Game.Balls == i + 1);
            session.Inspect(true);
            session.Advance(8, true);
            session.Back();
            Check(session.Game.Frame == frozen);
            session.Advance(70.0/36, false);
        }
        Check(session.Game.Won && session.Screen == ScreenState.Result && session.Game.Balls == 2);
        session.Back();
        Check(session.Screen == ScreenState.Home);
        session.Start(Mode.Challenge);
        session.Advance(140, false);
        Check(session.Game.Wickets == 6 && session.Game.Finished);
        session.Start(Mode.Challenge);
        for (int i = 0; i < 18; i++)
        {
            session.Advance((session.Game.Ball.BounceFrame - session.Game.Frame) / session.Game.MeterRate, true);
            session.Advance(session.Game.TimeLeft+71.0/36, false);
        }
        Check(session.Game.Finished && session.Game.Runs == 108);
        var straight = new QuickOver(3);
        straight.Advance(100);
        Check(straight.Wickets==10 && straight.Finished);
        foreach (var ball in Delivery.Plan(6,true,73))
        {
            ball.Incoming(ball.BounceFrame,out double side,out double depth,out double height);
            Check(Math.Abs(height+.212)<1e-6);
            ball.Incoming(84,out side,out depth,out height);
            Check(Math.Abs(height-ball.Height)<1e-6 && Math.Abs(side-ball.Line)<1e-6 && Math.Abs(depth-ball.Depth)<1e-6);
            var six = new DriveFlight(70.0/60,6,0,ball);
            Check(six.Vertical>4 && Math.Sqrt(six.Side*six.Side + Math.Pow(six.Forward-9.38,2))>29);
        }
        foreach (int score in new[] { 0, 1, 2, 4, 6 })
        {
            double previous = 0;
            for (int i = 0; i < 1200; i++)
            {
                var shot = new DriveFlight(i / 480.0, score, 0, new Delivery(Stroke.Drive,78,73));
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

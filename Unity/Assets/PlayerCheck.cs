#if UNITY_STANDALONE_WIN
using System;
using System.Collections;
using System.IO;
using UnityEngine;

namespace Polo.Cricket
{
    /// <summary>Opt-in standalone smoke test. Records rendered frames, then exits.</summary>
    public sealed class PlayerCheck : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "--polo-check") >= 0)
                new GameObject("Player verification").AddComponent<PlayerCheck>();
        }

        IEnumerator Start()
        {
            Application.runInBackground = true;
            Time.captureFramerate = 30;
            var match = FindFirstObjectByType<QuickMatch>();
            yield return null;
            Application.targetFrameRate=120;
            match.Session.SelectOvers(3);
            yield return Save("Home");
            match.Session.SelectOvers(1);
            var session = match.Session;
            session.Start(Mode.Quick,73);
            bool inspected = false, secondPass=false;
            var seen = new System.Collections.Generic.HashSet<Stroke>();
            for (int i = 0; i < 2600 && session.Screen != ScreenState.Result; i++)
            {
                var over = session.Game;
                if(over.Balls==0 && over.CanSwing)
                {
                    if(over.Returning && !secondPass)
                    {
                        secondPass=true;
                        yield return Save("Return");
                    }
                    if(over.Returning && over.Marker<=.75) over.Swing();
                }
                else if (over.CanSwing && over.Frame >= over.Ball.BounceFrame-.75 && (over.Ball.Shot!=Stroke.Drive || over.Wickets>0)) over.Swing();
                if(i==16) yield return Save("Bowler");
                if(i==39)
                {
                    over.Choose(over.Ball.Shot);
                    yield return Save("Selection");
                }
                if(over.Balls==0 && over.Frame>=47 && over.Frame<49) yield return Save("Batting");
                if(over.Balls==1 && match.Celebration && over.Frame>=142 && over.Frame<146) yield return Save("Celebration");
                if (over.Balls==4 && over.Frame>=45 && over.Frame<47) yield return Save("DeepField");
                if (over.LastRuns==6 && seen.Add(over.Ball.Shot))
                {
                    yield return Save(over.Ball.Shot.ToString());
                    if (!inspected) yield return Save("Impact");
                }
                if (!inspected && over.LastRuns==6 && over.Frame>112)
                {
                    inspected = true;
                    yield return Save("Six");
                    session.Inspect(true);
                    for (int j = 0; j < 27; j++) yield return null;
                    yield return Save("Stands");
                    session.Back();
                }
                yield return null;
            }
            yield return Save("Result");
            bool passed = secondPass && session.Screen == ScreenState.Result && seen.Count==3 && session.Game.Sixes==5 && session.Game.Runs == 30 &&
                session.Game.Wickets == 1 && session.Game.Balls == 6;
            // Exercise the return throw, both kinds of catch, and a safe single.
            session.Start(Mode.Quick,73);
            double[] offsets = {3.75,-7.50,-7.25,6.6,5.25,0};
            var captured = new System.Collections.Generic.HashSet<string>();
            for(int i=0;i<2600 && session.Screen!=ScreenState.Result;i++)
            {
                var g=session.Game;
                // Pin test input to sub-frame times to exercise narrow fingertip chances.
                if(g.CanSwing)
                {
                    double wait=(offsets[g.Balls]-g.Marker)/g.MeterRate;
                    if(wait<=1.0/30+.00001) { g.Advance(wait); g.Swing(); }
                }
                if(g.CanRun && g.Frame>=93 && (g.Balls==0 || g.Balls==4)) g.Swing();
                string name=g.Dropped && g.Frame>=86+g.Play.PickupFrame?"Recovery":g.Dropped?"Drop":g.RunOut?"RunOut":g.Running && g.Frame>101 && g.Frame<109?"Running":
                    g.Caught && !g.Edge && g.Frame>=g.Decision+9?"Landing":
                    g.Caught && !g.Edge && g.Frame>=g.Decision-8 && g.Frame<g.Decision-2?"Takeoff":
                    g.Caught && g.Frame>=g.Decision?(g.Edge?"Keeper":"Dive"):null;
                if(name!=null && captured.Add(name)) yield return Save(name);
                yield return null;
            }
            yield return Save("FieldResult");
            var book=session.Game.Players;
            passed &= book.Used==5 && book.Striker.Runs==6 && book.Partner.Runs==3 &&
                book.Current.Wickets==2 && book.Current.Runs==10;
            var hud=FindFirstObjectByType<MatchHud>();
            hud.showCard=true;
            yield return Save("Scorecard");
            hud.showCard=false;
            Debug.Log($"Field test {session.Game.Runs}/{session.Game.Wickets} {session.Game.History}");
            passed &= captured.Count==8 && session.Game.Finished && session.Game.Runs==10 && session.Game.Wickets==3;
            session.Start(Mode.Chase,73);
            for(int i=0;i<460;i++)
            {
                var g=session.Game;
                if(g.Balls==1 && g.Frame>=47 && g.Frame<70)
                {
                    passed &= g.Field.Tactic=="STOP SINGLES" && g.Runs==6;
                    yield return Save("Chase");
                    break;
                }
                if(g.CanSwing && g.Frame>=g.Ball.BounceFrame-.75) g.Swing();
                yield return null;
            }
            Debug.Log("POLO player check " + (passed ? "passed" : "failed"));
            Application.Quit(passed ? 0 : 1);
        }

        IEnumerator Save(string name)
        {
            var folder = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../../Review/Player"));
            Directory.CreateDirectory(folder);
            ScreenCapture.CaptureScreenshot(Path.Combine(folder, name + ".png"));
            yield return null;
            yield return null;
        }
    }
}
#endif

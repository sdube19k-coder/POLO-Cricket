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
            Time.captureFramerate = 60;
            var match = FindFirstObjectByType<QuickMatch>();
            yield return null;
            yield return Save("Home");
            var session = match.Session;
            session.Start(Mode.Quick,73);
            bool inspected = false;
            var seen = new System.Collections.Generic.HashSet<Stroke>();
            for (int i = 0; i < 850 && session.Screen != ScreenState.Result; i++)
            {
                var over = session.Game;
                if (over.CanSwing && over.Frame >= over.Ball.BounceFrame-.75 && (over.Ball.Shot!=Stroke.Drive || over.Wickets>0)) over.Swing();
                if (i == 36) yield return Save("Batting");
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
            bool passed = session.Screen == ScreenState.Result && seen.Count==3 && session.Game.Sixes==5 && session.Game.Runs == 30 &&
                session.Game.Wickets == 1 && session.Game.Balls == 6;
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

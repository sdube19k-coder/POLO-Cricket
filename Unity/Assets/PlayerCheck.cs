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
            session.Start(Mode.Quick);
            for (int i = 0; i < 850 && session.Screen != ScreenState.Result; i++)
            {
                var over = session.Game;
                if (over.CanSwing && over.Frame >= 72 && over.Balls != 1) over.Swing();
                if (i == 49) yield return Save("Batting");
                if (i == 66) yield return Save("Impact");
                if (i == 87)
                {
                    session.Inspect(true);
                    for (int j = 0; j < 27; j++) yield return null;
                    yield return Save("Stands");
                    session.Back();
                }
                yield return null;
            }
            yield return Save("Result");
            bool passed = session.Screen == ScreenState.Result && session.Game.Runs == 20 &&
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

using UnityEngine;

namespace Polo.Cricket
{
    /// <summary>All controls use safe-area coordinates, including pointer exclusion.</summary>
    public sealed class MatchHud : MonoBehaviour
    {
        public QuickMatch Match;
        MatchSession Session => Match.Session;
        static readonly Color Navy = new Color(.035f, .075f, .16f, .95f);
        static readonly Color Mint = new Color(.2f, .93f, .73f);
        static float Scale => Mathf.Min(Screen.safeArea.width / 360, Screen.safeArea.height / 340);

        public bool InPlayArea(Vector2 point)
        {
            Rect safe = Screen.safeArea;
            return safe.Contains(point) && point.y < safe.yMax - 60 * Scale;
        }

        static void Fill(Rect rect, Color color)
        {
            GUI.color = color;
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = Color.white;
        }

        static void Label(Rect rect, string text, int size = 15, bool dark = false)
        {
            var style = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter, fontSize = size, fontStyle = FontStyle.Bold
            };
            style.normal.textColor = dark ? Navy : Color.white;
            GUI.Label(rect, text, style);
        }

        static bool Button(Rect rect, string text, bool primary = false)
        {
            Fill(rect, primary ? Mint : new Color(.11f,.2f,.33f));
            Label(rect, text, 14, primary);
            return GUI.Button(rect, GUIContent.none, GUIStyle.none);
        }

        void OnGUI()
        {
            if (!Match) return;
            Rect safe = Screen.safeArea;
            float scale = Scale, w = safe.width / scale, h = safe.height / scale;
            Matrix4x4 saved = GUI.matrix;
            GUI.matrix = Matrix4x4.TRS(new Vector3(safe.x, Screen.height - safe.yMax),
                Quaternion.identity, Vector3.one * scale);
            Draw(w, h);
            GUI.matrix = saved;
        }

        void Draw(float w, float h)
        {
            var game = Session.Game;
            var screen = Session.Screen;
            float x = (w - 320) / 2, y = (h - 318) / 2;
            if (screen == ScreenState.Home)
            {
                if (w > 510) x = 14;
                Fill(new Rect(x,y,320,318), Navy);
                Label(new Rect(x,y+9,320,42), "POLO CRICKET", 26);
                Label(new Rect(x,y+49,320,26), "Tap as the ball bounces", 14);
                if (Button(new Rect(x+14,y+85,292,48), "Quick match  /  1 over", true)) Session.Start(Mode.Quick);
                if (Button(new Rect(x+14,y+141,292,48), "Chase 12  /  6 balls")) Session.Start(Mode.Chase);
                if (Button(new Rect(x+14,y+197,292,48), $"3 overs  /  Best {Match.Best}")) Session.Start(Mode.Challenge);
                if (Button(new Rect(x+14,y+257,292,46), $"Frame rate   {Match.FrameRate} FPS"))
                    Match.SetRate(Match.FrameRate == 60 ? 30 : 60);
                return;
            }
            if (screen == ScreenState.Crowd || screen == ScreenState.Replay)
            {
                if (Button(new Rect(6,6,78,46), "Back")) Session.Back();
                Label(new Rect(88,6,w-94,46), screen == ScreenState.Replay ? "SLOW REPLAY" : "STANDS");
                return;
            }

            string score = $"{game.Runs}/{game.Wickets}    {game.Balls/6}.{game.Balls%6} ov";
            if (screen == ScreenState.Playing)
            {
                float scoreX = (w - 84) / 2 - 63;
                Fill(new Rect(scoreX,6,126,40), Navy);
                if (Button(new Rect(6,6,62,46), "Back")) Session.Back();
                Label(new Rect(scoreX,6,126,40), score, 14);
                if (Button(new Rect(w-152,6,72,46), "Crowd")) Session.Inspect(true);
                if (game.LastDelivery != null && Button(new Rect(w-76,6,70,46), "Replay")) Session.Inspect(false);
                string cue = game.Frame >= QuickOver.Contact
                    ? game.Feedback + (game.Missed ? "  /  Wicket" : "  +" + game.LastRuns)
                    : game.TapFrame.HasValue ? "Swing" : game.Frame >= 67 ? "TAP NOW" : "Tap at the bounce";
                Fill(new Rect(x+25,h-59,270,51), Navy);
                Label(new Rect(x+25,h-58,270,28), cue, 17);
                string goal = game.Target > 0 ? $"Need {Mathf.Max(0,game.Target-game.Runs)}  /  " : "";
                Label(new Rect(x+25,h-32,270,22), goal + $"{game.Limit-game.Balls} balls left", 12);
                return;
            }

            bool paused = screen == ScreenState.Paused;
            Fill(new Rect(x,y,320,318), Navy);
            string heading = paused ? "Paused" : game.Won ? "Target reached" :
                game.Target > 0 ? "Chase ended" : game.Wickets == 10 ? "All out" : "Innings complete";
            Label(new Rect(x,y+8,320,37), heading, 23);
            Label(new Rect(x,y+45,320,30), score, 18);
            if (Button(new Rect(x+14,y+81,292,46), paused ? "Resume" : "Play again", true))
            {
                if (paused) Session.Back(); else Session.Start(Session.Mode);
            }
            if (game.LastDelivery != null && Button(new Rect(x+14,y+135,143,46), "Replay")) Session.Inspect(false);
            if (Button(new Rect(x+163,y+135,143,46), "Crowd")) Session.Inspect(true);
            if (Button(new Rect(x+14,y+189,292,46), paused ? "Restart match" : "Quick match"))
                Session.Start(paused ? Session.Mode : Mode.Quick);
            if (Button(new Rect(x+14,y+243,292,46), "Back to home")) Session.Home();
        }
    }
}

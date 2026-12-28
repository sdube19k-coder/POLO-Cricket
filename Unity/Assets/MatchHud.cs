using UnityEngine;

namespace Polo.Cricket
{
    /// <summary>Draw the overlay in safe-area units. Pointer filtering uses the same scale.</summary>
    public sealed class MatchHud : MonoBehaviour
    {
        public QuickMatch Match;
        MatchSession Session => Match.Session;
        static readonly Color Ink = new Color(.045f,.04f,.14f,.94f);
        static readonly Color Glass = new Color(.16f,.16f,.33f,.95f);
        static readonly Color Soft = new Color(.78f,.81f,1);
        static readonly Color Gold = new Color(1,.84f,.29f);
        static readonly Color Coral = new Color(1,.27f,.32f);
        static readonly Color White = Color.white;
        static bool Tall => Screen.safeArea.height > Screen.safeArea.width;
        static float Scale => Mathf.Min(Screen.safeArea.width/(Tall?420:820), Screen.safeArea.height/(Tall?710:540));
        GUIStyle type;
        Texture2D shade, sunset;
        float w,h;

        public bool InPlayArea(Vector2 point)
        {
            Rect safe = Screen.safeArea;
            return safe.Contains(point) && point.y < safe.yMax - 73*Scale;
        }

        // Small reusable ramps keep gradients independent of screen resolution.
        static Texture2D Ramp(Color a, Color b, bool vertical)
        {
            var tex = new Texture2D(vertical?1:128, vertical?128:1,TextureFormat.RGBA32,false);
            tex.wrapMode = TextureWrapMode.Clamp;
            for (int i=0;i<128;i++)
                tex.SetPixel(vertical?0:i,vertical?i:0,Color.Lerp(a,b,Mathf.SmoothStep(0,1,i/127f)));
            tex.Apply(false,true);
            return tex;
        }

        void OnDestroy() { Destroy(shade); Destroy(sunset); }

        static void Box(float x,float y,float width,float height,Color color,float radius=14,Texture2D texture=null)
        {
            GUI.DrawTexture(new Rect(x,y,width,height),texture?texture:Texture2D.whiteTexture,
                ScaleMode.StretchToFill,true,0,color,0,radius);
        }

        void Text(float x,float y,float width,float height,string caption,int size,Color color,
                  bool center=false,bool italic=false)
        {
            type.alignment = center ? TextAnchor.MiddleCenter : TextAnchor.MiddleLeft;
            type.normal.textColor = color;
            type.fontSize = size;
            type.fontStyle = italic ? FontStyle.BoldAndItalic : FontStyle.Bold;
            GUI.Label(new Rect(x,y,width,height),caption,type);
        }

        bool Button(float x,float y,float width,string title,bool primary=false,string detail=null)
        {
            var rect = new Rect(x,y,width,52);
            bool hover = rect.Contains(Event.current.mousePosition);
            Color fill=primary?new Color(1,.80f,.12f):
                title=="Challenge" || title=="Replay" || title=="Restart"?new Color(1,.44f,.68f):
                title=="Crowd" || title=="Chase 12" || title=="Home"?new Color(.14f,.94f,.69f):
                title=="II"?new Color(1,.74f,.17f):new Color(.19f,.82f,1);
            Color label=new Color(.055f,.058f,.18f);
            Box(x,y+5,width,52,new Color(fill.r*.65f,fill.g*.48f,fill.b*.72f),18);
            if(hover && Input.GetMouseButton(0)) y+=3;
            Box(x,y,width,52,fill,18);
            Box(x+3,y+2,width-6,25,new Color(1,1,1,hover?.32f:.15f),14);
            if (detail==null) Text(x,y,width,52,title,16,label,true);
            else
            {
                Text(x+20,y,width-40,52,title,19,label,false,true);
                Box(x+width-136,y+12,91,28,new Color(1,1,1,.42f),14);
                Text(x+width-136,y,91,52,detail,13,label,true);
                var matrix = GUI.matrix;
                var tip = new Vector2(x+width-21,y+26);
                GUIUtility.RotateAroundPivot(45,tip);
                Box(tip.x-10,tip.y,12,3,label,1);
                Box(tip.x-1,tip.y,3,12,label,1);
                GUI.matrix = matrix;
            }
            return GUI.Button(rect,GUIContent.none,GUIStyle.none);
        }

        void OnGUI()
        {
            if (!Match || Session==null || Scale<=0) return;
            if (type==null) type = new GUIStyle(GUIStyle.none);
            if (!sunset) sunset = Ramp(new Color(1,.39f,.12f),new Color(.93f,.08f,.38f),false);
            Rect safe = Screen.safeArea;
            w = safe.width/Scale;
            h = safe.height/Scale;
            var saved = GUI.matrix;
            GUI.matrix = Matrix4x4.TRS(new Vector3(safe.x,Screen.height-safe.yMax),Quaternion.identity,Vector3.one*Scale);
            switch (Session.Screen)
            {
                case ScreenState.Home: Home(); break;
                case ScreenState.Playing: Play(Session.Game); break;
                case ScreenState.Replay:
                case ScreenState.Crowd:
                    if (Button(14,14,90,"Back")) Session.Back();
                    Box(w-170,14,156,42,Ink,21);
                    Text(w-170,14,156,42,Session.Screen==ScreenState.Replay?"REPLAY   /   SLOW":"STADIUM",14,Gold,true);
                    break;
                default: Summary(Session.Game); break;
            }
            GUI.matrix = saved;
        }

        bool verticalShade;
        void Home()
        {
            if (!shade || verticalShade!=Tall)
            {
                if (shade) Destroy(shade);
                verticalShade = Tall;
                shade = Ramp(new Color(.045f,.035f,.16f,1),new Color(.045f,.035f,.16f,0),Tall);
            }
            if (Tall) Box(0,h-645,w,645,White,0,shade);
            else Box(0,0,Mathf.Max(700,w*.78f),h,White,0,shade);
            float x = Tall?(w-354)/2:w*.055f, y=Tall?h-460:(h-442)/2;
            Text(x,y,350,70,"POLO",67,White,false,true);
            Text(x,y+57,365,76,"CRICKET",69,Gold,false,true);
            Box(x+4,y+141,58,5,White,3,sunset);
            Text(x+4,y+158,370,28,"Tap at the bounce. Perfect timing hits six.",16,White);
            if (Button(x,y+202,354,"Quick match",true,"1 OVER")) Session.Start(Mode.Quick);
            if (Button(x,y+266,354,"Chase 12",false,"6 BALLS")) Session.Start(Mode.Chase);
            if (Button(x,y+330,354,"Challenge",false,"3 OVERS")) Session.Start(Mode.Challenge);
            Text(x+4,y+394,200,52,"PERSONAL BEST    "+Match.Best,13,Soft);
            if (Button(x+230,y+394,124,Match.FrameRate+" FPS")) Match.SetRate(Match.FrameRate==60?30:60);
        }

        void Play(QuickOver game)
        {
            Box(12,12,185,54,Ink,18);
            Text(24,12,99,54,$"{game.Runs}/{game.Wickets}",25,White,false,true);
            Text(109,12,84,54,$"{game.Balls} / {game.Limit}",15,Soft,true);
            if (Button(w-79,12,67,"II")) Session.Back();
            if (Button(w-164,12,78,"Crowd")) Session.Inspect(true);
            if (game.LastDelivery!=null && !Tall && Button(w-256,12,85,"Replay")) Session.Inspect(false);
            if (game.Target>0)
            {
                Box(12,70,116,30,Ink);
                Text(12,70,116,30,"NEED  "+Mathf.Max(0,game.Target-game.Runs),14,Gold,true);
            }
            var ball = game.Ball;
            float x=w/2-190,y=h-96;
            Box(x,y,380,82,Ink,24);
            if (game.Frame>=QuickOver.Contact)
            {
                if (game.Running || game.Caught)
                {
                    bool pending = game.Frame < game.Decision;
                    string action = pending ? game.Caught?"IN THE AIR":game.SecondCall.HasValue?"RUNNING TWO":
                        game.CanRun?"TAP FOR TWO":"HOLDING ONE":game.Feedback.ToUpperInvariant();
                    string note = pending ? game.Caught?ball.Name:game.Deep?"Deep field":"Close fielder":
                        game.Caught?"Wicket":game.LastRuns==1?"1 run":"2 runs";
                    if(game.Play.Dropped && pending)
                    {
                        if(!game.Dropped) { action="IN THE AIR"; note=ball.Name; }
                        else { action="DROPPED!"; note=game.SecondCall.HasValue?"Running two":game.CanRun?"Tap for two":"Single"; }
                    }
                    Text(x+19,y,235,82,action,21,Gold,false,true);
                    Text(x+231,y,139,82,note,15,White,true);
                    return;
                }
                string result = game.Wicket?"BOWLED":game.LastRuns==0?"DOT BALL":
                    game.LastRuns>=4?game.Feedback:"+"+game.LastRuns;
                Text(x+22,y,165,82,result,29,Gold,false,true);
                Text(x+177,y,190,82,game.Wicket?ball.Name:game.Missed?game.Feedback:ball.Name,18,White,true);
                return;
            }
            Text(x+20,y+5,245,32,$"{ball.Speed} km/h  /  {ball.LineName}  /  {ball.Length}",13,Soft);
            float delta=(float)(game.Frame-ball.BounceFrame);
            string hint = game.TapFrame.HasValue?"LOCKED":Mathf.Abs(delta)<=6?"TAP NOW":"GET READY";
            Text(x+259,y+5,110,32,hint,15,Gold,true,true);
            // Map the full flight to the track. The yellow band equals the six window.
            const float step=340f/45;
            float target=x+20+step*((float)ball.BounceFrame-39);
            float marker=x+20+step*Mathf.Clamp((float)(game.TapFrame??game.Frame)-39,0,45);
            Box(x+20,y+49,340,10,Glass,5);
            Box(target-6*step,y+49,12*step,10,Coral,5);
            Box(target-1.65f*step,y+45,3.3f*step,18,Gold,7);
            Box(marker-7,y+43,14,22,White,7);
        }

        void Summary(QuickOver game)
        {
            bool paused = Session.Screen==ScreenState.Paused;
            float x=w/2-170,y=h/2-185;
            Box(0,0,w,h,new Color(.03f,.02f,.1f,.66f),0);
            Box(x-18,y-14,376,402,Ink,30);
            string title=paused?"PAUSED":game.Won?"CHASE WON":game.Target>0?"CHASE LOST":"INNINGS OVER";
            Text(x,y,340,45,title,28,Gold,true,true);
            Text(x,y+43,340,61,$"{game.Runs}/{game.Wickets}",52,White,true,true);
            Text(x,y+105,340,32,$"{game.Balls} balls     /     {game.Sixes} sixes",17,Soft,true);
            Text(x,y+135,340,28,game.History,16,White,true);
            if (Button(x,y+178,340,paused?"Resume":"Play again",true))
            {
                if (paused) Session.Back(); else Session.Start(Session.Mode);
            }
            if (game.LastDelivery!=null && Button(x,y+242,164,"Replay")) Session.Inspect(false);
            if (Button(x+176,y+242,164,"Crowd")) Session.Inspect(true);
            if (Button(x,y+306,164,paused?"Restart":"Quick match")) Session.Start(paused?Session.Mode:Mode.Quick);
            if (Button(x+176,y+306,164,"Home")) Session.Home();
        }
    }
}

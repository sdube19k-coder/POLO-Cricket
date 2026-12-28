using UnityEngine;

namespace Polo.Cricket
{
    /// <summary>Draw the overlay in safe-area units. Pointer filtering uses the same scale.</summary>
    public sealed class MatchHud : MonoBehaviour
    {
        public QuickMatch Match;
        MatchSession Session => Match.Session;
        static readonly Color Ink = new Color(.035f,.075f,.15f,.97f);
        static readonly Color Glass = new Color(.17f,.24f,.36f,.95f);
        static readonly Color Soft = new Color(.77f,.84f,.94f);
        static readonly Color Gold = new Color(1,.82f,.28f);
        static readonly Color Coral = new Color(1,.27f,.32f);
        static readonly Color White = Color.white;
        static bool Tall => Screen.safeArea.height > Screen.safeArea.width;
        static float Scale => Mathf.Min(Screen.safeArea.width/(Tall?420:820), Screen.safeArea.height/(Tall?710:540));
        GUIStyle type;
        Texture2D shade;
        static readonly Color Paper=new Color(.95f,.97f,1);
        float w,h;

        static Rect Panel(float width,float height) =>
            new Rect(width-200,height-(Tall?429:339),188,204);

        // Hit-test in the same safe-area units used for rendering. Consume the
        // whole panel so picking a stroke can never also trigger a timing tap.
        public bool PickShot(Vector2 point)
        {
            var game=Session.Game;
            if(Session.Screen!=ScreenState.Playing || !game.CanChoose) return false;
            Rect safe=Screen.safeArea, panel=Panel(safe.width/Scale,safe.height/Scale);
            Vector2 local=new Vector2((point.x-safe.x)/Scale,(safe.yMax-point.y)/Scale);
            if(!panel.Contains(local)) return false;
            float row=local.y-panel.y-37;
            if(row>=0 && row<156) game.Choose((Stroke)(int)(row/52));
            return true;
        }

        static readonly string[] ShotLabels={"Straight drive","Cover drive","Pull shot"};
        void ShotPanel(QuickOver game)
        {
            Rect panel=Panel(w,h);
            float x=panel.x, y=panel.y;
            Box(x,y,188,204,Night,14);
            Text(x+13,y+3,116,32,game.Choice.HasValue?"SHOT READY":"SELECT SHOT",13,White);
            Text(x+126,y+3,54,32,$"{game.TimeLeft:F1}s",16,Gold,true);
            for(int i=0;i<3;i++)
            {
                float top=y+40+i*52;
                bool picked=game.Choice==(Stroke)i, fits=game.Ball.Shot==(Stroke)i;
                Box(x+8,top,172,46,picked?Gold:Paper,8);
                Box(x+18,top+13,20,20,picked?Night:Blue,6);
                Text(x+18,top+13,20,20,(i+1).ToString(),12,White,true);
                Text(x+46,top+3,130,fits?24:40,ShotLabels[i],15,Night);
                if(fits) Text(x+46,top+24,128,17,"RECOMMENDED",10,picked?Night:Blue);
            }
        }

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

        void OnDestroy() { Destroy(shade); }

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
            Color fill=primary?Gold:Paper;
            Color label=Night;
            bool down=hover && Input.GetMouseButton(0);
            if(down) y+=2;
            Box(x,y+2,width,52,new Color(.02f,.06f,.13f,.38f),10);
            Box(x,y,width,52,down?Color.Lerp(fill,Blue,.16f):fill,10);
            if (detail==null) Text(x,y,width,52,title,16,label,true);
            else
            {
                Text(x+20,y,width-40,52,title,19,label,false,true);
                Box(x+width-136,y+12,91,28,primary?new Color(1,1,1,.36f):new Color(.86f,.9f,.97f),6);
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
            Rect safe = Screen.safeArea;
            w = safe.width/Scale;
            h = safe.height/Scale;
            var saved = GUI.matrix;
            GUI.matrix = Matrix4x4.TRS(new Vector3(safe.x,Screen.height-safe.yMax),Quaternion.identity,Vector3.one*Scale);
            if(Session.Screen==ScreenState.Playing || Session.Screen==ScreenState.Home) showCard=false;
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

        static readonly int[] Lengths={1,3,5,10,20};
        bool verticalShade;
        void Home()
        {
            if (!shade || verticalShade!=Tall)
            {
                if (shade) Destroy(shade);
                verticalShade = Tall;
                shade = Ramp(new Color(.01f,.05f,.135f,1),new Color(.01f,.05f,.135f,0),Tall);
            }
            if (Tall) Box(0,h-645,w,645,White,0,shade);
            else Box(0,0,Mathf.Max(700,w*.78f),h,White,0,shade);
            float x = Tall?(w-354)/2:w*.055f, y=Tall?h-515:(h-504)/2;
            Text(x,y,350,70,"POLO",67,White,false,true);
            Text(x,y+57,365,76,"CRICKET",69,Gold,false,true);
            Box(x+4,y+141,58,4,Gold,2);
            Text(x+4,y+158,370,28,"Pick a shot. Tap in gold for extra power.",16,White);
            Text(x+3,y+198,80,45,"OVERS",14,White);
            for(int i=0;i<Lengths.Length;i++)
            {
                int n=Lengths[i];
                float left=x+76+i*56;
                bool chosen=Session.Overs==n;
                Box(left,y+198,51,45,chosen?Gold:Paper,9);
                Text(left,y+198,51,45,n.ToString(),18,Night,true);
                if(GUI.Button(new Rect(left,y+198,51,45),GUIContent.none,GUIStyle.none)) Match.ChooseOvers(n);
            }
            y+=56;
            string length=Session.Overs==1?"1 OVER":Session.Overs+" OVERS";
            if (Button(x,y+202,354,"Bat first",true,length)) Session.Start(Mode.Quick);
            if (Button(x,y+266,354,"Chase "+Session.ChaseTarget,false,Session.Overs*6+" BALLS")) Session.Start(Mode.Chase);
            if (Button(x,y+330,354,"Challenge",false,"3 OVERS")) Session.Start(Mode.Challenge);
            Text(x+4,y+394,200,52,"PERSONAL BEST    "+Match.Best,13,Soft);
            if (Button(x+230,y+394,124,Match.FrameRate+" FPS")) Match.SetRate(Match.FrameRate==60?30:60);
        }

        static readonly Color Blue=new Color(.055f,.27f,.84f), Aqua=new Color(.18f,.91f,.95f);
        static readonly Color Night=new Color(.025f,.063f,.16f,.98f);

        // Tactical inset uses exactly the same interpolation as the players on the pitch.
        void FieldMap(QuickOver g)
        {
            float x=71,y=69;
            Box(12,10,118,150,Night,18);
            Box(x-49,y-49,98,98,new Color(.085f,.39f,.35f),49);
            Box(x-29,y-29,58,58,new Color(.10f,.51f,.41f),29);
            Box(x-4,y-16,8,32,new Color(.89f,.78f,.55f),2);
            Box(x-3,y+12,6,6,Aqua,3);
            for(int i=0;i<g.Field.Spots.Length;i++)
            {
                var p=g.Station(i);
                float px=x+1.58f*(float)p.X,py=y-1.58f*((float)p.Z-9.38f);
                bool guard=g.Field.Focus!="BALANCED" && (i==0 || i==1 || i==2) &&
                    g.Field.Focus==(i==0?"STRAIGHT":i==1?"COVER":"LEG SIDE");
                if(guard) Box(px-6,py-6,12,12,Gold,6);
                Box(px-3,py-3,6,6,guard?Night:White,3);
            }
            Text(12,119,118,18,g.Field.Focus,12,Gold,true);
            Text(12,136,118,17,g.Field.Tactic,10,White,true);
        }
        static string EventName(QuickOver g)
        {
            if(g.Frame<QuickOver.Contact)
                return g.TapFrame.HasValue?"LOCKED":!g.CanSwing?(g.Choice.HasValue?"SHOT READY":"PICK A SHOT"):g.Returning?"TAP ON RETURN":Mathf.Abs((float)g.Marker)<=6?"TAP NOW":g.Choice.HasValue?"SHOT READY":"GET READY";
            if(g.Caught) return g.Frame<g.Decision?"IN THE AIR":g.Edge?"CAUGHT BEHIND":"CAUGHT";
            if(g.RunOut) return "RUN OUT";
            if(g.Running && g.Frame<g.Decision)
            {
                if(g.Play.Dropped && !g.Dropped) return "IN THE AIR";
                return g.SecondCall.HasValue?"RUNNING TWO":g.CanRun?"TAP FOR TWO":g.Dropped?"DROPPED!":"HOLDING ONE";
            }
            return g.Wicket?"BOWLED":g.WrongShot?"WRONG SHOT":g.LastRuns==0?"DOT BALL":g.LastRuns==6?"SIX!":g.LastRuns==4?"FOUR!":g.LastRuns==2?"TWO RUNS":"ONE RUN";
        }

        // Lower third. Team colours follow the two kits. Only completed balls
        // affect over notation, rates and the ball-by-ball ribbon.
        void Broadcast(QuickOver g)
        {
            float width=Mathf.Min(w-24,990), x=(w-width)/2, y=h-(Tall?199:123);
            float main=y+(Tall?63:38);
            string overs=$"{g.Balls/6}.{g.Balls%6}";
            int left=g.Limit-g.Balls, need=Mathf.Max(0,g.Target-g.Runs);
            string rate=g.Balls==0?"0.00":(6f*g.Runs/g.Balls).ToString("F2");
            string equation=g.Target>0?(need==0?"TARGET REACHED":left==0?"CHASE OVER":$"NEED {need} OFF {left}"):$"CRR  {rate}";
            string action=EventName(g);
            var ball=g.Ball;
            bool incoming=g.Frame<QuickOver.Contact;
            string detail=incoming?$"{ball.Speed} km/h   /   {ball.LineName}   /   {ball.Length}":
                g.RunOut?"1 run completed":g.Dropped?"Dropped catch":g.Running && g.Frame<g.Decision?
                (g.Deep?"Deep field":"Close fielder"):g.Missed && !g.Caught?g.Feedback:ball.Name;
            Box(x,y,width,main-y+51,Night,12);
            Box(x+6,y+5,147,27,Gold,8);
            Text(x+6,y+5,147,27,action,14,Night,true,true);
            Text(x+163,y+2,Tall?width-166:250,33,detail,Tall?12:14,White);
            float start=Tall?x+18:x+430,end=x+width-21,mid=Tall?y+47:y+19;
            if(incoming)
            {
                // Reflect the marker at the far end. Both passes share the same gold zone.
                float step=(end-start)/((float)ball.BounceFrame-39+10);
                float aim=start+step*((float)ball.BounceFrame-39);
                float marker=Mathf.Clamp(aim+step*(float)g.Marker,start,end);
                Box(start,mid-4,end-start,8,Glass,4);
                Box(aim-6*step,mid-4,12*step,8,Coral,4);
                Box(aim-1.65f*step,mid-7,3.3f*step,14,Gold,6);
                Box(marker-6,mid-10,12,20,g.Returning?Aqua:White,6);
            }
            else Text(start,mid-12,end-start,24,$"{g.Players.Striker.Name}    {g.Players.Striker.Line}    /    {ball.Speed} km/h",14,Aqua,true);
            Box(x,main,width,51,new Color(.065f,.12f,.26f),9);
            Box(x,main,114,51,Blue,9);
            Text(x+12,main+2,102,27,"AZURE",19,White,false,true);
            Text(x+13,main+27,99,19,"v  EMBER",12,new Color(1,.81f,.56f));
            Box(x+112,main,113,51,White,0);
            Text(x+112,main,113,51,$"{g.Runs}-{g.Wickets}",29,Night,true,true);
            Text(x+229,main+2,76,26,overs,19,White,true);
            Text(x+229,main+25,76,22,$"OF {g.Limit/6} OV",11,Soft,true);
            float right=x+width;
            float info=main+51;
            if(!Tall)
            {
                // Reserve a fixed rail for the six delivery markers on the right.
                float a=x+311, room=width-311-207, cut=room*.56f;
                int font=room<315?12:14;
                Text(a,main+2,cut,22,"* "+g.Players.Striker.Name,font,Gold);
                Text(a,main+25,cut,22,"   "+g.Players.Partner.Name,font,White);
                Text(a+cut-52,main+2,50,22,g.Players.Striker.Line,14,Gold,true);
                Text(a+cut-52,main+25,50,22,g.Players.Partner.Line,14,White,true);
                Box(a+cut,main+7,1,37,Glass,0);
                Text(a+cut+3,main+2,room-cut,22,g.Players.Current.Name,14,White,true);
                Text(a+cut+3,main+25,room-cut,22,g.Players.Current.Figures,14,Aqua,true);
                Box(x,info,width,24,Night,7);
                Text(x+14,info,207,24,g.Target>0?$"TARGET  {g.Target}":$"{left} BALLS LEFT",12,Aqua);
                Text(x+210,info,width-420,24,equation,14,Gold,true);
                string sub=g.Target>0 && left>0 && need>0?$"CRR  {rate}    RRR  {need*6f/left:F2}":$"ECON  {g.Players.Current.Economy}";
                Text(right-214,info,207,24,sub,12,White,true);
            }
            else
            {
                Text(right-90,main,90,51,"CRR "+rate,12,Gold,true);
                Box(x,info,width,76,Night,8);
                Text(x+11,info,165,26,g.Target>0?equation:$"{left} BALLS LEFT",13,Aqua);
                Text(x+10,info+26,214,22,$"* {g.Players.Striker.Name}   {g.Players.Striker.Line}",13,Gold);
                Text(x+10,info+48,214,22,$"   {g.Players.Partner.Name}   {g.Players.Partner.Line}",13,White);
                Text(right-170,info+26,162,22,g.Players.Current.Name,13,White,true);
                Text(right-170,info+48,162,22,g.Players.Current.Figures,13,Aqua,true);
            }
            float cy=Tall?main+63:main+25;
            for(int i=0;i<6;i++)
            {
                string r=g.Over[i];
                float cx=right-186+i*33;
                Color bg=r==null?Glass:r.Contains("W")?Coral:r=="6"?Gold:r=="4"?Aqua:White;
                float d=Tall?23:28;
                Box(cx-d/2,cy-d/2,d,d,bg,d/2);
                if(r!=null) Text(cx-17,cy-12,34,24,r,r.Length>1?10:14,Night,true);
            }
        }

        void Play(QuickOver game)
        {
            if(Match.RunUp || Match.Celebration)
            {
                Box(12,12,191,54,Night,14);
                Text(26,15,170,20,Match.RunUp?"NOW BOWLING":"IN THE STANDS",12,Gold);
                Text(26,34,170,26,Match.RunUp?game.Players.Current.Name:game.Feedback,18,White,false,true);
            }
            else if(game.Frame<QuickOver.Contact) FieldMap(game);
            if (Button(w-79,12,67,"II")) Session.Back();
            if (Button(w-164,12,78,"Crowd")) Session.Inspect(true);
            if (game.LastDelivery!=null && !Tall && Button(w-256,12,85,"Replay")) Session.Inspect(false);
            if(game.CanChoose) ShotPanel(game);
            Broadcast(game);
        }

        internal bool showCard;
        void Scorecard(QuickOver g)
        {
            var book=g.Players;
            int spells=0;
            for(int i=0;i<book.BowlerCount;i++) if(book.Bowling(i).Balls>0) spells++;
            float height=169+21*book.Used+22*spells;
            float width=Mathf.Min(550,w-24), x=(w-width)/2, y=(h-height)/2;
            float bowlTop=y+119+21*book.Used;
            Box(x,y,width,height,Night,20);
            Text(x+18,y+6,width-138,44,$"AZURE   {g.Runs}-{g.Wickets}",21,Gold,false,true);
            if(Button(x+width-106,y+7,94,"Back")) showCard=false;
            void Row(float top,string name,string a,string b,string c,string d,string e,Color colour)
            {
                Text(x+15,top,width*.39f,21,name,13,colour);
                float col=width*.116f;
                for(int i=0;i<5;i++)
                    Text(x+width*.395f+col*i,top,col,21,i==0?a:i==1?b:i==2?c:i==3?d:e,12,colour,true);
            }
            Row(y+65,"BATTERS","R","B","4s","6s","SR",Aqua);
            for(int i=0;i<book.Used;i++)
            {
                var b=book.Batting(i);
                string suffix=b.Dismissal==null?" *":"";
                Row(y+87+21*i,b.Name+suffix,b.Runs.ToString(),b.Balls.ToString(),b.Fours.ToString(),
                    b.Sixes.ToString(),b.StrikeRate,b.Dismissal==null?Gold:White);
            }
            Text(x+15,bowlTop-30,width-30,22,"* Not out",12,Soft);
            Row(bowlTop,"BOWLERS","OV","W","R","DOT","ECON",Aqua);
            for(int i=0;i<book.BowlerCount;i++)
            {
                var b=book.Bowling(i);
                if(b.Balls>0) Row(bowlTop+23+22*i,b.Name,b.Overs,b.Wickets.ToString(),b.Runs.ToString(),
                    b.Dots.ToString(),b.Economy,White);
            }
        }

        void Summary(QuickOver game)
        {
            if(showCard) { Scorecard(game); return; }
            bool paused = Session.Screen==ScreenState.Paused;
            float x=w/2-170,y=h/2-215;
            Box(0,0,w,h,new Color(.03f,.02f,.1f,.66f),0);
            Box(x-18,y-14,376,464,Ink,30);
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
            if (Button(x,y+306,164,paused?"Restart":"Bat first")) Session.Start(paused?Session.Mode:Mode.Quick);
            if (Button(x+176,y+306,164,"Home")) Session.Home();
            if (Button(x,y+370,340,"Full scorecard")) showCard=true;
        }
    }
}

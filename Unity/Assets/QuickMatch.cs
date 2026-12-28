using UnityEngine;

namespace Polo.Cricket
{
    /// <summary>Connects the shared match simulation to the replaceable character rigs.</summary>
    public sealed class QuickMatch : MonoBehaviour
    {
        public Animator field, batter;
        public Camera lens;
        public SkinnedMeshRenderer bakedBall;
        public int ballBoneIndex;
        public Transform liveBall;
        public readonly MatchSession Session = new MatchSession();
        public int Best { get; private set; }
        public int FrameRate { get; private set; }
        Transform ballBone;
        Vector3 localCenter, contact, forward, side;
        Vector3 BallPosition => ballBone.TransformPoint(localCenter);
        readonly int[] states = { Animator.StringToHash("Base Layer.Drive"),
            Animator.StringToHash("Base Layer.Cover"), Animator.StringToHash("Base Layer.Pull") };
        MatchHud hud;
        StandCrowd crowd;
        FieldTeam team;
        ScreenState previous;
        public bool RunUp => Session.Screen==ScreenState.Playing && Session.Game.Frame<34;
        public bool Celebration => Session.Screen==ScreenState.Playing &&
            Session.Game.LastRuns>=4 && Session.Game.Frame>=134;

        public void ChooseOvers(int value)
        {
            Session.SelectOvers(value);
            PlayerPrefs.SetInt("overs",value);
        }

        void Sample(Animator actor, double frame, Stroke stroke = Stroke.Drive)
        {
            actor.Play(states[(int)stroke], 0, (float)((frame - 1) / 167));
            actor.Update(0);
        }

        void Start()
        {
#if UNITY_ANDROID || UNITY_IOS
            // Respect either landscape grip, even with portrait rotation locked.
            Screen.autorotateToLandscapeLeft = Screen.autorotateToLandscapeRight = true;
            Screen.autorotateToPortrait = Screen.autorotateToPortraitUpsideDown = false;
            Screen.orientation = ScreenOrientation.AutoRotation;
#endif
            Session.SelectOvers(PlayerPrefs.GetInt("overs",3));
            Best = PlayerPrefs.GetInt("challengeBest", 0);
            SetRate(PlayerPrefs.GetInt("frameRate", 60));
            hud = gameObject.AddComponent<MatchHud>();
            hud.Match = this;
            field.speed = batter.speed = 0;
            // Read the moving skin in bind space. The renderer origin never moves.
            ballBone = bakedBall.bones[ballBoneIndex];
            localCenter = bakedBall.sharedMesh.bindposes[ballBoneIndex].MultiplyPoint3x4(
                bakedBall.sharedMesh.bounds.center);
            Sample(field, 39);
            Vector3 release = BallPosition;
            Sample(field, QuickOver.Contact);
            contact = BallPosition;
            forward = Vector3.ProjectOnPlane(release - contact, Vector3.up).normalized;
            side = Vector3.Cross(Vector3.up, forward);
            bakedBall.enabled = false;
            crowd = gameObject.AddComponent<StandCrowd>();
            team = new GameObject("Fielders and runners").AddComponent<FieldTeam>();
            team.Init(contact-Vector3.up*.26f,forward);
            crowd.Build(contact + forward * 9.38f, forward, side);
            Present();
        }

        public void SetRate(int rate)
        {
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = FrameRate = rate == 30 ? 30 : 60;
            PlayerPrefs.SetInt("frameRate", FrameRate);
        }

        void OnApplicationPause(bool background)
        {
            if (background && Session.Screen == ScreenState.Playing) Session.Back();
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape)) { Session.Back(); return; }
            bool swing = Input.GetKeyDown(KeyCode.Space);
            if(Session.Screen==ScreenState.Playing)
                for(int i=0;i<3;i++)
                    if(Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1+i))) Session.Game.Choose((Stroke)i);
            if (Input.touchCount > 0)
            {
                Touch touch = Input.GetTouch(0);
                swing |= touch.phase == TouchPhase.Began && !hud.PickShot(touch.position) && hud.InPlayArea(touch.position);
            }
            else if (Input.GetMouseButtonDown(0)) swing |= !hud.PickShot(Input.mousePosition) && hud.InPlayArea(Input.mousePosition);
            // The delivery clock owns slow motion. UI input stays in real time.
            Session.Advance(Mathf.Min(Time.deltaTime, .1f), swing);
            if (Session.Screen == ScreenState.Result && previous != ScreenState.Result &&
                Session.Mode == Mode.Challenge && Session.Game.Runs > Best)
            {
                Best = Session.Game.Runs;
                PlayerPrefs.SetInt("challengeBest", Best);
                PlayerPrefs.Save();
            }
            Present();
            previous = Session.Screen;
        }

        void Present()
        {
            QuickOver delivery = Session.View;
            Sample(field, delivery.Frame);
            if (!delivery.Running)
            {
                if (!batter.gameObject.activeSelf) batter.gameObject.SetActive(true);
                Sample(batter, delivery.BatFrame, delivery.StrokeToPlay);
            }
            float after = (float)(delivery.Frame - QuickOver.Contact);
            Vector3 ball = BallPosition;
            var path = delivery.Ball;
            if (after >= 0 && delivery.Play==null)
            {
                var shot = new DriveFlight(after / 60, delivery.LastRuns, delivery.Timing, path);
                ball = contact + forward * (float)(path.Depth+shot.Forward)
                    + side * (float)(path.Line+shot.Side) + Vector3.up * (float)(path.Height+shot.Vertical);
            }
            else if (delivery.Frame >= 39 && after<0)
            {
                path.Incoming(delivery.Frame,out double x,out double z,out double y);
                ball = contact + forward*(float)z + side*(float)x + Vector3.up*(float)y;
            }
            // The FBX marker is centred on the wrist. Seat the visible ball
            // between the palm and fingertips until it leaves the hand.
            if(delivery.Frame<39)
                ball+=(side*.032f-forward*.06f+Vector3.up*.009f)*Mathf.SmoothStep(1,0,((float)delivery.Frame-35)/4);
            ball = team.Pose(delivery,ball);
            if (delivery.Running && batter.gameObject.activeSelf) batter.gameObject.SetActive(false);
            liveBall.position = ball;
            // Compensate for perspective on a phone without changing the contact radius.
            float far = Mathf.InverseLerp(1, 14, Vector3.Distance(contact,ball));
            liveBall.localScale = Vector3.one * (.072f + (delivery.Frame<39 ? 0 : far*.13f*Mathf.InverseLerp(39,44,(float)delivery.Frame)));

            bool watching = Session.Screen == ScreenState.Crowd;
            // The audience camera can linger on the previous reaction between deliveries.
            var reaction = watching ? Session.Game.LastDelivery : delivery;
            float elapsed = watching ? (float)Session.CrowdTime : after / 60;
            crowd.React(reaction?.LastRuns ?? -1, elapsed);
            FrameCamera(ball, after);
        }

        void FrameCamera(Vector3 ball, float after)
        {
            bool replay = Session.Screen == ScreenState.Replay;
            float distance = Mathf.Max(5.5f, 3.5f / lens.aspect);
            Vector3 origin = contact - forward * .5f;
            Vector3 eye = origin + (side * .42f - forward) * distance + Vector3.up * 1.34f;
            Vector3 target = origin + Vector3.up * .79f + forward * .7f;
            if (Session.Screen == ScreenState.Home && lens.aspect > 1.45f)
            {
                // A front three-quarter portrait leaves the left side clear for the menu.
                eye = origin + forward * 2.32f + side * 1.42f + Vector3.up * .95f;
                target = origin + Vector3.up * .79f + forward * .57f + side * 1.02f;
            }
            if (replay)
            {
                eye = origin + side * distance + Vector3.up * 1.15f;
                target = origin + Vector3.up * .8f;
            }
            // Settle back behind the striker before the next delivery begins.
            float follow = Mathf.SmoothStep(0, 1, after / 17) *
                (1 - Mathf.SmoothStep(0, 1, (after - 47) / 23));
            if (Session.View.Running)
            {
                float wide = Mathf.SmoothStep(0,1,after/12)*(1-Mathf.SmoothStep(0,1,(after-60)/10));
                Vector3 centre = contact + forward*9 + side*Vector3.Dot(ball-contact,side)*.22f;
                eye = Vector3.Lerp(eye,centre + side*15 + Vector3.up*12 - forward*10,wide);
                target = Vector3.Lerp(target,centre,wide);
                if(Session.View.Play.Dropped)
                {
                    float near=Mathf.SmoothStep(0,1,after/18)*(1-Mathf.SmoothStep(0,1,(after-(float)Session.View.Play.AttemptFrame-3)/12));
                    eye=Vector3.Lerp(eye,ball+side*3.5f+Vector3.up*1.6f-forward*3,near);
                    target=Vector3.Lerp(target,ball,near);
                }
            }
            else if (Session.View.Caught)
            {
                float cut = Mathf.SmoothStep(0,1,after/22)*(1-Mathf.SmoothStep(0,1,(after-52)/18));
                target=Vector3.Lerp(target,ball,cut);
                eye=Vector3.Lerp(eye,ball + side*3.5f + Vector3.up*1.6f - forward*3,cut);
            }
            else if (!Session.View.Missed)
            {
                eye += (ball - contact) * (.32f * follow) + Vector3.up * follow;
                target = Vector3.Lerp(target, ball, follow);
            }
            // Broadcast cuts avoid sweeping the camera through the pitch.
            if(RunUp)
            {
                float u=(float)Session.Game.Frame/34;
                Vector3 mark=contact+forward*(18.74f-1.64f*u)+side*.17f;
                eye=mark-forward*4.15f+side*(2.75f-.45f*u)+Vector3.up*.92f;
                target=mark+Vector3.up*.51f;
            }
            if(Celebration || Session.Screen==ScreenState.Crowd)
            {
                float pan=Celebration ? Mathf.SmoothStep(-1.7f,1.7f,(after-50)/20) :
                    3.4f*Mathf.Sin((float)Session.CrowdTime*.66f);
                Vector3 focus=crowd.Focus+forward*pan;
                eye=focus-side*8.4f+forward*1.6f+Vector3.up*1.08f;
                target=focus-Vector3.up*(Celebration?.44f:0);
            }
            lens.transform.position=eye;
            lens.transform.LookAt(target);
        }
    }
}

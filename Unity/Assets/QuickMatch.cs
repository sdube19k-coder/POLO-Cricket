using UnityEngine;

namespace Polo.Cricket
{
    /// <summary>Presentation adapter. Character replacements only need the same pose markers.</summary>
    public sealed class QuickMatch : MonoBehaviour
    {
        public Animator field, batter;
        public Camera lens;
        public SkinnedMeshRenderer bakedBall;
        public int ballBoneIndex;
        Transform ballBone;
        Vector3 localCenter;
        Vector3 BallPosition => ballBone.TransformPoint(localCenter);
        public Transform liveBall;
        readonly int state = Animator.StringToHash("Base Layer.Drive");
        QuickOver over = new QuickOver();
        bool paused;
        Vector3 contact, downPitch;

        void Sample(Animator actor, double frame)
        {
            actor.Play(state, 0, (float)((frame - 1) / 167));
            actor.Update(0);
        }

        void Start()
        {
            Application.targetFrameRate = 60;
            field.speed = batter.speed = 0;
            // The exported ball is a single rigid skin. Its renderer stays at
            // the origin, while the bone moves the vertices in bind space.
            ballBone = bakedBall.bones[ballBoneIndex];
            localCenter = bakedBall.sharedMesh.bindposes[ballBoneIndex].MultiplyPoint3x4(
                bakedBall.sharedMesh.bounds.center);
            // Measure the actual imported pitch direction instead of assuming FBX handedness.
            Sample(field, 39);
            Vector3 release = BallPosition;
            Sample(field, QuickOver.Contact);
            contact = BallPosition;
            downPitch = Vector3.ProjectOnPlane(release - contact, Vector3.up).normalized;
            Present();
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape)) paused = !paused;
            if (paused || over.Finished) return;
            over.Advance(Mathf.Min(Time.deltaTime, .1f));
            if (Input.GetKeyDown(KeyCode.Space)) over.Swing();
            if (Input.GetMouseButtonDown(0) && !BackArea.Contains(
                new Vector2(Input.mousePosition.x, Screen.height - Input.mousePosition.y)))
                over.Swing();
            Present();
        }

        void Present()
        {
            Sample(field, over.Frame);
            Sample(batter, over.BatFrame);
            float t = Mathf.Max(0, (float)(over.Frame - QuickOver.Contact) / 60);
            Vector3 side = Vector3.Cross(Vector3.up, downPitch);
            // The original delivery stays intact until contact. Misses continue
            // through the crease. Scuffed drives travel less far than a boundary.
            bakedBall.enabled = false;
            Vector3 ball = BallPosition;
            if (over.Missed)
            {
                t = Mathf.Min(.082f, t);
                ball = contact - downPitch * (22.67f * t) + Vector3.up * (.26f*t - 4.905f*t*t);
            }
            else if (over.Frame >= QuickOver.Contact && over.LastRuns < 4)
            {
                Vector3 delta = ball - contact;
                ball -= Vector3.ProjectOnPlane(delta, Vector3.up) * (over.LastRuns == 1 ? .72f : .43f);
            }
            liveBall.position = ball;

            float distance = Mathf.Max(5.5f, 4.2f / lens.aspect);
            Vector3 origin = contact - downPitch * .5f;
            lens.transform.position = origin + (side * .42f - downPitch) * distance + Vector3.up * 1.8f;
            lens.transform.LookAt(origin + Vector3.up * .83f + downPitch * .7f);
        }

        static Rect BackArea => new Rect(Screen.safeArea.x + 8,
            Screen.height - Screen.safeArea.yMax + 8, 104, 46);

        void OnGUI()
        {
            Rect safe = Screen.safeArea;
            float top = Screen.height - safe.yMax;
            if (GUI.Button(BackArea, paused ? "Resume" : "Back / Pause")) paused = !paused;
            GUI.Box(new Rect(safe.x + 120, top + 8, safe.width - 128, 46),
                $"{over.Runs} / {over.Wickets}      Balls  {over.Balls} / 6");
            var panel = new Rect(safe.x + 10, Screen.height - safe.y - 72, safe.width - 20, 56);
            if (over.Finished || paused)
            {
                if (GUI.Button(panel, "New over"))
                {
                    over = new QuickOver();
                    paused = false;
                    Present();
                }
                return;
            }
            string cue = over.Frame >= QuickOver.Contact ?
                over.Feedback + (over.Missed ? "  •  Wicket" : "  +" + over.LastRuns) :
                over.CanSwing && over.Frame >= 67 ? "TAP NOW" : "Tap at the bounce";
            GUI.Box(panel, cue);
        }
    }
}

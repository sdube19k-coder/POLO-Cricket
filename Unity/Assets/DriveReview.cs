using UnityEngine;

namespace Polo.Cricket
{
    /// <summary>Inspection controls for the baked delivery. One Animator owns both rigs.</summary>
    public sealed class DriveReview : MonoBehaviour
    {
        public Animator players;
        public Camera lens;

        private bool paused;
        private bool slow;
        private int view;

        // Blender's +Y becomes Unity's +Z on import. Keep camera views in pitch space.
        private static readonly Vector3[] Eyes = {
            new(1.9f, 1.45f, 4), new(4, 1.1f, .45f), new(4, 1.6f, 14)
        };

        private void Start()
        {
            Application.targetFrameRate = 60;
            SetView(0);
        }

        private void SetView(int index)
        {
            view = index;
            lens.transform.position = Eyes[index];
            lens.transform.LookAt(index == 2 ? new Vector3(.6f, 1.1f, 18) : new Vector3(.2f, 1, .25f));
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape)) paused = !paused;
            players.speed = paused ? 0 : slow ? .25f : 1;
        }

        private void OnGUI()
        {
            // GUI coordinates start in the upper left, safeArea in the lower left.
            Rect area = Screen.safeArea;
            float scale = Mathf.Min(area.width / 480f, area.height / 250f);
            Matrix4x4 original = GUI.matrix;
            GUI.matrix = Matrix4x4.TRS(new Vector3(area.x, Screen.height - area.yMax),
                Quaternion.identity, Vector3.one * scale);
            if (GUI.Button(new Rect(8, 8, 104, 44), paused ? "Resume" : "Back / Pause"))
                paused = !paused;
            if (GUI.Button(new Rect(120, 8, 104, 44), slow ? "Normal" : "Slow motion"))
                slow = !slow;
            if (GUI.Button(new Rect(232, 8, 104, 44), "Camera"))
                SetView((view + 1) % Eyes.Length);
            if (GUI.Button(new Rect(344, 8, 104, 44), "Contact"))
            {
                paused = true;
                players.speed = 0;
                // Blender starts at frame 1, so frame 84 is 83 intervals into the clip.
                players.Play("Base Layer.Drive", 0, 83f / 167f);
                players.Update(0);
            }
            GUI.matrix = original;
        }
    }
}

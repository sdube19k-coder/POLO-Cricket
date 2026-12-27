using System;
using System.Linq;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Polo.Cricket.Editor
{
    /// <summary>Batch entry points. Validation runs before packaging a player.</summary>
    public static class MatchBuild
    {
        public static void Verify()
        {
            ReviewBuilder.Build();
            var match = UnityEngine.Object.FindFirstObjectByType<QuickMatch>();
            if (!match || !match.lens || !match.field || !match.batter || !match.liveBall)
                throw new InvalidOperationException("Quick match scene bindings missing.");

            var clip = match.field.runtimeAnimatorController.animationClips.First(c => c.name == "Drive");
            var blade = match.batter.GetComponentsInChildren<SkinnedMeshRenderer>()
                .Single(r => r.name == "StrikerBlade");
            if (!blade.enabled || match.field.GetComponentsInChildren<Renderer>()
                .Any(r => r.enabled && r.name.StartsWith("Striker", StringComparison.Ordinal)))
                throw new InvalidOperationException("Expected exactly one visible striker.");

            // Validate world-space skinning against Blender's metres, including importer scale.
            Vector3 Ball(int frame)
            {
                clip.SampleAnimation(match.field.gameObject, (frame - 1) / 60f);
                var skin = match.bakedBall;
                int index = match.ballBoneIndex;
                return skin.bones[index].TransformPoint(
                    skin.sharedMesh.bindposes[index].MultiplyPoint3x4(skin.sharedMesh.bounds.center));
            }

            var release = Ball(39);
            var bounce = Ball(73);
            var contact = Ball(84);
            if (Mathf.Abs(Vector3.Distance(release, contact) - 17.116f) > .08f ||
                Mathf.Abs(bounce.y - .048f) > .01f || Mathf.Abs(contact.y - .26f) > .01f)
                throw new InvalidOperationException("FBX pitch scale or ball timing is incorrect.");

            clip.SampleAnimation(match.batter.gameObject, 83 / 60f);
            var mesh = new Mesh();
            try
            {
                blade.BakeMesh(mesh);
                var bounds = new Bounds(blade.transform.TransformPoint(mesh.vertices[0]), Vector3.zero);
                foreach (Vector3 vertex in mesh.vertices)
                    bounds.Encapsulate(blade.transform.TransformPoint(vertex));
                float gap = Vector3.Distance(contact, bounds.ClosestPoint(contact));
                if (Mathf.Abs(gap - .036f) > .006f)
                    throw new InvalidOperationException($"Bat clearance at frame 84 was {gap:F4} m.");
            }
            finally { UnityEngine.Object.DestroyImmediate(mesh); }

            Debug.Log("POLO match scene, rig bindings, pitch scale and contact verified.");
        }

        [MenuItem("POLO/Build Android development APK")]
        public static void Android()
        {
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
                throw new InvalidOperationException("Install matching Android Build Support first.");
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
                throw new InvalidOperationException("Switch the active build target to Android first.");
            Verify();
            Directory.CreateDirectory("Builds");
            bool original = EditorUserBuildSettings.buildAppBundle;
            try
            {
                EditorUserBuildSettings.buildAppBundle = false;
                var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
                {
                    scenes = new[] { "Assets/Generated/QuickOver.unity" },
                    locationPathName = "Builds/PoloCricket-dev.apk",
                    target = BuildTarget.Android,
                    options = BuildOptions.Development
                });
                if (report.summary.result != BuildResult.Succeeded)
                    throw new InvalidOperationException("Android build failed. See the Unity log.");
            }
            finally { EditorUserBuildSettings.buildAppBundle = original; }
        }
    }
}

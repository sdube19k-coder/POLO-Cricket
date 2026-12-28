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
            // The blade is rigidly bound to one bone. Evaluate its eight local
            // bounding corners through the bind pose once, preserving FBX units.
            int index = Array.FindIndex(blade.bones, bone => bone && bone.name == "Blade");
            if (index < 0) throw new InvalidOperationException("Missing blade bone.");
            var world = blade.bones[index].localToWorldMatrix * blade.sharedMesh.bindposes[index];
            var local = blade.sharedMesh.bounds;
            var bounds = new Bounds(world.MultiplyPoint3x4(local.center), Vector3.zero);
            for (int corner = 0; corner < 8; corner++)
            {
                var signs = new Vector3((corner & 1) == 0 ? -1 : 1,
                    (corner & 2) == 0 ? -1 : 1, (corner & 4) == 0 ? -1 : 1);
                bounds.Encapsulate(world.MultiplyPoint3x4(local.center + Vector3.Scale(local.extents, signs)));
            }
            float gap = Vector3.Distance(contact, bounds.ClosestPoint(contact));
            Debug.Log($"Impact {contact:F4}, blade {bounds}, clearance {gap:F4} m");
            if (Mathf.Abs(gap - .036f) > .006f)
                throw new InvalidOperationException($"Bat clearance at frame 84 was {gap:F4} m.");
            // The two new faces are angled. Project into blade-local space to
            // measure the distance to the actual rotated plane, not its world AABB.
            foreach (var kind in new[] { Stroke.Cover, Stroke.Pull })
            {
                var shot = match.batter.runtimeAnimatorController.animationClips.Single(c => c.name == kind.ToString());
                var path = new Delivery(kind,78,73);
                shot.SampleAnimation(match.batter.gameObject,83/60f);
                var matrix = blade.bones[index].localToWorldMatrix * blade.sharedMesh.bindposes[index];
                var point = contact + new Vector3(-(float)path.Line,(float)path.Height,-(float)path.Depth);
                var nearest = matrix.MultiplyPoint3x4(local.ClosestPoint(matrix.inverse.MultiplyPoint3x4(point)));
                float separation = Vector3.Distance(nearest,point);
                Debug.Log($"{kind} clearance {separation:F4} m. Blade {matrix.MultiplyPoint3x4(local.center)}");
                if (Mathf.Abs(separation - .036f) > .006f)
                    throw new InvalidOperationException(kind + " does not align with its delivery.");
            }
            Debug.Log("POLO match scene, rig bindings, pitch scale and contact verified.");
        }

        [MenuItem("POLO/Build Windows game")]
        public static void Windows()
        {
            Verify();
            Directory.CreateDirectory("Builds/Windows");
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.defaultScreenWidth = 1280;
            PlayerSettings.defaultScreenHeight = 720;
            PlayerSettings.resizableWindow = true;
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Generated/QuickOver.unity" },
                locationPathName = "Builds/Windows/PoloCricket.exe",
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new InvalidOperationException("Windows build failed. See the Unity log.");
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

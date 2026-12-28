using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;



namespace Polo.Cricket.Editor
{
    public static partial class ReviewBuilder
    {
        private const string Model = "Assets/Models/Drive.fbx";
        private const string Output = "Assets/Generated/";

        [MenuItem("POLO/Build match and review")]
        public static void Build()
        {
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                throw new OperationCanceledException("Scene generation cancelled.");
            if (!AssetDatabase.IsValidFolder("Assets/Generated"))
                AssetDatabase.CreateFolder("Assets", "Generated");

            var importer = (ModelImporter)AssetImporter.GetAtPath(Model);
            importer.animationType = ModelImporterAnimationType.Generic;
            importer.animationCompression = ModelImporterAnimationCompression.Off;
            importer.importAnimation = true;
            importer.SaveAndReimport();
            var takes = importer.defaultClipAnimations;
            if (takes.Length != 1)
                throw new InvalidOperationException("Expected a single synchronized FBX take.");
            takes[0].name = "Drive";
            takes[0].loopTime = true;
            importer.clipAnimations = takes;
            importer.SaveAndReimport();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects);
            ConfigureRendering();
            var model = (GameObject)PrefabUtility.InstantiatePrefab(
                AssetDatabase.LoadAssetAtPath<GameObject>(Model));
            ApplyKitMaterials(model);
            var animator = model.GetComponent<Animator>();
            if (!animator) animator = model.AddComponent<Animator>();
            var clip = AssetDatabase.LoadAllAssetsAtPath(Model).OfType<AnimationClip>()
                .Single(c => c.name == "Drive");
            if (Mathf.Abs(clip.length - 167f / 60f) > .02f)
                throw new InvalidOperationException("Check exported frame range before reviewing contact.");

            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(Output + "Drive.controller");
            if (!controller)
            {
                controller = AnimatorController.CreateAnimatorControllerAtPath(Output + "Drive.controller");

            }
            // Recover an interrupted first import without replacing the asset GUID.
            if (controller.layers.Length == 0) controller.AddLayer("Base Layer");
            var machine = controller.layers[0].stateMachine;
            if (!machine.defaultState) machine.defaultState = controller.AddMotion(clip);
            machine.defaultState.motion = clip;
            foreach (var stroke in new[] { "Cover", "Pull" })
            {
                var strokePath = "Assets/Models/" + stroke + ".fbx";
                var motion = (ModelImporter)AssetImporter.GetAtPath(strokePath);
                motion.animationType = ModelImporterAnimationType.Generic;
                motion.importAnimation = true;
                motion.animationCompression = ModelImporterAnimationCompression.Off;
                motion.SaveAndReimport();
                var clips = motion.defaultClipAnimations;
                if (clips.Length != 1) throw new InvalidOperationException(stroke + " requires one take");
                clips[0].name = stroke;
                motion.clipAnimations = clips;
                motion.SaveAndReimport();
                var shot = AssetDatabase.LoadAllAssetsAtPath(strokePath).OfType<AnimationClip>().Single(c => c.name == stroke);
                var state = machine.states.Select(s => s.state).FirstOrDefault(s => s.name == stroke);
                if (!state) state = machine.AddState(stroke);
                state.motion = shot;
                EditorUtility.SetDirty(state);
            }
            EditorUtility.SetDirty(machine);
            EditorUtility.SetDirty(controller);
            AssetDatabase.SaveAssets();
            animator.runtimeAnimatorController = controller;
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            PrefabUtility.RecordPrefabInstancePropertyModifications(animator);
            var review = new GameObject("Drive Review").AddComponent<DriveReview>();
            review.players = animator;
            review.lens = Camera.main;
            review.lens.fieldOfView = 42;
            var sun = UnityEngine.Object.FindFirstObjectByType<Light>();
            sun.transform.rotation = Quaternion.Euler(42, 136, 0);
            sun.color = new Color(1f,.91f,.79f);
            sun.intensity = .96f;
            sun.shadows = LightShadows.Soft;
            sun.shadowBias = .035f;
            sun.shadowNormalBias = .17f;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(.69f,.76f,.89f);
            RenderSettings.ambientEquatorColor = new Color(.49f,.52f,.61f);
            RenderSettings.ambientGroundColor = new Color(.33f,.37f,.31f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogStartDistance = 19;
            RenderSettings.fogEndDistance = 208;
            RenderSettings.fogColor = new Color(.65f,.78f,.93f);
            PlayerSettings.companyName = "POLO GAMES";
            PlayerSettings.productName = "POLO CRICKET";
            PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android, "com.pologames.polocricket.dev");
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Android,
                ScriptingImplementation.IL2CPP);
            const string path = Output + "Drive.unity";
            if (!EditorSceneManager.SaveScene(scene, path))
                throw new InvalidOperationException("Could not save the review scene.");
            // Save a separate playable scene. The inspection scene remains available.
            UnityEngine.Object.DestroyImmediate(review.gameObject);
            var striker = UnityEngine.Object.Instantiate(model);
            striker.name = "Batter clock";
            model.name = "Delivery clock";
            var match = new GameObject("Quick Over").AddComponent<QuickMatch>();
            match.field = animator;
            match.batter = striker.GetComponent<Animator>();
            match.lens = Camera.main;
            foreach (var part in striker.GetComponentsInChildren<Renderer>())
                part.enabled = part.name.StartsWith("Striker", StringComparison.Ordinal);
            foreach (var part in model.GetComponentsInChildren<Renderer>())
            {
                if (part.name.StartsWith("Striker", StringComparison.Ordinal))
                    part.enabled = false;
                if (part.name == "SeamerBall")
                    match.bakedBall = part as SkinnedMeshRenderer;
                PrefabUtility.RecordPrefabInstancePropertyModifications(part);
            }
            if (!match.bakedBall)
                throw new InvalidOperationException("Expected the single-bone SeamerBall skin.");
            match.ballBoneIndex = Array.FindIndex(match.bakedBall.bones, bone => bone && bone.name == "Ball");
            if (match.ballBoneIndex < 0)
                throw new InvalidOperationException("Missing animated ball bone.");
            var ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            ball.name = "Match ball";
            UnityEngine.Object.DestroyImmediate(ball.GetComponent<Collider>());
            ball.GetComponent<Renderer>().sharedMaterial = match.bakedBall.sharedMaterial;
            ball.transform.localScale = Vector3.one * .072f;
            match.liveBall = ball.transform;
            const string playable = Output + "QuickOver.unity";
            if (!EditorSceneManager.SaveScene(scene, playable))
                throw new InvalidOperationException("Could not save the quick match.");
            EditorBuildSettings.scenes = new[] {
                new EditorBuildSettingsScene(playable, true),
                new EditorBuildSettingsScene(path, true)
            };
            AssetDatabase.SaveAssets();
        }

        // Embedded FBX materials may reference a built-in shader. Share one URP
        // material per palette entry across players, wicket and stadium sections.
        private static void ApplyKitMaterials(GameObject root)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (!shader) throw new InvalidOperationException("URP Lit shader is missing.");
            foreach (var renderer in root.GetComponentsInChildren<Renderer>())
            {
                var source = renderer.sharedMaterial;
                if (!source) continue;
                string path = Output + source.name + ".mat";
                var material = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (!material)
                {
                    material = new Material(shader);
                    AssetDatabase.CreateAsset(material, path);
                }
                // Blender Workbench stores display colours outside the imported
                // shader graph. Restore the named palette in sRGB explicitly.
                string hex = source.name switch
                {
                    "blue" => "#1855db", "red" => "#ef572c", "ink" => "#10213e",
                    "ivory" => "#fff5dd", "mint" => "#20dda8", "ash" => "#e7ad61",
                    "skin" => "#a65c39", "ball" => "#e51132", "green" => "#20633e",
                    "lime" => "#2c754a", "clay" => "#cba36d", "stand" => "#304969",
                    "slate" => "#506984", "gold" => "#ffc054", "steel" => "#9dafc0",
                    "pearl" => "#c4d3df", "glass" => "#176184", "lamp" => "#fff8de",
                    "hair" => "#211c22", "tan" => "#e49967", "umber" => "#663a2a",
                    "sand" => "#ddbc87", "dust" => "#b58b58",
                    _ => null
                };
                material.color = hex != null && ColorUtility.TryParseHtmlString(hex, out var tint)
                    ? tint : source.color;
                material.SetFloat("_Smoothness", source.name switch
                {
                    "ink" => .34f, "steel" => .65f, "glass" => .82f, "ball" => .41f,
                    "green" or "lime" or "clay" => .06f, _ => .19f
                });
                if (source.name == "clay" || source.name == "green" || source.name == "lime")
                    material.SetTexture("_BaseMap", SurfaceTexture(source.name != "clay"));
                if (source.name == "lamp")
                {
                    material.EnableKeyword("_EMISSION");
                    material.SetColor("_EmissionColor", new Color(2.3f,2.25f,2.1f));
                }
                if (source.name == "steel") material.SetFloat("_Metallic", .55f);
                EditorUtility.SetDirty(material);
                renderer.sharedMaterial = material;
                PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);
            }
        }

        static partial void ConfigureRendering();
    }
}

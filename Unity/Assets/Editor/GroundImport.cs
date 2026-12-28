using UnityEditor;
using UnityEngine;

namespace Polo.Cricket.Editor
{
    // Planar mapping keeps the grass grain continuous across mowing lanes.
    public sealed class GroundImport : AssetPostprocessor
    {
        void OnPostprocessModel(GameObject model)
        {
            if (assetPath != "Assets/Models/Drive.fbx") return;
            foreach (var surface in model.GetComponentsInChildren<MeshFilter>())
            {
                if (surface.name != "Arena_green" && surface.name != "Arena_lime" &&
                    surface.name != "Strip") continue;
                var mesh = surface.sharedMesh;
                var points = mesh.vertices;
                var uv = new Vector2[points.Length];
                for (int i = 0; i < uv.Length; i++)
                {
                    var p = surface.transform.TransformPoint(points[i]);
                    uv[i] = new Vector2(p.x, p.z) / 2.6f;
                }
                mesh.uv = uv;
            }
        }
    }

    public static partial class ReviewBuilder
    {
        // Bake small seamless textures once in the editor. No runtime noise or readback.
        static Texture2D SurfaceTexture(bool turf)
        {
            string path = Output + (turf ? "Outfield.asset" : "Wicket.asset");
            var cached = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (cached) return cached;
            const int size = 256;
            var random = new System.Random(turf ? 29 : 73);
            int[] scales = { 8, 32, 64 };
            var pixels = new Color32[size * size];
            var grain = new float[pixels.Length];
            for (int i = 0; i < grain.Length; i++) grain[i] = (float)random.NextDouble();
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                int i = y * size + x;
                float noise = grain[i];
                if (turf) noise = .6f * noise + .4f * grain[(i+size) % grain.Length];
                float mottling = 0;
                foreach (int scale in scales)
                {
                    int left = x/scale * scale, top = y/scale * scale;
                    int right = (left + scale) % size, bottom = (top + scale) % size;
                    float u = (x-left)/(float)scale, v = (y-top)/(float)scale;
                    mottling += Mathf.Lerp(
                        Mathf.Lerp(grain[top*size+left],grain[top*size+right],u),
                        Mathf.Lerp(grain[bottom*size+left],grain[bottom*size+right],u),v);
                }
                float intensity = Mathf.Clamp01(.60f + .31f * noise + .065f * mottling);
                pixels[i] = new Color(intensity, intensity, intensity * (turf ? .96f : .94f));
            }
            var map = new Texture2D(size,size,TextureFormat.RGBA32,true,true)
                { wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Trilinear, anisoLevel = 4 };
            map.SetPixels32(pixels);
            map.Apply(true,false);
            AssetDatabase.CreateAsset(map,path);
            return map;
        }
    }
}

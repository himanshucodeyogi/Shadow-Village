using System.IO;
using Game.CameraFX;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Game.Editor.Builders
{
    /// <summary>
    /// Renders preview PNGs of the generated scenes (with their UI) without entering Play Mode,
    /// for quick visual checks: Tools → Content → Capture Previews, or batchmode
    /// -executeMethod Game.Editor.Builders.PreviewCapture.CaptureAll -previewDir &lt;folder&gt;.
    /// Scenes are reopened afterwards without saving, so nothing changes on disk.
    /// </summary>
    public static class PreviewCapture
    {
        private const int Width = 1600;
        private const int Height = 720;

        // Camera centres in Level 1 (one per section of PRD Sec. 9).
        private static readonly (string name, Vector2 position)[] Level01Shots =
        {
            ("1_bamboo_path", new Vector2(14f, 3f)),
            ("2_spear_grove", new Vector2(92f, 3f)),
            ("3_watchtower", new Vector2(146f, 3f)),
            ("4_swinging_chasm", new Vector2(208f, 3f)),
            ("5_shadow_patrol", new Vector2(288f, 3f)),
            ("6_final_ascent", new Vector2(340f, 14f)),
            ("7_summit", new Vector2(336f, 21f)),
        };

        // One or two shots of each other generated scene.
        private static readonly (string scene, string name, Vector2 position)[] OtherShots =
        {
            ("Training", "training_1_start", new Vector2(14f, 3f)),
            ("Training", "training_2_combat", new Vector2(108f, 3f)),
            ("Levels/Level_02", "level02_stones", new Vector2(82f, 3f)),
            ("Levels/Level_03", "level03_ridge", new Vector2(100f, 6f)),
            ("Levels/Level_04", "level04_courtyard", new Vector2(100f, 3f)),
            ("Levels/Level_05", "level05_boss_arena", new Vector2(117f, 5f)),
        };

        [MenuItem("Tools/Content/Capture Previews")]
        public static void CaptureAll()
        {
            string folder = OutputFolder();
            Directory.CreateDirectory(folder);

            EditorSceneManager.OpenScene("Assets/_Project/Scenes/MainMenu.unity", OpenSceneMode.Single);
            Capture(Camera.main, Camera.main.transform.position, Path.Combine(folder, "0_main_menu.png"));

            EditorSceneManager.OpenScene("Assets/_Project/Scenes/Levels/Level_01.unity", OpenSceneMode.Single);
            foreach ((string name, Vector2 position) in Level01Shots)
                Capture(Camera.main, position, Path.Combine(folder, $"level01_{name}.png"));

            foreach ((string scene, string name, Vector2 position) in OtherShots)
            {
                EditorSceneManager.OpenScene($"Assets/_Project/Scenes/{scene}.unity", OpenSceneMode.Single);
                Capture(Camera.main, position, Path.Combine(folder, $"{name}.png"));
            }

            EditorSceneManager.OpenScene("Assets/_Project/Scenes/Boot.unity", OpenSceneMode.Single);
            Debug.Log($"[PreviewCapture] Saved previews to {folder}");
        }

        private static string OutputFolder()
        {
            string[] args = System.Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
                if (args[i] == "-previewDir")
                    return args[i + 1];
            return Path.GetFullPath("Builds/Previews");
        }

        private static void Capture(Camera camera, Vector2 center, string path)
        {
            var brain = camera.GetComponent<CinemachineBrain>();
            if (brain != null)
                brain.enabled = false;
            camera.transform.position = new Vector3(center.x, center.y, -10f);

            // Parallax layers only follow the camera in Play Mode; place them as they would be.
            foreach (ParallaxLayer layer in Object.FindObjectsByType<ParallaxLayer>())
            {
                float offset = new SerializedObject(layer).FindProperty("verticalOffset").floatValue;
                layer.transform.position = new Vector3(center.x, center.y + offset, 0f);
            }

            // Overlay canvases aren't drawn by Camera.Render, so draw them through the camera.
            foreach (Canvas canvas in Object.FindObjectsByType<Canvas>())
            {
                if (!canvas.isRootCanvas || canvas.renderMode != RenderMode.ScreenSpaceOverlay)
                    continue;
                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera = camera;
                canvas.planeDistance = 1f;
                // Overlay UI is always on top in the game; keep it above world sprites here too.
                canvas.sortingOrder += 1000;
            }

            var target = new RenderTexture(Width, Height, 24, RenderTextureFormat.ARGB32);
            camera.targetTexture = target;
            camera.aspect = (float)Width / Height;
            Canvas.ForceUpdateCanvases();
            // The first render after opening a scene can miss tiled sprite meshes; render twice.
            camera.Render();
            camera.Render();

            RenderTexture.active = target;
            var image = new Texture2D(Width, Height, TextureFormat.RGB24, false);
            image.ReadPixels(new Rect(0, 0, Width, Height), 0, 0);
            image.Apply();
            File.WriteAllBytes(path, image.EncodeToPNG());

            RenderTexture.active = null;
            camera.targetTexture = null;
            Object.DestroyImmediate(image);
            target.Release();
            Object.DestroyImmediate(target);
        }
    }
}

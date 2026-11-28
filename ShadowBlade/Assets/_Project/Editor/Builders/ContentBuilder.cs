using System.IO;
using System.Linq;
using Game.Core;
using UnityEditor;
using UnityEngine;

namespace Game.Editor.Builders
{
    /// <summary>
    /// Regenerates all generated content: placeholder art, effects, prefabs, UI and the scenes
    /// (Main Menu, Training, Levels 1–5, test room) and the Build Settings scene list. Generated
    /// assets are overwritten in place (GUIDs kept), so hand edits to them are lost on the next rebuild.
    ///
    /// Batchmode: -executeMethod Game.Editor.Builders.ContentBuilder.RebuildAll
    /// TextMeshPro's essential resources (Assets/TextMesh Pro) are committed with the project;
    /// the import menu item is only for a fresh checkout without them (it needs the interactive
    /// Editor, because a batchmode run quits before the package import finishes).
    /// </summary>
    public static class ContentBuilder
    {
        private const string Root = "Assets/_Project";
        private const string ScenesRoot = Root + "/Scenes";
        private const string TmpPackage = "Packages/com.unity.ugui/Package Resources/TMP Essential Resources.unitypackage";
        private const string TmpSettings = "Assets/TextMesh Pro/Resources/TMP Settings.asset";

        private static readonly string[] Folders =
        {
            "Resources", "Prefabs/VFX", "Prefabs/Projectiles", "Prefabs/Enemies", "Prefabs/Traps",
            "Prefabs/LevelObjects", "Prefabs/Collectibles", "Prefabs/UI", "Data/Skills", "Data/Enemies", "Materials",
        };

        [MenuItem("Tools/Content/Import TextMeshPro Resources")]
        public static void ImportTextMeshPro()
        {
            if (File.Exists(TmpSettings))
            {
                Debug.Log("[ContentBuilder] TextMeshPro resources already imported.");
                return;
            }
            AssetDatabase.ImportPackage(TmpPackage, false);
            AssetDatabase.Refresh();
            Debug.Log("[ContentBuilder] Imported TextMeshPro essential resources.");
        }

        [MenuItem("Tools/Content/Rebuild All")]
        public static void RebuildAll()
        {
            foreach (string folder in Folders)
                Directory.CreateDirectory(Path.Combine(Root, folder));
            AssetDatabase.Refresh();

            Art art = ArtBuilder.Build();
            Vfx vfx = VfxBuilder.Build(art);
            Prefabs prefabs = GameplayBuilder.Build(art, vfx);

            UiBuilder.BuildManagers(prefabs.Sounds);
            GameObject touchControls = UiBuilder.BuildTouchControls(art);
            GameObject levelUi = UiBuilder.BuildLevelUi(art, prefabs.Input);

            SceneBuilder.BuildMainMenu(art);
            SceneBuilder.BuildTestRoom(art, prefabs, levelUi, touchControls);
            TrainingBuilder.Build(art, prefabs, levelUi, touchControls);
            Level01Builder.Build(art, prefabs, levelUi, touchControls);
            Level02Builder.Build(art, prefabs, levelUi, touchControls);
            Level03Builder.Build(art, prefabs, levelUi, touchControls);
            Level04Builder.Build(art, prefabs, levelUi, touchControls);
            Level05Builder.Build(art, prefabs, levelUi, touchControls);
            UpdateBuildSettings();

            AssetDatabase.SaveAssets();
            Debug.Log("[ContentBuilder] Done.");
        }

        /// <summary>Boot, Main Menu, Training and the levels in order, then the dev scenes.</summary>
        private static void UpdateBuildSettings()
        {
            string[] gameScenes = new[] { SceneNames.Boot, SceneNames.MainMenu, SceneNames.Training }
                .Select(name => $"{ScenesRoot}/{name}.unity")
                .Concat(SceneNames.Levels.Select(name => $"{ScenesRoot}/Levels/{name}.unity"))
                .Append($"{ScenesRoot}/Dev/{SceneNames.MovementTestRoom}.unity")
                .ToArray();
            EditorBuildSettings.scenes = gameScenes.Select(path => new EditorBuildSettingsScene(path, true)).ToArray();
        }
    }
}

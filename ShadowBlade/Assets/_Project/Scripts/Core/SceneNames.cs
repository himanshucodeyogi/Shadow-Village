using Game.Save;

namespace Game.Core
{
    /// <summary>
    /// Scene names exactly as listed in Build Settings (PRD 8.3).
    /// </summary>
    public static class SceneNames
    {
        public const string Boot = "Boot";
        public const string MainMenu = "MainMenu";
        public const string Training = "Training";
        public const string Level01 = "Level_01";
        public const string Level02 = "Level_02";
        public const string Level03 = "Level_03";
        public const string Level04 = "Level_04";
        public const string Level05 = "Level_05";
        public const string Level06 = "Level_06";

        /// <summary>Level scenes in play order (Level 5 is the boss fight, Level 6 is the hard challenge).</summary>
        public static readonly string[] Levels = { Level01, Level02, Level03, Level04, Level05, Level06 };

        // Development builds only (Scenes/Dev).
        public const string MovementTestRoom = "MovementTestRoom";

        /// <summary>"level_03" → "Level_03", "training" → "Training"; null for anything else.</summary>
        public static string ForLevel(string levelId)
        {
            if (levelId == SaveManager.TrainingLevelId)
                return Training;
            if (string.IsNullOrEmpty(levelId) || !levelId.StartsWith("level_"))
                return null;
            return "Level_" + levelId.Substring("level_".Length);
        }
    }
}

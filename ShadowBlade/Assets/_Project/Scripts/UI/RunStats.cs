using Game.Core;

namespace Game.UI
{
    /// <summary>The "coins / gems / scrolls this run" block shown on Game Over and Level Complete.</summary>
    internal static class RunStats
    {
        public static string Format(LevelManager level)
        {
            if (level == null)
                return string.Empty;
            return $"Coins   {level.RunCoins}\nGems   {level.RunGems}\nScrolls   {level.RunScrolls}";
        }
    }
}

using Game.Core;
using Game.Player;

namespace Game.LevelObjects
{
    /// <summary>The torii shrine at the end of a level (PRD 6.6): reaching it completes the level.</summary>
    public class ExitShrine : PlayerTrigger
    {
        protected override void OnPlayerEnter(PlayerController player)
        {
            if (LevelManager.Current != null)
                LevelManager.Current.CompleteLevel();
        }
    }
}

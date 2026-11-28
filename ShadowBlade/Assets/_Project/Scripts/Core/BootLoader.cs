using Game.Save;
using UnityEngine;

namespace Game.Core
{
    /// <summary>
    /// Entry point of the Boot scene. The managers already exist (see <see cref="Bootstrapper"/>),
    /// so all that is left is moving on: to the Training dojo on the first launch after install,
    /// to the main menu after that.
    /// </summary>
    public class BootLoader : MonoBehaviour
    {
        private void Start()
        {
            GameManager.Instance.SetState(GameState.Menu);
            SceneLoader.Instance.Load(NeedsTraining(SaveManager.Instance) ? SceneNames.Training : SceneNames.MainMenu);
        }

        /// <summary>True until the player has finished training (or already cleared Level 1).</summary>
        public static bool NeedsTraining(SaveManager save)
        {
            if (save == null)
                return false;
            bool trained = save.GetLevel(SaveManager.TrainingLevelId)?.completed ?? false;
            bool clearedFirstLevel = save.GetLevel(SaveManager.FirstLevelId)?.completed ?? false;
            return !trained && !clearedFirstLevel;
        }
    }
}

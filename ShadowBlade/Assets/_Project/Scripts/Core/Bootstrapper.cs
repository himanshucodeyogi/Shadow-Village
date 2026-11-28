using UnityEngine;

namespace Game.Core
{
    /// <summary>
    /// Creates the persistent managers (Resources/Managers prefab) before the first scene loads,
    /// so every scene — including ones started directly in the Editor — has them (PRD 8.3).
    /// </summary>
    public static class Bootstrapper
    {
        private const string ManagersResource = "Managers";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void CreateManagers()
        {
            if (GameManager.Instance != null)
                return;

            var prefab = Resources.Load<GameObject>(ManagersResource);
            if (prefab == null)
            {
                Debug.LogError($"[Bootstrapper] Missing Resources/{ManagersResource} prefab.");
                return;
            }

            GameObject managers = Object.Instantiate(prefab);
            managers.name = prefab.name;
            Object.DontDestroyOnLoad(managers);
        }
    }
}

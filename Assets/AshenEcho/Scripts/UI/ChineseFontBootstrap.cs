using UnityEngine;
using UnityEngine.SceneManagement;

namespace AshenEcho.UI
{
    public sealed class ChineseFontBootstrap : MonoBehaviour
    {
        private void OnEnable()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
            ChineseFontProvider.ApplyToLoadedScenes();
        }

        private void OnDisable()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            ChineseFontProvider.ApplyToLoadedScenes();
        }
    }
}

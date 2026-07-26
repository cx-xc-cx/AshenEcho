using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using AshenEcho.Gameplay;
using AshenEcho.Infrastructure;

namespace AshenEcho.UI
{
    public sealed class TitleController : MonoBehaviour
    {
        [SerializeField] private string loadingScene = "Loading";
        private CanvasGroup titleGroup;
        private Tween transitionTween;
        private bool starting;

        private void Start()
        {
            Canvas canvas = FindObjectOfType<Canvas>();
            if (canvas == null)
            {
                return;
            }

            titleGroup = canvas.GetComponent<CanvasGroup>();
            if (titleGroup == null)
            {
                titleGroup = canvas.gameObject.AddComponent<CanvasGroup>();
            }

            titleGroup.alpha = 0f;
            transitionTween = DOTween.To(
                    () => titleGroup.alpha,
                    value => titleGroup.alpha = value,
                    1f,
                    0.32f)
                .SetEase(Ease.OutCubic)
                .SetUpdate(true)
                .SetTarget(this);
        }

        public void StartGame()
        {
            if (starting)
            {
                return;
            }

            starting = true;
            Time.timeScale = 1f;
            RunProgress.StartNewRun();
            KillTransitionTween();
            if (titleGroup != null)
            {
                transitionTween = DOTween.To(
                        () => titleGroup.alpha,
                        value => titleGroup.alpha = value,
                        0f,
                        0.16f)
                    .SetEase(Ease.InCubic)
                    .SetUpdate(true)
                    .SetTarget(this);
            }

            StartCoroutine(LoadAfterTransition());
        }

        private IEnumerator LoadAfterTransition()
        {
            yield return new WaitForSecondsRealtime(0.16f);
            if (HotUpdateRuntime.AssetService.IsInitialized)
            {
                StartCoroutine(HotUpdateRuntime.LoadSceneAsync(
                    loadingScene,
                    () => { },
                    error => Debug.LogError(error)));
            }
            else
            {
                SceneManager.LoadScene(loadingScene);
            }
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null &&
                (keyboard.enterKey.wasPressedThisFrame || keyboard.spaceKey.wasPressedThisFrame))
            {
                StartGame();
            }
        }

        private void OnDisable()
        {
            KillTransitionTween();
        }

        private void KillTransitionTween()
        {
            if (transitionTween != null && transitionTween.IsActive())
            {
                transitionTween.Kill(false);
            }

            transitionTween = null;
        }
    }
}

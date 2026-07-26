using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using AshenEcho.Infrastructure;
using DG.Tweening;

namespace AshenEcho.UI
{
    public sealed class LoadingController : MonoBehaviour
    {
        [SerializeField] private string roomScene = "Room_01_Entrance";
        [SerializeField] private Slider progress;
        private Tween progressTween;
        private float lastProgressTarget = -1f;

        private IEnumerator Start()
        {
            if (HotUpdateRuntime.AssetService.IsInitialized)
            {
                if (progress != null)
                {
                    SetProgress(0.35f);
                }

                string error = string.Empty;
                yield return HotUpdateRuntime.LoadSceneAsync(
                    roomScene,
                    () => { },
                    value => error = value);
                if (!string.IsNullOrEmpty(error))
                {
                    Debug.LogError(error);
                }

                yield break;
            }

            AsyncOperation operation = SceneManager.LoadSceneAsync(roomScene);
            operation.allowSceneActivation = false;
            while (operation.progress < 0.9f)
            {
                if (progress != null)
                {
                    SetProgress(operation.progress / 0.9f);
                }

                yield return null;
            }

            if (progress != null)
            {
                SetProgress(1f, true);
            }

            yield return new WaitForSecondsRealtime(0.12f);
            operation.allowSceneActivation = true;
        }

        private void OnDisable()
        {
            KillProgressTween();
        }

        private void SetProgress(float value, bool immediate = false)
        {
            float target = Mathf.Clamp01(value);
            if (progress == null ||
                (!immediate && Mathf.Abs(target - lastProgressTarget) < 0.04f))
            {
                return;
            }

            lastProgressTarget = target;
            KillProgressTween();
            if (immediate)
            {
                progress.value = target;
                return;
            }

            progressTween = DOTween.To(
                    () => progress.value,
                    current => progress.value = current,
                    target,
                    0.16f)
                .SetEase(Ease.OutCubic)
                .SetUpdate(true)
                .SetTarget(this);
        }

        private void KillProgressTween()
        {
            if (progressTween != null && progressTween.IsActive())
            {
                progressTween.Kill(false);
            }

            progressTween = null;
        }
    }
}

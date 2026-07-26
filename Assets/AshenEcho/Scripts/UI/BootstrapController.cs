using System.Collections;
using System.Globalization;
using System.Linq;
using AshenEcho.Config;
using AshenEcho.Infrastructure;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace AshenEcho.UI
{
    public sealed class BootstrapController : MonoBehaviour
    {
        [SerializeField] private AssetServiceSettings assetSettings;
        [SerializeField] private Text stageLabel;
        [SerializeField] private Text detailLabel;
        [SerializeField] private Slider progress;
        [SerializeField] private Button retryButton;
        [SerializeField] private Button exitButton;

        private bool running;
        private bool capturedDownload;
        private Tween progressTween;

        public AssetUpdateStage CurrentStage { get; private set; }
        public string LastError { get; private set; } = string.Empty;

        private void Awake()
        {
            if (retryButton != null)
            {
                retryButton.onClick.RemoveAllListeners();
                retryButton.onClick.AddListener(Retry);
                retryButton.gameObject.SetActive(false);
            }

            if (exitButton != null)
            {
                exitButton.onClick.RemoveAllListeners();
                exitButton.onClick.AddListener(ExitGame);
                exitButton.gameObject.SetActive(false);
            }
        }

        private void Start()
        {
            Time.timeScale = 1f;
            StartCoroutine(BeginStartup());
        }

        public void Retry()
        {
            if (!running)
            {
                StartCoroutine(BeginStartup());
            }
        }

        public void ExitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private IEnumerator BeginStartup()
        {
            running = true;
            capturedDownload = false;
            LastError = string.Empty;
            SetFailureButtons(false);
            if (assetSettings == null)
            {
                LastError = "资源服务配置缺失。";
                ApplyStatus(new AssetUpdateStatus(
                    AssetUpdateStage.Failed,
                    LastError));
                SetFailureButtons(true);
                running = false;
                yield break;
            }

            yield return HotUpdateRuntime.InitializeAsync(
                assetSettings,
                ApplyStatus,
                error => LastError = error);
            if (!string.IsNullOrEmpty(LastError))
            {
                ApplyStatus(new AssetUpdateStatus(
                    AssetUpdateStage.Failed,
                    LastError));
                SetFailureButtons(true);
                running = false;
                yield break;
            }

            string rewardSummary = BuildRewardSummary();
            string readyMessage =
                assetSettings.ResolveMode() == AssetServiceMode.Host
                    ? "热更新配置已加载"
                    : "本地资源配置已加载";
            ApplyStatus(new AssetUpdateStatus(
                AssetUpdateStage.Ready,
                $"{readyMessage}\n{rewardSummary}",
                1f));
            string readyCapture = AssetServiceSettings.CommandLineValue(
                "-ashenEchoCaptureReady=");
            if (!string.IsNullOrWhiteSpace(readyCapture))
            {
                yield return CaptureAfterFrame(readyCapture);
            }

            if (AssetServiceSettings.HasCommandLineFlag("-ashenEchoHotUpdateDemo"))
            {
                running = false;
                yield break;
            }

            yield return new WaitForSecondsRealtime(0.2f);
            ApplyStatus(new AssetUpdateStatus(
                AssetUpdateStage.LoadingScene,
                "正在进入游戏",
                1f));
            string sceneError = string.Empty;
            yield return HotUpdateRuntime.LoadSceneAsync(
                assetSettings.StartupSceneLocation,
                () => { },
                error => sceneError = error);
            if (!string.IsNullOrEmpty(sceneError))
            {
                LastError = sceneError;
                ApplyStatus(new AssetUpdateStatus(
                    AssetUpdateStage.Failed,
                    sceneError));
                SetFailureButtons(true);
            }

            running = false;
        }

        private void ApplyStatus(AssetUpdateStatus status)
        {
            CurrentStage = status.Stage;
            if (stageLabel != null)
            {
                stageLabel.text = status.Message;
            }

            if (progress != null)
            {
                progress.minValue = 0f;
                progress.maxValue = 1f;
                KillProgressTween();
                if (status.Stage == AssetUpdateStage.Ready ||
                    status.Stage == AssetUpdateStage.Failed)
                {
                    progress.value = status.Progress;
                }
                else
                {
                    progressTween = DOTween.To(
                            () => progress.value,
                            value => progress.value = value,
                            status.Progress,
                            0.16f)
                        .SetEase(Ease.OutCubic)
                        .SetUpdate(true)
                        .SetTarget(this);
                }
            }

            if (detailLabel != null)
            {
                detailLabel.text = BuildDetail(status);
            }

            if (status.Stage == AssetUpdateStage.Downloading &&
                !capturedDownload &&
                status.TotalFiles > 0)
            {
                string capture = AssetServiceSettings.CommandLineValue(
                    "-ashenEchoCaptureDownload=");
                if (!string.IsNullOrWhiteSpace(capture))
                {
                    capturedDownload = true;
                    StartCoroutine(CaptureAfterFrame(capture));
                }
            }
        }

        private string BuildRewardSummary()
        {
            IConfigProvider provider = HotUpdateRuntime.ConfigProvider;
            if (provider == null ||
                !provider.TryGet("rewards.room.default", out RewardConfig rewards))
            {
                return "配置目录验证失败";
            }

            RewardEntry attack = rewards.Rewards.FirstOrDefault(entry =>
                entry.StatType == AshenEcho.Core.RunStatType.AttackPower);
            if (attack == null)
            {
                return $"配置目录 {rewards.Rewards.Count} 项";
            }

            string percent = (attack.Amount * 100f)
                .ToString("0", CultureInfo.InvariantCulture);
            return $"攻击强化数值：+{percent}%";
        }

        private static string BuildDetail(AssetUpdateStatus status)
        {
            if (status.TotalFiles <= 0)
            {
                return status.Stage == AssetUpdateStage.Ready
                    ? "资源句柄已保留，进入场景后按生命周期释放"
                    : string.Empty;
            }

            return $"{status.CurrentFiles}/{status.TotalFiles} 个文件  " +
                   $"{FormatBytes(status.CurrentBytes)}/{FormatBytes(status.TotalBytes)}";
        }

        private static string FormatBytes(long bytes)
        {
            if (bytes >= 1024L * 1024L)
            {
                return $"{bytes / (1024f * 1024f):0.00} MB";
            }

            if (bytes >= 1024L)
            {
                return $"{bytes / 1024f:0.0} KB";
            }

            return $"{bytes} B";
        }

        private IEnumerator CaptureAfterFrame(string path)
        {
            yield return new WaitForEndOfFrame();
            ScreenCapture.CaptureScreenshot(path);
            yield return null;
        }

        private void SetFailureButtons(bool visible)
        {
            if (retryButton != null)
            {
                retryButton.gameObject.SetActive(visible);
            }

            if (exitButton != null)
            {
                exitButton.gameObject.SetActive(visible);
            }
        }

        private void OnDisable()
        {
            KillProgressTween();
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

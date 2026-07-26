using System;
using AshenEcho.Core;
using AshenEcho.Infrastructure;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace AshenEcho.Gameplay
{
    public sealed class BossRoomController : MonoBehaviour
    {
        [SerializeField] private string roomId = "room.03.moon-altar";
        [SerializeField] private NightBorneBossController boss;
        [SerializeField] private Collider2D entryBlocker;
        [SerializeField] private SpriteRenderer entryDoor;
        [SerializeField] private Slider bossHealth;
        [SerializeField] private Text bossHealthLabel;
        [SerializeField] private Text phaseLabel;
        [SerializeField] private GameObject victoryPanel;
        private Tween healthTween;
        private bool returningToTitle;

        public event Action Victory;

        public string RoomId => roomId;
        public bool IsVictorious { get; private set; }

        public void Configure(
            NightBorneBossController configuredBoss,
            Collider2D configuredEntryBlocker,
            SpriteRenderer configuredEntryDoor,
            Slider configuredBossHealth,
            Text configuredBossHealthLabel,
            Text configuredPhaseLabel,
            GameObject configuredVictoryPanel)
        {
            boss = configuredBoss;
            entryBlocker = configuredEntryBlocker;
            entryDoor = configuredEntryDoor;
            bossHealth = configuredBossHealth;
            bossHealthLabel = configuredBossHealthLabel;
            phaseLabel = configuredPhaseLabel;
            victoryPanel = configuredVictoryPanel;
        }

        private void OnEnable()
        {
            if (boss == null)
            {
                boss = FindObjectOfType<NightBorneBossController>();
            }

            if (boss != null)
            {
                boss.HealthChanged += OnHealthChanged;
                boss.PhaseChanged += OnPhaseChanged;
                boss.Died += OnBossDied;
                OnHealthChanged(boss.CurrentHealth, boss.MaxHealth);
                OnPhaseChanged(boss.IsPhaseTwo);
            }

            if (victoryPanel != null)
            {
                victoryPanel.SetActive(false);
            }

            SetDoorLocked(true);
        }

        private void OnDisable()
        {
            KillHealthTween();
            if (boss == null)
            {
                return;
            }

            boss.HealthChanged -= OnHealthChanged;
            boss.PhaseChanged -= OnPhaseChanged;
            boss.Died -= OnBossDied;
        }

        private void Update()
        {
            if (IsVictorious && UnityEngine.InputSystem.Keyboard.current != null &&
                UnityEngine.InputSystem.Keyboard.current.enterKey.wasPressedThisFrame)
            {
                ReturnToTitle();
            }
        }

        public void ReturnToTitle()
        {
            if (returningToTitle)
            {
                return;
            }

            Time.timeScale = 1f;
            returningToTitle = true;
            if (HotUpdateRuntime.AssetService.IsInitialized)
            {
                StartCoroutine(HotUpdateRuntime.LoadSceneAsync(
                    "Title",
                    () => { },
                    error =>
                    {
                        returningToTitle = false;
                        Debug.LogError(error);
                    }));
            }
            else
            {
                SceneManager.LoadScene("Title");
            }
        }

        private void OnHealthChanged(int current, int maximum)
        {
            if (bossHealth != null)
            {
                bossHealth.minValue = 0f;
                bossHealth.maxValue = Mathf.Max(1, maximum);
                KillHealthTween();
                healthTween = DOTween.To(
                        () => bossHealth.value,
                        value => bossHealth.value = value,
                        current,
                        0.22f)
                    .SetEase(Ease.OutCubic)
                    .SetTarget(this);
            }

            if (bossHealthLabel != null)
            {
                bossHealthLabel.text = $"NightBorne · 月蚀君王  {current}/{maximum}";
            }
        }

        private void OnPhaseChanged(bool phaseTwo)
        {
            if (phaseLabel == null)
            {
                return;
            }

            phaseLabel.text = phaseTwo ? "第二阶段：月蚀狂怒" : "第一阶段：暗夜追猎";
            phaseLabel.color = phaseTwo
                ? new Color32(255, 94, 138, 255)
                : new Color32(213, 188, 255, 255);
        }

        private void OnBossDied()
        {
            IsVictorious = true;
            RunProgress.Session.MarkRoomComplete(roomId);
            SetDoorLocked(false);
            if (victoryPanel != null)
            {
                victoryPanel.SetActive(true);
            }

            if (bossHealth != null)
            {
                bossHealth.gameObject.SetActive(false);
            }

            if (bossHealthLabel != null)
            {
                bossHealthLabel.gameObject.SetActive(false);
            }

            if (phaseLabel != null)
            {
                phaseLabel.gameObject.SetActive(false);
            }

            Victory?.Invoke();
        }

        private void SetDoorLocked(bool locked)
        {
            if (entryBlocker != null)
            {
                entryBlocker.enabled = locked;
            }

            if (entryDoor != null)
            {
                entryDoor.color = locked
                    ? new Color(0.72f, 0.18f, 0.3f, 0.9f)
                    : new Color(0.3f, 1f, 0.72f, 0.72f);
            }
        }

        private void KillHealthTween()
        {
            if (healthTween != null && healthTween.IsActive())
            {
                healthTween.Kill(false);
            }

            healthTween = null;
        }
    }
}

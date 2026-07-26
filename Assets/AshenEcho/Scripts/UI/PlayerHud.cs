using AshenEcho.Gameplay;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace AshenEcho.UI
{
    public sealed class PlayerHud : MonoBehaviour
    {
        [SerializeField] private PlayerController2D player;
        [SerializeField] private Slider healthSlider;
        [SerializeField] private Text healthLabel;
        [SerializeField] private Text pauseLabel;
        [SerializeField] private Text deathLabel;
        private Tween healthTween;

        public void Configure(
            PlayerController2D configuredPlayer,
            Slider configuredHealth,
            Text configuredHealthLabel,
            Text configuredPause,
            Text configuredDeath)
        {
            player = configuredPlayer;
            healthSlider = configuredHealth;
            healthLabel = configuredHealthLabel;
            pauseLabel = configuredPause;
            deathLabel = configuredDeath;
        }

        private void OnEnable()
        {
            if (player == null)
            {
                player = FindObjectOfType<PlayerController2D>();
            }

            if (player == null)
            {
                return;
            }

            player.HealthChanged += OnHealthChanged;
            player.PauseChanged += OnPauseChanged;
            player.Died += OnDied;
            OnHealthChanged(player.CurrentHealth, player.MaxHealth);
            OnPauseChanged(false);
            if (deathLabel != null)
            {
                deathLabel.gameObject.SetActive(false);
            }
        }

        private void OnDisable()
        {
            KillHealthTween();
            if (player == null)
            {
                return;
            }

            player.HealthChanged -= OnHealthChanged;
            player.PauseChanged -= OnPauseChanged;
            player.Died -= OnDied;
        }

        private void OnHealthChanged(int current, int maximum)
        {
            if (healthSlider != null)
            {
                healthSlider.minValue = 0f;
                healthSlider.maxValue = Mathf.Max(1, maximum);
                KillHealthTween();
                healthTween = DOTween.To(
                        () => healthSlider.value,
                        value => healthSlider.value = value,
                        current,
                        0.18f)
                    .SetEase(Ease.OutCubic)
                    .SetTarget(this);
            }

            if (healthLabel != null)
            {
                healthLabel.text = $"生命 {current}/{maximum}";
            }
        }

        private void OnPauseChanged(bool paused)
        {
            if (pauseLabel != null)
            {
                pauseLabel.gameObject.SetActive(paused);
                pauseLabel.text = "游戏已暂停\n按 ESC 继续";
            }
        }

        private void OnDied()
        {
            if (deathLabel != null)
            {
                deathLabel.gameObject.SetActive(true);
                deathLabel.text = "余烬已经熄灭\n按 R / 回车重新开始";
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

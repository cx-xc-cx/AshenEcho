using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace AshenEcho.UI
{
    [DisallowMultipleComponent]
    public sealed class RewardChoiceTweenView : MonoBehaviour
    {
        [SerializeField, Min(0.01f)] private float showDuration = 0.24f;
        [SerializeField, Min(0.01f)] private float hideDuration = 0.16f;
        [SerializeField, Min(0f)] private float cardStagger = 0.045f;

        private readonly List<RectTransform> cards = new List<RectTransform>();
        private CanvasGroup canvasGroup;
        private UnityEngine.UI.Image background;
        private Color originalBackgroundColor;
        private bool backgroundColorCaptured;
        private Sequence sequence;

        public bool IsTweenActive =>
            sequence != null && sequence.IsActive() && sequence.IsPlaying();

        public int AnimationGeneration { get; private set; }

        public void PlayShow(IReadOnlyList<RectTransform> animatedCards)
        {
            EnsureCanvasGroup();
            SetBackgroundOpaque();
            KillTween();
            CacheCards(animatedCards);
            AnimationGeneration++;
            canvasGroup.alpha = 0.35f;
            foreach (RectTransform card in cards)
            {
                card.localScale = Vector3.one * 0.86f;
            }

            Sequence current = DOTween.Sequence()
                .SetUpdate(true)
                .SetTarget(this);
            current.Append(DOTween.To(
                    () => canvasGroup.alpha,
                    value => canvasGroup.alpha = value,
                    1f,
                    showDuration)
                .SetEase(Ease.OutCubic));
            for (int index = 0; index < cards.Count; index++)
            {
                RectTransform card = cards[index];
                current.Insert(
                    index * cardStagger,
                    DOTween.To(
                            () => card.localScale,
                            value => card.localScale = value,
                            Vector3.one,
                            showDuration)
                        .SetEase(Ease.OutBack));
            }

            sequence = current;
            current.OnComplete(() =>
            {
                if (sequence == current)
                {
                    sequence = null;
                }
            });
        }

        public void PlayHide(Action completed)
        {
            EnsureCanvasGroup();
            KillTween();
            AnimationGeneration++;
            Sequence current = DOTween.Sequence()
                .SetUpdate(true)
                .SetTarget(this);
            current.Append(DOTween.To(
                    () => canvasGroup.alpha,
                    value => canvasGroup.alpha = value,
                    0f,
                    hideDuration)
                .SetEase(Ease.InCubic));
            foreach (RectTransform card in cards)
            {
                current.Join(DOTween.To(
                        () => card.localScale,
                        value => card.localScale = value,
                        Vector3.one * 0.94f,
                        hideDuration)
                    .SetEase(Ease.InCubic));
            }

            sequence = current;
            current.OnComplete(() =>
            {
                if (sequence == current)
                {
                    sequence = null;
                }

                completed?.Invoke();
            });
        }

        private void OnDisable()
        {
            KillTween();
            RestoreBackgroundColor();
        }

        private void OnDestroy()
        {
            KillTween();
        }

        private void EnsureCanvasGroup()
        {
            if (canvasGroup == null)
            {
                canvasGroup = GetComponent<CanvasGroup>();
            }

            if (canvasGroup == null)
            {
                canvasGroup = gameObject.AddComponent<CanvasGroup>();
            }
        }

        private void SetBackgroundOpaque()
        {
            if (background == null)
            {
                background = GetComponent<UnityEngine.UI.Image>();
            }

            if (background == null)
            {
                return;
            }

            if (!backgroundColorCaptured)
            {
                originalBackgroundColor = background.color;
                backgroundColorCaptured = true;
            }

            Color color = originalBackgroundColor;
            color.a = 1f;
            background.color = color;
        }

        private void RestoreBackgroundColor()
        {
            if (background != null && backgroundColorCaptured)
            {
                background.color = originalBackgroundColor;
            }
        }

        private void CacheCards(IReadOnlyList<RectTransform> animatedCards)
        {
            cards.Clear();
            if (animatedCards == null)
            {
                return;
            }

            for (int index = 0; index < animatedCards.Count; index++)
            {
                RectTransform card = animatedCards[index];
                if (card != null)
                {
                    cards.Add(card);
                }
            }
        }

        private void KillTween()
        {
            if (sequence != null && sequence.IsActive())
            {
                sequence.Kill(false);
            }

            sequence = null;
        }
    }
}

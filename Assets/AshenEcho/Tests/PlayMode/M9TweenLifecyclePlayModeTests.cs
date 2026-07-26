using System.Collections;
using DG.Tweening;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using AshenEcho.UI;

namespace AshenEcho.Tests.PlayMode
{
    public sealed class M9TweenLifecyclePlayModeTests
    {
        [UnityTest]
        public IEnumerator RewardPanel_RepeatedOpenCloseLeavesNoActiveTween()
        {
            float previousTimeScale = Time.timeScale;
            Time.timeScale = 0f;
            GameObject root = new GameObject(
                "TweenPanelTest",
                typeof(RectTransform),
                typeof(CanvasGroup),
                typeof(RewardChoiceTweenView));
            RewardChoiceTweenView view =
                root.GetComponent<RewardChoiceTweenView>();
            RectTransform[] cards = new RectTransform[3];
            for (int index = 0; index < cards.Length; index++)
            {
                GameObject card = new GameObject(
                    $"Card{index + 1}",
                    typeof(RectTransform));
                card.transform.SetParent(root.transform, false);
                cards[index] = card.GetComponent<RectTransform>();
            }

            for (int iteration = 0; iteration < 5; iteration++)
            {
                view.PlayShow(cards);
                yield return null;
                view.PlayHide(null);
                yield return null;
            }

            view.PlayShow(cards);
            yield return new WaitForSecondsRealtime(0.4f);
            Assert.That(view.IsTweenActive, Is.False);
            Assert.That(root.GetComponent<CanvasGroup>().alpha, Is.EqualTo(1f).Within(0.01f));
            foreach (RectTransform card in cards)
            {
                Assert.That(
                    Vector3.Distance(card.localScale, Vector3.one),
                    Is.LessThan(0.001f));
            }

            view.PlayHide(null);
            yield return null;
            root.SetActive(false);
            yield return null;
            Assert.That(view.IsTweenActive, Is.False);
            Assert.That(DOTween.IsTweening(view), Is.False);

            Object.Destroy(root);
            Time.timeScale = previousTimeScale;
        }
    }
}

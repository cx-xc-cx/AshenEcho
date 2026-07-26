using System.Collections.Generic;
using System.Linq;
using AshenEcho.Config;
using AshenEcho.Gameplay;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace AshenEcho.UI
{
    public sealed class RewardChoicePanel : MonoBehaviour
    {
        [SerializeField] private RewardConfig rewardConfig;
        [SerializeField] private WaveRoomController room;
        [SerializeField] private PlayerController2D player;
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private Button[] choiceButtons;
        [SerializeField] private Text[] choiceLabels;
        [SerializeField] private Image[] choiceIcons;
        [SerializeField] private Sprite[] statIcons;
        [SerializeField] private Text summaryLabel;

        private readonly List<RewardEntry> currentChoices = new List<RewardEntry>();
        private bool previousOne;
        private bool previousTwo;
        private bool previousThree;
        private bool pausedByChoice;
        private bool closing;
        private float previousTimeScale = 1f;
        private RewardChoiceTweenView tweenView;

        public bool IsVisible =>
            panelRoot != null && panelRoot.activeSelf && !closing;
        public IReadOnlyList<RewardEntry> CurrentChoices => currentChoices;

        public void Configure(
            RewardConfig configuredRewards,
            WaveRoomController configuredRoom,
            PlayerController2D configuredPlayer,
            GameObject configuredPanel,
            Button[] configuredButtons,
            Text[] configuredLabels,
            Image[] configuredIcons,
            Sprite[] configuredStatIcons,
            Text configuredSummary)
        {
            rewardConfig = configuredRewards;
            room = configuredRoom;
            player = configuredPlayer;
            panelRoot = configuredPanel;
            choiceButtons = configuredButtons;
            choiceLabels = configuredLabels;
            choiceIcons = configuredIcons;
            statIcons = configuredStatIcons;
            summaryLabel = configuredSummary;
            BindButtons();
        }

        private void Start()
        {
            BindButtons();
            if (panelRoot != null)
            {
                EnsureTweenView();
                panelRoot.SetActive(false);
            }

            if (room != null)
            {
                room.StateChanged += OnRoomStateChanged;
                if (room.State == WaveRoomState.Completed)
                {
                    ShowChoices();
                }
            }
        }

        private void Update()
        {
            if (!IsVisible || Keyboard.current == null)
            {
                return;
            }

            bool one = Keyboard.current.digit1Key.isPressed ||
                       Keyboard.current.numpad1Key.isPressed;
            bool two = Keyboard.current.digit2Key.isPressed ||
                       Keyboard.current.numpad2Key.isPressed;
            bool three = Keyboard.current.digit3Key.isPressed ||
                         Keyboard.current.numpad3Key.isPressed;
            if (one && !previousOne)
            {
                SelectChoice(0);
            }
            else if (two && !previousTwo)
            {
                SelectChoice(1);
            }
            else if (three && !previousThree)
            {
                SelectChoice(2);
            }

            previousOne = one;
            previousTwo = two;
            previousThree = three;
        }

        private void OnDestroy()
        {
            if (room != null)
            {
                room.StateChanged -= OnRoomStateChanged;
            }

            RestoreTimeScale();
        }

        private void OnRoomStateChanged(WaveRoomState state)
        {
            if (state == WaveRoomState.Completed)
            {
                ShowChoices();
            }
        }

        public void ShowChoices()
        {
            if (room == null ||
                rewardConfig == null ||
                IsVisible ||
                RunProgress.Session.HasClaimedRoomReward(room.RoomId))
            {
                return;
            }

            currentChoices.Clear();
            currentChoices.AddRange(RewardChoiceSelector.Select(
                rewardConfig,
                room.RoomId,
                3));
            if (currentChoices.Count != 3)
            {
                return;
            }

            for (int index = 0; index < currentChoices.Count; index++)
            {
                RewardEntry entry = currentChoices[index];
                if (choiceLabels != null && index < choiceLabels.Length && choiceLabels[index] != null)
                {
                    choiceLabels[index].text =
                        $"{index + 1}\n{entry.DisplayName}\n{entry.Description}";
                }

                int iconIndex = (int)entry.StatType;
                if (choiceIcons != null &&
                    index < choiceIcons.Length &&
                    choiceIcons[index] != null &&
                    statIcons != null &&
                    iconIndex >= 0 &&
                    iconIndex < statIcons.Length)
                {
                    choiceIcons[index].sprite = statIcons[iconIndex];
                }
            }

            if (summaryLabel != null)
            {
                summaryLabel.text = "选择一项灰烬赐福   [1] [2] [3]";
            }

            if (panelRoot != null)
            {
                closing = false;
                panelRoot.SetActive(true);
                EnsureTweenView();
                tweenView.PlayShow(choiceButtons?
                    .Where(button => button != null)
                    .Select(button => button.transform as RectTransform)
                    .ToArray());
            }

            previousTimeScale = Time.timeScale;
            Time.timeScale = 0f;
            pausedByChoice = true;
        }

        public bool SelectChoice(int index)
        {
            if (!IsVisible || index < 0 || index >= currentChoices.Count || room == null)
            {
                return false;
            }

            if (!RunProgress.Session.TryClaimRoomReward(room.RoomId))
            {
                HideImmediately();
                RestoreTimeScale();
                return false;
            }

            RewardEntry selected = currentChoices[index];
            if (!RunProgress.Session.ApplyReward(
                    selected.RewardId,
                    selected.StatType,
                    selected.Amount))
            {
                HideImmediately();
                RestoreTimeScale();
                return false;
            }

            if (player != null)
            {
                player.RefreshRunModifiers();
            }

            if (summaryLabel != null)
            {
                summaryLabel.text = $"已选择：{selected.DisplayName}";
            }

            RestoreTimeScale();
            closing = true;
            EnsureTweenView();
            if (tweenView != null)
            {
                tweenView.PlayHide(() =>
                {
                    if (panelRoot != null)
                    {
                        panelRoot.SetActive(false);
                    }

                    closing = false;
                });
            }
            else
            {
                HideImmediately();
            }

            return true;
        }

        private void RestoreTimeScale()
        {
            if (!pausedByChoice)
            {
                return;
            }

            Time.timeScale = previousTimeScale;
            pausedByChoice = false;
        }

        private void BindButtons()
        {
            if (choiceButtons == null)
            {
                return;
            }

            for (int index = 0; index < choiceButtons.Length; index++)
            {
                Button button = choiceButtons[index];
                if (button == null)
                {
                    continue;
                }

                int choiceIndex = index;
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(() => SelectChoice(choiceIndex));
            }
        }

        private void EnsureTweenView()
        {
            if (tweenView == null && panelRoot != null)
            {
                tweenView = panelRoot.GetComponent<RewardChoiceTweenView>();
            }

            if (tweenView == null && panelRoot != null)
            {
                tweenView = panelRoot.AddComponent<RewardChoiceTweenView>();
            }
        }

        private void HideImmediately()
        {
            closing = false;
            if (panelRoot != null)
            {
                panelRoot.SetActive(false);
            }
        }
    }
}

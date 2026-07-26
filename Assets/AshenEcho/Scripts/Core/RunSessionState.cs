using System.Collections.Generic;
using System;
using UnityEngine;

namespace AshenEcho.Core
{
    public enum RunStatType
    {
        AttackPower,
        MaxHealth,
        SkillCooldownReduction,
        CriticalChance,
        RollInvulnerability
    }

    public sealed class RunSessionState
    {
        private readonly HashSet<string> completedRooms = new HashSet<string>();
        private readonly HashSet<string> claimedRoomRewards = new HashSet<string>();
        private readonly List<string> selectedRewards = new List<string>();

        public event Action ModifiersChanged;

        public float AttackDamageMultiplier { get; private set; } = 1f;
        public int MaxHealthBonus { get; private set; }
        public float SkillCooldownMultiplier { get; private set; } = 1f;
        public float CriticalChance { get; private set; }
        public float RollInvulnerabilityBonus { get; private set; }
        public IReadOnlyList<string> SelectedRewards => selectedRewards;

        public bool IsRoomComplete(string roomId)
        {
            return !string.IsNullOrWhiteSpace(roomId) && completedRooms.Contains(roomId);
        }

        public bool MarkRoomComplete(string roomId)
        {
            return !string.IsNullOrWhiteSpace(roomId) && completedRooms.Add(roomId);
        }

        public bool TryClaimRoomReward(string roomId)
        {
            return IsRoomComplete(roomId) && claimedRoomRewards.Add(roomId);
        }

        public bool HasClaimedRoomReward(string roomId)
        {
            return !string.IsNullOrWhiteSpace(roomId) && claimedRoomRewards.Contains(roomId);
        }

        public bool ApplyReward(string rewardId, RunStatType statType, float amount)
        {
            if (string.IsNullOrWhiteSpace(rewardId) || amount <= 0f)
            {
                return false;
            }

            switch (statType)
            {
                case RunStatType.AttackPower:
                    AttackDamageMultiplier += amount;
                    break;
                case RunStatType.MaxHealth:
                    MaxHealthBonus += Mathf.Max(1, Mathf.RoundToInt(amount));
                    break;
                case RunStatType.SkillCooldownReduction:
                    SkillCooldownMultiplier = Mathf.Max(0.1f, SkillCooldownMultiplier - amount);
                    break;
                case RunStatType.CriticalChance:
                    CriticalChance = Mathf.Clamp01(CriticalChance + amount);
                    break;
                case RunStatType.RollInvulnerability:
                    RollInvulnerabilityBonus += amount;
                    break;
                default:
                    return false;
            }

            selectedRewards.Add(rewardId);
            ModifiersChanged?.Invoke();
            return true;
        }
    }
}

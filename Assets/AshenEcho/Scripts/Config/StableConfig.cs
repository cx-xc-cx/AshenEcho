using System;
using AshenEcho.Core;
using UnityEngine;

namespace AshenEcho.Config
{
    public abstract class StableConfig : ScriptableObject
    {
        [SerializeField] private string stableId;

        public string StableId => stableId;

        public void SetStableId(string value)
        {
            stableId = value == null ? string.Empty : value.Trim();
        }
    }

    [Serializable]
    public sealed class AttackDefinition
    {
        [SerializeField] private string stableId;
        [SerializeField, Min(0)] private int damage = 10;
        [SerializeField, Min(0f)] private float range = 1.2f;
        [SerializeField, Min(0f)] private float cooldown = 0.25f;
        [SerializeField, Min(0f)] private float activeTime = 0.1f;
        [SerializeField] private Vector2 knockback = new Vector2(4f, 2f);

        public string StableId => stableId;
        public int Damage => damage;
        public float Range => range;
        public float Cooldown => cooldown;
        public float ActiveTime => activeTime;
        public Vector2 Knockback => knockback;

        public AttackDefinition Configure(
            string id,
            int configuredDamage,
            float configuredRange,
            float configuredCooldown,
            float configuredActiveTime,
            Vector2 configuredKnockback)
        {
            stableId = id;
            damage = configuredDamage;
            range = configuredRange;
            cooldown = configuredCooldown;
            activeTime = configuredActiveTime;
            knockback = configuredKnockback;
            return this;
        }
    }

    [Serializable]
    public sealed class RewardEntry
    {
        [SerializeField] private string rewardId;
        [SerializeField] private string displayName;
        [SerializeField] private string description;
        [SerializeField] private RunStatType statType;
        [SerializeField, Min(0f)] private float amount;
        [SerializeField, Min(0f)] private float weight = 1f;

        public string RewardId => rewardId;
        public string DisplayName => displayName;
        public string Description => description;
        public RunStatType StatType => statType;
        public float Amount => amount;
        public float Weight => weight;

        public RewardEntry Configure(
            string id,
            string configuredDisplayName,
            string configuredDescription,
            RunStatType configuredStatType,
            float configuredAmount,
            float configuredWeight)
        {
            rewardId = id;
            displayName = configuredDisplayName;
            description = configuredDescription;
            statType = configuredStatType;
            amount = configuredAmount;
            weight = configuredWeight;
            return this;
        }

        public RewardEntry Configure(string id, float configuredWeight)
        {
            return Configure(
                id,
                id,
                id,
                RunStatType.AttackPower,
                1f,
                configuredWeight);
        }
    }

    public interface IConfigProvider
    {
        T Get<T>(string stableId) where T : StableConfig;
        bool TryGet<T>(string stableId, out T config) where T : StableConfig;
    }
}

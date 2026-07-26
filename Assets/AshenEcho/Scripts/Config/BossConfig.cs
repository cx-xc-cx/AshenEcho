using UnityEngine;

namespace AshenEcho.Config
{
    [CreateAssetMenu(menuName = "Ashen Echo/Config/Boss")]
    public sealed class BossConfig : StableConfig
    {
        [SerializeField, Min(1)] private int maxHealth = 420;
        [SerializeField, Min(1)] private int presentationScale = 3;
        [SerializeField, Range(0.1f, 0.9f)] private float phaseTwoThreshold = 0.5f;
        [SerializeField, Min(0f)] private float detectRange = 18f;
        [SerializeField, Min(0f)] private float moveSpeed = 2.4f;
        [SerializeField, Min(0f)] private float meleeRange = 2.1f;
        [SerializeField, Min(0)] private int meleeDamage = 18;
        [SerializeField, Min(0)] private int comboDamage = 24;
        [SerializeField, Min(0f)] private float dashRange = 7f;
        [SerializeField, Min(0f)] private float dashSpeed = 11f;
        [SerializeField, Min(0)] private int dashDamage = 28;
        [SerializeField, Min(0f)] private float projectileSpeed = 8f;
        [SerializeField, Min(0)] private int projectileDamage = 16;
        [SerializeField, Min(0f)] private float attackCooldown = 1.35f;
        [SerializeField, Min(0f)] private float telegraphDuration = 0.45f;
        [SerializeField, Range(0.1f, 1f)] private float phaseTwoCooldownMultiplier = 0.68f;
        [SerializeField, Min(1f)] private float phaseTwoSpeedMultiplier = 1.3f;

        public int MaxHealth => maxHealth;
        public int PresentationScale => presentationScale;
        public float PhaseTwoThreshold => phaseTwoThreshold;
        public float DetectRange => detectRange;
        public float MoveSpeed => moveSpeed;
        public float MeleeRange => meleeRange;
        public int MeleeDamage => meleeDamage;
        public int ComboDamage => comboDamage;
        public float DashRange => dashRange;
        public float DashSpeed => dashSpeed;
        public int DashDamage => dashDamage;
        public float ProjectileSpeed => projectileSpeed;
        public int ProjectileDamage => projectileDamage;
        public float AttackCooldown => attackCooldown;
        public float TelegraphDuration => telegraphDuration;
        public float PhaseTwoCooldownMultiplier => phaseTwoCooldownMultiplier;
        public float PhaseTwoSpeedMultiplier => phaseTwoSpeedMultiplier;

        public void Configure(
            int configuredMaxHealth,
            int configuredPresentationScale,
            float configuredPhaseTwoThreshold,
            float configuredDetectRange,
            float configuredMoveSpeed,
            float configuredMeleeRange,
            int configuredMeleeDamage,
            int configuredComboDamage,
            float configuredDashRange,
            float configuredDashSpeed,
            int configuredDashDamage,
            float configuredProjectileSpeed,
            int configuredProjectileDamage,
            float configuredAttackCooldown,
            float configuredTelegraphDuration,
            float configuredPhaseTwoCooldownMultiplier,
            float configuredPhaseTwoSpeedMultiplier)
        {
            maxHealth = Mathf.Max(1, configuredMaxHealth);
            presentationScale = Mathf.Max(1, configuredPresentationScale);
            phaseTwoThreshold = Mathf.Clamp(configuredPhaseTwoThreshold, 0.1f, 0.9f);
            detectRange = Mathf.Max(0f, configuredDetectRange);
            moveSpeed = Mathf.Max(0f, configuredMoveSpeed);
            meleeRange = Mathf.Max(0f, configuredMeleeRange);
            meleeDamage = Mathf.Max(0, configuredMeleeDamage);
            comboDamage = Mathf.Max(0, configuredComboDamage);
            dashRange = Mathf.Max(meleeRange, configuredDashRange);
            dashSpeed = Mathf.Max(0f, configuredDashSpeed);
            dashDamage = Mathf.Max(0, configuredDashDamage);
            projectileSpeed = Mathf.Max(0f, configuredProjectileSpeed);
            projectileDamage = Mathf.Max(0, configuredProjectileDamage);
            attackCooldown = Mathf.Max(0f, configuredAttackCooldown);
            telegraphDuration = Mathf.Max(0f, configuredTelegraphDuration);
            phaseTwoCooldownMultiplier = Mathf.Clamp(configuredPhaseTwoCooldownMultiplier, 0.1f, 1f);
            phaseTwoSpeedMultiplier = Mathf.Max(1f, configuredPhaseTwoSpeedMultiplier);
        }
    }
}

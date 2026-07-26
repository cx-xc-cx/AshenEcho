using UnityEngine;

namespace AshenEcho.Config
{
    [CreateAssetMenu(menuName = "Ashen Echo/Config/Elite Enemy")]
    public sealed class EliteEnemyConfig : StableConfig
    {
        [SerializeField, Min(1)] private int maxHealth = 90;
        [SerializeField, Min(0f)] private float detectRange = 8f;
        [SerializeField, Min(0f)] private float attackRange = 1.45f;
        [SerializeField, Min(0f)] private float thrustRange = 4.5f;
        [SerializeField, Min(0f)] private float moveSpeed = 2.7f;
        [SerializeField, Min(0f)] private float thrustSpeed = 8.5f;
        [SerializeField, Min(0f)] private float attackCooldown = 1.1f;
        [SerializeField, Min(0)] private int lightDamage = 10;
        [SerializeField, Min(0)] private int comboDamage = 16;
        [SerializeField, Min(0)] private int thrustDamage = 20;

        public int MaxHealth => maxHealth;
        public float DetectRange => detectRange;
        public float AttackRange => attackRange;
        public float ThrustRange => thrustRange;
        public float MoveSpeed => moveSpeed;
        public float ThrustSpeed => thrustSpeed;
        public float AttackCooldown => attackCooldown;
        public int LightDamage => lightDamage;
        public int ComboDamage => comboDamage;
        public int ThrustDamage => thrustDamage;
    }
}

using UnityEngine;

namespace AshenEcho.Config
{
    [CreateAssetMenu(menuName = "Ashen Echo/Config/Enemy")]
    public sealed class EnemyConfig : StableConfig
    {
        [SerializeField, Min(1)] private int maxHealth = 36;
        [SerializeField, Min(0f)] private float detectRange = 6f;
        [SerializeField, Min(0f)] private float attackRange = 1.3f;
        [SerializeField, Min(0f)] private float moveSpeed = 2.4f;
        [SerializeField, Min(0f)] private float attackCooldown = 1.15f;
        [SerializeField, Min(0)] private int contactDamage = 12;

        public int MaxHealth => maxHealth;
        public float DetectRange => detectRange;
        public float AttackRange => attackRange;
        public float MoveSpeed => moveSpeed;
        public float AttackCooldown => attackCooldown;
        public int ContactDamage => contactDamage;
    }
}

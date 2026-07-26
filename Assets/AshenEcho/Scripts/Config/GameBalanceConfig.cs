using UnityEngine;

namespace AshenEcho.Config
{
    [CreateAssetMenu(menuName = "Ashen Echo/Config/Game Balance")]
    public sealed class GameBalanceConfig : StableConfig
    {
        [SerializeField, Min(0f)] private float globalDamageMultiplier = 1f;
        [SerializeField, Min(0f)] private float enemyHealthMultiplier = 1f;

        public float GlobalDamageMultiplier => globalDamageMultiplier;
        public float EnemyHealthMultiplier => enemyHealthMultiplier;
    }
}

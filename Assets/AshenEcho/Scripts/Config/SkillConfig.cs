using UnityEngine;

namespace AshenEcho.Config
{
    [CreateAssetMenu(menuName = "Ashen Echo/Config/Skill")]
    public sealed class SkillConfig : StableConfig
    {
        [SerializeField, Min(0)] private int damage = 24;
        [SerializeField, Min(0f)] private float cooldown = 3.5f;
        [SerializeField, Min(0f)] private float dashDistance = 3.2f;
        [SerializeField, Min(0f)] private float duration = 0.18f;
        [SerializeField, Min(0f)] private float range = 1.8f;

        public int Damage => damage;
        public float Cooldown => cooldown;
        public float DashDistance => dashDistance;
        public float Duration => duration;
        public float Range => range;
    }
}

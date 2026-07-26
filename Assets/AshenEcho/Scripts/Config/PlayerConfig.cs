using UnityEngine;

namespace AshenEcho.Config
{
    [CreateAssetMenu(menuName = "Ashen Echo/Config/Player")]
    public sealed class PlayerConfig : StableConfig
    {
        [SerializeField, Min(1)] private int maxHealth = 100;
        [SerializeField, Min(0f)] private float acceleration = 55f;
        [SerializeField, Min(0f)] private float deceleration = 70f;
        [SerializeField, Min(0f)] private float maxMoveSpeed = 7f;
        [SerializeField, Min(0f)] private float jumpVelocity = 12f;
        [SerializeField, Range(0f, 1f)] private float variableJumpCut = 0.48f;
        [SerializeField, Min(0f)] private float coyoteTime = 0.12f;
        [SerializeField, Min(0f)] private float jumpBufferTime = 0.14f;
        [SerializeField, Min(0f)] private float rollSpeed = 12f;
        [SerializeField, Min(0f)] private float rollDuration = 0.32f;
        [SerializeField, Min(0f)] private float rollInvulnerability = 0.26f;
        [SerializeField, Min(0f)] private float rollCooldown = 0.55f;
        [SerializeField, Min(0f)] private float hurtInvulnerability = 0.8f;

        public int MaxHealth => maxHealth;
        public float Acceleration => acceleration;
        public float Deceleration => deceleration;
        public float MaxMoveSpeed => maxMoveSpeed;
        public float JumpVelocity => jumpVelocity;
        public float VariableJumpCut => variableJumpCut;
        public float CoyoteTime => coyoteTime;
        public float JumpBufferTime => jumpBufferTime;
        public float RollSpeed => rollSpeed;
        public float RollDuration => rollDuration;
        public float RollInvulnerability => rollInvulnerability;
        public float RollCooldown => rollCooldown;
        public float HurtInvulnerability => hurtInvulnerability;
    }
}

using System;
using AshenEcho.Config;
using AshenEcho.Core;
using UnityEngine;

namespace AshenEcho.Gameplay
{
    public enum SoldierVisualState
    {
        Idle,
        Move,
        Attack1,
        Attack2,
        Thrust,
        Hurt,
        Death
    }

    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D), typeof(SpriteRenderer))]
    [RequireComponent(typeof(Animator))]
    public sealed class SoldierEliteController : MonoBehaviour, IDamageable
    {
        [SerializeField] private EliteEnemyConfig config;
        [SerializeField] private PlayerController2D target;

        private readonly CooldownRuntime attackCooldown = new CooldownRuntime();
        private Rigidbody2D body;
        private Collider2D bodyCollider;
        private SpriteRenderer spriteRenderer;
        private Animator animator;
        private HealthRuntime health;
        private SoldierVisualState lastVisualState = (SoldierVisualState)(-1);
        private float hurtRemaining;
        private float actionRemaining;
        private int facing = -1;
        private int meleePattern;

        public bool IsAlive => health != null && health.IsAlive;
        public SoldierVisualState VisualState { get; private set; }
        public int DistinctAttackModesUsed { get; private set; }
        public event Action Died;

        public void Configure(EliteEnemyConfig configured, PlayerController2D configuredTarget)
        {
            config = configured;
            target = configuredTarget;
        }

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            bodyCollider = GetComponent<Collider2D>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            animator = GetComponent<Animator>();
            health = new HealthRuntime(config == null ? 90 : config.MaxHealth);
        }

        private void Update()
        {
            attackCooldown.Tick(Time.deltaTime);
            hurtRemaining = Mathf.Max(0f, hurtRemaining - Time.deltaTime);
            actionRemaining = Mathf.Max(0f, actionRemaining - Time.deltaTime);
            if (!IsAlive)
            {
                SetVisualState(SoldierVisualState.Death);
                return;
            }

            if (hurtRemaining > 0f)
            {
                SetVisualState(SoldierVisualState.Hurt);
                return;
            }

            if (actionRemaining > 0f)
            {
                return;
            }

            if (target == null || !target.IsAlive || config == null)
            {
                body.velocity = new Vector2(0f, body.velocity.y);
                SetVisualState(SoldierVisualState.Idle);
                return;
            }

            float signedDistance = target.transform.position.x - transform.position.x;
            float distance = Mathf.Abs(signedDistance);
            facing = signedDistance >= 0f ? 1 : -1;
            spriteRenderer.flipX = facing > 0;
            if (distance > config.DetectRange)
            {
                body.velocity = new Vector2(0f, body.velocity.y);
                SetVisualState(SoldierVisualState.Idle);
                return;
            }

            if (distance <= config.AttackRange && attackCooldown.TryStart(config.AttackCooldown))
            {
                UseMeleePattern();
                return;
            }

            if (distance > config.AttackRange &&
                distance <= config.ThrustRange &&
                attackCooldown.TryStart(config.AttackCooldown * 1.25f))
            {
                UseThrust();
                return;
            }

            body.velocity = new Vector2(facing * config.MoveSpeed, body.velocity.y);
            SetVisualState(SoldierVisualState.Move);
        }

        private void UseMeleePattern()
        {
            body.velocity = new Vector2(0f, body.velocity.y);
            bool combo = meleePattern++ % 2 == 1;
            SetVisualState(combo ? SoldierVisualState.Attack2 : SoldierVisualState.Attack1);
            DistinctAttackModesUsed |= combo ? 2 : 1;
            actionRemaining = combo ? 0.55f : 0.38f;
            int damage = combo ? config.ComboDamage : config.LightDamage;
            target.TakeDamage(new DamageRequest(
                damage,
                target.transform.position,
                new Vector2(facing * (combo ? 6f : 4f), 2f),
                this));
        }

        private void UseThrust()
        {
            SetVisualState(SoldierVisualState.Thrust);
            DistinctAttackModesUsed |= 4;
            actionRemaining = 0.42f;
            body.velocity = new Vector2(facing * config.ThrustSpeed, body.velocity.y);
            target.TakeDamage(new DamageRequest(
                config.ThrustDamage,
                target.transform.position,
                new Vector2(facing * 7f, 2.5f),
                this));
        }

        public bool TakeDamage(DamageRequest request)
        {
            if (!IsAlive || health.ApplyDamage(request.Amount) <= 0)
            {
                return false;
            }

            body.velocity = request.Knockback;
            if (!health.IsAlive)
            {
                SetVisualState(SoldierVisualState.Death);
                body.velocity = Vector2.zero;
                body.bodyType = RigidbodyType2D.Kinematic;
                bodyCollider.enabled = false;
                Died?.Invoke();
            }
            else
            {
                hurtRemaining = 0.25f;
                SetVisualState(SoldierVisualState.Hurt);
            }

            return true;
        }

        private void SetVisualState(SoldierVisualState state)
        {
            VisualState = state;
            if (lastVisualState == state)
            {
                return;
            }

            lastVisualState = state;
            animator.Play(state.ToString(), 0, 0f);
        }
    }
}

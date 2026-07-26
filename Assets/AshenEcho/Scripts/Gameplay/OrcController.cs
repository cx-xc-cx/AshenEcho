using System;
using AshenEcho.Config;
using AshenEcho.Core;
using UnityEngine;

namespace AshenEcho.Gameplay
{
    public enum EnemyVisualState
    {
        Idle,
        Move,
        Attack,
        Hurt,
        Death
    }

    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D), typeof(SpriteRenderer))]
    [RequireComponent(typeof(Animator))]
    public sealed class OrcController : MonoBehaviour, IDamageable
    {
        [SerializeField] private EnemyConfig config;
        [SerializeField] private PlayerController2D target;
        [SerializeField] private RoomController room;

        private Rigidbody2D body;
        private Collider2D bodyCollider;
        private SpriteRenderer spriteRenderer;
        private Animator animator;
        private HealthRuntime health;
        private CooldownRuntime attackCooldown = new CooldownRuntime();
        private float hurtRemaining;
        private int facing = -1;
        private EnemyVisualState lastVisualState = (EnemyVisualState)(-1);

        public bool IsAlive => health != null && health.IsAlive;
        public EnemyVisualState VisualState { get; private set; }
        public event Action Died;

        public void Configure(EnemyConfig configured, PlayerController2D configuredTarget, RoomController configuredRoom)
        {
            config = configured;
            target = configuredTarget;
            room = configuredRoom;
        }

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            bodyCollider = GetComponent<Collider2D>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            animator = GetComponent<Animator>();
            health = new HealthRuntime(config == null ? 36 : config.MaxHealth);
        }

        private void Update()
        {
            attackCooldown.Tick(Time.deltaTime);
            hurtRemaining = Mathf.Max(0f, hurtRemaining - Time.deltaTime);
            if (!IsAlive)
            {
                SetVisualState(EnemyVisualState.Death);
                return;
            }

            if (hurtRemaining > 0f)
            {
                SetVisualState(EnemyVisualState.Hurt);
                return;
            }

            if (target == null || !target.IsAlive || config == null)
            {
                SetVisualState(EnemyVisualState.Idle);
                return;
            }

            float distance = Mathf.Abs(target.transform.position.x - transform.position.x);
            if (distance > config.DetectRange)
            {
                SetVisualState(EnemyVisualState.Idle);
                return;
            }

            facing = target.transform.position.x >= transform.position.x ? 1 : -1;
            spriteRenderer.flipX = facing > 0;
            if (distance <= config.AttackRange)
            {
                body.velocity = new Vector2(0f, body.velocity.y);
                SetVisualState(EnemyVisualState.Attack);
                if (attackCooldown.TryStart(config.AttackCooldown))
                {
                    target.TakeDamage(new DamageRequest(
                        config.ContactDamage,
                        target.transform.position,
                        new Vector2(facing * 5f, 2.5f),
                        this));
                }

                return;
            }

            body.velocity = new Vector2(facing * config.MoveSpeed, body.velocity.y);
            SetVisualState(EnemyVisualState.Move);
        }

        public bool TakeDamage(DamageRequest request)
        {
            if (!IsAlive)
            {
                return false;
            }

            if (health.ApplyDamage(request.Amount) <= 0)
            {
                return false;
            }

            body.velocity = request.Knockback;
            if (!health.IsAlive)
            {
                SetVisualState(EnemyVisualState.Death);
                body.velocity = Vector2.zero;
                body.bodyType = RigidbodyType2D.Kinematic;
                bodyCollider.enabled = false;
                room?.RegisterEnemyDefeated(this);
                Died?.Invoke();
            }
            else
            {
                hurtRemaining = 0.22f;
                SetVisualState(EnemyVisualState.Hurt);
            }

            return true;
        }

        private void SetVisualState(EnemyVisualState state)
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

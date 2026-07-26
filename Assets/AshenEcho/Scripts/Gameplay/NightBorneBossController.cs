using System;
using AshenEcho.Config;
using AshenEcho.Core;
using DG.Tweening;
using UnityEngine;

namespace AshenEcho.Gameplay
{
    public enum NightBorneState
    {
        Idle,
        Chase,
        Telegraph,
        MeleeCombo,
        Dash,
        Ranged,
        Hurt,
        Death
    }

    public enum NightBorneAttackMode
    {
        MeleeCombo = 1,
        Dash = 2,
        Ranged = 4
    }

    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D), typeof(SpriteRenderer))]
    [RequireComponent(typeof(Animator))]
    public sealed class NightBorneBossController : MonoBehaviour, IDamageable
    {
        [SerializeField] private BossConfig config;
        [SerializeField] private PlayerController2D target;
        [SerializeField] private GameObject projectilePrefab;
        [SerializeField] private Transform projectileOrigin;
        [SerializeField] private TextMesh telegraphText;

        private Rigidbody2D body;
        private Collider2D bodyCollider;
        private SpriteRenderer spriteRenderer;
        private Animator animator;
        private HealthRuntime health;
        private NightBorneState lastVisualState = (NightBorneState)(-1);
        private NightBorneAttackMode pendingAttack;
        private float attackCooldown;
        private float actionRemaining;
        private float hurtRemaining;
        private bool comboSecondHit;
        private int facing = -1;
        private int attackPattern;
        private Tween entranceTween;

        public event Action<int, int> HealthChanged;
        public event Action<NightBorneState> StateChanged;
        public event Action<bool> PhaseChanged;
        public event Action Died;

        public bool IsAlive => health != null && health.IsAlive;
        public int CurrentHealth => health?.Current ?? 0;
        public int MaxHealth => health?.Maximum ?? 0;
        public bool IsPhaseTwo { get; private set; }
        public NightBorneState State { get; private set; } = NightBorneState.Idle;
        public NightBorneAttackMode PendingAttack => pendingAttack;
        public int DistinctAttackModesUsed { get; private set; }

        public void Configure(
            BossConfig configured,
            PlayerController2D configuredTarget,
            GameObject configuredProjectile,
            Transform configuredProjectileOrigin,
            TextMesh configuredTelegraphText)
        {
            config = configured;
            target = configuredTarget;
            projectilePrefab = configuredProjectile;
            projectileOrigin = configuredProjectileOrigin;
            telegraphText = configuredTelegraphText;
        }

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            bodyCollider = GetComponent<Collider2D>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            animator = GetComponent<Animator>();
            health = new HealthRuntime(config == null ? 420 : config.MaxHealth);
        }

        private void Start()
        {
            if (target == null)
            {
                target = FindObjectOfType<PlayerController2D>();
            }

            SetState(NightBorneState.Idle);
            HealthChanged?.Invoke(CurrentHealth, MaxHealth);
            RefreshTelegraph();
            PlayEntrance();
        }

        private void Update()
        {
            float deltaTime = Time.deltaTime;
            attackCooldown = Mathf.Max(0f, attackCooldown - deltaTime);
            actionRemaining = Mathf.Max(0f, actionRemaining - deltaTime);
            hurtRemaining = Mathf.Max(0f, hurtRemaining - deltaTime);

            if (!IsAlive)
            {
                SetState(NightBorneState.Death);
                return;
            }

            if (hurtRemaining > 0f)
            {
                SetState(NightBorneState.Hurt);
                return;
            }

            if (State == NightBorneState.Telegraph)
            {
                body.velocity = new Vector2(0f, body.velocity.y);
                if (actionRemaining <= 0f)
                {
                    ExecutePendingAttack();
                }

                return;
            }

            if (State == NightBorneState.MeleeCombo)
            {
                body.velocity = new Vector2(0f, body.velocity.y);
                if (!comboSecondHit && actionRemaining <= 0.28f)
                {
                    comboSecondHit = true;
                    ApplyContactDamage(config == null ? 24 : config.ComboDamage, 6f);
                }

                if (actionRemaining > 0f)
                {
                    return;
                }
            }
            else if (State == NightBorneState.Dash)
            {
                if (actionRemaining > 0f)
                {
                    float speed = config == null ? 11f : config.DashSpeed;
                    if (IsPhaseTwo)
                    {
                        speed *= config == null ? 1.3f : config.PhaseTwoSpeedMultiplier;
                    }

                    body.velocity = new Vector2(facing * speed, body.velocity.y);
                    return;
                }
            }
            else if (State == NightBorneState.Ranged && actionRemaining > 0f)
            {
                body.velocity = new Vector2(0f, body.velocity.y);
                return;
            }

            Think();
        }

        private void Think()
        {
            if (target == null || !target.IsAlive || config == null)
            {
                body.velocity = new Vector2(0f, body.velocity.y);
                SetState(NightBorneState.Idle);
                return;
            }

            float signedDistance = target.transform.position.x - transform.position.x;
            float distance = Mathf.Abs(signedDistance);
            facing = signedDistance >= 0f ? 1 : -1;
            spriteRenderer.flipX = facing > 0;
            if (distance > config.DetectRange)
            {
                body.velocity = new Vector2(0f, body.velocity.y);
                SetState(NightBorneState.Idle);
                return;
            }

            if (attackCooldown <= 0f)
            {
                NightBorneAttackMode selected;
                if (distance <= config.MeleeRange)
                {
                    selected = NightBorneAttackMode.MeleeCombo;
                }
                else if (distance <= config.DashRange && attackPattern++ % 2 == 0)
                {
                    selected = NightBorneAttackMode.Dash;
                }
                else
                {
                    selected = NightBorneAttackMode.Ranged;
                }

                BeginTelegraph(selected);
                return;
            }

            float moveSpeed = config.MoveSpeed *
                              (IsPhaseTwo ? config.PhaseTwoSpeedMultiplier : 1f);
            body.velocity = new Vector2(facing * moveSpeed, body.velocity.y);
            SetState(NightBorneState.Chase);
        }

        private void PlayEntrance()
        {
            Color initial = spriteRenderer.color;
            initial.a = 0.2f;
            spriteRenderer.color = initial;
            entranceTween = DOTween.To(
                    () => spriteRenderer.color.a,
                    alpha =>
                    {
                        Color color = spriteRenderer.color;
                        color.a = alpha;
                        spriteRenderer.color = color;
                    },
                    1f,
                    0.42f)
                .SetEase(Ease.OutCubic)
                .SetTarget(this);
        }

        private void OnDisable()
        {
            if (entranceTween != null && entranceTween.IsActive())
            {
                entranceTween.Kill(false);
            }

            entranceTween = null;
        }

        public bool ForceAttack(NightBorneAttackMode mode)
        {
            if (!IsAlive || config == null)
            {
                return false;
            }

            BeginTelegraph(mode);
            return true;
        }

        private void BeginTelegraph(NightBorneAttackMode mode)
        {
            pendingAttack = mode;
            body.velocity = new Vector2(0f, body.velocity.y);
            actionRemaining = config == null ? 0.45f : config.TelegraphDuration;
            SetState(NightBorneState.Telegraph);
            RefreshTelegraph();
        }

        private void ExecutePendingAttack()
        {
            DistinctAttackModesUsed |= (int)pendingAttack;
            float multiplier = IsPhaseTwo && config != null
                ? config.PhaseTwoCooldownMultiplier
                : 1f;
            attackCooldown = (config == null ? 1.35f : config.AttackCooldown) * multiplier;
            if (pendingAttack == NightBorneAttackMode.MeleeCombo)
            {
                comboSecondHit = false;
                actionRemaining = IsPhaseTwo ? 0.48f : 0.62f;
                SetState(NightBorneState.MeleeCombo);
                ApplyContactDamage(config == null ? 18 : config.MeleeDamage, 4.5f);
            }
            else if (pendingAttack == NightBorneAttackMode.Dash)
            {
                actionRemaining = IsPhaseTwo ? 0.32f : 0.42f;
                SetState(NightBorneState.Dash);
                ApplyContactDamage(config == null ? 28 : config.DashDamage, 8f);
            }
            else
            {
                actionRemaining = IsPhaseTwo ? 0.22f : 0.34f;
                SetState(NightBorneState.Ranged);
                SpawnProjectile();
            }

            RefreshTelegraph();
        }

        private void ApplyContactDamage(int damage, float knockback)
        {
            if (target == null || !target.IsAlive || config == null)
            {
                return;
            }

            float allowedRange = pendingAttack == NightBorneAttackMode.Dash
                ? config.DashRange
                : config.MeleeRange + 0.5f;
            if (Mathf.Abs(target.transform.position.x - transform.position.x) > allowedRange)
            {
                return;
            }

            target.TakeDamage(new DamageRequest(
                damage,
                target.transform.position,
                new Vector2(facing * knockback, 2f),
                this));
        }

        private void SpawnProjectile()
        {
            if (projectilePrefab == null)
            {
                return;
            }

            Vector3 origin = projectileOrigin == null
                ? transform.position + new Vector3(facing * 1.2f, 1.1f, 0f)
                : projectileOrigin.position;
            GameObject projectileObject = Instantiate(projectilePrefab, origin, Quaternion.identity);
            projectileObject.name = "NightBorne_Arrow";
            NightBorneProjectile projectile = projectileObject.GetComponent<NightBorneProjectile>();
            Vector2 direction = target == null
                ? new Vector2(facing, 0f)
                : ((Vector2)target.transform.position + Vector2.up * 0.6f - (Vector2)origin).normalized;
            projectile.Configure(
                this,
                direction,
                config == null ? 8f : config.ProjectileSpeed,
                config == null ? 16 : config.ProjectileDamage);
        }

        public bool TakeDamage(DamageRequest request)
        {
            if (!IsAlive || health.ApplyDamage(request.Amount) <= 0)
            {
                return false;
            }

            HealthChanged?.Invoke(CurrentHealth, MaxHealth);
            if (!IsPhaseTwo && CurrentHealth <= Mathf.CeilToInt(MaxHealth * PhaseThreshold()))
            {
                IsPhaseTwo = true;
                PhaseChanged?.Invoke(true);
            }

            body.velocity = request.Knockback * 0.25f;
            if (!health.IsAlive)
            {
                body.velocity = Vector2.zero;
                body.bodyType = RigidbodyType2D.Kinematic;
                bodyCollider.enabled = false;
                SetState(NightBorneState.Death);
                RefreshTelegraph();
                Died?.Invoke();
            }
            else
            {
                hurtRemaining = 0.18f;
                SetState(NightBorneState.Hurt);
            }

            return true;
        }

        private float PhaseThreshold()
        {
            return config == null ? 0.5f : config.PhaseTwoThreshold;
        }

        private void SetState(NightBorneState next)
        {
            State = next;
            if (lastVisualState == next)
            {
                return;
            }

            lastVisualState = next;
            string animationName;
            switch (next)
            {
                case NightBorneState.Chase:
                case NightBorneState.Dash:
                    animationName = "Move";
                    break;
                case NightBorneState.Telegraph:
                case NightBorneState.MeleeCombo:
                case NightBorneState.Ranged:
                    animationName = "Attack";
                    break;
                case NightBorneState.Hurt:
                    animationName = "Hurt";
                    break;
                case NightBorneState.Death:
                    animationName = "Death";
                    break;
                default:
                    animationName = "Idle";
                    break;
            }

            animator.Play(animationName, 0, 0f);
            StateChanged?.Invoke(next);
        }

        private void RefreshTelegraph()
        {
            if (telegraphText == null)
            {
                return;
            }

            bool telegraphing = State == NightBorneState.Telegraph;
            telegraphText.gameObject.SetActive(telegraphing);
            if (!telegraphing)
            {
                spriteRenderer.color = Color.white;
                return;
            }

            string attackName = pendingAttack == NightBorneAttackMode.MeleeCombo
                ? "月刃连斩"
                : pendingAttack == NightBorneAttackMode.Dash
                    ? "暗影突袭"
                    : "蚀月箭";
            telegraphText.text = $"危险：{attackName}";
            spriteRenderer.color = IsPhaseTwo
                ? new Color(1f, 0.28f, 0.5f, 1f)
                : new Color(1f, 0.72f, 0.3f, 1f);
        }
    }
}

using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using AshenEcho.Config;
using AshenEcho.Core;
using AshenEcho.Infrastructure;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace AshenEcho.Gameplay
{
    public enum CharacterVisualState
    {
        Idle,
        Run,
        Jump,
        Fall,
        Roll,
        Attack1,
        Attack2,
        Skill,
        Hurt,
        Death
    }

    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D), typeof(SpriteRenderer))]
    public sealed class PlayerController2D : MonoBehaviour, IDamageable
    {
        [Header("Static configuration")]
        [SerializeField] private PlayerConfig playerConfig;
        [SerializeField] private AttackConfig attackConfig;
        [SerializeField] private SkillConfig skillConfig;

        [Header("Scene references")]
        [SerializeField] private LayerMask groundMask = -1;
        [SerializeField] private Transform attackOrigin;

        private readonly CooldownRuntime attackCooldown = new CooldownRuntime();
        private readonly CooldownRuntime rollCooldown = new CooldownRuntime();
        private readonly CooldownRuntime skillCooldown = new CooldownRuntime();
        private Rigidbody2D body;
        private Collider2D bodyCollider;
        private SpriteRenderer spriteRenderer;
        private HealthRuntime health;
        private float moveAxis;
        private float coyoteRemaining;
        private float jumpBufferRemaining;
        private float invulnerabilityRemaining;
        private float stateRemaining;
        private float comboRemaining;
        private int comboStep;
        private int facing = 1;
        private bool grounded;
        private bool rollActive;
        private bool skillActive;
        private bool paused;
        private bool previousSpace;
        private bool previousRoll;
        private bool previousAttack;
        private bool previousSkill;
        private bool previousPause;
        private bool restarting;

        public event Action<int, int> HealthChanged;
        public event Action Died;
        public event Action<bool> PauseChanged;

        public bool IsAlive => health != null && health.IsAlive;
        public bool IsInvulnerable => invulnerabilityRemaining > 0f;
        public int CurrentHealth => health?.Current ?? 0;
        public int MaxHealth => health?.Maximum ?? 0;
        public int Facing => facing;
        public CharacterVisualState VisualState { get; private set; } = CharacterVisualState.Idle;
        public float SkillCooldownRemaining => skillCooldown.Remaining;
        public float EffectiveAttackMultiplier => RunProgress.Session.AttackDamageMultiplier;
        public float EffectiveSkillCooldownMultiplier => RunProgress.Session.SkillCooldownMultiplier;
        public float EffectiveRollInvulnerability =>
            (playerConfig == null ? 0.26f : playerConfig.RollInvulnerability) +
            RunProgress.Session.RollInvulnerabilityBonus;

        public void Configure(
            PlayerConfig configuredPlayer,
            AttackConfig configuredAttacks,
            SkillConfig configuredSkill,
            Transform configuredAttackOrigin)
        {
            playerConfig = configuredPlayer;
            attackConfig = configuredAttacks;
            skillConfig = configuredSkill;
            attackOrigin = configuredAttackOrigin;
        }

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            bodyCollider = GetComponent<Collider2D>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            if (attackOrigin == null)
            {
                attackOrigin = transform;
            }

            int maximum = (playerConfig == null ? 100 : playerConfig.MaxHealth) +
                          RunProgress.Session.MaxHealthBonus;
            health = new HealthRuntime(maximum);
        }

        private void OnEnable()
        {
            RunProgress.Session.ModifiersChanged += RefreshRunModifiers;
        }

        private void Start()
        {
            HealthChanged?.Invoke(health.Current, health.Maximum);
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return;
            }

            bool spaceHeld = keyboard.spaceKey.isPressed;
            bool rollHeld = keyboard.kKey.isPressed;
            bool attackHeld = keyboard.jKey.isPressed;
            bool skillHeld = keyboard.lKey.isPressed;
            bool pauseHeld = keyboard.escapeKey.isPressed;
            bool spacePressed = spaceHeld && !previousSpace;
            bool spaceReleased = !spaceHeld && previousSpace;
            bool rollPressed = rollHeld && !previousRoll;
            bool attackPressed = attackHeld && !previousAttack;
            bool skillPressed = skillHeld && !previousSkill;
            bool pausePressed = pauseHeld && !previousPause;
            previousSpace = spaceHeld;
            previousRoll = rollHeld;
            previousAttack = attackHeld;
            previousSkill = skillHeld;
            previousPause = pauseHeld;

            if (pausePressed)
            {
                TogglePause();
            }

            if (paused)
            {
                return;
            }

            float deltaTime = Time.deltaTime;
            TickRuntime(deltaTime);

            if (!IsAlive)
            {
                if (!restarting &&
                    (keyboard.rKey.wasPressedThisFrame ||
                     keyboard.enterKey.wasPressedThisFrame))
                {
                    Time.timeScale = 1f;
                    restarting = true;
                    StartCoroutine(RestartCurrentScene());
                }

                return;
            }

            moveAxis = (keyboard.dKey.isPressed ? 1f : 0f) -
                       (keyboard.aKey.isPressed ? 1f : 0f);
            if (Mathf.Abs(moveAxis) > 0.01f && !rollActive && !skillActive)
            {
                facing = moveAxis > 0f ? 1 : -1;
                spriteRenderer.flipX = facing < 0;
            }

            if (spacePressed)
            {
                if (keyboard.sKey.isPressed && grounded)
                {
                    StartCoroutine(DropThroughOneWay());
                }
                else
                {
                    jumpBufferRemaining = playerConfig == null ? 0.14f : playerConfig.JumpBufferTime;
                }
            }

            if (spaceReleased && body.velocity.y > 0f)
            {
                float cut = playerConfig == null ? 0.48f : playerConfig.VariableJumpCut;
                body.velocity = new Vector2(body.velocity.x, body.velocity.y * Mathf.Clamp01(cut));
            }

            if (rollPressed)
            {
                TryRoll();
            }

            if (attackPressed)
            {
                TryAttack();
            }

            if (skillPressed)
            {
                TryAshSlash();
            }

            UpdateVisualState();
        }

        private IEnumerator RestartCurrentScene()
        {
            string sceneName = SceneManager.GetActiveScene().name;
            if (HotUpdateRuntime.AssetService.IsInitialized)
            {
                string error = string.Empty;
                yield return HotUpdateRuntime.LoadSceneAsync(
                    sceneName,
                    () => { },
                    value => error = value);
                if (!string.IsNullOrEmpty(error))
                {
                    restarting = false;
                    Debug.LogError(error);
                }

                yield break;
            }

            SceneManager.LoadScene(sceneName);
        }

        private void FixedUpdate()
        {
            if (paused || !IsAlive || playerConfig == null)
            {
                return;
            }

            grounded = CheckGrounded();
            if (grounded)
            {
                coyoteRemaining = playerConfig.CoyoteTime;
            }

            if (jumpBufferRemaining > 0f && coyoteRemaining > 0f && !rollActive && !skillActive)
            {
                body.velocity = new Vector2(body.velocity.x, playerConfig.JumpVelocity);
                jumpBufferRemaining = 0f;
                coyoteRemaining = 0f;
                grounded = false;
            }

            if (rollActive)
            {
                body.velocity = new Vector2(facing * playerConfig.RollSpeed, body.velocity.y);
                return;
            }

            if (skillActive)
            {
                float speed = skillConfig == null || skillConfig.Duration <= 0f
                    ? playerConfig.RollSpeed
                    : skillConfig.DashDistance / skillConfig.Duration;
                body.velocity = new Vector2(facing * speed, 0f);
                return;
            }

            float target = moveAxis * playerConfig.MaxMoveSpeed;
            float rate = Mathf.Abs(target) > 0.01f
                ? playerConfig.Acceleration
                : playerConfig.Deceleration;
            body.velocity = new Vector2(
                Mathf.MoveTowards(body.velocity.x, target, rate * Time.fixedDeltaTime),
                body.velocity.y);
        }

        public bool TakeDamage(DamageRequest request)
        {
            if (!IsAlive || IsInvulnerable)
            {
                return false;
            }

            int applied = health.ApplyDamage(request.Amount);
            if (applied <= 0)
            {
                return false;
            }

            HealthChanged?.Invoke(health.Current, health.Maximum);
            rollActive = false;
            skillActive = false;
            body.velocity = request.Knockback;

            if (!health.IsAlive)
            {
                VisualState = CharacterVisualState.Death;
                stateRemaining = float.PositiveInfinity;
                Died?.Invoke();
            }
            else
            {
                invulnerabilityRemaining = playerConfig == null ? 0.8f : playerConfig.HurtInvulnerability;
                stateRemaining = 0.25f;
                VisualState = CharacterVisualState.Hurt;
                StartCoroutine(DamageFlash());
            }

            return true;
        }

        private void TickRuntime(float deltaTime)
        {
            attackCooldown.Tick(deltaTime);
            rollCooldown.Tick(deltaTime);
            skillCooldown.Tick(deltaTime);
            invulnerabilityRemaining = Mathf.Max(0f, invulnerabilityRemaining - deltaTime);
            coyoteRemaining = Mathf.Max(0f, coyoteRemaining - deltaTime);
            jumpBufferRemaining = Mathf.Max(0f, jumpBufferRemaining - deltaTime);
            comboRemaining = Mathf.Max(0f, comboRemaining - deltaTime);
            stateRemaining = Mathf.Max(0f, stateRemaining - deltaTime);

            if (comboRemaining <= 0f)
            {
                comboStep = 0;
            }

            if (rollActive && stateRemaining <= 0f)
            {
                rollActive = false;
            }

            if (skillActive && stateRemaining <= 0f)
            {
                skillActive = false;
            }
        }

        private bool CheckGrounded()
        {
            Bounds bounds = bodyCollider.bounds;
            Vector2 center = new Vector2(bounds.center.x, bounds.min.y - 0.055f);
            Vector2 size = new Vector2(Mathf.Max(0.2f, bounds.size.x * 0.7f), 0.08f);
            Collider2D[] hits = Physics2D.OverlapBoxAll(center, size, 0f, groundMask);
            for (int index = 0; index < hits.Length; index++)
            {
                if (hits[index] != null && hits[index] != bodyCollider && !hits[index].isTrigger)
                {
                    return true;
                }
            }

            return false;
        }

        private void TryRoll()
        {
            if (playerConfig == null || rollActive || skillActive || !rollCooldown.TryStart(playerConfig.RollCooldown))
            {
                return;
            }

            rollActive = true;
            stateRemaining = playerConfig.RollDuration;
            invulnerabilityRemaining = Mathf.Max(invulnerabilityRemaining, EffectiveRollInvulnerability);
            VisualState = CharacterVisualState.Roll;
        }

        private void TryAttack()
        {
            AttackDefinition definition = attackConfig?.GetStep(comboStep);
            if (definition == null || rollActive || skillActive || !attackCooldown.TryStart(definition.Cooldown))
            {
                return;
            }

            comboStep = comboRemaining > 0f ? (comboStep + 1) % attackConfig.Attacks.Count : 0;
            definition = attackConfig.GetStep(comboStep);
            comboRemaining = attackConfig.ComboResetWindow;
            stateRemaining = Mathf.Max(0.15f, definition.ActiveTime + 0.12f);
            VisualState = comboStep % 2 == 0
                ? CharacterVisualState.Attack1
                : CharacterVisualState.Attack2;
            ApplyMeleeDamage(
                CalculateRunAdjustedAttackDamage(definition.Damage, UnityEngine.Random.value),
                definition.Range,
                definition.Knockback);
        }

        private void TryAshSlash()
        {
            if (skillConfig == null || rollActive || skillActive ||
                !skillCooldown.TryStart(skillConfig.Cooldown * EffectiveSkillCooldownMultiplier))
            {
                return;
            }

            skillActive = true;
            stateRemaining = skillConfig.Duration;
            invulnerabilityRemaining = Mathf.Max(invulnerabilityRemaining, skillConfig.Duration);
            VisualState = CharacterVisualState.Skill;
            ApplyMeleeDamage(
                skillConfig.Damage,
                skillConfig.Range,
                new Vector2(7f, 2.5f));
            StartCoroutine(SpawnAfterimages());
        }

        private void ApplyMeleeDamage(int damage, float range, Vector2 knockback)
        {
            Vector2 origin = attackOrigin.position;
            origin.x += facing * range * 0.5f;
            Collider2D[] hits = Physics2D.OverlapBoxAll(
                origin,
                new Vector2(Mathf.Max(0.4f, range), 1.25f),
                0f);
            HashSet<IDamageable> damaged = new HashSet<IDamageable>();
            foreach (Collider2D hit in hits)
            {
                if (hit == null || hit == bodyCollider)
                {
                    continue;
                }

                MonoBehaviour[] behaviours = hit.GetComponentsInParent<MonoBehaviour>();
                for (int index = 0; index < behaviours.Length; index++)
                {
                    if (behaviours[index] is IDamageable damageable &&
                        !ReferenceEquals(damageable, this) &&
                        damaged.Add(damageable))
                    {
                        Vector2 directedKnockback =
                            new Vector2(Mathf.Abs(knockback.x) * facing, knockback.y);
                        damageable.TakeDamage(new DamageRequest(damage, hit.bounds.center, directedKnockback, this));
                        break;
                    }
                }
            }
        }

        private IEnumerator DropThroughOneWay()
        {
            Bounds bounds = bodyCollider.bounds;
            Collider2D[] hits = Physics2D.OverlapBoxAll(
                new Vector2(bounds.center.x, bounds.min.y - 0.08f),
                new Vector2(bounds.size.x * 0.8f, 0.2f),
                0f,
                groundMask);
            List<Collider2D> ignored = new List<Collider2D>();
            foreach (Collider2D hit in hits)
            {
                if (hit != null && hit.GetComponent<PlatformEffector2D>() != null)
                {
                    Physics2D.IgnoreCollision(bodyCollider, hit, true);
                    ignored.Add(hit);
                }
            }

            body.velocity = new Vector2(body.velocity.x, -2f);
            yield return new WaitForSeconds(0.35f);
            foreach (Collider2D hit in ignored)
            {
                if (hit != null)
                {
                    Physics2D.IgnoreCollision(bodyCollider, hit, false);
                }
            }
        }

        private IEnumerator SpawnAfterimages()
        {
            for (int index = 0; index < 4; index++)
            {
                GameObject ghost = new GameObject("AshSlashAfterimage");
                ghost.transform.position = transform.position;
                ghost.transform.localScale = transform.lossyScale;
                SpriteRenderer renderer = ghost.AddComponent<SpriteRenderer>();
                renderer.sprite = spriteRenderer.sprite;
                renderer.flipX = spriteRenderer.flipX;
                renderer.sortingOrder = spriteRenderer.sortingOrder - 1;
                renderer.color = new Color(0.35f, 0.85f, 1f, 0.55f);
                ghost.AddComponent<AfterimageFade>();
                yield return new WaitForSeconds(0.04f);
            }
        }

        private IEnumerator DamageFlash()
        {
            for (int index = 0; index < 4 && IsAlive; index++)
            {
                spriteRenderer.color = index % 2 == 0
                    ? new Color(1f, 0.35f, 0.35f, 0.45f)
                    : Color.white;
                yield return new WaitForSeconds(0.09f);
            }

            spriteRenderer.color = Color.white;
        }

        private void UpdateVisualState()
        {
            if (!IsAlive || rollActive || skillActive || stateRemaining > 0f)
            {
                return;
            }

            if (!grounded)
            {
                VisualState = body.velocity.y > 0.1f
                    ? CharacterVisualState.Jump
                    : CharacterVisualState.Fall;
            }
            else
            {
                VisualState = Mathf.Abs(body.velocity.x) > 0.15f
                    ? CharacterVisualState.Run
                    : CharacterVisualState.Idle;
            }
        }

        private void TogglePause()
        {
            paused = !paused;
            Time.timeScale = paused ? 0f : 1f;
            PauseChanged?.Invoke(paused);
        }

        private void OnDisable()
        {
            RunProgress.Session.ModifiersChanged -= RefreshRunModifiers;
            if (paused)
            {
                Time.timeScale = 1f;
            }
        }

        public int CalculateRunAdjustedAttackDamage(int baseDamage, float normalizedCriticalRoll)
        {
            int damage = DamageCalculator.Calculate(baseDamage, EffectiveAttackMultiplier);
            return normalizedCriticalRoll < RunProgress.Session.CriticalChance
                ? DamageCalculator.Calculate(damage, 2f)
                : damage;
        }

        public void RefreshRunModifiers()
        {
            if (health == null)
            {
                return;
            }

            int baseMaximum = playerConfig == null ? 100 : playerConfig.MaxHealth;
            health.SetMaximum(baseMaximum + RunProgress.Session.MaxHealthBonus, true);
            HealthChanged?.Invoke(health.Current, health.Maximum);
        }

        private sealed class AfterimageFade : MonoBehaviour
        {
            private SpriteRenderer target;
            private Tween fadeTween;

            private void Awake()
            {
                target = GetComponent<SpriteRenderer>();
            }

            private void Start()
            {
                fadeTween = DOTween.To(
                        () => target.color.a,
                        alpha =>
                        {
                            Color color = target.color;
                            color.a = alpha;
                            target.color = color;
                        },
                        0f,
                        0.28f)
                    .SetEase(Ease.OutQuad)
                    .SetTarget(this)
                    .OnComplete(() => Destroy(gameObject));
            }

            private void OnDisable()
            {
                if (fadeTween != null && fadeTween.IsActive())
                {
                    fadeTween.Kill(false);
                }

                fadeTween = null;
            }
        }
    }
}

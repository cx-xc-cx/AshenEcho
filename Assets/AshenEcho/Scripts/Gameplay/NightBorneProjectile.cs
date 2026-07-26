using AshenEcho.Core;
using UnityEngine;

namespace AshenEcho.Gameplay
{
    [RequireComponent(typeof(Collider2D), typeof(SpriteRenderer))]
    public sealed class NightBorneProjectile : MonoBehaviour
    {
        private Vector2 velocity;
        private int damage;
        private float lifetime;
        private NightBorneBossController owner;

        public void Configure(
            NightBorneBossController configuredOwner,
            Vector2 direction,
            float speed,
            int configuredDamage,
            float configuredLifetime = 4f)
        {
            owner = configuredOwner;
            velocity = direction.normalized * Mathf.Max(0f, speed);
            damage = Mathf.Max(0, configuredDamage);
            lifetime = Mathf.Max(0.1f, configuredLifetime);
            if (velocity.sqrMagnitude > 0.01f)
            {
                transform.right = velocity.normalized;
            }
        }

        private void Update()
        {
            transform.position += (Vector3)(velocity * Time.deltaTime);
            lifetime -= Time.deltaTime;
            if (lifetime <= 0f)
            {
                Destroy(gameObject);
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other == null || other.GetComponentInParent<NightBorneBossController>() == owner)
            {
                return;
            }

            PlayerController2D player = other.GetComponentInParent<PlayerController2D>();
            if (player == null)
            {
                if (!other.isTrigger)
                {
                    Destroy(gameObject);
                }

                return;
            }

            float direction = velocity.x >= 0f ? 1f : -1f;
            player.TakeDamage(new DamageRequest(
                damage,
                other.bounds.center,
                new Vector2(direction * 5f, 1.5f),
                owner));
            Destroy(gameObject);
        }
    }
}

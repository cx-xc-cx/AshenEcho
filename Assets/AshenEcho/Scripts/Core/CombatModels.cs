using System;
using System.Collections.Generic;
using UnityEngine;

namespace AshenEcho.Core
{
    public readonly struct DamageRequest
    {
        public DamageRequest(int amount, Vector2 point, Vector2 knockback, object source = null)
        {
            Amount = Mathf.Max(0, amount);
            Point = point;
            Knockback = knockback;
            Source = source;
        }

        public int Amount { get; }
        public Vector2 Point { get; }
        public Vector2 Knockback { get; }
        public object Source { get; }
    }

    public interface IDamageable
    {
        bool IsAlive { get; }
        bool TakeDamage(DamageRequest request);
    }

    public static class DamageCalculator
    {
        public static int Calculate(int baseDamage, float multiplier)
        {
            return Mathf.Max(0, Mathf.RoundToInt(Mathf.Max(0, baseDamage) * Mathf.Max(0f, multiplier)));
        }
    }

    public sealed class HealthRuntime
    {
        public HealthRuntime(int maximum)
        {
            Maximum = Mathf.Max(1, maximum);
            Current = Maximum;
        }

        public int Maximum { get; private set; }
        public int Current { get; private set; }
        public bool IsAlive => Current > 0;

        public int ApplyDamage(int amount)
        {
            int previous = Current;
            Current = Mathf.Max(0, Current - Mathf.Max(0, amount));
            return previous - Current;
        }

        public void Restore()
        {
            Current = Maximum;
        }

        public void SetMaximum(int maximum, bool healIncrease)
        {
            int next = Mathf.Max(1, maximum);
            int increase = Mathf.Max(0, next - Maximum);
            Maximum = next;
            Current = healIncrease
                ? Mathf.Min(Maximum, Current + increase)
                : Mathf.Min(Current, Maximum);
        }
    }

    public sealed class CooldownRuntime
    {
        public float Remaining { get; private set; }
        public bool IsReady => Remaining <= 0f;

        public bool TryStart(float duration)
        {
            if (!IsReady)
            {
                return false;
            }

            Remaining = Mathf.Max(0f, duration);
            return true;
        }

        public void Tick(float deltaTime)
        {
            Remaining = Mathf.Max(0f, Remaining - Mathf.Max(0f, deltaTime));
        }

        public void Reset()
        {
            Remaining = 0f;
        }
    }

    public static class WeightedRewardSelector
    {
        public static int SelectIndex(IReadOnlyList<float> weights, float normalizedRoll)
        {
            if (weights == null || weights.Count == 0)
            {
                return -1;
            }

            float total = 0f;
            for (int index = 0; index < weights.Count; index++)
            {
                total += Mathf.Max(0f, weights[index]);
            }

            if (total <= 0f)
            {
                return -1;
            }

            float target = Mathf.Clamp01(normalizedRoll) * total;
            float accumulated = 0f;
            for (int index = 0; index < weights.Count; index++)
            {
                accumulated += Mathf.Max(0f, weights[index]);
                if (target < accumulated || index == weights.Count - 1)
                {
                    return index;
                }
            }

            return weights.Count - 1;
        }
    }
}

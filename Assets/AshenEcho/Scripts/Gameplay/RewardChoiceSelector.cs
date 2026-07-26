using System;
using System.Collections.Generic;
using System.Linq;
using AshenEcho.Config;
using AshenEcho.Core;

namespace AshenEcho.Gameplay
{
    public static class RewardChoiceSelector
    {
        public static IReadOnlyList<RewardEntry> Select(
            RewardConfig config,
            string roomId,
            int count = 3)
        {
            if (config == null || config.Rewards == null || count <= 0)
            {
                return Array.Empty<RewardEntry>();
            }

            List<RewardEntry> remaining = config.Rewards
                .Where(entry => entry != null && entry.Weight > 0f)
                .ToList();
            List<RewardEntry> result = new List<RewardEntry>();
            Random random = new Random(unchecked(config.FixedSeed + StableHash(roomId)));
            while (remaining.Count > 0 && result.Count < count)
            {
                List<float> weights = remaining.Select(entry => entry.Weight).ToList();
                int selectedIndex = WeightedRewardSelector.SelectIndex(
                    weights,
                    (float)random.NextDouble());
                if (selectedIndex < 0)
                {
                    break;
                }

                result.Add(remaining[selectedIndex]);
                remaining.RemoveAt(selectedIndex);
            }

            return result;
        }

        private static int StableHash(string value)
        {
            unchecked
            {
                int hash = 17;
                foreach (char character in value ?? string.Empty)
                {
                    hash = hash * 31 + character;
                }

                return hash;
            }
        }
    }
}

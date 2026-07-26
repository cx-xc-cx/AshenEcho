using System;
using System.Collections.Generic;
using System.Linq;

namespace AshenEcho.Config
{
    public static class ConfigValidator
    {
        public static IReadOnlyList<string> Validate(ConfigCatalog catalog)
        {
            List<string> errors = new List<string>();
            if (catalog == null)
            {
                errors.Add("ConfigCatalog is null.");
                return errors;
            }

            StableConfig[] entries = catalog.Entries == null
                ? Array.Empty<StableConfig>()
                : catalog.Entries.ToArray();

            if (entries.Any(item => item == null))
            {
                errors.Add("ConfigCatalog contains a null entry.");
            }

            foreach (IGrouping<string, StableConfig> group in entries
                         .Where(item => item != null)
                         .GroupBy(item => item.StableId ?? string.Empty))
            {
                if (string.IsNullOrWhiteSpace(group.Key))
                {
                    errors.Add("A config has an empty stable ID.");
                }
                else if (group.Count() > 1)
                {
                    errors.Add($"Duplicate stable ID: {group.Key}");
                }
            }

            foreach (AttackConfig attackConfig in entries.OfType<AttackConfig>())
            {
                if (attackConfig.Attacks == null || attackConfig.Attacks.Count < 2)
                {
                    errors.Add($"{attackConfig.StableId}: requires at least two attack definitions.");
                    continue;
                }

                if (attackConfig.Attacks.Any(attack =>
                        attack == null ||
                        string.IsNullOrWhiteSpace(attack.StableId) ||
                        attack.Damage < 0 ||
                        attack.Range < 0f ||
                        attack.Cooldown < 0f))
                {
                    errors.Add($"{attackConfig.StableId}: contains an invalid attack definition.");
                }
            }

            foreach (RoomConfig room in entries.OfType<RoomConfig>())
            {
                if (string.IsNullOrWhiteSpace(room.SceneName))
                {
                    errors.Add($"{room.StableId}: scene address is empty.");
                }
            }

            foreach (RewardConfig rewardConfig in entries.OfType<RewardConfig>())
            {
                RewardEntry[] rewards = rewardConfig.Rewards == null
                    ? Array.Empty<RewardEntry>()
                    : rewardConfig.Rewards.ToArray();
                if (rewards.Length < 3)
                {
                    errors.Add($"{rewardConfig.StableId}: requires at least three reward entries.");
                    continue;
                }

                if (rewards.Any(reward =>
                        reward == null ||
                        string.IsNullOrWhiteSpace(reward.RewardId) ||
                        string.IsNullOrWhiteSpace(reward.DisplayName) ||
                        string.IsNullOrWhiteSpace(reward.Description) ||
                        reward.Amount <= 0f ||
                        reward.Weight <= 0f))
                {
                    errors.Add($"{rewardConfig.StableId}: contains an invalid reward entry.");
                }

                if (rewards
                    .Where(reward => reward != null)
                    .GroupBy(reward => reward.RewardId)
                    .Any(group => group.Count() > 1))
                {
                    errors.Add($"{rewardConfig.StableId}: contains duplicate reward IDs.");
                }
            }

            return errors;
        }
    }
}

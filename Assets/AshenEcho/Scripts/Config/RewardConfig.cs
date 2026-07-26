using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace AshenEcho.Config
{
    [CreateAssetMenu(menuName = "Ashen Echo/Config/Rewards")]
    public sealed class RewardConfig : StableConfig
    {
        [SerializeField] private List<RewardEntry> rewards = new List<RewardEntry>();
        [SerializeField] private int fixedSeed = 20260726;
        public IReadOnlyList<RewardEntry> Rewards => rewards;
        public int FixedSeed => fixedSeed;

        public void Configure(IEnumerable<RewardEntry> entries, int seed)
        {
            rewards = entries == null ? new List<RewardEntry>() : entries.ToList();
            fixedSeed = seed;
        }

        public void Configure(IEnumerable<RewardEntry> entries)
        {
            Configure(entries, fixedSeed);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace AshenEcho.Config
{
    [CreateAssetMenu(menuName = "Ashen Echo/Config/Catalog")]
    public sealed class ConfigCatalog : ScriptableObject
    {
        [SerializeField] private List<StableConfig> entries = new List<StableConfig>();
        public IReadOnlyList<StableConfig> Entries => entries;

        public void Configure(IEnumerable<StableConfig> configs)
        {
            entries = configs == null
                ? new List<StableConfig>()
                : configs.Where(item => item != null).ToList();
        }

        public bool TryGet<T>(string stableId, out T config) where T : StableConfig
        {
            config = entries.OfType<T>().FirstOrDefault(item =>
                string.Equals(item.StableId, stableId, StringComparison.Ordinal));
            return config != null;
        }

        public bool AddIfMissing(StableConfig config)
        {
            if (config == null ||
                entries.Any(item => item != null &&
                    string.Equals(item.StableId, config.StableId, StringComparison.Ordinal)))
            {
                return false;
            }

            entries.Add(config);
            return true;
        }
    }
}

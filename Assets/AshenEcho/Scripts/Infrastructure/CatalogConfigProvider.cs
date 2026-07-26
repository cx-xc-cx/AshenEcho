using System;
using AshenEcho.Config;

namespace AshenEcho.Infrastructure
{
    public sealed class CatalogConfigProvider : IConfigProvider
    {
        private readonly ConfigCatalog catalog;

        public CatalogConfigProvider(ConfigCatalog catalog)
        {
            this.catalog = catalog;
        }

        public T Get<T>(string stableId) where T : StableConfig
        {
            if (!TryGet(stableId, out T config))
            {
                throw new InvalidOperationException(
                    $"Config '{stableId}' ({typeof(T).Name}) was not found in the catalog.");
            }

            return config;
        }

        public bool TryGet<T>(string stableId, out T config) where T : StableConfig
        {
            if (catalog == null)
            {
                config = null;
                return false;
            }

            return catalog.TryGet(stableId, out config);
        }
    }
}

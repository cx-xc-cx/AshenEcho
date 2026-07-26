using System;
using System.Collections;
using AshenEcho.Config;

namespace AshenEcho.Infrastructure
{
    public static class HotUpdateRuntime
    {
        private static IAssetService assetService;
        private static IAssetLease<ConfigCatalog> catalogLease;

        public static IAssetService AssetService =>
            assetService ?? (assetService = new YooAssetService());
        public static IConfigProvider ConfigProvider { get; private set; }
        public static ConfigCatalog Catalog => catalogLease?.Asset;

        public static IEnumerator InitializeAsync(
            AssetServiceSettings settings,
            Action<AssetUpdateStatus> onStatus,
            Action<string> onFailed)
        {
            ConfigProvider = null;
            catalogLease?.Dispose();
            catalogLease = null;
            string error = string.Empty;
            yield return AssetService.InitializeAsync(
                settings,
                onStatus,
                value => error = value);
            if (!string.IsNullOrEmpty(error))
            {
                onFailed?.Invoke(error);
                yield break;
            }

            onStatus?.Invoke(new AssetUpdateStatus(
                AssetUpdateStage.LoadingCatalog,
                "正在加载热更新配置",
                0.92f));
            yield return AssetService.LoadAssetAsync<ConfigCatalog>(
                settings.CatalogLocation,
                lease => catalogLease = lease,
                value => error = value);
            if (!string.IsNullOrEmpty(error) || catalogLease?.Asset == null)
            {
                onFailed?.Invoke(string.IsNullOrEmpty(error)
                    ? "ConfigCatalog 加载结果为空。"
                    : error);
                yield break;
            }

            ConfigProvider = new CatalogConfigProvider(catalogLease.Asset);
            onStatus?.Invoke(new AssetUpdateStatus(
                AssetUpdateStage.Ready,
                $"配置已加载 · {AssetService.PackageVersion}",
                1f));
        }

        public static IEnumerator LoadSceneAsync(
            string location,
            Action onLoaded,
            Action<string> onFailed)
        {
            return AssetService.LoadSceneAsync(location, onLoaded, onFailed);
        }

        public static void Reset()
        {
            ConfigProvider = null;
            catalogLease?.Dispose();
            catalogLease = null;
            assetService?.ReleaseAll();
            assetService = null;
        }
    }
}

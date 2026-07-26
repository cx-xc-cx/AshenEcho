using System;
using UnityEngine;

namespace AshenEcho.Infrastructure
{
    [CreateAssetMenu(menuName = "Ashen Echo/Infrastructure/Asset Service Settings")]
    public sealed class AssetServiceSettings : ScriptableObject
    {
        [SerializeField] private string packageName = "AshenEchoMain";
        [SerializeField] private string catalogLocation = "ConfigCatalog";
        [SerializeField] private string startupSceneLocation = "Title";
        [SerializeField] private AssetServiceMode editorMode = AssetServiceMode.EditorSimulate;
        [SerializeField] private AssetServiceMode playerMode = AssetServiceMode.Host;
        [SerializeField] private string remoteMainUrl = "http://127.0.0.1:8088";
        [SerializeField] private string remoteFallbackUrl = "http://127.0.0.1:8088";
        [SerializeField, Min(1)] private int downloadConcurrency = 8;
        [SerializeField, Min(0)] private int downloadRetryCount = 2;
        [SerializeField, Min(1)] private int requestTimeoutSeconds = 15;

        public string PackageName => packageName;
        public string CatalogLocation => catalogLocation;
        public string StartupSceneLocation => startupSceneLocation;
        public AssetServiceMode EditorMode => editorMode;
        public AssetServiceMode PlayerMode => playerMode;
        public string RemoteMainUrl => remoteMainUrl;
        public string RemoteFallbackUrl => remoteFallbackUrl;
        public int DownloadConcurrency => downloadConcurrency;
        public int DownloadRetryCount => downloadRetryCount;
        public int RequestTimeoutSeconds => requestTimeoutSeconds;

        public AssetServiceMode ResolveMode()
        {
            string overrideValue = CommandLineValue("-ashenEchoAssetMode=");
            if (Enum.TryParse(overrideValue, true, out AssetServiceMode overrideMode))
            {
                return overrideMode;
            }

#if UNITY_EDITOR
            return editorMode;
#else
            return playerMode;
#endif
        }

        public string ResolveRemoteMainUrl()
        {
            string value = CommandLineValue("-ashenEchoRemoteMain=");
            return string.IsNullOrWhiteSpace(value) ? remoteMainUrl : value;
        }

        public string ResolveRemoteFallbackUrl()
        {
            string value = CommandLineValue("-ashenEchoRemoteFallback=");
            return string.IsNullOrWhiteSpace(value) ? remoteFallbackUrl : value;
        }

        public void Configure(
            string configuredPackageName,
            string configuredCatalogLocation,
            string configuredStartupScene,
            AssetServiceMode configuredEditorMode,
            AssetServiceMode configuredPlayerMode,
            string configuredRemoteMain,
            string configuredRemoteFallback,
            int configuredConcurrency,
            int configuredRetryCount,
            int configuredTimeout)
        {
            packageName = configuredPackageName;
            catalogLocation = configuredCatalogLocation;
            startupSceneLocation = configuredStartupScene;
            editorMode = configuredEditorMode;
            playerMode = configuredPlayerMode;
            remoteMainUrl = configuredRemoteMain;
            remoteFallbackUrl = configuredRemoteFallback;
            downloadConcurrency = Mathf.Max(1, configuredConcurrency);
            downloadRetryCount = Mathf.Max(0, configuredRetryCount);
            requestTimeoutSeconds = Mathf.Max(1, configuredTimeout);
        }

        public static string CommandLineValue(string prefix)
        {
            string[] arguments = Environment.GetCommandLineArgs();
            for (int index = 0; index < arguments.Length; index++)
            {
                if (arguments[index].StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                {
                    return arguments[index].Substring(prefix.Length).Trim('"');
                }
            }

            return string.Empty;
        }

        public static bool HasCommandLineFlag(string flag)
        {
            return Array.Exists(
                Environment.GetCommandLineArgs(),
                argument => string.Equals(argument, flag, StringComparison.OrdinalIgnoreCase));
        }
    }
}

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using YooAsset;

namespace AshenEcho.Infrastructure
{
    public sealed class YooAssetService : IAssetService
    {
        private readonly List<IDisposable> retainedHandles = new List<IDisposable>();
        private ResourcePackage package;
        private SceneHandle retainedScene;

        public bool IsInitialized { get; private set; }
        public string PackageVersion { get; private set; } = string.Empty;
        public int ActiveHandleCount => retainedHandles.Count + (retainedScene == null ? 0 : 1);

        public IEnumerator InitializeAsync(
            AssetServiceSettings settings,
            Action<AssetUpdateStatus> onStatus,
            Action<string> onFailed)
        {
            if (settings == null)
            {
                Fail("资源服务配置缺失。", onStatus, onFailed);
                yield break;
            }

            IsInitialized = false;
            PackageVersion = string.Empty;
            ReleaseAll();
            if (YooAssets.Initialized)
            {
                YooAssets.Destroy();
                yield return null;
            }

            YooAssets.Initialize();
            package = YooAssets.CreatePackage(settings.PackageName);
            YooAssets.SetDefaultPackage(package);
            AssetServiceMode mode = settings.ResolveMode();
            onStatus?.Invoke(new AssetUpdateStatus(
                AssetUpdateStage.Initializing,
                $"正在初始化资源包 · {ModeLabel(mode)}",
                0.05f));

            InitializationOperation initialization = CreateInitialization(
                mode,
                settings,
                onStatus,
                onFailed);
            if (initialization == null)
            {
                yield break;
            }

            yield return initialization;
            if (initialization.Status != EOperationStatus.Succeed)
            {
                Fail($"资源包初始化失败：{initialization.Error}", onStatus, onFailed);
                yield break;
            }

            onStatus?.Invoke(new AssetUpdateStatus(
                AssetUpdateStage.RequestingVersion,
                "正在获取资源版本",
                0.15f));
            RequestPackageVersionOperation versionOperation =
                package.RequestPackageVersionAsync(false, settings.RequestTimeoutSeconds);
            yield return versionOperation;
            if (versionOperation.Status != EOperationStatus.Succeed)
            {
                Fail($"获取资源版本失败：{versionOperation.Error}", onStatus, onFailed);
                yield break;
            }

            PackageVersion = versionOperation.PackageVersion;
            onStatus?.Invoke(new AssetUpdateStatus(
                AssetUpdateStage.UpdatingManifest,
                $"正在更新资源清单 · {PackageVersion}",
                0.28f));
            UpdatePackageManifestOperation manifestOperation =
                package.UpdatePackageManifestAsync(
                    PackageVersion,
                    settings.RequestTimeoutSeconds);
            yield return manifestOperation;
            if (manifestOperation.Status != EOperationStatus.Succeed)
            {
                Fail($"更新资源清单失败：{manifestOperation.Error}", onStatus, onFailed);
                yield break;
            }

            onStatus?.Invoke(new AssetUpdateStatus(
                AssetUpdateStage.CheckingDownloads,
                "正在检查更新文件",
                0.38f));
            ResourceDownloaderOperation downloader = package.CreateResourceDownloader(
                settings.DownloadConcurrency,
                settings.DownloadRetryCount);
            int totalFiles = downloader.TotalDownloadCount;
            long totalBytes = downloader.TotalDownloadBytes;
            if (totalFiles > 0)
            {
                onStatus?.Invoke(new AssetUpdateStatus(
                    AssetUpdateStage.Downloading,
                    $"正在下载 {totalFiles} 个更新文件",
                    0f,
                    0,
                    totalFiles,
                    0,
                    totalBytes));
                string downloadError = string.Empty;
                downloader.DownloadUpdateCallback = data =>
                    onStatus?.Invoke(new AssetUpdateStatus(
                        AssetUpdateStage.Downloading,
                        $"正在下载资源 · {data.CurrentDownloadCount}/{data.TotalDownloadCount}",
                        data.Progress,
                        data.CurrentDownloadCount,
                        data.TotalDownloadCount,
                        data.CurrentDownloadBytes,
                        data.TotalDownloadBytes));
                downloader.DownloadErrorCallback = data =>
                    downloadError = $"{data.FileName}：{data.ErrorInfo}";
                downloader.BeginDownload();
                yield return downloader;
                if (downloader.Status != EOperationStatus.Succeed)
                {
                    string detail = string.IsNullOrWhiteSpace(downloadError)
                        ? downloader.Error
                        : downloadError;
                    Fail($"资源下载失败：{detail}", onStatus, onFailed);
                    yield break;
                }
            }

            IsInitialized = true;
            onStatus?.Invoke(new AssetUpdateStatus(
                AssetUpdateStage.Ready,
                $"资源已就绪 · {PackageVersion}",
                1f,
                totalFiles,
                totalFiles,
                totalBytes,
                totalBytes));
        }

        public IEnumerator LoadAssetAsync<T>(
            string location,
            Action<IAssetLease<T>> onLoaded,
            Action<string> onFailed)
            where T : UnityEngine.Object
        {
            if (!IsInitialized || package == null)
            {
                onFailed?.Invoke("资源服务尚未初始化。");
                yield break;
            }

            AssetHandle handle = package.LoadAssetAsync<T>(location);
            yield return handle;
            if (handle.Status != EOperationStatus.Succeed)
            {
                string error = handle.LastError;
                handle.Release();
                onFailed?.Invoke($"加载资源 {location} 失败：{error}");
                yield break;
            }

            YooAssetLease<T> lease = new YooAssetLease<T>(handle, null);
            lease.SetReleaseCallback(() => retainedHandles.Remove(lease));
            retainedHandles.Add(lease);
            onLoaded?.Invoke(lease);
        }

        public IEnumerator LoadSceneAsync(
            string location,
            Action onLoaded,
            Action<string> onFailed)
        {
            if (!IsInitialized || package == null)
            {
                onFailed?.Invoke("资源服务尚未初始化。");
                yield break;
            }

            SceneHandle next = package.LoadSceneAsync(location, LoadSceneMode.Single);
            yield return next;
            if (next.Status != EOperationStatus.Succeed)
            {
                string error = next.LastError;
                next.Release();
                onFailed?.Invoke($"加载场景 {location} 失败：{error}");
                yield break;
            }

            retainedScene?.Release();
            retainedScene = next;
            onLoaded?.Invoke();
        }

        public void ReleaseAll()
        {
            for (int index = retainedHandles.Count - 1; index >= 0; index--)
            {
                retainedHandles[index]?.Dispose();
            }

            retainedHandles.Clear();
            retainedScene?.Release();
            retainedScene = null;
        }

        private InitializationOperation CreateInitialization(
            AssetServiceMode mode,
            AssetServiceSettings settings,
            Action<AssetUpdateStatus> onStatus,
            Action<string> onFailed)
        {
            if (mode == AssetServiceMode.EditorSimulate)
            {
#if UNITY_EDITOR
                PackageInvokeBuildResult simulation =
                    EditorSimulateModeHelper.SimulateBuild(settings.PackageName);
                EditorSimulateModeParameters parameters = new EditorSimulateModeParameters
                {
                    EditorFileSystemParameters =
                        FileSystemParameters.CreateDefaultEditorFileSystemParameters(
                            simulation.PackageRootDirectory)
                };
                return package.InitializeAsync(parameters);
#else
                Fail("EditorSimulate 模式只能在 Unity 编辑器中运行。", onStatus, onFailed);
                return null;
#endif
            }

            if (mode == AssetServiceMode.Offline)
            {
                OfflinePlayModeParameters parameters = new OfflinePlayModeParameters
                {
                    BuildinFileSystemParameters =
                        FileSystemParameters.CreateDefaultBuildinFileSystemParameters()
                };
                return package.InitializeAsync(parameters);
            }

            RemoteServices remote = new RemoteServices(
                settings.ResolveRemoteMainUrl(),
                settings.ResolveRemoteFallbackUrl());
            HostPlayModeParameters host = new HostPlayModeParameters
            {
                BuildinFileSystemParameters =
                    FileSystemParameters.CreateDefaultBuildinFileSystemParameters(),
                CacheFileSystemParameters =
                    FileSystemParameters.CreateDefaultCacheFileSystemParameters(remote)
            };
            return package.InitializeAsync(host);
        }

        private static void Fail(
            string error,
            Action<AssetUpdateStatus> onStatus,
            Action<string> onFailed)
        {
            onStatus?.Invoke(new AssetUpdateStatus(
                AssetUpdateStage.Failed,
                error,
                0f));
            onFailed?.Invoke(error);
        }

        private static string ModeLabel(AssetServiceMode mode)
        {
            switch (mode)
            {
                case AssetServiceMode.EditorSimulate:
                    return "编辑器模拟";
                case AssetServiceMode.Offline:
                    return "离线模式";
                default:
                    return "联机热更新";
            }
        }

        private sealed class RemoteServices : IRemoteServices
        {
            private readonly string main;
            private readonly string fallback;

            public RemoteServices(string configuredMain, string configuredFallback)
            {
                main = Normalize(configuredMain);
                fallback = Normalize(configuredFallback);
            }

            public string GetRemoteMainURL(string fileName)
            {
                return $"{main}/{fileName}";
            }

            public string GetRemoteFallbackURL(string fileName)
            {
                return $"{fallback}/{fileName}";
            }

            private static string Normalize(string value)
            {
                return string.IsNullOrWhiteSpace(value)
                    ? "http://127.0.0.1:8088"
                    : value.Trim().TrimEnd('/');
            }
        }

        private sealed class YooAssetLease<T> : IAssetLease<T>
            where T : UnityEngine.Object
        {
            private AssetHandle handle;
            private Action onReleased;

            public YooAssetLease(AssetHandle configuredHandle, Action configuredRelease)
            {
                handle = configuredHandle;
                onReleased = configuredRelease;
            }

            public T Asset => handle == null ? null : handle.GetAssetObject<T>();
            public bool IsValid => handle != null && handle.IsValid;

            public void SetReleaseCallback(Action callback)
            {
                onReleased = callback;
            }

            public void Dispose()
            {
                if (handle == null)
                {
                    return;
                }

                handle.Release();
                handle = null;
                Action callback = onReleased;
                onReleased = null;
                callback?.Invoke();
            }
        }
    }
}

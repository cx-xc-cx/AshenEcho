using System;
using System.Collections;
using UnityEngine;

namespace AshenEcho.Infrastructure
{
    public enum AssetServiceMode
    {
        EditorSimulate,
        Offline,
        Host
    }

    public enum AssetUpdateStage
    {
        None,
        Initializing,
        RequestingVersion,
        UpdatingManifest,
        CheckingDownloads,
        Downloading,
        LoadingCatalog,
        LoadingScene,
        Ready,
        Failed
    }

    public readonly struct AssetUpdateStatus
    {
        public AssetUpdateStatus(
            AssetUpdateStage stage,
            string message,
            float progress = 0f,
            int currentFiles = 0,
            int totalFiles = 0,
            long currentBytes = 0,
            long totalBytes = 0)
        {
            Stage = stage;
            Message = message ?? string.Empty;
            Progress = Mathf.Clamp01(progress);
            CurrentFiles = Mathf.Max(0, currentFiles);
            TotalFiles = Mathf.Max(0, totalFiles);
            CurrentBytes = Math.Max(0L, currentBytes);
            TotalBytes = Math.Max(0L, totalBytes);
        }

        public AssetUpdateStage Stage { get; }
        public string Message { get; }
        public float Progress { get; }
        public int CurrentFiles { get; }
        public int TotalFiles { get; }
        public long CurrentBytes { get; }
        public long TotalBytes { get; }
    }

    public interface IAssetLease<out T> : IDisposable where T : UnityEngine.Object
    {
        T Asset { get; }
        bool IsValid { get; }
    }

    public interface IAssetService
    {
        bool IsInitialized { get; }
        string PackageVersion { get; }
        int ActiveHandleCount { get; }

        IEnumerator InitializeAsync(
            AssetServiceSettings settings,
            Action<AssetUpdateStatus> onStatus,
            Action<string> onFailed);

        IEnumerator LoadAssetAsync<T>(
            string location,
            Action<IAssetLease<T>> onLoaded,
            Action<string> onFailed)
            where T : UnityEngine.Object;

        IEnumerator LoadSceneAsync(
            string location,
            Action onLoaded,
            Action<string> onFailed);

        void ReleaseAll();
    }
}

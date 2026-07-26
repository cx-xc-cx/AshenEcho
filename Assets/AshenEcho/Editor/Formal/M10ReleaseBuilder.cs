using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using AshenEcho.Infrastructure;
using UnityEditor;
using UnityEngine;
using YooAsset.Editor;

namespace AshenEcho.Editor.Formal
{
    public static class M10ReleaseBuilder
    {
        public const string ProductName = "Ashen Echo";
        public const string CompanyName = "Ashen Echo Project";
        public const string ApplicationIdentifier = "com.ashenecho.game";
        public const string PlayerVersion = "1.0.0";
        public const string ResourceVersion = "1.2.0";
        public const string ReleaseDirectory = "Builds/Windows";
        public const string ExecutablePath = ReleaseDirectory + "/AshenEcho.exe";
        public const string BuildInfoPath = ReleaseDirectory + "/BUILD_INFO.txt";

        private const string Root = "Assets/AshenEcho";
        private const string BootstrapPath = Root + "/Scenes/Bootstrap.unity";
        private const string SettingsPath =
            Root + "/YooAsset/AssetServiceSettings.asset";
        private const string BundleOutputRoot = "Bundles/M10";

        public static AssetServiceMode ReleasePlayerMode =>
            AssetServiceMode.Offline;

        public static string[] ReleaseScenes => new[] { BootstrapPath };

        [MenuItem("Ashen Echo/Formal Development/M10 Apply Release Settings")]
        public static void ApplyReleaseSettings()
        {
            PlayerSettings.companyName = CompanyName;
            PlayerSettings.productName = ProductName;
            PlayerSettings.bundleVersion = PlayerVersion;
            PlayerSettings.SetApplicationIdentifier(
                BuildTargetGroup.Standalone,
                ApplicationIdentifier);
            PlayerSettings.defaultScreenWidth = 1280;
            PlayerSettings.defaultScreenHeight = 720;
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.resizableWindow = true;
            PlayerSettings.runInBackground = false;
            PlayerSettings.usePlayerLog = true;
            AssetDatabase.SaveAssets();
            Debug.Log("M10 release player settings applied.");
        }

        [MenuItem("Ashen Echo/Formal Development/M10 Build Windows Release")]
        public static void BuildWindowsRelease()
        {
            ApplyReleaseSettings();
            M8HotUpdateBuilder.SetupFoundation();
            AssetServiceSettings settings =
                AssetDatabase.LoadAssetAtPath<AssetServiceSettings>(SettingsPath);
            if (settings == null)
            {
                throw new FileNotFoundException(
                    $"Asset service settings are missing: {SettingsPath}");
            }

            SettingsSnapshot original = new SettingsSnapshot(settings);
            try
            {
                settings.Configure(
                    original.PackageName,
                    original.CatalogLocation,
                    original.StartupSceneLocation,
                    original.EditorMode,
                    ReleasePlayerMode,
                    original.RemoteMainUrl,
                    original.RemoteFallbackUrl,
                    original.DownloadConcurrency,
                    original.DownloadRetryCount,
                    original.RequestTimeoutSeconds);
                EditorUtility.SetDirty(settings);
                AssetDatabase.SaveAssets();

                string packageOutput = M8HotUpdateBuilder.BuildPackage(
                    ResourceVersion,
                    EBuildinFileCopyOption.ClearAndCopyAll,
                    BundleOutputRoot,
                    $"Ashen Echo M10 Windows Release {ResourceVersion}");
                AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
                BuildPlayer(packageOutput);
            }
            finally
            {
                AssetServiceSettings restoredSettings =
                    AssetDatabase.LoadAssetAtPath<AssetServiceSettings>(
                        SettingsPath);
                if (restoredSettings == null)
                {
                    throw new FileNotFoundException(
                        $"Could not restore asset service settings: {SettingsPath}");
                }

                original.Restore(restoredSettings);
                EditorUtility.SetDirty(restoredSettings);
                AssetDatabase.SaveAssets();
            }
        }

        public static void ExecuteSetup()
        {
            ApplyReleaseSettings();
        }

        public static void ExecuteRelease()
        {
            BuildWindowsRelease();
        }

        public static void ExecuteRestoreProjectMode()
        {
            AssetServiceSettings settings =
                AssetDatabase.LoadAssetAtPath<AssetServiceSettings>(SettingsPath);
            if (settings == null)
            {
                throw new FileNotFoundException(
                    $"Asset service settings are missing: {SettingsPath}");
            }

            settings.Configure(
                settings.PackageName,
                settings.CatalogLocation,
                settings.StartupSceneLocation,
                settings.EditorMode,
                AssetServiceMode.Host,
                settings.RemoteMainUrl,
                settings.RemoteFallbackUrl,
                settings.DownloadConcurrency,
                settings.DownloadRetryCount,
                settings.RequestTimeoutSeconds);
            EditorUtility.SetDirty(settings);
            AssetDatabase.SaveAssets();
            Debug.Log("Restored project player asset mode to Host.");
        }

        private static void BuildPlayer(string packageOutput)
        {
            if (!BuildPipeline.IsBuildTargetSupported(
                    BuildTargetGroup.Standalone,
                    BuildTarget.StandaloneWindows64))
            {
                throw new InvalidOperationException(
                    "Windows Standalone Build Support is not installed.");
            }

            if (!EditorUserBuildSettings.SwitchActiveBuildTarget(
                    BuildTargetGroup.Standalone,
                    BuildTarget.StandaloneWindows64))
            {
                throw new InvalidOperationException(
                    "Could not switch to StandaloneWindows64.");
            }

            string projectRoot = Path.GetFullPath(
                Path.Combine(Application.dataPath, ".."));
            string releaseRoot = Path.GetFullPath(
                Path.Combine(projectRoot, ReleaseDirectory));
            string expectedPrefix =
                projectRoot.TrimEnd(Path.DirectorySeparatorChar) +
                Path.DirectorySeparatorChar;
            if (!releaseRoot.StartsWith(
                    expectedPrefix,
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    $"Release path escaped the project: {releaseRoot}");
            }

            if (Directory.Exists(releaseRoot))
            {
                Directory.Delete(releaseRoot, true);
            }

            Directory.CreateDirectory(releaseRoot);
            string executable = Path.GetFullPath(
                Path.Combine(projectRoot, ExecutablePath));
            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = ReleaseScenes,
                locationPathName = executable,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };
            UnityEditor.Build.Reporting.BuildReport report =
                BuildPipeline.BuildPlayer(options);
            if (report.summary.result !=
                UnityEditor.Build.Reporting.BuildResult.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Windows release build failed: {report.summary.result}");
            }

            string executableHash = ComputeSha256(executable);
            string info = string.Join(
                Environment.NewLine,
                $"Product: {ProductName}",
                $"Player version: {PlayerVersion}",
                $"Resource version: {ResourceVersion}",
                $"Unity: {Application.unityVersion}",
                "Platform: Windows x86_64",
                "Default asset mode: Offline",
                $"Entry scene: {BootstrapPath}",
                $"YooAsset package output: {packageOutput}",
                $"Build result: {report.summary.result}",
                $"Build size: {report.summary.totalSize} bytes",
                $"Build time: {report.summary.totalTime.TotalSeconds:0.0} seconds",
                $"Warnings: {report.summary.totalWarnings}",
                $"Errors: {report.summary.totalErrors}",
                $"Executable SHA256: {executableHash}",
                $"Built UTC: {DateTime.UtcNow:O}",
                string.Empty);
            File.WriteAllText(
                Path.Combine(projectRoot, BuildInfoPath),
                info,
                new UTF8Encoding(false));
            Debug.Log(
                $"M10 Windows release built at {executable}\n" +
                $"SHA256: {executableHash}");
        }

        private static string ComputeSha256(string path)
        {
            using (SHA256 algorithm = SHA256.Create())
            using (FileStream stream = File.OpenRead(path))
            {
                byte[] hash = algorithm.ComputeHash(stream);
                StringBuilder result = new StringBuilder(hash.Length * 2);
                foreach (byte value in hash)
                {
                    result.Append(value.ToString("x2"));
                }

                return result.ToString().ToUpperInvariant();
            }
        }

        private readonly struct SettingsSnapshot
        {
            public SettingsSnapshot(AssetServiceSettings settings)
            {
                PackageName = settings.PackageName;
                CatalogLocation = settings.CatalogLocation;
                StartupSceneLocation = settings.StartupSceneLocation;
                EditorMode = settings.EditorMode;
                PlayerMode = settings.PlayerMode;
                RemoteMainUrl = settings.RemoteMainUrl;
                RemoteFallbackUrl = settings.RemoteFallbackUrl;
                DownloadConcurrency = settings.DownloadConcurrency;
                DownloadRetryCount = settings.DownloadRetryCount;
                RequestTimeoutSeconds = settings.RequestTimeoutSeconds;
            }

            public string PackageName { get; }
            public string CatalogLocation { get; }
            public string StartupSceneLocation { get; }
            public AssetServiceMode EditorMode { get; }
            public AssetServiceMode PlayerMode { get; }
            public string RemoteMainUrl { get; }
            public string RemoteFallbackUrl { get; }
            public int DownloadConcurrency { get; }
            public int DownloadRetryCount { get; }
            public int RequestTimeoutSeconds { get; }

            public void Restore(AssetServiceSettings settings)
            {
                settings.Configure(
                    PackageName,
                    CatalogLocation,
                    StartupSceneLocation,
                    EditorMode,
                    PlayerMode,
                    RemoteMainUrl,
                    RemoteFallbackUrl,
                    DownloadConcurrency,
                    DownloadRetryCount,
                    RequestTimeoutSeconds);
            }
        }
    }
}

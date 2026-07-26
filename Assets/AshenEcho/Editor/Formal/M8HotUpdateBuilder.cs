using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AshenEcho.Core;
using AshenEcho.Infrastructure;
using AshenEcho.UI;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using YooAsset;
using YooAsset.Editor;
using Object = UnityEngine.Object;

namespace AshenEcho.Editor.Formal
{
    public static class M8HotUpdateBuilder
    {
        public const string PackageName = "AshenEchoMain";
        public const string BaselineVersion = "1.0.0";
        public const string UpdatedVersion = "1.1.0";

        private const string Root = "Assets/AshenEcho";
        private const string SettingsPath = Root + "/YooAsset/AssetServiceSettings.asset";
        private const string CollectorPath =
            Root + "/YooAsset/AssetBundleCollectorSetting.asset";
        private const string BootstrapPath = Root + "/Scenes/Bootstrap.unity";
        private const string BundleOutputRoot = "Bundles/M8";
        private const string ClientPath =
            "Builds/M8HotUpdate/AshenEchoHotUpdateDemo.exe";
        private const string ServerRoot = "HotUpdateServer";
        private static readonly List<string> Log = new List<string>();
        private static int changes;

        [MenuItem("Ashen Echo/Formal Development/Build M8 Hot Update Foundation")]
        public static void Setup()
        {
            BeginLog("M8 YooAsset foundation");
            SetupFoundation();
            FinishLog();
        }

        [MenuItem("Ashen Echo/Formal Development/M8 Build Baseline and Client")]
        public static void BuildBaselineAndClient()
        {
            BeginLog("M8 baseline resources and old client");
            SetupFoundation();
            SetAttackRewardAmount(0.2f);
            string output = BuildPackage(
                BaselineVersion,
                EBuildinFileCopyOption.ClearAndCopyAll);
            BuildWindowsClient();
            Log.Add($"Baseline package: {output}");
            Log.Add($"Old client: {Path.GetFullPath(ClientPath)}");
            FinishLog();
        }

        [MenuItem("Ashen Echo/Formal Development/M8 Build Updated Server Content")]
        public static void BuildUpdatedServerContent()
        {
            BeginLog("M8 updated resources and local server deployment");
            SetupFoundation();
            SetAttackRewardAmount(0.3f);
            string output = BuildPackage(
                UpdatedVersion,
                EBuildinFileCopyOption.None);
            DeployToServer(output);
            Log.Add($"Updated package: {output}");
            Log.Add($"Server root: {Path.GetFullPath(ServerRoot)}");
            FinishLog();
        }

        public static void ExecuteSetup()
        {
            Setup();
        }

        public static void ExecuteBaseline()
        {
            BuildBaselineAndClient();
        }

        public static void ExecuteUpdated()
        {
            BuildUpdatedServerContent();
        }

        internal static void SetupFoundation()
        {
            EnsureFolder(Root + "/YooAsset");
            CreateSettings();
            CreateCollectorSettings();
            AssetDatabase.SaveAssets();
            UpdateBootstrapScene();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private static AssetServiceSettings CreateSettings()
        {
            AssetServiceSettings settings =
                AssetDatabase.LoadAssetAtPath<AssetServiceSettings>(SettingsPath);
            if (settings == null)
            {
                settings = ScriptableObject.CreateInstance<AssetServiceSettings>();
                settings.Configure(
                    PackageName,
                    "ConfigCatalog",
                    "Title",
                    AssetServiceMode.EditorSimulate,
                    AssetServiceMode.Host,
                    "http://127.0.0.1:8088",
                    "http://127.0.0.1:8088",
                    8,
                    2,
                    15);
                AssetDatabase.CreateAsset(settings, SettingsPath);
                changes++;
                Log.Add("Created AssetServiceSettings with local-server defaults.");
            }
            else
            {
                Log.Add("Preserved AssetServiceSettings.");
            }

            return settings;
        }

        private static void CreateCollectorSettings()
        {
            AssetBundleCollectorSetting existing =
                AssetDatabase.LoadAssetAtPath<AssetBundleCollectorSetting>(
                    CollectorPath);
            if (existing != null)
            {
                AssetBundleCollectorPackage existingPackage =
                    existing.GetPackage(PackageName);
                if (UseFolderAddresses(existingPackage))
                {
                    EditorUtility.SetDirty(existing);
                    changes++;
                    Log.Add("Migrated folder collectors to collision-free addresses.");
                }

                existing.CheckPackageConfigError(PackageName);
                Log.Add("Preserved validated YooAsset collector settings.");
                return;
            }

            AssetBundleCollectorSetting setting =
                ScriptableObject.CreateInstance<AssetBundleCollectorSetting>();
            setting.UniqueBundleName = true;
            AssetBundleCollectorPackage package = new AssetBundleCollectorPackage
            {
                PackageName = PackageName,
                PackageDesc = "Ashen Echo hot-update assets and ScriptableObject configs",
                EnableAddressable = true,
                SupportExtensionless = true,
                IncludeAssetGUID = true,
                AutoCollectShaders = true
            };
            package.Groups.Add(Group(
                "Common",
                "Common",
                Collector(Root + "/Animations", nameof(PackDirectory)),
                Collector(Root + "/Scenes/Title.unity", nameof(PackSeparately), nameof(CollectScene)),
                Collector(Root + "/Scenes/Loading.unity", nameof(PackSeparately), nameof(CollectScene))));
            package.Groups.Add(Group(
                "UI",
                "UI",
                Collector(Root + "/Art/UI", nameof(PackDirectory))));
            package.Groups.Add(Group(
                "Player",
                "Player",
                Collector(Root + "/Art/Characters/Player", nameof(PackDirectory)),
                Collector(Root + "/Prefabs/Characters", nameof(PackDirectory))));
            package.Groups.Add(Group(
                "Enemies",
                "Enemies",
                Collector(Root + "/Art/Characters/Enemies", nameof(PackDirectory)),
                Collector(Root + "/Art/Characters/Bosses", nameof(PackDirectory)),
                Collector(Root + "/Prefabs/Enemies", nameof(PackDirectory)),
                Collector(Root + "/Prefabs/Bosses", nameof(PackDirectory)),
                Collector(Root + "/Prefabs/Projectiles", nameof(PackDirectory))));
            package.Groups.Add(Group(
                "Environment",
                "Environment",
                Collector(Root + "/Art/Environment", nameof(PackDirectory))));
            package.Groups.Add(Group(
                "Config",
                "Config",
                Collector(Root + "/Configs", nameof(PackDirectory))));
            package.Groups.Add(Group(
                "Room01",
                "Room01",
                Collector(
                    Root + "/Scenes/Room_01_Entrance.unity",
                    nameof(PackSeparately),
                    nameof(CollectScene))));
            package.Groups.Add(Group(
                "Room02",
                "Room02",
                Collector(
                    Root + "/Scenes/Room_02_Ruins.unity",
                    nameof(PackSeparately),
                    nameof(CollectScene))));
            package.Groups.Add(Group(
                "Room03",
                "Room03",
                Collector(
                    Root + "/Scenes/Room_03_MoonAltar.unity",
                    nameof(PackSeparately),
                    nameof(CollectScene))));
            setting.Packages.Add(package);
            UseFolderAddresses(package);
            AssetDatabase.CreateAsset(setting, CollectorPath);
            setting.CheckPackageConfigError(PackageName);
            EditorUtility.SetDirty(setting);
            changes++;
            Log.Add("Created nine-group YooAsset collector settings.");
        }

        private static AssetBundleCollectorGroup Group(
            string name,
            string tags,
            params AssetBundleCollector[] collectors)
        {
            AssetBundleCollectorGroup group = new AssetBundleCollectorGroup
            {
                GroupName = name,
                GroupDesc = $"{name} shared dependency boundary",
                AssetTags = tags,
                ActiveRuleName = nameof(EnableGroup)
            };
            group.Collectors.AddRange(collectors);
            return group;
        }

        private static AssetBundleCollector Collector(
            string path,
            string packRule,
            string filterRule = nameof(CollectAll))
        {
            return new AssetBundleCollector
            {
                CollectPath = path,
                CollectorGUID = AssetDatabase.AssetPathToGUID(path),
                CollectorType = ECollectorType.MainAssetCollector,
                AddressRuleName = nameof(AddressByFileName),
                PackRuleName = packRule,
                FilterRuleName = filterRule
            };
        }

        private static bool UseFolderAddresses(
            AssetBundleCollectorPackage package)
        {
            bool dirty = false;
            foreach (AssetBundleCollectorGroup group in package.Groups)
            {
                if (group.GroupName == "Config")
                {
                    continue;
                }

                foreach (AssetBundleCollector collector in group.Collectors)
                {
                    if (!AssetDatabase.IsValidFolder(collector.CollectPath) ||
                        collector.AddressRuleName ==
                        nameof(AddressByFolderAndFileName))
                    {
                        continue;
                    }

                    collector.AddressRuleName =
                        nameof(AddressByFolderAndFileName);
                    dirty = true;
                }
            }

            return dirty;
        }

        private static void UpdateBootstrapScene()
        {
            Scene scene = EditorSceneManager.OpenScene(BootstrapPath, OpenSceneMode.Single);
            AssetServiceSettings settings =
                AssetDatabase.LoadAssetAtPath<AssetServiceSettings>(SettingsPath);
            if (settings == null)
            {
                throw new InvalidOperationException(
                    $"AssetServiceSettings could not be loaded from {SettingsPath}.");
            }

            BootstrapController controller = scene.GetRootGameObjects()
                .SelectMany(root =>
                    root.GetComponentsInChildren<BootstrapController>(true))
                .FirstOrDefault();
            if (controller == null)
            {
                controller = new GameObject("Bootstrap").AddComponent<BootstrapController>();
                changes++;
            }

            GameObject canvasRoot = scene.GetRootGameObjects()
                .SelectMany(root =>
                    root.GetComponentsInChildren<Transform>(true))
                .Select(item => item.gameObject)
                .FirstOrDefault(item => item.name == "HotUpdateCanvas");
            if (canvasRoot != null)
            {
                SerializedObject existing = new SerializedObject(controller);
                existing.Update();
                bool dirty = SetObject(existing, "assetSettings", settings);
                bool applied = existing.ApplyModifiedPropertiesWithoutUndo();
                RectTransform stageRect = canvasRoot.transform
                    .Find("UpdateStage")?.GetComponent<RectTransform>();
                RectTransform progressRect = canvasRoot.transform
                    .Find("UpdateProgress")?.GetComponent<RectTransform>();
                bool layoutDirty =
                    SetRectLayout(
                        stageRect,
                        new Vector2(0.5f, 0.58f),
                        Vector2.zero,
                        new Vector2(900f, 120f)) |
                    SetRectLayout(
                        progressRect,
                        new Vector2(0.5f, 0.5f),
                        new Vector2(0f, -40f),
                        new Vector2(680f, 30f));
                if (dirty || applied || layoutDirty)
                {
                    EditorUtility.SetDirty(controller);
                    SaveScene(scene);
                    changes++;
                }

                Log.Add("Preserved Bootstrap hot-update UI.");
                return;
            }

            canvasRoot = new GameObject("HotUpdateCanvas");
            Canvas canvas = canvasRoot.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasRoot.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            canvasRoot.AddComponent<GraphicRaycaster>();
            Image background = canvasRoot.AddComponent<Image>();
            background.color = new Color32(9, 12, 23, 255);

            Text brand = CreateText(
                canvasRoot.transform,
                "Brand",
                "灰烬回响",
                new Vector2(0.5f, 0.72f),
                new Vector2(760f, 92f),
                50,
                new Color32(244, 194, 96, 255));
            brand.fontStyle = FontStyle.Bold;
            Text stage = CreateText(
                canvasRoot.transform,
                "UpdateStage",
                "正在准备资源更新",
                new Vector2(0.5f, 0.58f),
                new Vector2(900f, 120f),
                30,
                new Color32(224, 228, 241, 255));
            Slider progress = CreateSlider(canvasRoot.transform);
            Text detail = CreateText(
                canvasRoot.transform,
                "UpdateDetail",
                string.Empty,
                new Vector2(0.5f, 0.37f),
                new Vector2(900f, 60f),
                20,
                new Color32(174, 192, 218, 255));
            Button retry = CreateButton(
                canvasRoot.transform,
                "RetryButton",
                "重试",
                new Vector2(-120f, -130f));
            Button exit = CreateButton(
                canvasRoot.transform,
                "ExitButton",
                "退出",
                new Vector2(120f, -130f));
            retry.gameObject.SetActive(false);
            exit.gameObject.SetActive(false);

            if (Object.FindObjectOfType<EventSystem>() == null)
            {
                GameObject eventSystem = new GameObject("EventSystem");
                eventSystem.AddComponent<EventSystem>();
                eventSystem.AddComponent<
                    UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
            }

            SerializedObject serialized = new SerializedObject(controller);
            serialized.Update();
            SetObject(serialized, "assetSettings", settings);
            SetObject(serialized, "stageLabel", stage);
            SetObject(serialized, "detailLabel", detail);
            SetObject(serialized, "progress", progress);
            SetObject(serialized, "retryButton", retry);
            SetObject(serialized, "exitButton", exit);
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(controller);
            SaveScene(scene);
            changes++;
            Log.Add("Created Chinese Bootstrap update, retry and exit UI.");
        }

        internal static string BuildPackage(
            string version,
            EBuildinFileCopyOption copyOption,
            string bundleOutputRoot = BundleOutputRoot,
            string packageNote = null)
        {
            string projectRoot = Directory.GetParent(Application.dataPath).FullName;
            string versionOutput = Path.Combine(
                projectRoot,
                bundleOutputRoot,
                BuildTarget.StandaloneWindows64.ToString(),
                PackageName,
                version);
            if (Directory.Exists(versionOutput))
            {
                Directory.Delete(versionOutput, true);
                Log.Add($"Cleared generated package version {version}.");
            }

            ScriptableBuildParameters parameters = new ScriptableBuildParameters
            {
                BuildOutputRoot = Path.Combine(projectRoot, bundleOutputRoot)
                    .Replace('\\', '/'),
                BuildinFileRoot = AssetBundleBuilderHelper.GetStreamingAssetsRoot(),
                BuildPipeline = EBuildPipeline.ScriptableBuildPipeline.ToString(),
                BuildBundleType = (int)EBuildBundleType.AssetBundle,
                BuildTarget = BuildTarget.StandaloneWindows64,
                PackageName = PackageName,
                PackageVersion = version,
                PackageNote = string.IsNullOrWhiteSpace(packageNote)
                    ? $"Ashen Echo M8 {version}"
                    : packageNote,
                EnableSharePackRule = true,
                SingleReferencedPackAlone = false,
                VerifyBuildingResult = true,
                FileNameStyle = EFileNameStyle.HashName,
                BuildinFileCopyOption = copyOption,
                BuildinFileCopyParams = string.Empty,
                CompressOption = ECompressOption.LZ4,
                ClearBuildCacheFiles = false,
                UseAssetDependencyDB = true,
                BuiltinShadersBundleName = DefaultPackRule
                    .CreateShadersPackRuleResult()
                    .GetBundleName(
                        PackageName,
                        AssetBundleCollectorSettingData.Setting.UniqueBundleName),
                EncryptionServices = new EncryptionNone(),
                ManifestProcessServices = new ManifestProcessNone(),
                ManifestRestoreServices = new ManifestRestoreNone()
            };
            ScriptableBuildPipeline pipeline = new ScriptableBuildPipeline();
            YooAsset.Editor.BuildResult result = pipeline.Run(parameters, true);
            if (!result.Success)
            {
                throw new InvalidOperationException(
                    $"YooAsset package {version} failed: {result.ErrorInfo}");
            }

            Log.Add($"Built YooAsset package {version}.");
            return result.OutputPackageDirectory;
        }

        private static void BuildWindowsClient()
        {
            string fullPath = Path.GetFullPath(ClientPath);
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = new[] { BootstrapPath },
                locationPathName = fullPath,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };
            UnityEditor.Build.Reporting.BuildReport report =
                BuildPipeline.BuildPlayer(options);
            if (report.summary.result !=
                UnityEditor.Build.Reporting.BuildResult.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Windows client build failed: {report.summary.result}");
            }

            Log.Add(
                $"Built old Windows client: {report.summary.totalSize} bytes, " +
                $"{report.summary.totalTime.TotalSeconds:0.0}s.");
        }

        private static void SetAttackRewardAmount(float amount)
        {
            Object asset = AssetDatabase.LoadMainAssetAtPath(
                Root + "/Configs/RewardConfig.asset");
            if (asset == null)
            {
                throw new FileNotFoundException(
                    "RewardConfig asset could not be loaded.");
            }

            SerializedObject serialized = new SerializedObject(asset);
            SerializedProperty entries = serialized.FindProperty("rewards");
            if (entries == null)
            {
                throw new InvalidDataException(
                    "RewardConfig serialized rewards list is missing.");
            }

            for (int index = 0; index < entries.arraySize; index++)
            {
                SerializedProperty entry = entries.GetArrayElementAtIndex(index);
                SerializedProperty type = entry.FindPropertyRelative("statType");
                if (type.enumValueIndex != (int)RunStatType.AttackPower)
                {
                    continue;
                }

                SerializedProperty value = entry.FindPropertyRelative("amount");
                SerializedProperty description =
                    entry.FindPropertyRelative("description");
                string expectedDescription =
                    $"攻击力 +{amount * 100f:0}%";
                bool valueMatches =
                    Mathf.Abs(value.floatValue - amount) < 0.0001f;
                bool descriptionMatches =
                    description.stringValue == expectedDescription;
                if (valueMatches && descriptionMatches)
                {
                    Log.Add($"Preserved attack reward at +{amount * 100f:0}%.");
                    return;
                }

                value.floatValue = amount;
                description.stringValue = expectedDescription;
                serialized.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(asset);
                AssetDatabase.SaveAssets();
                changes++;
                Log.Add($"Set attack reward to +{amount * 100f:0}%.");
                return;
            }

            throw new InvalidDataException("AttackPower reward entry is missing.");
        }

        private static void DeployToServer(string packageOutput)
        {
            string destination = Path.GetFullPath(ServerRoot);
            Directory.CreateDirectory(destination);
            foreach (string source in Directory.GetFiles(packageOutput))
            {
                File.Copy(
                    source,
                    Path.Combine(destination, Path.GetFileName(source)),
                    true);
            }

            string versionFile = Path.Combine(destination, PackageName + ".version");
            if (!File.Exists(versionFile) ||
                File.ReadAllText(versionFile).Trim() != UpdatedVersion)
            {
                throw new InvalidDataException(
                    "Deployed server version file is invalid.");
            }
        }

        private static Text CreateText(
            Transform parent,
            string name,
            string content,
            Vector2 anchor,
            Vector2 size,
            int fontSize,
            Color color)
        {
            GameObject gameObject = new GameObject(name);
            gameObject.transform.SetParent(parent, false);
            Text text = gameObject.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.text = content;
            text.fontSize = fontSize;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = color;
            RectTransform rect = text.rectTransform;
            rect.anchorMin = rect.anchorMax = anchor;
            rect.sizeDelta = size;
            return text;
        }

        private static Slider CreateSlider(Transform parent)
        {
            GameObject root = new GameObject("UpdateProgress");
            root.transform.SetParent(parent, false);
            RectTransform rect = root.AddComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(0f, -40f);
            rect.sizeDelta = new Vector2(680f, 30f);
            root.AddComponent<Image>().color = new Color32(43, 49, 69, 255);
            Slider slider = root.AddComponent<Slider>();
            GameObject fillObject = new GameObject("Fill");
            fillObject.transform.SetParent(root.transform, false);
            RectTransform fillRect = fillObject.AddComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.offsetMin = new Vector2(4f, 4f);
            fillRect.offsetMax = new Vector2(-4f, -4f);
            Image fill = fillObject.AddComponent<Image>();
            fill.color = new Color32(176, 91, 204, 255);
            slider.fillRect = fillRect;
            slider.targetGraphic = fill;
            slider.value = 0f;
            return slider;
        }

        private static Button CreateButton(
            Transform parent,
            string name,
            string label,
            Vector2 position)
        {
            GameObject gameObject = new GameObject(name);
            gameObject.transform.SetParent(parent, false);
            RectTransform rect = gameObject.AddComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(190f, 58f);
            Image image = gameObject.AddComponent<Image>();
            image.color = new Color32(92, 65, 119, 255);
            Button button = gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            CreateText(
                gameObject.transform,
                "Label",
                label,
                new Vector2(0.5f, 0.5f),
                new Vector2(180f, 52f),
                24,
                Color.white);
            return button;
        }

        private static bool SetObject(
            SerializedObject serialized,
            string name,
            Object value)
        {
            SerializedProperty property = serialized.FindProperty(name);
            if (property == null)
            {
                throw new InvalidOperationException(
                    $"Serialized property '{name}' was not found.");
            }

            if (property.objectReferenceValue == value)
            {
                return false;
            }

            property.objectReferenceValue = value;
            return true;
        }

        private static bool SetRectLayout(
            RectTransform rect,
            Vector2 anchor,
            Vector2 position,
            Vector2 size)
        {
            if (rect == null)
            {
                throw new InvalidOperationException(
                    "Bootstrap hot-update layout element is missing.");
            }

            if (rect.anchorMin == anchor &&
                rect.anchorMax == anchor &&
                rect.anchoredPosition == position &&
                rect.sizeDelta == size)
            {
                return false;
            }

            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            EditorUtility.SetDirty(rect);
            return true;
        }

        private static void SaveScene(Scene scene)
        {
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene, BootstrapPath))
            {
                throw new InvalidOperationException(
                    $"Failed to save Bootstrap scene at {BootstrapPath}.");
            }
        }

        private static void EnsureFolder(string path)
        {
            string[] segments = path.Split('/');
            string current = segments[0];
            for (int index = 1; index < segments.Length; index++)
            {
                string next = current + "/" + segments[index];
                if (!AssetDatabase.IsValidFolder(next))
                {
                    AssetDatabase.CreateFolder(current, segments[index]);
                    changes++;
                }

                current = next;
            }
        }

        private static void BeginLog(string title)
        {
            Log.Clear();
            changes = 0;
            Log.Add(title);
            Log.Add("YooAsset: 2.3.19");
            Log.Add("Scriptable Build Pipeline: 1.21.25");
        }

        private static void FinishLog()
        {
            Log.Add($"Changes: {changes}");
            string root = Directory.GetParent(Application.dataPath).FullName;
            string directory = Path.Combine(root, "Logs");
            Directory.CreateDirectory(directory);
            File.WriteAllLines(Path.Combine(directory, "M8HotUpdatePipeline.log"), Log);
            Debug.Log($"[AshenEcho] M8 complete. Changes: {changes}");
        }
    }
}

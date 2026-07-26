using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AshenEcho.Infrastructure;
using AshenEcho.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using YooAsset;
using YooAsset.Editor;

namespace AshenEcho.Tests.EditMode
{
    public sealed class M8HotUpdateEditModeTests
    {
        [Test]
        public void InstalledPackage_IsVerifiedYooAsset2319()
        {
            string packageJson = File.ReadAllText(
                "Packages/com.tuyoogame.yooasset/package.json");
            Assert.That(packageJson, Does.Contain("\"version\": \"2.3.19\""));
            Assert.That(packageJson, Does.Contain("\"unity\": \"2019.4\""));
            Assert.That(typeof(YooAssets).Assembly.GetName().Name, Is.EqualTo("YooAsset"));

            string lockFile = File.ReadAllText("Packages/packages-lock.json");
            Assert.That(lockFile, Does.Contain("\"com.tuyoogame.yooasset\""));
            Assert.That(lockFile, Does.Contain("\"com.unity.scriptablebuildpipeline\""));
            Assert.That(lockFile, Does.Contain("\"version\": \"1.21.25\""));
        }

        [Test]
        public void AssetServiceInterface_DoesNotExposeYooAssetTypes()
        {
            Type interfaceType = typeof(IAssetService);
            IEnumerable<Type> exposed = interfaceType.GetMethods()
                .SelectMany(method =>
                    method.GetParameters().Select(parameter => parameter.ParameterType)
                        .Append(method.ReturnType));
            Assert.That(
                exposed.Any(type =>
                    (type.Namespace ?? string.Empty).StartsWith("YooAsset")),
                Is.False);
        }

        [Test]
        public void Settings_SupportThreeModesAndConfiguredRemoteEndpoint()
        {
            AssetServiceSettings settings =
                AssetDatabase.LoadAssetAtPath<AssetServiceSettings>(
                    "Assets/AshenEcho/YooAsset/AssetServiceSettings.asset");
            Assert.That(settings, Is.Not.Null);
            Assert.That(settings.PackageName, Is.EqualTo("AshenEchoMain"));
            Assert.That(settings.CatalogLocation, Is.EqualTo("ConfigCatalog"));
            Assert.That(settings.StartupSceneLocation, Is.EqualTo("Title"));
            Assert.That(settings.EditorMode, Is.EqualTo(AssetServiceMode.EditorSimulate));
            Assert.That(settings.PlayerMode, Is.EqualTo(AssetServiceMode.Host));
            Assert.That(settings.RemoteMainUrl, Is.EqualTo("http://127.0.0.1:8088"));
            Assert.That(settings.RemoteFallbackUrl, Is.EqualTo("http://127.0.0.1:8088"));
            CollectionAssert.AreEquivalent(
                new[]
                {
                    AssetServiceMode.EditorSimulate,
                    AssetServiceMode.Offline,
                    AssetServiceMode.Host
                },
                Enum.GetValues(typeof(AssetServiceMode)));
        }

        [Test]
        public void Collectors_ContainNineBoundariesWithoutDuplicatePaths()
        {
            AssetBundleCollectorSetting setting =
                AssetDatabase.LoadAssetAtPath<AssetBundleCollectorSetting>(
                    "Assets/AshenEcho/YooAsset/AssetBundleCollectorSetting.asset");
            Assert.That(setting, Is.Not.Null);
            AssetBundleCollectorPackage package = setting.GetPackage("AshenEchoMain");
            string[] groupNames = package.Groups.Select(group => group.GroupName).ToArray();
            CollectionAssert.AreEquivalent(
                new[]
                {
                    "Common", "UI", "Player", "Enemies", "Environment",
                    "Config", "Room01", "Room02", "Room03"
                },
                groupNames);
            string[] paths = package.Groups
                .SelectMany(group => group.Collectors)
                .Select(collector => collector.CollectPath)
                .ToArray();
            Assert.That(paths.Distinct().Count(), Is.EqualTo(paths.Length));
            setting.CheckPackageConfigError("AshenEchoMain");
            CollectResult result = setting.BeginCollect(
                "AshenEchoMain",
                true,
                true);
            Assert.That(result.CollectAssets.Count, Is.GreaterThan(20));
        }

        [Test]
        public void BootstrapScene_HasChineseProgressRetryAndExitUi()
        {
            Scene scene = EditorSceneManager.OpenScene(
                "Assets/AshenEcho/Scenes/Bootstrap.unity",
                OpenSceneMode.Single);
            Assert.That(scene.name, Is.EqualTo("Bootstrap"));
            BootstrapController controller =
                UnityEngine.Object.FindObjectOfType<BootstrapController>();
            Assert.That(controller, Is.Not.Null);
            Assert.That(GameObject.Find("HotUpdateCanvas"), Is.Not.Null);
            Text[] texts = UnityEngine.Object.FindObjectsOfType<Text>(true);
            Assert.That(texts.Any(text => text.text.Contains("灰烬回响")), Is.True);
            Assert.That(texts.Any(text => text.text == "重试"), Is.True);
            Assert.That(texts.Any(text => text.text == "退出"), Is.True);
            SerializedObject serialized = new SerializedObject(controller);
            Assert.That(
                serialized.FindProperty("assetSettings").objectReferenceValue,
                Is.Not.Null);
        }
    }
}

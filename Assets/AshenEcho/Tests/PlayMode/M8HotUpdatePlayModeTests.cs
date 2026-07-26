using System.Collections;
using System.Text.RegularExpressions;
using AshenEcho.Config;
using AshenEcho.Infrastructure;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace AshenEcho.Tests.PlayMode
{
    public sealed class M8HotUpdatePlayModeTests
    {
        [SetUp]
        public void Setup()
        {
            HotUpdateRuntime.Reset();
        }

        [TearDown]
        public void TearDown()
        {
            HotUpdateRuntime.Reset();
        }

        [UnityTest]
        public IEnumerator EditorSimulate_LoadsCatalogAndReleasesHandle()
        {
            AssetServiceSettings settings =
                ScriptableObject.CreateInstance<AssetServiceSettings>();
            settings.Configure(
                "AshenEchoMain",
                "ConfigCatalog",
                "Title",
                AssetServiceMode.EditorSimulate,
                AssetServiceMode.Host,
                "http://127.0.0.1:8088",
                "http://127.0.0.1:8088",
                8,
                2,
                15);
            string error = string.Empty;
            AssetUpdateStage lastStage = AssetUpdateStage.None;
            yield return HotUpdateRuntime.InitializeAsync(
                settings,
                status => lastStage = status.Stage,
                value => error = value);

            Assert.That(error, Is.Empty);
            Assert.That(lastStage, Is.EqualTo(AssetUpdateStage.Ready));
            Assert.That(HotUpdateRuntime.AssetService.IsInitialized, Is.True);
            Assert.That(HotUpdateRuntime.AssetService.PackageVersion, Is.EqualTo("Simulate"));
            Assert.That(HotUpdateRuntime.Catalog, Is.Not.Null);
            Assert.That(HotUpdateRuntime.Catalog.Entries.Count, Is.GreaterThanOrEqualTo(9));
            Assert.That(
                HotUpdateRuntime.ConfigProvider.Get<RewardConfig>("rewards.room.default"),
                Is.Not.Null);
            Assert.That(HotUpdateRuntime.AssetService.ActiveHandleCount, Is.EqualTo(1));

            HotUpdateRuntime.Reset();
            yield return null;
            Assert.That(HotUpdateRuntime.AssetService.ActiveHandleCount, Is.Zero);
            Object.Destroy(settings);
        }

        [UnityTest]
        public IEnumerator HostFailure_ReturnsActionableError()
        {
            AssetServiceSettings settings =
                ScriptableObject.CreateInstance<AssetServiceSettings>();
            settings.Configure(
                "AshenEchoFailureTest",
                "ConfigCatalog",
                "Title",
                AssetServiceMode.Host,
                AssetServiceMode.Host,
                "http://127.0.0.1:1",
                "http://127.0.0.1:1",
                1,
                0,
                1);
            YooAssetService service = new YooAssetService();
            string error = string.Empty;
            AssetUpdateStage lastStage = AssetUpdateStage.None;
            LogAssert.Expect(
                LogType.Error,
                new Regex(
                    @"URL : .*AshenEchoFailureTest/BuildinCatalog\.bytes Error : .*"));
            yield return service.InitializeAsync(
                settings,
                status => lastStage = status.Stage,
                value => error = value);

            Assert.That(service.IsInitialized, Is.False);
            Assert.That(lastStage, Is.EqualTo(AssetUpdateStage.Failed));
            Assert.That(error, Is.Not.Empty);
            Assert.That(error, Does.Contain("失败"));
            service.ReleaseAll();
            Object.Destroy(settings);
        }
    }
}

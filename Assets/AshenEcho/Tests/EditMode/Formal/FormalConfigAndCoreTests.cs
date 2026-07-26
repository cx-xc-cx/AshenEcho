using System.Linq;
using AshenEcho.Config;
using AshenEcho.Core;
using AshenEcho.Infrastructure;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace AshenEcho.Tests.EditMode
{
    public sealed class FormalConfigAndCoreTests
    {
        private const string ConfigRoot = "Assets/AshenEcho/Configs/";

        [Test]
        public void Catalog_LookupUsesStableId()
        {
            ConfigCatalog catalog = AssetDatabase.LoadAssetAtPath<ConfigCatalog>(
                ConfigRoot + "ConfigCatalog.asset");
            CatalogConfigProvider provider = new CatalogConfigProvider(catalog);

            PlayerConfig player = provider.Get<PlayerConfig>("player.default");

            Assert.That(player, Is.Not.Null);
            Assert.That(player.MaxHealth, Is.GreaterThan(0));
            Assert.That(provider.TryGet("missing", out SkillConfig missing), Is.False);
            Assert.That(missing, Is.Null);
        }

        [Test]
        public void Catalog_HasNoValidationErrors()
        {
            ConfigCatalog catalog = AssetDatabase.LoadAssetAtPath<ConfigCatalog>(
                ConfigRoot + "ConfigCatalog.asset");
            Assert.That(ConfigValidator.Validate(catalog), Is.Empty);
            Assert.That(catalog.Entries.Select(item => item.StableId).Distinct().Count(),
                Is.EqualTo(catalog.Entries.Count));
        }

        [TestCase(10, 1f, 10)]
        [TestCase(10, 1.5f, 15)]
        [TestCase(-10, 2f, 0)]
        [TestCase(10, -1f, 0)]
        public void DamageCalculation_IsClampedAndDeterministic(
            int baseDamage,
            float multiplier,
            int expected)
        {
            Assert.That(DamageCalculator.Calculate(baseDamage, multiplier), Is.EqualTo(expected));
        }

        [Test]
        public void HealthRuntime_ClampsDamageAndRestores()
        {
            HealthRuntime health = new HealthRuntime(25);
            Assert.That(health.ApplyDamage(9), Is.EqualTo(9));
            Assert.That(health.Current, Is.EqualTo(16));
            Assert.That(health.ApplyDamage(999), Is.EqualTo(16));
            Assert.That(health.IsAlive, Is.False);
            health.Restore();
            Assert.That(health.Current, Is.EqualTo(25));
        }

        [Test]
        public void CooldownRuntime_BlocksUntilDurationElapses()
        {
            CooldownRuntime cooldown = new CooldownRuntime();
            Assert.That(cooldown.TryStart(1f), Is.True);
            Assert.That(cooldown.TryStart(1f), Is.False);
            cooldown.Tick(0.4f);
            Assert.That(cooldown.Remaining, Is.EqualTo(0.6f).Within(0.001f));
            cooldown.Tick(1f);
            Assert.That(cooldown.IsReady, Is.True);
        }

        [TestCase(0f, 0)]
        [TestCase(0.69f, 0)]
        [TestCase(0.70f, 1)]
        [TestCase(0.949f, 1)]
        [TestCase(0.95f, 2)]
        public void RewardSelection_UsesConfiguredWeightBands(float roll, int expectedIndex)
        {
            Assert.That(
                WeightedRewardSelector.SelectIndex(new[] { 70f, 25f, 5f }, roll),
                Is.EqualTo(expectedIndex));
        }

        [Test]
        public void NightBorne_UsesUserApprovedIntegerThreeScale()
        {
            BossConfig boss = AssetDatabase.LoadAssetAtPath<BossConfig>(
                ConfigRoot + "NightBorneBossConfig.asset");
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(
                "Assets/AshenEcho/Prefabs/Bosses/NightBorne.prefab");

            Assert.That(boss.PresentationScale, Is.EqualTo(3));
            Assert.That(prefab.transform.localScale, Is.EqualTo(UnityEngine.Vector3.one * 3f));
        }

        [Test]
        public void FormalScenesAndPrototypePrefabsExist()
        {
            string[] paths =
            {
                "Assets/AshenEcho/Scenes/Bootstrap.unity",
                "Assets/AshenEcho/Scenes/Title.unity",
                "Assets/AshenEcho/Scenes/Loading.unity",
                "Assets/AshenEcho/Scenes/Room_01_Entrance.unity",
                "Assets/AshenEcho/Prefabs/Characters/Player.prefab",
                "Assets/AshenEcho/Prefabs/Enemies/Orc_Prototype.prefab"
            };

            foreach (string path in paths)
            {
                Assert.That(AssetDatabase.LoadMainAssetAtPath(path), Is.Not.Null, path);
            }
        }
    }
}

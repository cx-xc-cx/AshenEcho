using System.Linq;
using AshenEcho.Config;
using AshenEcho.Core;
using AshenEcho.Gameplay;
using AshenEcho.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AshenEcho.Tests.EditMode
{
    public sealed class M6RewardEditModeTests
    {
        [Test]
        public void RewardConfig_ContainsFiveValidRunStats()
        {
            RewardConfig config = AssetDatabase.LoadAssetAtPath<RewardConfig>(
                "Assets/AshenEcho/Configs/RewardConfig.asset");
            Assert.That(config, Is.Not.Null);
            Assert.That(config.FixedSeed, Is.EqualTo(20260726));
            Assert.That(config.Rewards.Count, Is.EqualTo(5));
            Assert.That(config.Rewards.Select(entry => entry.RewardId).Distinct().Count(), Is.EqualTo(5));
            CollectionAssert.AreEquivalent(
                new[]
                {
                    RunStatType.AttackPower,
                    RunStatType.MaxHealth,
                    RunStatType.SkillCooldownReduction,
                    RunStatType.CriticalChance,
                    RunStatType.RollInvulnerability
                },
                config.Rewards.Select(entry => entry.StatType).ToArray());

            ConfigCatalog catalog = AssetDatabase.LoadAssetAtPath<ConfigCatalog>(
                "Assets/AshenEcho/Configs/ConfigCatalog.asset");
            Assert.That(ConfigValidator.Validate(catalog), Is.Empty);
        }

        [Test]
        public void RewardSelection_IsSeededAndHasNoDuplicates()
        {
            RewardConfig config = AssetDatabase.LoadAssetAtPath<RewardConfig>(
                "Assets/AshenEcho/Configs/RewardConfig.asset");
            string[] first = RewardChoiceSelector.Select(config, "room.02.ruins")
                .Select(entry => entry.RewardId)
                .ToArray();
            string[] second = RewardChoiceSelector.Select(config, "room.02.ruins")
                .Select(entry => entry.RewardId)
                .ToArray();

            Assert.That(first.Length, Is.EqualTo(3));
            Assert.That(first.Distinct().Count(), Is.EqualTo(3));
            CollectionAssert.AreEqual(first, second);
        }

        [Test]
        public void RunSession_AppliesAllFiveGrowthTypesAndNewRunClearsThem()
        {
            RunSessionState session = new RunSessionState();
            Assert.That(session.ApplyReward("attack", RunStatType.AttackPower, 0.2f), Is.True);
            Assert.That(session.ApplyReward("health", RunStatType.MaxHealth, 25f), Is.True);
            Assert.That(session.ApplyReward(
                "cooldown",
                RunStatType.SkillCooldownReduction,
                0.2f), Is.True);
            Assert.That(session.ApplyReward("critical", RunStatType.CriticalChance, 0.15f), Is.True);
            Assert.That(session.ApplyReward(
                "roll",
                RunStatType.RollInvulnerability,
                0.12f), Is.True);

            Assert.That(session.AttackDamageMultiplier, Is.EqualTo(1.2f).Within(0.001f));
            Assert.That(session.MaxHealthBonus, Is.EqualTo(25));
            Assert.That(session.SkillCooldownMultiplier, Is.EqualTo(0.8f).Within(0.001f));
            Assert.That(session.CriticalChance, Is.EqualTo(0.15f).Within(0.001f));
            Assert.That(session.RollInvulnerabilityBonus, Is.EqualTo(0.12f).Within(0.001f));
            Assert.That(session.SelectedRewards.Count, Is.EqualTo(5));

            RunProgress.StartNewRun();
            Assert.That(RunProgress.Session.AttackDamageMultiplier, Is.EqualTo(1f));
            Assert.That(RunProgress.Session.MaxHealthBonus, Is.Zero);
            Assert.That(RunProgress.Session.SelectedRewards, Is.Empty);
        }

        [Test]
        public void RunGrowth_CalculationsMatchPlayerConfig()
        {
            RunProgress.StartNewRun();
            PlayerConfig playerConfig = AssetDatabase.LoadAssetAtPath<PlayerConfig>(
                "Assets/AshenEcho/Configs/PlayerConfig.asset");
            SkillConfig skillConfig = AssetDatabase.LoadAssetAtPath<SkillConfig>(
                "Assets/AshenEcho/Configs/AshSlashSkillConfig.asset");
            Assert.That(playerConfig, Is.Not.Null);
            Assert.That(skillConfig, Is.Not.Null);

            RunProgress.Session.ApplyReward("attack", RunStatType.AttackPower, 0.2f);
            RunProgress.Session.ApplyReward("health", RunStatType.MaxHealth, 25f);
            RunProgress.Session.ApplyReward("cooldown", RunStatType.SkillCooldownReduction, 0.2f);
            RunProgress.Session.ApplyReward("critical", RunStatType.CriticalChance, 0.15f);
            RunProgress.Session.ApplyReward("roll", RunStatType.RollInvulnerability, 0.12f);

            HealthRuntime health = new HealthRuntime(playerConfig.MaxHealth);
            health.SetMaximum(
                playerConfig.MaxHealth + RunProgress.Session.MaxHealthBonus,
                true);
            int adjustedDamage = DamageCalculator.Calculate(
                10,
                RunProgress.Session.AttackDamageMultiplier);

            Assert.That(health.Maximum, Is.EqualTo(playerConfig.MaxHealth + 25));
            Assert.That(adjustedDamage, Is.EqualTo(12));
            Assert.That(DamageCalculator.Calculate(adjustedDamage, 2f), Is.EqualTo(24));
            Assert.That(
                skillConfig.Cooldown * RunProgress.Session.SkillCooldownMultiplier,
                Is.EqualTo(skillConfig.Cooldown * 0.8f).Within(0.001f));
            Assert.That(
                playerConfig.RollInvulnerability + RunProgress.Session.RollInvulnerabilityBonus,
                Is.EqualTo(playerConfig.RollInvulnerability + 0.12f).Within(0.001f));

            RunProgress.StartNewRun();
        }

        [Test]
        public void Room02_ContainsWoodenThreeChoicePanel()
        {
            Scene scene = EditorSceneManager.OpenScene(
                "Assets/AshenEcho/Scenes/Room_02_Ruins.unity",
                OpenSceneMode.Single);
            RewardChoicePanel panel = Object.FindObjectOfType<RewardChoicePanel>(true);
            Assert.That(panel, Is.Not.Null);
            SerializedObject serialized = new SerializedObject(panel);
            Assert.That(serialized.FindProperty("choiceButtons").arraySize, Is.EqualTo(3));
            Assert.That(serialized.FindProperty("choiceLabels").arraySize, Is.EqualTo(3));
            Assert.That(serialized.FindProperty("choiceIcons").arraySize, Is.EqualTo(3));
            Assert.That(serialized.FindProperty("statIcons").arraySize, Is.EqualTo(5));
            Assert.That(scene.GetRootGameObjects().Any(root => root.name == "RewardChoiceController"),
                Is.True);
        }
    }
}

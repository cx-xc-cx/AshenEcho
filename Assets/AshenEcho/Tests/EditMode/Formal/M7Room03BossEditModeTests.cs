using System.Linq;
using AshenEcho.Config;
using AshenEcho.Gameplay;
using AshenEcho.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace AshenEcho.Tests.EditMode
{
    public sealed class M7Room03BossEditModeTests
    {
        [Test]
        public void BossConfig_ContainsCompleteAssetDrivenCombatValues()
        {
            BossConfig config = AssetDatabase.LoadAssetAtPath<BossConfig>(
                "Assets/AshenEcho/Configs/NightBorneBossConfig.asset");
            Assert.That(config, Is.Not.Null);
            Assert.That(config.StableId, Is.EqualTo("boss.nightborne"));
            Assert.That(config.MaxHealth, Is.EqualTo(420));
            Assert.That(config.PresentationScale, Is.EqualTo(3));
            Assert.That(config.PhaseTwoThreshold, Is.EqualTo(0.5f).Within(0.001f));
            Assert.That(config.DetectRange, Is.GreaterThan(config.DashRange));
            Assert.That(config.DashRange, Is.GreaterThan(config.MeleeRange));
            Assert.That(config.MeleeDamage, Is.GreaterThan(0));
            Assert.That(config.ComboDamage, Is.GreaterThan(config.MeleeDamage));
            Assert.That(config.DashDamage, Is.GreaterThan(config.ComboDamage));
            Assert.That(config.ProjectileDamage, Is.GreaterThan(0));
            Assert.That(config.TelegraphDuration, Is.GreaterThan(0f));
            Assert.That(config.PhaseTwoCooldownMultiplier, Is.LessThan(1f));
            Assert.That(config.PhaseTwoSpeedMultiplier, Is.GreaterThan(1f));
        }

        [Test]
        public void NightBornePrefab_IsIntegerThreeTimesAndCombatReady()
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(
                "Assets/AshenEcho/Prefabs/Bosses/NightBorne.prefab");
            Assert.That(prefab, Is.Not.Null);
            Assert.That(prefab.transform.localScale, Is.EqualTo(Vector3.one * 3f));
            Assert.That(prefab.GetComponent<NightBorneBossController>(), Is.Not.Null);
            Assert.That(prefab.GetComponent<Rigidbody2D>(), Is.Not.Null);
            Assert.That(prefab.GetComponent<Animator>(), Is.Not.Null);
            Assert.That(prefab.GetComponent<Collider2D>(), Is.Not.Null);
            Assert.That(prefab.transform.Find("ProjectileOrigin"), Is.Not.Null);

            SerializedObject serialized =
                new SerializedObject(prefab.GetComponent<NightBorneBossController>());
            Assert.That(serialized.FindProperty("config").objectReferenceValue, Is.Not.Null);
            Assert.That(serialized.FindProperty("projectilePrefab").objectReferenceValue, Is.Not.Null);
        }

        [Test]
        public void ArrowPrefab_UsesProvidedProjectileArt()
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(
                "Assets/AshenEcho/Prefabs/Projectiles/NightBorneArrow.prefab");
            Assert.That(prefab, Is.Not.Null);
            Assert.That(prefab.GetComponent<NightBorneProjectile>(), Is.Not.Null);
            Assert.That(prefab.GetComponent<Collider2D>().isTrigger, Is.True);
            Sprite sprite = prefab.GetComponent<SpriteRenderer>().sprite;
            Assert.That(sprite, Is.Not.Null);
            Assert.That(
                AssetDatabase.GetAssetPath(sprite),
                Is.EqualTo("Assets/AshenEcho/Art/Projectiles/Arrow01.png"));
        }

        [Test]
        public void Room03_ContainsBossRoomAndChineseVictoryUi()
        {
            Scene scene = EditorSceneManager.OpenScene(
                "Assets/AshenEcho/Scenes/Room_03_MoonAltar.unity",
                OpenSceneMode.Single);
            Assert.That(scene.name, Is.EqualTo("Room_03_MoonAltar"));
            Assert.That(Object.FindObjectOfType<NightBorneBossController>(), Is.Not.Null);
            Assert.That(Object.FindObjectOfType<BossRoomController>(), Is.Not.Null);
            Assert.That(Object.FindObjectOfType<PlayerController2D>(), Is.Not.Null);

            Text[] texts = Object.FindObjectsOfType<Text>(true);
            Assert.That(texts.Any(text => text.text.Contains("月蚀终结")), Is.True);
            Assert.That(texts.Any(text => text.text.Contains("返回标题")), Is.True);
            Assert.That(texts.Any(text => text.text.Contains("第二阶段")), Is.False);
            Assert.That(
                Object.FindObjectsOfType<TextMesh>(true)
                    .Any(text => text.text.Contains("第三关")),
                Is.True);
        }

        [Test]
        public void Room02Exit_RequiresRewardAndTargetsRoom03()
        {
            EditorSceneManager.OpenScene(
                "Assets/AshenEcho/Scenes/Room_02_Ruins.unity",
                OpenSceneMode.Single);
            ExitPortal portal = Object.FindObjectOfType<ExitPortal>();
            Assert.That(portal, Is.Not.Null);
            SerializedObject serialized = new SerializedObject(portal);
            Assert.That(
                serialized.FindProperty("destinationScene").stringValue,
                Is.EqualTo("Room_03_MoonAltar"));
            Assert.That(serialized.FindProperty("requireRoomReward").boolValue, Is.True);
        }

        [Test]
        public void BuildSettings_ContainsThreeFormalRoomsInOrder()
        {
            string[] scenes = EditorBuildSettings.scenes
                .Where(scene => scene.enabled)
                .Select(scene => scene.path)
                .ToArray();
            CollectionAssert.AreEqual(
                new[]
                {
                    "Assets/AshenEcho/Scenes/Bootstrap.unity",
                    "Assets/AshenEcho/Scenes/Title.unity",
                    "Assets/AshenEcho/Scenes/Loading.unity",
                    "Assets/AshenEcho/Scenes/Room_01_Entrance.unity",
                    "Assets/AshenEcho/Scenes/Room_02_Ruins.unity",
                    "Assets/AshenEcho/Scenes/Room_03_MoonAltar.unity"
                },
                scenes);
        }
    }
}

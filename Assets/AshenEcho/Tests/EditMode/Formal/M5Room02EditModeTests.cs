using System.Linq;
using AshenEcho.Config;
using AshenEcho.Core;
using AshenEcho.Gameplay;
using AshenEcho.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AshenEcho.Tests.EditMode
{
    public sealed class M5Room02EditModeTests
    {
        [Test]
        public void RunSession_CompletionAndRewardClaimAreIdempotent()
        {
            RunSessionState session = new RunSessionState();
            Assert.That(session.TryClaimRoomReward("room.02.ruins"), Is.False);
            Assert.That(session.MarkRoomComplete("room.02.ruins"), Is.True);
            Assert.That(session.MarkRoomComplete("room.02.ruins"), Is.False);
            Assert.That(session.TryClaimRoomReward("room.02.ruins"), Is.True);
            Assert.That(session.TryClaimRoomReward("room.02.ruins"), Is.False);
            Assert.That(session.HasClaimedRoomReward("room.02.ruins"), Is.True);
        }

        [Test]
        public void SoldierElite_ConfigPrefabAndControllerAreComplete()
        {
            EliteEnemyConfig config = AssetDatabase.LoadAssetAtPath<EliteEnemyConfig>(
                "Assets/AshenEcho/Configs/SoldierEliteConfig.asset");
            ConfigCatalog catalog = AssetDatabase.LoadAssetAtPath<ConfigCatalog>(
                "Assets/AshenEcho/Configs/ConfigCatalog.asset");
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(
                "Assets/AshenEcho/Prefabs/Enemies/Soldier_Elite_Prototype.prefab");
            AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(
                "Assets/AshenEcho/Animations/SoldierElite.controller");

            Assert.That(config, Is.Not.Null);
            Assert.That(catalog.TryGet("enemy.soldier.elite.prototype", out EliteEnemyConfig found),
                Is.True);
            Assert.That(found, Is.SameAs(config));
            Assert.That(config.ThrustRange, Is.GreaterThan(config.AttackRange));
            Assert.That(prefab, Is.Not.Null);
            Assert.That(prefab.GetComponent<SoldierEliteController>(), Is.Not.Null);
            Assert.That(controller, Is.Not.Null);

            string[] stateNames = controller.layers[0].stateMachine.states
                .Select(item => item.state.name)
                .ToArray();
            CollectionAssert.IsSubsetOf(
                new[] { "Idle", "Move", "Attack1", "Attack2", "Thrust", "Hurt", "Death" },
                stateNames);
        }

        [TestCase("Soldier_Idle.png", 6)]
        [TestCase("Soldier_Walk.png", 8)]
        [TestCase("Soldier_Attack01.png", 6)]
        [TestCase("Soldier_Attack02.png", 6)]
        [TestCase("Soldier_Attack03.png", 9)]
        [TestCase("Soldier_Hurt.png", 4)]
        [TestCase("Soldier_Death.png", 4)]
        public void SoldierSheets_HaveExpectedFrameCounts(string file, int expected)
        {
            string path = "Assets/AshenEcho/Art/Characters/Enemies/Soldier/" + file;
            Sprite[] sprites = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().ToArray();
            Assert.That(sprites.Length, Is.EqualTo(expected), path);
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            Assert.That(importer, Is.Not.Null);
            Assert.That(importer.spritePixelsPerUnit, Is.EqualTo(32f));
            Assert.That(importer.filterMode, Is.EqualTo(FilterMode.Point));
            Assert.That(importer.mipmapEnabled, Is.False);
            Assert.That(importer.textureCompression, Is.EqualTo(TextureImporterCompression.Uncompressed));
        }

        [Test]
        public void Room02AndRoom01Connection_AreGenerated()
        {
            string room02 = "Assets/AshenEcho/Scenes/Room_02_Ruins.unity";
            Assert.That(AssetDatabase.LoadMainAssetAtPath(room02), Is.Not.Null);
            Assert.That(
                EditorBuildSettings.scenes.Any(scene => scene.enabled && scene.path == room02),
                Is.True);

            Scene room02Scene = EditorSceneManager.OpenScene(room02, OpenSceneMode.Single);
            Assert.That(Object.FindObjectOfType<WaveRoomController>(), Is.Not.Null);
            Assert.That(room02Scene.GetRootGameObjects().Any(root => root.name == "EntryDoor"), Is.True);
            Assert.That(room02Scene.GetRootGameObjects().Any(root => root.name == "ExitDoor"), Is.True);

            EditorSceneManager.OpenScene(
                "Assets/AshenEcho/Scenes/Room_01_Entrance.unity",
                OpenSceneMode.Single);
            ExitPortal portal = Object.FindObjectOfType<ExitPortal>();
            SerializedObject serialized = new SerializedObject(portal);
            Assert.That(
                serialized.FindProperty("destinationScene").stringValue,
                Is.EqualTo("Room_02_Ruins"));
        }
    }
}

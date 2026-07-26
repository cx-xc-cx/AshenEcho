using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace AshenEcho.ArtCompatibility.Tests
{
    public sealed class ArtCompatibilityImportTests
    {
        private static readonly string[] TexturePaths =
        {
            "Assets/AshenEcho/Art/Compatibility/Player/Player_Idle.png",
            "Assets/AshenEcho/Art/Compatibility/Player/Player_Run.png",
            "Assets/AshenEcho/Art/Compatibility/Player/Player_Attack.png",
            "Assets/AshenEcho/Art/Compatibility/Enemies/Orc/Orc_Idle.png",
            "Assets/AshenEcho/Art/Compatibility/Enemies/Orc/Orc_Walk.png",
            "Assets/AshenEcho/Art/Compatibility/Enemies/Orc/Orc_Attack01.png",
            "Assets/AshenEcho/Art/Compatibility/Enemies/Soldier/Soldier_Idle.png",
            "Assets/AshenEcho/Art/Compatibility/Enemies/Soldier/Soldier_Walk.png",
            "Assets/AshenEcho/Art/Compatibility/Enemies/Soldier/Soldier_Attack01.png",
            "Assets/AshenEcho/Art/Compatibility/Enemies/BloodMonster/BloodMonster_Idle.png",
            "Assets/AshenEcho/Art/Compatibility/Enemies/BloodMonster/BloodMonster_Walk.png",
            "Assets/AshenEcho/Art/Compatibility/Enemies/BloodMonster/BloodMonster_Attack01.png",
            "Assets/AshenEcho/Art/Compatibility/Enemies/Demon/Demon_Idle.png",
            "Assets/AshenEcho/Art/Compatibility/Enemies/Demon/Demon_Walk.png",
            "Assets/AshenEcho/Art/Compatibility/Enemies/Demon/Demon_Attack01.png",
            "Assets/AshenEcho/Art/Compatibility/Boss/NightBorne.png",
            "Assets/AshenEcho/Art/Compatibility/Environment/Tiles.png",
            "Assets/AshenEcho/Art/Compatibility/Environment/Background_0.png",
            "Assets/AshenEcho/Art/Compatibility/Environment/brush.png",
            "Assets/AshenEcho/Art/Compatibility/UI/MediavelFree.png"
        };

        [Test]
        public void CompatibilityTextures_UsePixelSafeSettings()
        {
            foreach (string path in TexturePaths)
            {
                TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
                Assert.That(importer, Is.Not.Null, $"Missing TextureImporter: {path}");
                Assert.That(importer.filterMode, Is.EqualTo(FilterMode.Point), path);
                Assert.That(importer.mipmapEnabled, Is.False, path);
                Assert.That(importer.textureCompression, Is.EqualTo(TextureImporterCompression.Uncompressed), path);
                Assert.That(importer.spritePixelsPerUnit, Is.EqualTo(32f), path);
            }
        }

        [TestCase("Assets/AshenEcho/Art/Compatibility/Player/Player_Idle.png", 10)]
        [TestCase("Assets/AshenEcho/Art/Compatibility/Player/Player_Run.png", 10)]
        [TestCase("Assets/AshenEcho/Art/Compatibility/Player/Player_Attack.png", 4)]
        [TestCase("Assets/AshenEcho/Art/Compatibility/Enemies/Orc/Orc_Idle.png", 6)]
        [TestCase("Assets/AshenEcho/Art/Compatibility/Enemies/Orc/Orc_Walk.png", 8)]
        [TestCase("Assets/AshenEcho/Art/Compatibility/Enemies/Orc/Orc_Attack01.png", 6)]
        [TestCase("Assets/AshenEcho/Art/Compatibility/Enemies/Soldier/Soldier_Idle.png", 6)]
        [TestCase("Assets/AshenEcho/Art/Compatibility/Enemies/Soldier/Soldier_Walk.png", 8)]
        [TestCase("Assets/AshenEcho/Art/Compatibility/Enemies/Soldier/Soldier_Attack01.png", 6)]
        [TestCase("Assets/AshenEcho/Art/Compatibility/Enemies/BloodMonster/BloodMonster_Idle.png", 6)]
        [TestCase("Assets/AshenEcho/Art/Compatibility/Enemies/BloodMonster/BloodMonster_Walk.png", 8)]
        [TestCase("Assets/AshenEcho/Art/Compatibility/Enemies/BloodMonster/BloodMonster_Attack01.png", 8)]
        [TestCase("Assets/AshenEcho/Art/Compatibility/Enemies/Demon/Demon_Idle.png", 6)]
        [TestCase("Assets/AshenEcho/Art/Compatibility/Enemies/Demon/Demon_Walk.png", 8)]
        [TestCase("Assets/AshenEcho/Art/Compatibility/Enemies/Demon/Demon_Attack01.png", 7)]
        [TestCase("Assets/AshenEcho/Art/Compatibility/Boss/NightBorne.png", 55)]
        public void CharacterSheets_HaveExpectedFrameCounts(string path, int expected)
        {
            int count = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().Count();
            Assert.That(count, Is.EqualTo(expected), path);
        }

        [Test]
        public void GeneratedSceneAndControllers_Exist()
        {
            Assert.That(
                AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/AshenEcho/Scenes/ArtCompatibility.unity"),
                Is.Not.Null);
            Assert.That(
                AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(
                    "Assets/AshenEcho/ArtCompatibility/Generated/Animations/Player.controller"),
                Is.Not.Null);
            Assert.That(
                AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(
                    "Assets/AshenEcho/ArtCompatibility/Generated/Animations/Orc.controller"),
                Is.Not.Null);
            Assert.That(
                AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(
                    "Assets/AshenEcho/ArtCompatibility/Generated/Animations/Soldier.controller"),
                Is.Not.Null);
            Assert.That(
                AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(
                    "Assets/AshenEcho/ArtCompatibility/Generated/Animations/BloodMonster.controller"),
                Is.Not.Null);
            Assert.That(
                AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(
                    "Assets/AshenEcho/ArtCompatibility/Generated/Animations/Demon.controller"),
                Is.Not.Null);
            Assert.That(
                AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(
                    "Assets/AshenEcho/ArtCompatibility/Generated/Animations/Boss.controller"),
                Is.Not.Null);
        }

        [TestCase("Boss_Idle", 9)]
        [TestCase("Boss_Move", 6)]
        [TestCase("Boss_Attack", 12)]
        [TestCase("Boss_Hurt", 5)]
        [TestCase("Boss_Death", 23)]
        public void BossSheet_HasExpectedStateFrameCounts(string prefix, int expected)
        {
            int count = AssetDatabase
                .LoadAllAssetsAtPath("Assets/AshenEcho/Art/Compatibility/Boss/NightBorne.png")
                .OfType<Sprite>()
                .Count(sprite => sprite.name.StartsWith(prefix));
            Assert.That(count, Is.EqualTo(expected), prefix);
        }

        [Test]
        public void GeneratedScene_HasInteractiveButtonsAndCollisionReference()
        {
            EditorSceneManager.OpenScene(
                "Assets/AshenEcho/Scenes/ArtCompatibility.unity",
                OpenSceneMode.Single);

            Assert.That(Object.FindObjectOfType<EventSystem>(), Is.Not.Null);
            Assert.That(GameObject.Find("CollisionReferenceLine"), Is.Not.Null);

            GameObject collisionReference = GameObject.Find("CollisionReference");
            Assert.That(collisionReference, Is.Not.Null);
            Assert.That(collisionReference.GetComponent<BoxCollider2D>(), Is.Not.Null);

            foreach (string buttonName in new[] { "IdleButton", "MoveButton", "AttackButton" })
            {
                Button button = GameObject.Find(buttonName)?.GetComponent<Button>();
                Assert.That(button, Is.Not.Null, buttonName);
                Assert.That(button.onClick.GetPersistentEventCount(), Is.EqualTo(1), buttonName);
            }
        }
    }
}

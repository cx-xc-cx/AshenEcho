using System.Linq;
using AshenEcho.Config;
using AshenEcho.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace AshenEcho.Tests.EditMode
{
    public sealed class ChineseLocalizationEditModeTests
    {
        [Test]
        public void RewardConfig_UsesSimplifiedChinese()
        {
            RewardConfig config = AssetDatabase.LoadAssetAtPath<RewardConfig>(
                "Assets/AshenEcho/Configs/RewardConfig.asset");
            Assert.That(config, Is.Not.Null);
            Assert.That(config.Rewards, Has.Count.EqualTo(5));
            Assert.That(config.Rewards.All(entry =>
                ContainsChinese(entry.DisplayName) && ContainsChinese(entry.Description)), Is.True);
        }

        [TestCase("Title", "Title", "灰烬回响")]
        [TestCase("Title", "Subtitle", "横版像素动作 · 轻量肉鸽")]
        [TestCase("Loading", "LoadingLabel", "正在聚拢余烬……")]
        [TestCase("Room_01_Entrance", "HealthLabel", "生命")]
        [TestCase("Room_02_Ruins", "RewardHeader", "选择一项灰烬赐福   [1] [2] [3]")]
        public void ProductionScene_UguiTextIsChinese(
            string sceneName,
            string objectName,
            string expected)
        {
            EditorSceneManager.OpenScene(
                $"Assets/AshenEcho/Scenes/{sceneName}.unity",
                OpenSceneMode.Single);
            Text text = Object.FindObjectsOfType<Text>(true)
                .FirstOrDefault(candidate => candidate.name == objectName);
            Assert.That(text, Is.Not.Null);
            Assert.That(text.text, Is.EqualTo(expected));
        }

        [TestCase("Room_01_Entrance", "Tutorial")]
        [TestCase("Room_01_Entrance", "RoomStatus")]
        [TestCase("Room_02_Ruins", "RoomHint")]
        [TestCase("Room_02_Ruins", "WaveStatus")]
        public void ProductionScene_WorldTextContainsChinese(
            string sceneName,
            string objectName)
        {
            EditorSceneManager.OpenScene(
                $"Assets/AshenEcho/Scenes/{sceneName}.unity",
                OpenSceneMode.Single);
            TextMesh text = Object.FindObjectsOfType<TextMesh>(true)
                .FirstOrDefault(candidate => candidate.name == objectName);
            Assert.That(text, Is.Not.Null);
            Assert.That(ContainsChinese(text.text), Is.True);
        }

        private static bool ContainsChinese(string value)
        {
            return !string.IsNullOrWhiteSpace(value) &&
                   value.Any(character => character >= '\u4e00' && character <= '\u9fff');
        }
    }
}

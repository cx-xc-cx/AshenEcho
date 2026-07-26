using System.Collections;
using System.IO;
using System.Linq;
using AshenEcho.Core;
using AshenEcho.Gameplay;
using AshenEcho.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace AshenEcho.Tests.PlayMode
{
    public sealed class RewardChoicePlayModeTests
    {
        [SetUp]
        public void Setup()
        {
            Time.timeScale = 1f;
            RunProgress.StartNewRun();
        }

        [TearDown]
        public void TearDown()
        {
            Time.timeScale = 1f;
        }

        [UnityTest]
        public IEnumerator Title_UsesChineseTextAndDynamicFont()
        {
            SceneManager.LoadScene("Title");
            yield return null;

            Text title = Object.FindObjectsOfType<Text>()
                .First(text => text.name == "Title");
            Text startLabel = Object.FindObjectsOfType<Text>()
                .First(text =>
                    text.name == "Label" &&
                    text.transform.parent != null &&
                    text.transform.parent.name == "StartButton");
            Assert.That(title.text, Is.EqualTo("灰烬回响"));
            Assert.That(startLabel.text, Is.EqualTo("开始游戏  [回车]"));
            Assert.That(title.font, Is.SameAs(ChineseFontProvider.RuntimeFont));
            Assert.That(title.font.HasCharacter('灰'), Is.True);
            CaptureRuntimeFrame("08-title-chinese-runtime.png");
        }

        [UnityTest]
        public IEnumerator Player_ConsumesAllCurrentRunGrowth()
        {
            SceneManager.LoadScene("Room_02_Ruins");
            yield return null;

            PlayerController2D player = Object.FindObjectOfType<PlayerController2D>();
            Assert.That(player, Is.Not.Null);
            int baseMaximum = player.MaxHealth;
            RunProgress.Session.ApplyReward("attack", RunStatType.AttackPower, 0.2f);
            RunProgress.Session.ApplyReward("health", RunStatType.MaxHealth, 25f);
            RunProgress.Session.ApplyReward("cooldown", RunStatType.SkillCooldownReduction, 0.2f);
            RunProgress.Session.ApplyReward("critical", RunStatType.CriticalChance, 0.15f);
            RunProgress.Session.ApplyReward("roll", RunStatType.RollInvulnerability, 0.12f);
            yield return null;

            Assert.That(player.MaxHealth, Is.EqualTo(baseMaximum + 25));
            Assert.That(player.CalculateRunAdjustedAttackDamage(10, 0.9f), Is.EqualTo(12));
            Assert.That(player.CalculateRunAdjustedAttackDamage(10, 0.1f), Is.EqualTo(24));
            Assert.That(player.EffectiveSkillCooldownMultiplier, Is.EqualTo(0.8f).Within(0.001f));
            Assert.That(player.EffectiveRollInvulnerability, Is.EqualTo(0.38f).Within(0.001f));
        }

        [UnityTest]
        public IEnumerator Room02_OffersThreeChoicesAndAppliesExactlyOne()
        {
            SceneManager.LoadScene("Room_02_Ruins");
            yield return null;
            yield return new WaitForFixedUpdate();

            WaveRoomController room = Object.FindObjectOfType<WaveRoomController>();
            RewardChoicePanel panel = Object.FindObjectOfType<RewardChoicePanel>();
            Assert.That(room, Is.Not.Null);
            Assert.That(panel, Is.Not.Null);

            KillActiveEnemies(room);
            yield return new WaitForSeconds(0.9f);
            KillActiveEnemies(room);
            yield return null;

            Assert.That(room.State, Is.EqualTo(WaveRoomState.Completed));
            Assert.That(panel.IsVisible, Is.True);
            Assert.That(Time.timeScale, Is.Zero);
            Assert.That(panel.CurrentChoices.Count, Is.EqualTo(3));
            Assert.That(
                panel.CurrentChoices.Select(entry => entry.RewardId).Distinct().Count(),
                Is.EqualTo(3));
            Text header = Object.FindObjectsOfType<Text>(true)
                .First(text => text.name == "RewardHeader");
            Assert.That(header.text, Does.Contain("选择一项灰烬赐福"));
            Assert.That(header.font, Is.SameAs(ChineseFontProvider.RuntimeFont));
            yield return new WaitForSecondsRealtime(0.35f);
            CaptureRuntimeFrame("07-room02-reward-choice-runtime.png");

            string selectedId = panel.CurrentChoices[0].RewardId;
            Assert.That(panel.SelectChoice(0), Is.True);
            Assert.That(panel.IsVisible, Is.False);
            Assert.That(Time.timeScale, Is.EqualTo(1f));
            Assert.That(RunProgress.Session.SelectedRewards, Is.EqualTo(new[] { selectedId }));
            Assert.That(RunProgress.Session.HasClaimedRoomReward(room.RoomId), Is.True);
            Assert.That(panel.SelectChoice(1), Is.False);
            Assert.That(RunProgress.Session.SelectedRewards.Count, Is.EqualTo(1));
        }

        private static void KillActiveEnemies(WaveRoomController room)
        {
            MonoBehaviour[] snapshot = room.ActiveEnemies.ToArray();
            foreach (MonoBehaviour enemy in snapshot)
            {
                if (enemy is IDamageable damageable && damageable.IsAlive)
                {
                    damageable.TakeDamage(new DamageRequest(
                        9999,
                        enemy.transform.position,
                        Vector2.zero,
                        room));
                }
            }
        }

        private static void CaptureRuntimeFrame(string fileName)
        {
            Camera camera = Camera.main;
            Assert.That(camera, Is.Not.Null);
            const int width = 1280;
            const int height = 720;
            RenderTexture target = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32)
            {
                filterMode = FilterMode.Point,
                antiAliasing = 1
            };
            Texture2D image = new Texture2D(width, height, TextureFormat.RGB24, false);
            RenderTexture previousActive = RenderTexture.active;
            RenderTexture previousTarget = camera.targetTexture;
            try
            {
                camera.targetTexture = target;
                RenderTexture.active = target;
                camera.Render();
                image.ReadPixels(new Rect(0, 0, width, height), 0, 0);
                image.Apply();
                string projectRoot = Directory.GetParent(Application.dataPath).FullName;
                string outputDirectory = Path.Combine(projectRoot, "Docs", "Images");
                Directory.CreateDirectory(outputDirectory);
                File.WriteAllBytes(
                    Path.Combine(outputDirectory, fileName),
                    image.EncodeToPNG());
            }
            finally
            {
                camera.targetTexture = previousTarget;
                RenderTexture.active = previousActive;
                target.Release();
                Object.Destroy(target);
                Object.Destroy(image);
            }
        }
    }
}

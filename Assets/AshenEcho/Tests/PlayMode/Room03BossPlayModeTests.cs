using System.Collections;
using System.IO;
using AshenEcho.Core;
using AshenEcho.Gameplay;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace AshenEcho.Tests.PlayMode
{
    public sealed class Room03BossPlayModeTests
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
        public IEnumerator Room03_NightBorneUsesAllAttackModesAndEntersPhaseTwo()
        {
            SceneManager.LoadScene("Room_03_MoonAltar");
            yield return null;
            yield return new WaitForFixedUpdate();

            NightBorneBossController boss =
                Object.FindObjectOfType<NightBorneBossController>();
            BossRoomController room = Object.FindObjectOfType<BossRoomController>();
            Assert.That(boss, Is.Not.Null);
            Assert.That(room, Is.Not.Null);
            Assert.That(boss.transform.localScale, Is.EqualTo(Vector3.one * 3f));
            Assert.That(boss.MaxHealth, Is.EqualTo(420));
            Assert.That(boss.IsPhaseTwo, Is.False);

            Assert.That(boss.ForceAttack(NightBorneAttackMode.MeleeCombo), Is.True);
            yield return new WaitForSeconds(0.5f);
            Assert.That(boss.DistinctAttackModesUsed & 1, Is.EqualTo(1));

            Assert.That(boss.ForceAttack(NightBorneAttackMode.Dash), Is.True);
            yield return new WaitForSeconds(0.5f);
            Assert.That(boss.DistinctAttackModesUsed & 2, Is.EqualTo(2));

            Assert.That(boss.ForceAttack(NightBorneAttackMode.Ranged), Is.True);
            yield return new WaitForSeconds(0.5f);
            Assert.That(boss.DistinctAttackModesUsed & 4, Is.EqualTo(4));

            boss.TakeDamage(new DamageRequest(211, boss.transform.position, Vector2.zero));
            yield return null;
            Assert.That(boss.CurrentHealth, Is.EqualTo(209));
            Assert.That(boss.IsPhaseTwo, Is.True);
            Text phase = GameObject.Find("BossPhaseLabel").GetComponent<Text>();
            Assert.That(phase.text, Does.Contain("第二阶段"));
            CaptureRuntimeFrame("09-room03-nightborne-combat.png");
        }

        [UnityTest]
        public IEnumerator Room03_KillingBossShowsChineseVictoryAndCompletesRoom()
        {
            SceneManager.LoadScene("Room_03_MoonAltar");
            yield return null;
            yield return new WaitForFixedUpdate();

            NightBorneBossController boss =
                Object.FindObjectOfType<NightBorneBossController>();
            BossRoomController room = Object.FindObjectOfType<BossRoomController>();
            Assert.That(boss, Is.Not.Null);
            Assert.That(room, Is.Not.Null);
            Assert.That(room.IsVictorious, Is.False);

            Assert.That(
                boss.TakeDamage(new DamageRequest(
                    9999,
                    boss.transform.position,
                    Vector2.zero,
                    this)),
                Is.True);
            yield return null;

            Assert.That(boss.IsAlive, Is.False);
            Assert.That(room.IsVictorious, Is.True);
            Assert.That(RunProgress.Session.IsRoomComplete(room.RoomId), Is.True);
            GameObject victory = GameObject.Find("VictoryPanel");
            Assert.That(victory, Is.Not.Null);
            Assert.That(victory.activeInHierarchy, Is.True);
            Text title = GameObject.Find("VictoryTitle").GetComponent<Text>();
            Text button = GameObject.Find("Label").GetComponent<Text>();
            Assert.That(title.text, Is.EqualTo("月蚀终结"));
            Assert.That(button.text, Does.Contain("返回标题"));
            Assert.That(GameObject.Find("BossHealth"), Is.Null);
            Assert.That(GameObject.Find("BossPhaseLabel"), Is.Null);
            yield return new WaitForSeconds(0.2f);
            CaptureRuntimeFrame("09-room03-nightborne-victory.png");
        }

        private static void CaptureRuntimeFrame(string fileName)
        {
            Camera camera = Camera.main;
            Assert.That(camera, Is.Not.Null);
            const int width = 1280;
            const int height = 720;
            RenderTexture target = new RenderTexture(
                width,
                height,
                24,
                RenderTextureFormat.ARGB32)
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

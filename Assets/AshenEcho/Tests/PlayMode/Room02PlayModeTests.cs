using System.Collections;
using System.IO;
using System.Linq;
using AshenEcho.Core;
using AshenEcho.Gameplay;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace AshenEcho.Tests.PlayMode
{
    public sealed class Room02PlayModeTests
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
        public IEnumerator Room02_RunsTwoWavesAndPreventsRepeatRewardClaim()
        {
            SceneManager.LoadScene("Room_02_Ruins");
            yield return null;
            yield return new WaitForFixedUpdate();

            WaveRoomController room = Object.FindObjectOfType<WaveRoomController>();
            Assert.That(room, Is.Not.Null);
            Assert.That(room.State, Is.EqualTo(WaveRoomState.WaveOne));
            Assert.That(room.AliveEnemies, Is.EqualTo(2));
            Assert.That(Object.FindObjectsOfType<OrcController>().Length, Is.EqualTo(2));
            Assert.That(room.ExitOpen, Is.False);

            KillActiveEnemies(room);
            Assert.That(room.State, Is.EqualTo(WaveRoomState.Intermission));
            yield return new WaitForSeconds(0.9f);

            Assert.That(room.State, Is.EqualTo(WaveRoomState.WaveTwo));
            Assert.That(room.AliveEnemies, Is.EqualTo(2));
            SoldierEliteController soldier = Object.FindObjectOfType<SoldierEliteController>();
            Assert.That(soldier, Is.Not.Null);
            Assert.That(Object.FindObjectsOfType<OrcController>().Count(orc => orc.IsAlive), Is.EqualTo(1));
            CaptureRuntimeFrame();

            OrcController waveTwoOrc = Object.FindObjectsOfType<OrcController>()
                .First(orc => orc.IsAlive);
            waveTwoOrc.TakeDamage(new DamageRequest(
                9999,
                waveTwoOrc.transform.position,
                Vector2.zero,
                room));
            PlayerController2D player = Object.FindObjectOfType<PlayerController2D>();
            player.transform.position = soldier.transform.position + Vector3.left * 3f;
            soldier.SendMessage("Update");
            Assert.That(soldier.VisualState, Is.EqualTo(SoldierVisualState.Thrust));
            player.transform.position = soldier.transform.position + Vector3.left * 0.5f;
            yield return new WaitForSeconds(3.1f);
            Assert.That(soldier.DistinctAttackModesUsed & 7, Is.EqualTo(7));

            KillActiveEnemies(room);
            yield return null;
            Assert.That(room.State, Is.EqualTo(WaveRoomState.Completed));
            Assert.That(room.ExitOpen, Is.True);
            Assert.That(RunProgress.Session.IsRoomComplete(room.RoomId), Is.True);
            Assert.That(RunProgress.Session.TryClaimRoomReward(room.RoomId), Is.True);
            Assert.That(RunProgress.Session.TryClaimRoomReward(room.RoomId), Is.False);

            SceneManager.LoadScene("Room_02_Ruins");
            yield return null;
            WaveRoomController reentered = Object.FindObjectOfType<WaveRoomController>();
            Assert.That(reentered.State, Is.EqualTo(WaveRoomState.Completed));
            Assert.That(reentered.AliveEnemies, Is.EqualTo(0));
            Assert.That(RunProgress.Session.TryClaimRoomReward(reentered.RoomId), Is.False);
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

        private static void CaptureRuntimeFrame()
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
                    Path.Combine(outputDirectory, "06-room02-wave2-runtime.png"),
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

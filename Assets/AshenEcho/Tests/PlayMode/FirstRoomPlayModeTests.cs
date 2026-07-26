using System.Collections;
using System.IO;
using AshenEcho.Core;
using AshenEcho.Gameplay;
using AshenEcho.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace AshenEcho.Tests.PlayMode
{
    public sealed class FirstRoomPlayModeTests
    {
        private Keyboard keyboard;

        [SetUp]
        public void Setup()
        {
            Time.timeScale = 1f;
        }

        [TearDown]
        public void TearDown()
        {
            Time.timeScale = 1f;
            if (keyboard != null && keyboard.added)
            {
                InputSystem.RemoveDevice(keyboard);
            }
        }

        [UnityTest]
        public IEnumerator TitleLoadingAndRoom_FormAPlayableFlow()
        {
            SceneManager.LoadScene("Title");
            yield return null;
            TitleController title = Object.FindObjectOfType<TitleController>();
            Assert.That(title, Is.Not.Null);

            title.StartGame();
            float deadline = Time.realtimeSinceStartup + 8f;
            while (SceneManager.GetActiveScene().name != "Room_01_Entrance" &&
                   Time.realtimeSinceStartup < deadline)
            {
                yield return null;
            }

            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo("Room_01_Entrance"));
            Assert.That(Object.FindObjectOfType<PlayerController2D>(), Is.Not.Null);
            Assert.That(Object.FindObjectOfType<OrcController>(), Is.Not.Null);
            Assert.That(Object.FindObjectOfType<RoomController>(), Is.Not.Null);
        }

        [UnityTest]
        public IEnumerator PlayerActionsEnemyAndExit_WorkInTheRunningRoom()
        {
            SceneManager.LoadScene("Room_01_Entrance");
            yield return new WaitForFixedUpdate();
            yield return new WaitForFixedUpdate();

            PlayerController2D player = Object.FindObjectOfType<PlayerController2D>();
            OrcController orc = Object.FindObjectOfType<OrcController>();
            RoomController room = Object.FindObjectOfType<RoomController>();
            Assert.That(player, Is.Not.Null);
            Assert.That(orc, Is.Not.Null);
            Assert.That(room.ExitOpen, Is.False);
            keyboard = InputSystem.AddDevice<Keyboard>();
            InputSystem.Update();

            SendKeysToPlayer(player, Key.D);
            Assert.That(Keyboard.current, Is.SameAs(keyboard));
            Assert.That(keyboard.dKey.isPressed, Is.True);
            player.SendMessage("FixedUpdate");
            Assert.That(player.GetComponent<Rigidbody2D>().velocity.x, Is.GreaterThan(0f));
            yield return new WaitForFixedUpdate();
            yield return new WaitForFixedUpdate();
            ReleaseKeys(player);

            SendKeysToPlayer(player, Key.K);
            ReleaseKeys(player);
            Assert.That(player.VisualState, Is.EqualTo(CharacterVisualState.Roll));
            yield return new WaitForSeconds(0.6f);

            SendKeysToPlayer(player, Key.L);
            ReleaseKeys(player);
            Assert.That(player.VisualState, Is.EqualTo(CharacterVisualState.Skill));
            Assert.That(player.SkillCooldownRemaining, Is.GreaterThan(0f));
            yield return new WaitForSeconds(0.3f);

            SendKeysToPlayer(player, Key.Space);
            ReleaseKeys(player);
            yield return new WaitForFixedUpdate();
            Assert.That(player.GetComponent<Rigidbody2D>().velocity.y, Is.GreaterThan(0f));

            SendKeysToPlayer(player, Key.Escape);
            ReleaseKeys(player);
            Assert.That(Time.timeScale, Is.EqualTo(0f));
            SendKeysToPlayer(player, Key.Escape);
            ReleaseKeys(player);
            Assert.That(Time.timeScale, Is.EqualTo(1f));

            player.transform.position = orc.transform.position + Vector3.left * 0.8f;
            player.GetComponent<Rigidbody2D>().velocity = Vector2.zero;
            SendKeysToPlayer(player, Key.J);
            ReleaseKeys(player);
            Assert.That(
                player.VisualState == CharacterVisualState.Attack1 ||
                player.VisualState == CharacterVisualState.Attack2,
                Is.True);

            Assert.That(orc.TakeDamage(new DamageRequest(9999, orc.transform.position, Vector2.zero, player)),
                Is.True);
            yield return null;
            Assert.That(orc.IsAlive, Is.False);
            Assert.That(room.ExitOpen, Is.True);

            CaptureRuntimeFrame();

            Assert.That(player.TakeDamage(new DamageRequest(
                9999,
                player.transform.position,
                Vector2.zero,
                orc)), Is.True);
            Assert.That(player.IsAlive, Is.False);
            Assert.That(player.VisualState, Is.EqualTo(CharacterVisualState.Death));
        }

        private void SendKeysToPlayer(PlayerController2D player, params Key[] keys)
        {
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));
            InputSystem.Update();
            keyboard.MakeCurrent();
            player.SendMessage("Update");
        }

        private void ReleaseKeys(PlayerController2D player)
        {
            InputSystem.QueueStateEvent(keyboard, new KeyboardState());
            InputSystem.Update();
            keyboard.MakeCurrent();
            player.SendMessage("Update");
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
                    Path.Combine(outputDirectory, "04-first-room-runtime.png"),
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

using System;
using AshenEcho.Config;
using AshenEcho.Core;
using UnityEngine;

namespace AshenEcho.Gameplay
{
    public sealed class RoomController : MonoBehaviour
    {
        [SerializeField] private RoomConfig config;
        [SerializeField] private Collider2D exitBlocker;
        [SerializeField] private SpriteRenderer exitRenderer;
        [SerializeField] private TextMesh statusText;

        private RoomRuntimeState runtime;
        public bool ExitOpen => runtime != null && runtime.ExitOpen;
        public event Action ExitOpened;

        public void Configure(
            RoomConfig configured,
            Collider2D configuredExitBlocker,
            SpriteRenderer configuredExitRenderer,
            TextMesh configuredStatus)
        {
            config = configured;
            exitBlocker = configuredExitBlocker;
            exitRenderer = configuredExitRenderer;
            statusText = configuredStatus;
        }

        private void Awake()
        {
            runtime = new RoomRuntimeState(config == null ? 1 : config.EnemyCount);
            RefreshExit();
        }

        public void RegisterEnemyDefeated(OrcController enemy)
        {
            runtime.RegisterEnemyDefeated();
            RefreshExit();
            if (runtime.ExitOpen)
            {
                ExitOpened?.Invoke();
            }
        }

        private void RefreshExit()
        {
            bool open = runtime != null && runtime.ExitOpen;
            if (exitBlocker != null)
            {
                exitBlocker.enabled = !open;
            }

            if (exitRenderer != null)
            {
                exitRenderer.color = open
                    ? new Color(0.28f, 1f, 0.72f, 0.7f)
                    : new Color(1f, 0.22f, 0.25f, 0.75f);
            }

            if (statusText != null)
            {
                statusText.text = open
                    ? "出口已开启  →"
                    : "击败房间中的敌人";
                statusText.color = open
                    ? new Color(0.45f, 1f, 0.75f)
                    : new Color(1f, 0.74f, 0.38f);
            }
        }
    }
}

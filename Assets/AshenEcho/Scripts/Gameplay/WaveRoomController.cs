using System;
using System.Collections;
using System.Collections.Generic;
using AshenEcho.Config;
using AshenEcho.Core;
using UnityEngine;

namespace AshenEcho.Gameplay
{
    public enum WaveRoomState
    {
        Locked,
        WaveOne,
        Intermission,
        WaveTwo,
        Completed
    }

    public sealed class WaveRoomController : MonoBehaviour
    {
        [SerializeField] private string roomId = "room.02.ruins";
        [SerializeField] private PlayerController2D player;
        [SerializeField] private EnemyConfig orcConfig;
        [SerializeField] private EliteEnemyConfig soldierConfig;
        [SerializeField] private GameObject orcPrefab;
        [SerializeField] private GameObject soldierPrefab;
        [SerializeField] private Vector3[] waveOneSpawns;
        [SerializeField] private Vector3[] waveTwoOrcSpawns;
        [SerializeField] private Vector3 soldierSpawn;
        [SerializeField] private Collider2D entryBlocker;
        [SerializeField] private Collider2D exitBlocker;
        [SerializeField] private SpriteRenderer entryDoor;
        [SerializeField] private SpriteRenderer exitDoor;
        [SerializeField] private TextMesh statusText;
        [SerializeField, Min(0f)] private float intermissionSeconds = 0.75f;

        private readonly List<MonoBehaviour> activeEnemies = new List<MonoBehaviour>();
        private int aliveEnemies;
        private bool transitionScheduled;

        public WaveRoomState State { get; private set; } = WaveRoomState.Locked;
        public bool ExitOpen => State == WaveRoomState.Completed;
        public int AliveEnemies => aliveEnemies;
        public IReadOnlyList<MonoBehaviour> ActiveEnemies => activeEnemies;
        public string RoomId => roomId;
        public event Action<WaveRoomState> StateChanged;

        public void Configure(
            PlayerController2D configuredPlayer,
            EnemyConfig configuredOrc,
            EliteEnemyConfig configuredSoldier,
            GameObject configuredOrcPrefab,
            GameObject configuredSoldierPrefab,
            Vector3[] configuredWaveOne,
            Vector3[] configuredWaveTwoOrcs,
            Vector3 configuredSoldierSpawn,
            Collider2D configuredEntryBlocker,
            Collider2D configuredExitBlocker,
            SpriteRenderer configuredEntryDoor,
            SpriteRenderer configuredExitDoor,
            TextMesh configuredStatus)
        {
            player = configuredPlayer;
            orcConfig = configuredOrc;
            soldierConfig = configuredSoldier;
            orcPrefab = configuredOrcPrefab;
            soldierPrefab = configuredSoldierPrefab;
            waveOneSpawns = configuredWaveOne;
            waveTwoOrcSpawns = configuredWaveTwoOrcs;
            soldierSpawn = configuredSoldierSpawn;
            entryBlocker = configuredEntryBlocker;
            exitBlocker = configuredExitBlocker;
            entryDoor = configuredEntryDoor;
            exitDoor = configuredExitDoor;
            statusText = configuredStatus;
        }

        private void Start()
        {
            if (RunProgress.Session.IsRoomComplete(roomId))
            {
                SetState(WaveRoomState.Completed);
                return;
            }

            SpawnWaveOne();
        }

        private void SpawnWaveOne()
        {
            ClearEnemyList();
            foreach (Vector3 position in waveOneSpawns ?? Array.Empty<Vector3>())
            {
                SpawnOrc(position);
            }

            SetState(WaveRoomState.WaveOne);
        }

        private IEnumerator StartWaveTwoAfterDelay()
        {
            transitionScheduled = true;
            SetState(WaveRoomState.Intermission);
            yield return new WaitForSeconds(intermissionSeconds);
            ClearEnemyList();
            foreach (Vector3 position in waveTwoOrcSpawns ?? Array.Empty<Vector3>())
            {
                SpawnOrc(position);
            }

            SpawnSoldier(soldierSpawn);
            transitionScheduled = false;
            SetState(WaveRoomState.WaveTwo);
        }

        private void SpawnOrc(Vector3 position)
        {
            GameObject instance = Instantiate(orcPrefab, position, Quaternion.identity);
            instance.name = "Orc_Wave_Prototype";
            OrcController orc = instance.GetComponent<OrcController>();
            orc.Configure(orcConfig, player, null);
            orc.Died += OnEnemyDied;
            activeEnemies.Add(orc);
            aliveEnemies++;
        }

        private void SpawnSoldier(Vector3 position)
        {
            GameObject instance = Instantiate(soldierPrefab, position, Quaternion.identity);
            instance.name = "Soldier_Elite_Prototype";
            SoldierEliteController soldier = instance.GetComponent<SoldierEliteController>();
            soldier.Configure(soldierConfig, player);
            soldier.Died += OnEnemyDied;
            activeEnemies.Add(soldier);
            aliveEnemies++;
        }

        private void OnEnemyDied()
        {
            aliveEnemies = Mathf.Max(0, aliveEnemies - 1);
            if (aliveEnemies > 0 || transitionScheduled)
            {
                RefreshPresentation();
                return;
            }

            if (State == WaveRoomState.WaveOne)
            {
                StartCoroutine(StartWaveTwoAfterDelay());
            }
            else if (State == WaveRoomState.WaveTwo)
            {
                RunProgress.Session.MarkRoomComplete(roomId);
                SetState(WaveRoomState.Completed);
            }
        }

        private void SetState(WaveRoomState state)
        {
            State = state;
            RefreshPresentation();
            StateChanged?.Invoke(state);
        }

        private void RefreshPresentation()
        {
            bool completed = State == WaveRoomState.Completed;
            if (entryBlocker != null)
            {
                entryBlocker.enabled = !completed;
            }

            if (exitBlocker != null)
            {
                exitBlocker.enabled = !completed;
            }

            Color doorColor = completed
                ? new Color(0.28f, 1f, 0.72f, 0.72f)
                : new Color(0.88f, 0.25f, 0.2f, 0.82f);
            if (entryDoor != null)
            {
                entryDoor.color = doorColor;
            }

            if (exitDoor != null)
            {
                exitDoor.color = doorColor;
            }

            if (statusText != null)
            {
                switch (State)
                {
                    case WaveRoomState.WaveOne:
                        statusText.text = $"第 1 / 2 波   剩余敌人 {aliveEnemies}";
                        break;
                    case WaveRoomState.Intermission:
                        statusText.text = "本波敌人已清除";
                        break;
                    case WaveRoomState.WaveTwo:
                        statusText.text = $"第 2 / 2 波   精英士兵 + 兽人   {aliveEnemies}";
                        break;
                    case WaveRoomState.Completed:
                        statusText.text = "遗迹已清除   出口开启";
                        break;
                    default:
                        statusText.text = "房间封锁";
                        break;
                }

                statusText.color = completed
                    ? new Color(0.45f, 1f, 0.75f)
                    : new Color(1f, 0.76f, 0.38f);
            }
        }

        private void ClearEnemyList()
        {
            activeEnemies.Clear();
            aliveEnemies = 0;
        }
    }
}

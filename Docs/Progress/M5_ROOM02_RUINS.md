# M5 Room 02 Ruins and Enemy Waves

Date: 2026-07-26  
Status: **Complete**

## Outcome

`Room_02_Ruins` is a second playable combat room reached from the Room 01 exit.
The room locks both doors and runs a state machine:

1. Wave One — two melee Orc prototypes.
2. Intermission — short cleared state.
3. Wave Two — one Orc plus one Soldier elite prototype.
4. Completed — both doors open and current-run completion is recorded.

Re-entering a completed room during the same run does not respawn the waves.
`RunSessionState.TryClaimRoomReward(roomId)` succeeds only once, so the next
reward milestone cannot grant duplicate rewards by repeated scene entry.

## Soldier elite

The Soldier prototype uses seven animation states:

- Idle and Move;
- Attack1 light strike;
- Attack2 melee combo;
- Thrust using Attack03;
- Hurt and Death.

`EliteEnemyConfig` owns health, detection/attack/thrust ranges, movement and
thrust speed, cooldowns and damage values. PlayMode validation forces all three
attack modes to execute in the running room.

## Art boundary

Orc and Soldier remain mixed-perspective prototype art. The room/wave logic
depends on prefabs and controller interfaces rather than sprite identities, so
future compatible side-view enemies can replace them without rewriting the
room state machine.

## Evidence

- Runtime screenshot: `Docs/Images/06-room02-wave2-runtime.png`
- EditMode XML: `Docs/Tests/M5-EditMode-final.xml` — 49/49 passed
- PlayMode XML: `Docs/Tests/M5-PlayMode-final.xml` — 3/3 passed
- Pipeline log: `Logs/M5Room02Pipeline.log`
- Idempotency log: `Logs/M5-idempotency-rerun.log`

The next unfinished milestone is reward three-choice and current-run stat
growth. It was not started during M5.

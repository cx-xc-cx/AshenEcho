# Prompt 1 Validation Record

Date: 2026-07-26  
Unity: `2022.3.62f3c1 (1623fc0bbb97)`

## Compile and generation

- Formal builder returned code 0.
- Idempotency rerun returned code 0.
- C# compiler errors: none.
- Active Input Handling: Both (`activeInputHandler: 2`).
- Build scenes: Bootstrap, Title, Loading, Room_01_Entrance.
- Project is not a Git repository; no commit was created.

## Final automated tests

| Suite | Total | Passed | Failed | Skipped | NUnit duration |
|---|---:|---:|---:|---:|---:|
| EditMode | 39 | 39 | 0 | 0 | 0.2172007 s |
| PlayMode | 2 | 2 | 0 | 0 | 1.3229604 s |

EditMode covers import compatibility plus stable-ID lookup, config validation,
damage, health, cooldown, weighted reward selection, required scenes/prefabs
and NightBorne's integer 3× config/prefab.

PlayMode loads Title → Loading → Room, exercises the Input System path for
movement, jump, roll, Ash Slash, pause and attack, defeats the Orc to open the
exit, verifies Player death, and captures the running room.

## Visual evidence

- `Docs/Images/04-first-room-runtime.png` — 1280×720 render from the active
  PlayMode camera after the Orc defeat opened the exit.
- `Docs/Images/05-nightborne-config-inspector.png` — actual Unity 2022.3
  Inspector with stable ID `boss.nightborne`, max health 420, presentation
  scale 3 and phase-two threshold 0.5.

Both images were inspected at original resolution.

## Test runner shutdown

This Unity editor build can finish the NUnit XML and then remain active during
EditMode shutdown. The bounded runner therefore:

1. waits up to 45 seconds for valid fresh XML;
2. grants eight seconds for normal exit;
3. stops only the recorded test PID if still present.

The final EditMode XML passed 39/39 and then required that exact-PID watchdog.
Final PlayMode passed 2/2 and exited normally with code 0. No AshenEcho Unity
process was intentionally left running.

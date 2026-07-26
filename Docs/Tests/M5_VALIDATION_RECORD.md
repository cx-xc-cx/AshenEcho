# M5 Validation Record

Date: 2026-07-26  
Unity: `2022.3.62f3c1 (1623fc0bbb97)`

## Build and repeatability

- Initial M5 compile: return code 0.
- Initial M5 builder: return code 0.
- Idempotency rerun: return code 0.
- The rerun preserved SoldierElite Controller, Config, ConfigCatalog entry,
  prefab and Room_02_Ruins scene.
- Room 01 exit and build settings were re-applied deterministically.

## Final tests

| Suite | Total | Passed | Failed | Skipped | NUnit duration |
|---|---:|---:|---:|---:|---:|
| EditMode | 49 | 49 | 0 | 0 | 0.55037 s |
| PlayMode | 3 | 3 | 0 | 0 | 5.5166361 s |

EditMode verifies:

- current-run completion and one-time room reward claims;
- Soldier config/catalog/prefab/controller;
- seven Soldier sheet frame counts and pixel-safe imports;
- seven required Animator states;
- Room 02 scene, entry/exit doors, build inclusion and Room 01 connection.

PlayMode verifies:

- Wave One contains two live Orcs;
- intermission transitions to Wave Two;
- Wave Two contains one Orc and one Soldier;
- Soldier executes Thrust, Attack1 and Attack2 modes;
- defeating Wave Two opens the exit and records completion;
- the room reward token cannot be claimed twice;
- re-entering Room 02 does not respawn waves or restore reward eligibility.

## Visual evidence

`Docs/Images/06-room02-wave2-runtime.png` is a genuine 1280×720 render from the
running PlayMode camera. It shows the second-wave Orc and Soldier, the Player,
red locked doors and the `WAVE 2/2` room-state label.

The final EditMode runner wrote passing XML and then required the existing
exact-PID shutdown watchdog. Final PlayMode exited normally with return code 0.

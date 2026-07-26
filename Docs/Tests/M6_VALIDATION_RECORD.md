# M6 Reward Choice Validation Record

Date: 2026-07-26  
Unity: `2022.3.62f3c1 (1623fc0bbb97)`

## Build and repeatability

- Final M6 builder: return code 0.
- Five UI icons were created with Unity Sprite Editor APIs.
- RewardConfig was migrated from three placeholder drops to five typed boons.
- Room 02 contains exactly one `RewardChoicePanel`.
- Root HUD sorting order is 100, keeping reward cards above world sprites.
- Final idempotency rerun: return code 0 and `Changes: 0`.

## Final tests

| Suite | Total | Passed | Failed | Skipped | NUnit duration |
|---|---:|---:|---:|---:|---:|
| EditMode | 54 | 54 | 0 | 0 | 0.262165 s |
| PlayMode | 5 | 5 | 0 | 0 | 6.6008925 s |

EditMode verifies:

- five valid reward types and catalog validation;
- deterministic fixed-seed selection and no duplicate cards;
- accumulation and new-run reset of all five runtime modifiers;
- health, damage, cooldown and roll calculations;
- three buttons, three labels, three visible-choice icons and five stat icons
  serialized into Room 02.

PlayMode verifies:

- `PlayerController2D` consumes every current-run modifier;
- Room 02 completion presents exactly three unique rewards;
- gameplay pauses while a reward is required and resumes after selection;
- exactly one selected reward is applied;
- a second selection and repeated room claim are rejected;
- all prior Room 01 and Room 02 gameplay tests remain passing.

## Visual evidence

`Docs/Images/07-room02-reward-choice-runtime.png` is a genuine 1280×720
PlayMode render using DX11. It shows the cleared Room 02 behind a darkened
overlay and three wooden reward cards with atlas-derived icons, stable reward
names and numerical effects.

The first PlayMode attempt used `-nographics`; Unity's NullGfxDevice crashed in
the pre-existing `Camera.Render` screenshot path before writing XML. The final
suite was rerun with DX11 and passed 5/5. This is a test-launch correction, not
a suppressed product failure.

The final EditMode run exited normally after writing its passing XML. The final
PlayMode run also exited normally; no exact-PID watchdog termination was needed
for either final result.

## Deferred

- DOTween presentation is intentionally deferred to its own milestone.
- `Room_03_MoonAltar` and NightBorne boss combat were not started in this round.
- A standalone Windows build remains part of later QA.

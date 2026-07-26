# M6 Reward Choice and Current-Run Growth

Date: 2026-07-26  
Status: **Complete**

## Outcome

Clearing both waves in `Room_02_Ruins` now opens one mandatory three-card
reward choice. The panel uses the existing wooden UI atlas, three different
seeded choices and keyboard `[1]`, `[2]`, `[3]` or mouse input.

The choice pauses gameplay until one boon is selected. It then restores the
previous time scale, applies exactly one reward and closes. Re-entering the
room cannot grant another reward for the same completion.

## Configured reward pool

| Stable ID | Current-run effect |
|---|---|
| `reward.attack-power` | +20% attack power |
| `reward.max-health` | +25 maximum health and immediate matching heal |
| `reward.skill-cooldown` | -20% Ash Slash cooldown |
| `reward.critical-chance` | +15% critical chance; critical hits deal 2× |
| `reward.roll-invulnerability` | +0.12 seconds roll invulnerability |

`RewardConfig.fixedSeed` is `20260726`. The room ID is combined with that seed
using a stable hash, so tests and bug reports reproduce the same three choices.
Selection is weighted without replacement.

## Runtime boundary

Static names, descriptions, types, amounts and weights remain in
`RewardConfig`. `RunSessionState` is a plain runtime C# object that owns the
selected rewards and accumulated modifiers. `PlayerController2D` consumes the
runtime values for health, normal-attack damage, critical damage, skill
cooldown and roll invulnerability.

`TitleController.StartGame()` still creates a new `RunSessionState`, so none of
these modifiers become permanent progression.

## UI and automation

Five 8×8 icons were sliced from the existing `MediavelFree.png` through the
Unity Sprite Editor data API. Unity generated and serialized their sprite IDs;
no `.meta` GUID was hand-authored.

`RewardMilestoneBuilder` upgrades the placeholder reward pool and adds the
Room 02 panel. Its final repeat run preserved the scene, config and icon slices
with `Changes: 0`.

## Evidence

- Runtime screenshot: `Docs/Images/07-room02-reward-choice-runtime.png`
- EditMode XML: `Docs/Tests/M6-EditMode-final.xml` — 54/54 passed
- PlayMode XML: `Docs/Tests/M6-PlayMode-final.xml` — 5/5 passed
- Pipeline log: `Logs/M6RewardPipeline.log`
- Final idempotency log: `Logs/M6-idempotency-final.log`

The next unfinished milestone is `Room_03_MoonAltar` with the user-approved
NightBorne final Boss at integer 3×.

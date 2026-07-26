# Prompt 1 / M2 Formal Development

Date: 2026-07-26  
Status: **Complete for the first playable slice**

## Outcome

The project now opens through Bootstrap, Title and Loading into a playable
`Room_01_Entrance`. The room contains a bounded follow camera, ground, a high
platform, a one-way platform, a Player spawn, an Orc prototype, a control
tutorial and an exit that opens when the Orc dies.

NightBorne is configured and prefabbed at the user-approved integer 3×. It is
not placed into Room 01 and no later boss encounter is claimed.

## Runtime controls

| Input | Action |
|---|---|
| A / D | Accelerated horizontal movement with deceleration |
| Space | Buffered jump, coyote time and variable jump height |
| S + Space | Drop through a one-way platform |
| J | Config-driven 3-step light combo |
| K | Roll with configured invulnerability and cooldown |
| L | Ash Slash dash attack with cooldown and afterimages |
| Esc | Pause / resume |
| R or Enter while dead | Restart the room |

Player hurt, knockback, i-frames, death and restart are implemented.
`CharacterAnimationDriver` keeps presentation decisions separate from gameplay
state. Orc implements idle, detection, chase, attack, hurt and death states.

## Architecture

- `AshenEcho.Core` — damage, health, cooldown, reward selection, room runtime.
- `AshenEcho.Config` — static ScriptableObject definitions, catalog and validator.
- `AshenEcho.Infrastructure` — `CatalogConfigProvider`.
- `AshenEcho.Gameplay` — Player, Orc, room and camera behaviour.
- `AshenEcho.UI` — bootstrap/title/loading, HUD and exit portal.
- `AshenEcho.Editor` — formal import/config/prefab/scene builder.
- EditMode and PlayMode test assemblies depend on runtime assemblies, never the
  reverse.

Eight stable-ID config assets exist: Player, Attacks, Skill, Enemy, Boss,
Rewards, Room and GameBalance, collected by `ConfigCatalog`. Current health,
cooldowns and room progress are plain runtime objects and never written back to
assets. `IConfigProvider` is the seam for later YooAsset-backed delivery.

## Known boundary

The current Orc art remains a mixed-perspective prototype. Its prefab and room
reference are deliberately isolated so compatible side-view art can replace it
without rewriting room progression.

## Evidence

- Runtime: `Docs/Images/04-first-room-runtime.png`
- Boss config Inspector: `Docs/Images/05-nightborne-config-inspector.png`
- EditMode: `Docs/Tests/Prompt1-EditMode-final.xml` — 39/39 passed
- PlayMode: `Docs/Tests/Prompt1-PlayMode-final.xml` — 2/2 passed
- Idempotency log: `Logs/Prompt1-idempotency-rerun.log`
- Pipeline log: `Logs/FormalAssetPipeline.log`

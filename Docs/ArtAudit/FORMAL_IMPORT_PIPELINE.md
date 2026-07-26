# Formal Import Pipeline

Date: 2026-07-26  
Builder: `Assets/AshenEcho/Editor/Formal/FormalDevelopmentBuilder.cs`

## Mutation scope

The builder mutates only:

- `Assets/AshenEcho`;
- `ProjectSettings` input/build-scene settings;
- `Logs/FormalAssetPipeline.log`.

Original client delivery folders remain read-only. Source PNGs are copied to
the formal `Assets/AshenEcho/Art` hierarchy before Unity imports them.

## Pixel baseline

| Setting | Value |
|---|---|
| Texture type | Sprite (2D and UI) |
| Pixels per unit | 32 |
| Filter | Point |
| Mipmaps | Off |
| Compression | Uncompressed |
| Alpha is transparency | On |
| NPOT scale | None |
| Wrap | Clamp |

Player sheets are sliced at 120×80, Orc at 100×100, NightBorne at 80×80, and
environment tiles at 32×32. NightBorne contains 55 populated frames:
9 Idle, 6 Run, 12 Attack, 5 Hurt and 23 Death.

## Repeatability and manual-edit protection

- Texture import metadata and animation sprite curves are deterministic.
- Existing Animator Controllers are retained; only missing states are added.
- Existing configs, catalog contents, prefabs and formal scenes are preserved.
- The second run completed with return code 0 and logged every preserved asset
  in `Logs/FormalAssetPipeline.log`.
- Unity APIs create `.meta`, slicing, clips, controllers, configs, prefabs and
  scenes; no GUID or `.meta` file is fabricated.

An early generated batch exposed a real Unity serialization issue because
several ScriptableObject/MonoBehaviour classes shared a non-matching source
filename. Those unedited generated assets were moved, not erased, to
`Assets/AshenEcho/GeneratedRecovery/Prompt1ScriptRepair`, the classes were split
into matching files, and the assets were regenerated with valid script GUIDs.

## M5 Soldier prototype extension

`Room02MilestoneBuilder` extends the same pixel baseline to seven Soldier
actions: Idle 6, Walk 8, Attack01 6, Attack02 6, Attack03 9, Hurt 4 and Death
4. The M5 idempotency rerun preserved the existing Soldier config, catalog
entry, Animator Controller, prefab and Room 02 scene.

Soldier remains a replaceable mixed-perspective prototype; successful technical
import does not supersede the art compatibility gate.

# M1 Art Compatibility Gate

Date: 2026-07-26  
Status: **Complete; decision resolved**

M1 audited Player, Orc, Soldier, Blood Monster, Demon, NightBorne, environment
and UI sources without modifying the original delivery folders.

Verified outputs:

- 20 compatibility PNGs with source/project SHA-256 matches;
- deterministic Unity import and animation generation;
- `Assets/AshenEcho/Scenes/ArtCompatibility.unity`;
- three genuine 1280×720 Unity camera renders;
- 24/24 passing M1 EditMode tests.

The audit concluded that current regular-enemy candidates do not match the
side-view Player. NightBorne is side-view and has complete Idle, Run, Attack,
Hurt and Death coverage.

On 2026-07-26, the user explicitly approved NightBorne as the Boss at integer
3× and requested Prompt 1 formal development. The formal project records that
choice in `NightBorneBossConfig` and the Boss prefab. Orc is used in Room 01
only as a replaceable prototype while compatible final regular-enemy art remains
outstanding.

See:

- `Docs/ArtAudit/COMPATIBILITY_GATE.md`
- `Docs/Progress/M2_FORMAL_DEVELOPMENT.md`
- `Docs/Tests/PROMPT1_VALIDATION_RECORD.md`

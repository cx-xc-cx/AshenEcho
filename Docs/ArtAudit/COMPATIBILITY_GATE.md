# Art Compatibility Gate

Date: 2026-07-26  
Decision: **NightBorne approved by the user at integer 3×; regular enemies remain blocked as final art**

The compatibility experiment is complete and was not repeated during formal
development. The user explicitly approved NightBorne as the Boss at integer
3× on 2026-07-26. Production therefore uses:

- `BossConfig.presentationScale = 3`;
- `Prefabs/Bosses/NightBorne.prefab` local scale `(3, 3, 3)`;
- the verified side-view Idle / Run / Attack / Hurt / Death sheet.

The earlier 2× recommendation was an audit recommendation, not a locked
production value. The user's explicit 3× decision supersedes it.

## Regular-enemy gate

Orc, Soldier, Blood Monster and Demon remain unsuitable as final regular-enemy
art because their frontal/3/4 perspective does not match the side-view Player.
Integer scaling can change body size but cannot correct camera angle or
silhouette language.

Prompt 1 requires an Orc in the entrance room and M5 requires a Soldier elite
in Room 02. They are therefore used as **replaceable prototype enemies** to
validate AI, combat, hurt/death, waves and room progression. This does not
approve either asset as final shipped art.

## Measured audit summary at PPU 32

| Character | Cell | Approx. native body height | Perspective | Final decision |
|---|---:|---:|---|---|
| Player | 120×80 | ~38 px | Side-view | Reference |
| Orc | 100×100 | ~15–16 px | 3/4/top-down | Prototype only |
| Soldier | 100×100 | ~21–22 px | 3/4/top-down | Blocked |
| Blood Monster | 100×100 | ~15–16 px | Frontal/3/4 | Blocked |
| Demon | 100×100 | ~19–20 px | 3/4/top-down | Blocked |
| NightBorne | 80×80 | ~27–30 px | Side-view | User-approved Boss at 3× |

## Evidence

- `Docs/Images/01-art-compatibility-overview.png`
- `Docs/Images/02-player-enemy-scale.png`
- `Docs/Images/03-animation-comparison.png`
- `Docs/Images/05-nightborne-config-inspector.png`
- `Docs/Tests/EditMode-results-art-update.xml` — 24/24 passed
- `Docs/Tests/Prompt1-EditMode-final.xml` — 39/39 passed

The gate no longer blocks Prompt 1. It continues to block treating any current
regular-enemy candidate as final art.

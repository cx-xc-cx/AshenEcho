# M7 Room 03 and NightBorne Validation

Date: 2026-07-26  
Unity: `2022.3.62f3c1`

## Build and repeatability

- Room 03 builder completed with return code 0.
- NightBorne combat prefab contains Rigidbody2D, collider, Animator, state
  machine controller and projectile origin.
- BossConfig values are serialized in the asset.
- Room 02 has a reward-required exit targeting Room 03.
- Build settings contain Bootstrap, Title, Loading and all three rooms.
- Final builder rerun completed with `Changes: 0`.

## Automated tests

| Suite | Total | Passed | Failed | Skipped |
|---|---:|---:|---:|---:|
| EditMode | 70 | 70 | 0 | 0 |
| PlayMode | 8 | 8 | 0 | 0 |

EditMode verifies BossConfig tuning, integer `3×` prefab scale, the supplied
arrow art path, required Room 03 objects and Chinese UI, Room 02 reward gate
and complete build order.

PlayMode verifies real Room 03 loading, all three distinct attack modes,
phase-two transition at 209/420 health, Boss death, room completion and the
Chinese victory panel. The suite also includes every earlier Room 01, Room 02,
reward and localization PlayMode test.

## Visual validation

The two 1280×720 screenshots were captured by the real DX11 PlayMode scene:

- `Docs/Images/09-room03-nightborne-combat.png`
- `Docs/Images/09-room03-nightborne-victory.png`

They show the 3× NightBorne, moon-altar arena, phase-two HUD and Chinese victory
screen. PlayMode used `-force-d3d11`; no NullGfx screenshot backend was used.

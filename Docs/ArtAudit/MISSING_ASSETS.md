# Missing or Unsuitable Assets

Date: 2026-07-26

## Still needed for final regular enemies

- Matching side-view regular enemies with Idle, movement, attack, Hurt and
  Death states.
- A consistent foot baseline and body scale designed around the Player's
  roughly 38 px effective body height.
- No baked top-down ground shadow.
- If Soldier is retained, a genuinely shadow-free sheet; the delivered
  nominal no-shadow action files are byte-identical to the shadow versions.

Blood Monster and Demon are not missing actions, but their frontal/3/4
construction is still incompatible. Room 01's Orc is intentionally labeled
`Orc_Prototype` and must be replaceable without changing room logic.

## Resolved Boss decision

NightBorne is delivered and user-approved as the Boss at integer 3×. The formal
config, prefab, imports and Inspector evidence are complete. Boss collision
boxes, telegraphs, phases and encounter logic belong to the later boss
milestone.

## Later-production gaps

- No combat/UI/ambience/music audio delivery was found.
- Confirm distribution/license provenance before public release.
- The UI is an irregular atlas; Prompt 1 formally slices only the verified
  health-bar and button regions.
- YooAsset, DOTween, a standalone Windows build, later rooms and boss combat are
  not part of Prompt 1.

No substitute art was downloaded or generated.

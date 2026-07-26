# M7 Room 03 and NightBorne Final Boss

Date: 2026-07-26  
Status: **Complete**

## Outcome

`Room_03_MoonAltar` is now the third formal playable room. The Room 02 exit
targets it only after both waves are cleared and one room reward has been
claimed.

NightBorne is the final Boss and retains the user-approved integer `3×`
presentation scale. The room uses the existing background and tile art to form
a moonlit altar arena with a sealed entry, dedicated Boss HUD and Chinese
victory panel.

## Boss combat

`BossConfig` serializes the complete tuning surface: health, detection and
movement, melee and combo damage, dash range/speed/damage, projectile
speed/damage, cooldown, telegraph duration, phase threshold and phase-two
multipliers.

`NightBorneBossController` uses an explicit state machine:

- idle and horizontal chase;
- readable attack telegraph;
- two-hit melee combo;
- dash/thrust attack;
- ranged arrow attack;
- hurt response and death animation;
- phase two at 50% health, with faster movement and shorter attack cooldowns.

The arrow is a byte-identical copy of the supplied Soldier projectile art. Its
source hash and production path are recorded in
`Docs/ArtAudit/FORMAL_ASSET_MAPPING.csv`.

## Victory and run flow

Defeating NightBorne records `room.03.moon-altar` as complete for the current
run, unlocks the sealed entrance and presents `月蚀终结`. The button and Enter
key both return to the Chinese title scene.

## Evidence

- Boss combat: `Docs/Images/09-room03-nightborne-combat.png`
- Victory: `Docs/Images/09-room03-nightborne-victory.png`
- EditMode XML: `Docs/Tests/M7Room03-EditMode.xml` — 70/70 passed
- Final PlayMode XML: `Docs/Tests/M7Room03-PlayMode-Verified.xml` — 8/8 passed
- Builder log: `Logs/M7Room03NightBorne.log`
- Final repeat build: `Changes: 0`

YooAsset, DOTween presentation and a Windows standalone build remain separate
later milestones.

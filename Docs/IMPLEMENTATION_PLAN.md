# Ashen Echo Implementation Plan

Last updated: 2026-07-27  
Unity: `2022.3.62f3c1`  
Current state: Three-room Chinese playable flow, NightBorne final Boss, YooAsset resource/config hot update, DOTween presentation and verified local Windows Release complete.

| Milestone | Scope | Status | Verified evidence / remaining risk |
|---|---|---|---|
| M0 | Environment and project | Complete | Real project at `E:\AshenEcho`; Unity version, packages, `AGENTS.md` and logs recorded |
| M1 | Art compatibility gate | Complete | 24/24 audit tests and three Unity renders; regular-enemy art remains unsuitable; user approved NightBorne at integer 3× |
| M2 | Production art pipeline | Complete for first-room subset | Repeatable Editor API pipeline, 22 byte-identical source copies, clips/controllers/prefabs, second-run preservation log |
| M3 | Player loop | Complete for Prompt 1 | A/D, jump, one-way drop, combo, roll, Ash Slash, hurt, i-frames, death/restart and pause implemented |
| M4 | Room 01 | Complete for Prompt 1 | Bootstrap → Title → Loading → Room flow, camera bounds, ground/high/one-way platforms, Orc prototype, tutorial and defeat-gated exit |
| M5 | Room 02 | Complete | Room 01 transitions to a two-wave ruins room; Orc chase plus three-mode Soldier elite prototype; state-driven doors and idempotent completion |
| M6 | Rewards and boss | Complete | Five seeded non-repeating reward types plus Room 03 NightBorne final Boss, three attack modes, phase two and victory flow pass |
| M7 | Data-driven configuration | Foundation complete | Nine stable-ID configs, catalog/provider/validators and lookup/damage/reward/cooldown tests; runtime state is plain C# |
| M8 | YooAsset | Complete | YooAsset 2.3.19; EditorSimulate/Offline/Host; real old-client HTTP update from RewardConfig +20% to +30%; three screenshots |
| M9 | DOTween presentation | Complete | DOTween 1.3.030; owned lifecycle-safe tweens, paused reward animation, 77/77 EditMode and 11/11 PlayMode |
| M10 | QA and Windows build | Complete | 83/83 EditMode, 11/11 PlayMode; Offline Windows x86_64 Release and verified ZIP; genuine Player screenshot |
| M11 | Portfolio documentation | Complete | English README, Chinese guides 00-09, merged technical guide, 26-page rendered PDF, screenshot checklist and privacy-path cleanup; editor screenshot gaps remain explicitly listed |

## M11 acceptance checklist

- [x] English `README.md` describes the verified game, controls, architecture, update boundary, build and known limitations.
- [x] Chinese guides `00` through `09` cover overview, art intake, import, architecture, YooAsset, configuration, DOTween, build, new-project workflow and interview presentation.
- [x] `Docs/PORTFOLIO_TECHNICAL_GUIDE.md` merges the verified material and includes Mermaid architecture/startup/room diagrams.
- [x] `Docs/Ashen_Echo_Technical_Guide.pdf` contains a cover, table of contents, page numbers, figure captions and 26 rendered pages.
- [x] Every PDF page was rendered to PNG and visually checked after a pagination fix.
- [x] `Docs/SCREENSHOT_CHECKLIST.md` distinguishes genuine screenshots from editor evidence still requiring manual capture.
- [x] Public documentation paths were sanitized to logical delivery/project paths where appropriate.
- [x] No source delivery, build or prompt content was uploaded or publicly published.
- [ ] Capture the remaining editor screenshots listed in `Docs/SCREENSHOT_CHECKLIST.md`.
- [ ] Replace regular-enemy prototype art, add audio and complete public-release licensing/signing checks.

## Simplified Chinese player interface

- [x] Title, subtitle and start button use Simplified Chinese.
- [x] Loading, health, pause, death and restart prompts use Simplified Chinese.
- [x] Room 01 tutorial and room-state text use Simplified Chinese.
- [x] Room 02 wave, elite, clear and exit text use Simplified Chinese.
- [x] Reward names, descriptions, header and current-run notice use Simplified Chinese.
- [x] Runtime text uses an installed Chinese system font without copying a
  licensed Windows font file into the project.
- [x] Localization builder final rerun reports `Changes: 0`.
- [x] Localization EditMode: 64/64 passed.
- [x] Localization PlayMode: 6/6 passed.

## Prompt 1 acceptance checklist

- [x] Compatibility audit was not repeated.
- [x] User decision recorded: NightBorne is the Boss at integer 3×.
- [x] Orc is explicitly marked as a replaceable prototype, not final approved regular-enemy art.
- [x] Formal directory structure, namespaces and directional assembly dependencies exist.
- [x] Production art imports are Point filtered, PPU 32, mipmaps off and uncompressed.
- [x] Formal pipeline is repeatable and preserves existing configs, controllers, prefabs and scenes.
- [x] Player first-loop controls and combat survivability states are implemented.
- [x] Gameplay state and Animator presentation are separated.
- [x] Required static ScriptableObject configs and plain runtime state objects exist.
- [x] Bootstrap, Title, Loading and Room_01_Entrance are in build settings.
- [x] Room 01 contains camera bounds, ground, high platform, one-way platform, Orc prototype, tutorial and gated exit.
- [x] Final EditMode result: 39 passed, 0 failed.
- [x] Final PlayMode result: 2 passed, 0 failed.
- [x] Genuine running-room and BossConfig Inspector screenshots exist.
- [ ] Replace the Orc prototype with compatible final side-view regular-enemy art when supplied/approved.

Prompt 1 is closed. No Git commit was created because `E:\AshenEcho` is not a
Git repository.

## M5 acceptance checklist

- [x] `Room_02_Ruins` is generated and included in build settings.
- [x] Room 01's exit transitions to Room 02.
- [x] Wave 1 spawns two melee Orc prototypes.
- [x] Wave 2 spawns one Orc and one Soldier elite prototype.
- [x] Soldier actually executes light, combo and thrust modes in PlayMode.
- [x] Entry/exit doors remain locked until both waves are defeated.
- [x] Room completion persists for the current run.
- [x] A room reward token can be claimed only once, including after re-entry.
- [x] M5 EditMode: 49/49 passed.
- [x] M5 PlayMode: 3/3 passed.
- [x] Genuine Room 02 wave-two runtime screenshot saved.
- [ ] Replace Orc/Soldier prototype art when compatible side-view enemies are supplied.

## Reward choice acceptance checklist

- [x] `RewardConfig` contains attack, maximum-health, skill-cooldown,
  critical-chance and roll-invulnerability entries.
- [x] A fixed seed produces three deterministic, non-repeating choices.
- [x] Room 02 completion opens one three-card choice using the existing wooden
  UI atlas and five atlas-derived icons.
- [x] Choice can be made by mouse or keyboard `[1]`, `[2]`, `[3]`.
- [x] Gameplay pauses while the choice is required and restores afterward.
- [x] The selected effect immediately changes the current run and the active
  `PlayerController2D`.
- [x] Room reward claim remains one-time and cannot be duplicated by re-entry.
- [x] Starting a new run resets all selected rewards and stat modifiers.
- [x] Final generator rerun reports `Changes: 0`.
- [x] M6 EditMode: 54/54 passed.
- [x] M6 PlayMode: 5/5 passed.
- [x] Genuine 1280×720 reward-choice runtime screenshot saved.
- [x] `Room_03_MoonAltar` is the third formal room and follows the claimed
  Room 02 reward.
- [x] NightBorne remains the approved integer 3× final Boss.
- [x] Boss chase, telegraph, melee combo, dash, arrow, hurt, death and
  below-half-health phase two are implemented.
- [x] Chinese Boss HUD and victory panel are implemented.
- [x] M7 final generator rerun reports `Changes: 0`.
- [x] M7 EditMode: 70/70 passed.
- [x] M7 PlayMode: 8/8 passed.
- [x] Genuine 1280×720 Boss combat and victory screenshots saved.
- [x] DOTween card entrance/selection/exit completed and verified in M9.

## M8 acceptance checklist

- [x] YooAsset `2.3.19` and Scriptable Build Pipeline `1.21.25` use the installed package API.
- [x] Business code accesses assets through `IAssetService`.
- [x] EditorSimulate, Offline and Host modes are supported.
- [x] Startup covers package initialization, version, manifest, downloader, ConfigCatalog and scene loading.
- [x] Chinese progress, file count, byte count, failure, retry and exit UI is present.
- [x] Remote main and fallback URLs are configurable.
- [x] Common, UI, Player, Enemies, Environment, Config and three room groups exist.
- [x] ConfigCatalog handle ownership is verified from 1 active handle to 0 after reset.
- [x] EditMode: 75/75 passed.
- [x] PlayMode: 10/10 passed.
- [x] A real local HTTP update changed RewardConfig from +20% to +30% in the same old client.
- [x] Update-before, downloading and update-after screenshots were visually checked at 1280×720.
- [x] Documentation states that resource/config hot update is not C# hot update; HybridCLR is out of scope.

## M9 acceptance checklist

- [x] DOTween Free `1.3.030` is installed under `Assets/AshenEcho/ThirdParty`.
- [x] Source archive SHA256 is recorded and verified by EditMode.
- [x] Title, startup/loading progress, health bars, reward cards, skill afterimages and Boss entrance use DOTween.
- [x] No feature creates Tween instances from `Update`.
- [x] Every Tween has an explicit owner and is killed on replacement and disable/destroy paths.
- [x] Paused reward animations use independent update and complete at `Time.timeScale == 0`.
- [x] Reward application, room completion and combat state do not depend on Tween completion callbacks.
- [x] Five interrupted reward panel show/hide cycles leave no active Tween.
- [x] Final reward screenshot is readable with no underlying room-status overlap.
- [x] M9 EditMode: 77/77 passed.
- [x] M9 PlayMode: 11/11 passed.

## M10 acceptance checklist

- [x] Release player settings use product metadata, 1280×720 windowed mode and Player logging.
- [x] Six formal scenes remain enabled and ordered in Build Settings.
- [x] Release directly embeds Bootstrap and loads the remaining scenes through YooAsset.
- [x] YooAsset `1.2.0` is fully built into StreamingAssets for Offline startup.
- [x] The Release builder restores the project Player mode to Host after building.
- [x] Death restart and Boss return-to-title use the asset service when initialized.
- [x] Production scripts do not use `Resources.Load`.
- [x] AshenEcho assembly-definition dependencies are acyclic.
- [x] Final EditMode: 83/83 passed.
- [x] Final PlayMode: 11/11 passed.
- [x] Windows x86_64 build succeeded with 0 warnings and 0 errors.
- [x] Default Offline Player launched, remained responsive and produced a genuine 1280×720 screenshot.
- [x] Complete local ZIP was inspected and assigned a SHA256.
- [x] No project or build artifact was uploaded or publicly published.

# Simplified Chinese Player Interface

Date: 2026-07-26  
Status: **Complete**

## Outcome

The player-facing build now defaults to Simplified Chinese:

- title, subtitle and start button;
- loading message;
- health, pause, death and restart prompts;
- Room 01 tutorial and room state;
- Room 02 wave, elite, completion and exit state;
- reward header, card names, numerical descriptions and current-run notice.

`ArtCompatibility` remains an internal engineering audit scene and retains its
technical labels. It is not part of the playable scene flow.

## Font handling

Unity's built-in legacy font does not contain Chinese glyphs.
`ChineseFontProvider` selects an installed font in this order:

1. Microsoft YaHei UI;
2. Microsoft YaHei;
3. SimHei;
4. SimSun;
5. Arial Unicode MS.

The font is created dynamically at runtime and applied to both UGUI `Text` and
world-space `TextMesh` components whenever a scene loads. No Windows font file
is copied or redistributed with the project.

## Automation

`ChineseLocalizationBuilder` updates RewardConfig and all four production
scenes. It also applies readable two-line layouts and larger character sizes to
the world-space tutorial/status text.

The final repeat run preserved all localized data and reported `Changes: 0`.

## Evidence

- Title: `Docs/Images/08-title-chinese-runtime.png`
- Room 01: `Docs/Images/04-first-room-runtime.png`
- Room 02: `Docs/Images/06-room02-wave2-runtime.png`
- Reward choice: `Docs/Images/07-room02-reward-choice-runtime.png`
- EditMode: `Docs/Tests/ChineseLocalization-EditMode.xml` — 64/64 passed
- PlayMode: `Docs/Tests/ChineseLocalization-PlayMode.xml` — 6/6 passed
- Pipeline: `Logs/ChineseLocalizationPipeline.log` — `Changes: 0`

The next milestone remains `Room_03_MoonAltar` and the NightBorne final Boss.

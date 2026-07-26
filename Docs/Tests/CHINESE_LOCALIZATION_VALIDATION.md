# Simplified Chinese Localization Validation

Date: 2026-07-26  
Unity: `2022.3.62f3c1 (1623fc0bbb97)`

## Final automated results

| Suite | Total | Passed | Failed | Skipped | NUnit duration |
|---|---:|---:|---:|---:|---:|
| EditMode | 64 | 64 | 0 | 0 | 0.4051294 s |
| PlayMode | 6 | 6 | 0 | 0 | 6.8177319 s |

EditMode verifies:

- all five reward names and descriptions contain Chinese;
- Title, subtitle, Loading, Room 01 HUD and Room 02 reward header have their
  exact approved Simplified Chinese values;
- Room 01 and Room 02 world-space hints and status labels contain Chinese;
- all prior gameplay, configuration and asset tests still pass.

PlayMode verifies:

- the title and start button render their Chinese strings;
- the runtime font is applied to UGUI and can render `灰`;
- the reward header and three randomized reward cards render in Chinese;
- all prior Room 01, Room 02 and current-run reward behavior still passes.

Both final runners exited normally after writing valid XML. No watchdog
termination was needed.

## Visual review

The four genuine DX11 screenshots show:

- Chinese glyphs without missing-character squares;
- a readable Chinese title and start button;
- two-line Room 01 controls and clear exit status;
- readable Room 02 wave and elite labels;
- three Chinese reward cards with explicit numerical effects.

## Platform note

The current target is Windows and uses installed Microsoft YaHei/SimHei/SimSun
fonts. If a later milestone adds another operating system, a redistributable
CJK font asset and its license must be selected and packaged explicitly.

# M1 Validation Record

Date: 2026-07-26  
Unity: `2022.3.62f3c1 (1623fc0bbb97)`

## Compile, generation, and capture

Command method:
`AshenEcho.Editor.ArtCompatibilityBuilder.BuildAndCapture`

Final log: `E:\AshenEcho\Logs\M1-build-capture-r7-full-art.log`

- Script compilation: success.
- Scene generation marker: present.
- Camera-render marker: present.
- C# compiler errors: none.
- Unhandled builder exceptions: none.
- Unity termination: clean, return code 0.
- Generated scene size: 234,278 bytes.
- Camera outputs: three PNG files at 1280×720.

## EditMode tests

Final NUnit XML:
`E:\AshenEcho\Docs\Tests\EditMode-results-art-update.xml`

| Result | Total | Passed | Failed | Skipped | NUnit duration |
|---|---:|---:|---:|---:|---:|
| Passed | 24 | 24 | 0 | 0 | 0.1476208 s |

Coverage:

- Pixel-safe import settings for all 20 copied textures.
- Expected frame counts for all sixteen imported character sheets.
- Five NightBorne row-prefix counts: 9 / 6 / 12 / 5 / 23.
- Generated scene and all six Animator Controllers exist.
- Generated scene contains an EventSystem.
- Idle, Move, and Attack buttons each have a persistent callback.
- Generated scene contains the collision reference line and BoxCollider2D.

## Test-runner shutdown behavior

An initial command included `-quit`; Unity exited before the asynchronous test
runner started and created no XML. That attempt is not counted as a test run.

Without `-quit`, Unity Test Framework ran and saved passing XML, but this editor
build remained active during shutdown after disconnecting licensing and stopping
the Input System. The final run therefore used a bounded watchdog:

- Wait up to 45 seconds for a fresh NUnit XML.
- Validate the XML result instead of trusting process exit code.
- Allow eight additional seconds for normal editor exit.
- End only the recorded Unity PID if it is still present.

The final art-update run produced 24/24 passing results, then required the watchdog to end
the already-finished editor process. No `E:\AshenEcho` Unity process remained.

## Source integrity and working-directory audit

- All 20 copied PNGs match an original-source PNG by SHA-256.
- No client art file was modified.
- Two Sentinel logs accidentally emitted into the enemy source root by the first
  Unity launch were moved to `Logs/SourceRootRecovery`.
- The enemy source root was rechecked and contains only its original delivery
  folder.
- All final Unity launches used `E:\AshenEcho` as their explicit working
  directory.

## Visual QA

All three final r7 renders were inspected at original resolution. The UI atlas
slices are clean, the cyan foot line remains visible inside the wider magenta
collider-top guide, and all six identities are visible in native and attack
comparisons. The scale render clearly shows Player 1×, all four regular
candidates at integer 2×, and NightBorne at 1×/2×.

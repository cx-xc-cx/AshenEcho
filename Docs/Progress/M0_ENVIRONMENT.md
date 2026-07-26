# M0 Environment Record

Date: 2026-07-26

- Project path: `<PROJECT_ROOT>`
- Project creation: successful through Unity `-createProject`
- Editor: Unity `2022.3.62f3c1`
- Windows Standalone Build Support: reported installed; build validation belongs to M10
- Source roots: all four are readable and remain outside the project
- Source counts: Player 121 PNG; Environment 10 PNG; UI 1 usable PNG; Enemies 34 PNG and 4 Aseprite files
- Ignored content: `__MACOSX` and files prefixed with `._`

## Incremental read-only deliveries

Added during the reopened M1 gate:

- `DELIVERY_ROOT/敌人2`: 28 PNG and 4 Aseprite files; two identities
  (Blood Monster_A and Demon_A).
- `DELIVERY_ROOT/boss`: 1 PNG production sheet and 5 GIF previews;
  NightBorne identity.

Both directories are treated as read-only client deliveries and are listed in
the project `AGENTS.md`.

## Startup incident and resolution

The first M1 batch invocation was interrupted after launch and left an orphaned
Unity process. It consumed only 9.14 seconds of CPU during 16 h 35 min and never
created its requested log or project lock. PID 9332 was terminated.

A second launch inside the restricted sandbox could not complete Unity
licensing/IPC startup and was also terminated after it produced no log. The
validated launch method is a hidden Unity batch process outside the restricted
sandbox, followed by explicit PID and log monitoring. With that method the log
appears within seconds and records real package/import/compile progress.

## Working-directory correction

The first Unity/licensing launch inherited
`DELIVERY_ROOT/敌人` as its process working directory. Sentinel emitted
two task-generated files there: `access_36049.log` and `error_36049.log`. No art
file was modified, but creating those logs still violated the read-only-source
rule.

Both exact files were moved to
`<PROJECT_ROOT>/Logs/SourceRootRecovery` on 2026-07-26. The enemy source root was
then rechecked and contains only the original delivery folder. Every later Unity
launch explicitly used `<PROJECT_ROOT>` as `Start-Process -WorkingDirectory`.

## Batch-process guard

- Record the Unity PID immediately after launch.
- Require a fresh, explicitly named log/result file.
- Monitor both process state and file progress.
- For the Unity Test Framework shutdown issue, allow eight seconds after the
  result XML is complete, then end the exact PID if it has not exited.
- Never infer success from process exit code alone; require the expected success
  marker or NUnit XML result.
- Final process inspection found no Unity process whose command line referenced
  `<PROJECT_ROOT>`; unrelated Unity 6000 processes belonged to another project.

# Ashen Echo Project Rules

These rules apply to the entire repository.

- Treat `DELIVERY_ROOT/主角`, `DELIVERY_ROOT/场景`, `DELIVERY_ROOT/面板`, `DELIVERY_ROOT/敌人`, `DELIVERY_ROOT/敌人2`, and `DELIVERY_ROOT/boss` as read-only client deliveries. Never modify, move, rename, overwrite, recompress, or upload them.
- Keep every production asset under `Assets/AshenEcho`.
- Editor automation must be repeatable, document its scope, and only mutate `Assets/AshenEcho`.
- Never hand-author or bulk-replace Unity `.meta` GUIDs.
- Prefer Unity Editor APIs for scenes, prefabs, animation clips, Animator Controllers, and import metadata; do not guess serialized YAML.
- Isolate YooAsset behind `IAssetService` (or an equivalent abstraction); gameplay code must not scatter YooAsset calls.
- Store static definitions in ScriptableObjects and runtime state in plain C# objects.
- Do not use `Resources.Load` as the production asset-loading path.
- Bind DOTween tweens to their owners' lifetimes and stop them on disable/destruction.
- Every milestone must compile, run available tests, save genuine screenshots, and update the plan/progress records.
- If Unity cannot be launched, say so explicitly and never claim successful validation.
- Do not upgrade Unity or dependency versions without a recorded reason.
- Do not download additional art, audio, or code assets without explicit permission.
- During the compatibility gate, stop after M1; do not start formal gameplay until the user accepts an art direction.

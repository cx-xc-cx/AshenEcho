# DOTween installation record

- Source archive: `DOTween_1_3_030.zip`
- Source SHA256:
  `62A0ECECD274E1587EB0DEA15F3AFAB392FBDA5A0F8CAC7287FBF7F64925A1BA`
- Upstream: Demigiant DOTween Free
- Installed runtime: core `DOTween.dll`, XML API documentation, upstream readme,
  `DOTweenModuleUtils.cs` and `DOTweenModuleUnityVersion.cs`
  plus the Physics and Physics2D bridge modules required by ModuleUtils
- Removed after import: unused Editor, Audio, Sprite, UI and UI Toolkit modules

Ashen Echo uses the core getter/setter APIs (`DOTween.To` and `Sequence`).
`DOTweenModuleUtils` is required by DOTween runtime initialization and
`DOTweenModuleUnityVersion` supplies Unity-version integration. The Physics
bridges satisfy ModuleUtils path integration; feature code still uses core
getter/setter tweens. No feature code depends on Audio, UI, UI Toolkit or
third-party modules.

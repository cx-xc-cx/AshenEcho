# Dependency Baseline

Last updated: 2026-07-26  
Unity project: `2022.3.62f3c1`

Versions are taken from the resolved project/package state and verified milestone records, not from the original plan.

| Dependency | Resolved version | Source / location | Final state |
|---|---:|---|---|
| Unity Editor | `2022.3.62f3c1` | Unity Hub installation | Verified by batch compile, tests and Windows build |
| 2D Sprite | `1.0.0` | Unity built-in package | Installed |
| 2D Tilemap | `1.0.0` | Unity built-in package | Installed |
| 2D Tilemap Extras | `3.1.2` | Unity Package Manager | Installed |
| 2D Pixel Perfect | `5.0.3` | Unity Package Manager | Installed and used at PPU 32 / 640×360 reference |
| Input System | `1.6.1` | Unity Package Manager | Installed and used for keyboard controls |
| Unity Test Framework | `1.1.33` | Unity Package Manager | M10: 83 EditMode and 11 PlayMode tests passed |
| TextMeshPro | `3.0.6` | Unity Package Manager | Installed; runtime UI uses the project's verified Chinese-font path |
| UGUI | `1.0.0` | Unity built-in package | Installed and used |
| YooAsset | `2.3.19` | Project package source | EditorSimulate, Offline and Host verified |
| Scriptable Build Pipeline | `1.21.25` | YooAsset build dependency | Installed and used for bundle builds |
| DOTween Free | `1.3.030` | `Assets/AshenEcho/ThirdParty/DOTween` | Installed; lifecycle and paused-UI tests passed |

DOTween source archive SHA256:

```text
62A0ECECD274E1587EB0DEA15F3AFAB392FBDA5A0F8CAC7287FBF7F64925A1BA
```

## Boundaries

- Dependency versions remain locked to the verified Unity 2022.3-compatible state.
- YooAsset is isolated behind `IAssetService`; production gameplay does not use `Resources.Load`.
- DOTween is used only for presentation and is not a source of truth for combat or progression.
- HybridCLR and C# logic hot update are not installed or claimed.
- No replacement art, audio or code dependency was downloaded without approval.

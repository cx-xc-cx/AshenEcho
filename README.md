# 灰烬回响 / Ashen Echo

《灰烬回响》是一个基于 Unity 2022.3 LTS 的三关横版像素动作肉鸽作品集 Demo，面向中国玩家，所有游戏内按钮和文本使用简体中文。

![Windows Release](Docs/Images/13-m10-windows-release.png)

## 项目内容

- 三个固定关卡：入口教学、遗迹两波战斗、月蚀祭坛 Boss。
- 玩家操作：移动、跳跃、下落穿台、普通连击、翻滚无敌、灰烬斩、受伤、死亡、重开和暂停。
- 三类敌人：Orc 近战原型、Soldier 精英原型、NightBorne 最终 Boss。
- NightBorne 使用用户确认的整数 3 倍展示比例，具备追击、近战连击、突进、箭矢、第二阶段和胜利结算。
- 五类本局奖励，固定随机种子，不重复三选一。
- ScriptableObject 静态配置、稳定 ID、ConfigCatalog 和配置校验。
- YooAsset `EditorSimulate`、`Offline`、`Host` 三种资源模式。
- 已验证的本地 HTTP 配置热更新：攻击强化从 `+20%` 更新为 `+30%`。
- DOTween 表现层：标题、加载、血条、奖励卡、技能残影和 Boss 入场。

## 操作

| 按键 | 功能 |
|---|---|
| `A` / `D` | 左右移动 |
| `Space` | 跳跃 |
| `S` + `Space` | 下落穿过单向平台 |
| `J` | 普通攻击 / 连击 |
| `K` | 翻滚 |
| `L` | 灰烬斩技能 |
| `Esc` | 暂停 |
| `1` / `2` / `3` 或鼠标 | 选择奖励 |

## 技术栈

| 组件 | 版本 |
|---|---:|
| Unity | `2022.3.62f3c1` |
| YooAsset | `2.3.19` |
| Scriptable Build Pipeline | `1.21.25` |
| DOTween Free | `1.3.030` |
| Input System | `1.6.1` |
| 2D Pixel Perfect | `5.0.3` |
| 2D Tilemap Extras | `3.1.2` |
| Unity Test Framework | `1.1.33` |

生产程序集按 `Core`、`Config`、`Infrastructure`、`Gameplay`、`UI` 和 `Editor` 分层。Gameplay 通过 `IAssetService` 访问 YooAsset，生产代码不使用 `Resources.Load`。

## 打开项目

1. 使用 Unity `2022.3.62f3c1` 打开项目根目录。
2. 等待 Package Manager 和资源导入完成。
3. 打开 `Assets/AshenEcho/Scenes/Bootstrap.unity` 并进入 Play Mode。
4. 运行 EditMode/PlayMode 测试，或参考 `Docs/Guide/07_BUILD_AND_DEMO.md`。

## Windows 运行版

完整 Windows Release 位于本地 `Builds/Windows`，不能只复制 `.exe`。默认使用 YooAsset Offline 模式，不依赖 HTTP 服务器。

完整压缩包：`Builds/AshenEcho-Windows-1.0.0.zip`  
SHA256：

```text
43D07DAF152FB8872DAC4B6F5C038881903F0A763495E3A16469D2C24A4F4585
```

## 验证结果

- EditMode：`83/83`。
- PlayMode：`11/11`。
- Windows x86_64 Release：构建成功，0 警告、0 错误。
- 默认 Offline Player：已真实启动并加载本地配置。

## 资源热更新边界

YooAsset 更新美术、场景、Bundle 和 ScriptableObject 配置，不更新 C# 逻辑。HybridCLR、联网、账号、复杂背包、程序化地图、手柄支持、安装器和商店发布不在当前项目范围内。

## 当前限制

- Orc 和 Soldier 已接入并可运行，但仍是可替换的混合透视原型美术，不是最终侧视角敌人。
- 原始交付没有音乐和音效。
- Windows 包未签名，没有安装器和商店清单。
- 部分 Unity 编辑器截图仍需按 `Docs/SCREENSHOT_CHECKLIST.md` 手工补拍。

## 文档

- 项目概览：`Docs/Guide/00_PROJECT_OVERVIEW.md`
- 甲方美术接入 SOP：`Docs/Guide/01_CLIENT_ART_INTAKE_SOP.md`
- 美术导入管线：`Docs/Guide/02_ART_IMPORT_PIPELINE.md`
- 游戏架构：`Docs/Guide/03_GAME_ARCHITECTURE.md`
- YooAsset 热更新：`Docs/Guide/04_YOOASSET_HOT_UPDATE.md`
- ScriptableObject 配置：`Docs/Guide/05_SCRIPTABLEOBJECT_CONFIG.md`
- DOTween 工作流：`Docs/Guide/06_DOTWEEN_WORKFLOW.md`
- 构建与演示：`Docs/Guide/07_BUILD_AND_DEMO.md`
- 从甲方美术开始新项目：`Docs/Guide/08_START_A_NEW_GAME_FROM_CLIENT_ART.md`
- 面试演示笔记：`Docs/Guide/09_INTERVIEW_NOTES.md`
- 合并技术手册：`Docs/PORTFOLIO_TECHNICAL_GUIDE.md`
- PDF 技术手册：`Docs/Ashen_Echo_Technical_Guide.pdf`

## 资源授权说明

本仓库包含已确认允许公开再分发的项目美术资源和项目依赖。原始交付目录仍作为只读来源，不在本项目中修改。新增第三方资源时，应同步补充许可证和 Notices。

# 《灰烬回响》作品集技术手册

**Ashen Echo Portfolio Technical Guide**  
版本：1.0  
日期：2026-07-26  
Unity：`2022.3.62f3c1`

> 本手册只描述项目中已经存在的代码、配置、测试、构建和真实截图。流程图是架构图，不是 Unity 截图。项目及文档只保存在本机，未自动上传或公开发布。

![图 1：最终 Windows Release 本地资源启动画面](Images/13-m10-windows-release.png)

## 目录

1. 项目目标与最终结果
2. 甲方美术接入与兼容性门槛
3. Unity 自动导入管线
4. 工程架构与运行流程
5. 玩家、房间、奖励与 Boss
6. ScriptableObject 数据配置
7. YooAsset 资源与配置热更新
8. DOTween 表现层
9. 测试、Windows 构建与交付
10. 五分钟面试演示
11. 已知限制与公开发布检查

---

## 1. 项目目标与最终结果

### 目的

制作一个可用于 Unity 客户端初级岗位面试的横版像素动作肉鸽垂直切片，同时保留甲方美术接入、数据驱动、资源热更新、工程分层、自动测试和本地 Windows 交付证据。

### 前置条件

使用 Unity `2022.3.62f3c1` 和完整项目目录。默认 Release 为 Offline 模式，不依赖 HTTP 服务。

### 已完成结果

- 三个固定房间：入口教学、遗迹两波战斗、月蚀祭坛 Boss。
- 玩家完整小闭环：移动、跳跃、穿台、连击、翻滚、灰烬斩、受伤、死亡/重开、暂停。
- Orc 常规敌人原型、Soldier 精英原型、NightBorne 最终 Boss。
- 五种本局奖励，固定种子和不重复三选一。
- 简体中文玩家界面。
- YooAsset 真实配置更新和 DOTween 生命周期管理。
- EditMode `83/83`、PlayMode `11/11`、Windows Release 0 警告/0 错误。

![图 2：第二关奖励三选一](Images/07-room02-reward-choice-runtime.png)

![图 3：NightBorne 第二阶段战斗](Images/09-room03-nightborne-combat.png)

![图 4：NightBorne 胜利结算](Images/09-room03-nightborne-victory.png)

### 逐步体验

1. 运行 `Builds/Windows/AshenEcho.exe`。
2. 等待本地资源配置加载后进入标题。
3. 完成第一关教学和 Orc 战斗。
4. 完成第二关两波敌人并选择一个奖励。
5. 在第三关击败 420 HP NightBorne，并从胜利面板返回标题。

### 预期结果

流程从 Bootstrap 到标题、三关和结算完整闭合；本局奖励只在当前局生效；开始新局后状态重置。

### 常见问题与恢复

不能单独复制 `.exe`。如果运行缺少文件，重新解压完整 ZIP。Host 参数仅用于热更新演示，普通体验使用默认 Offline Release。

---

## 2. 甲方美术接入与兼容性门槛

### 目的

保护原始交付、保留版权和哈希追溯，并在正式制作前判断像素密度、透视和动画是否兼容。

### 前置条件

把源目录登记为 `DELIVERY_ROOT`，只读访问；确认使用、修改、作品集展示和再分发权限。禁止移动、重命名、覆盖或重新压缩源文件。

### 逐步操作

1. 扫描格式、数量、尺寸、动作和异常元数据。
2. 计算 SHA256，建立源逻辑路径到 `Assets/AshenEcho` 的映射。
3. 只复制最小集合进入兼容性场景。
4. 以 PPU 32、Point、整数缩放同屏比较主角、敌人、场景和 UI。
5. 检查身体高度、透视、Pivot、轮廓和动画抖动。
6. 输出“最终可用 / 原型 / 阻塞”结论，并由需求方确认。

![图 5：美术兼容性总览](Images/01-art-compatibility-overview.png)

![图 6：主角与候选敌人比例](Images/02-player-enemy-scale.png)

### 实际结论

主角是侧视角参考。NightBorne 是侧视角，并由用户批准以整数 3 倍作为最终 Boss。Orc、Soldier、Blood Monster 和 Demon 为正视或 3/4 透视，不适合作为最终横版常规敌人；其中 Orc/Soldier 只作为可替换技术原型。

### 预期结果

正式资产有逻辑源路径、项目路径和 SHA256；源目录零修改；兼容性风险不会被非整数缩放掩盖。

### 常见问题与恢复

如果目录名称与像素内容不一致，以哈希和画面为准。UI 图集不规则时只切测量过的 Rect。发现许可不清或透视不匹配时，停止最终美术声明，但可以继续用明确标记的原型验证代码。

---

## 3. Unity 自动导入管线

### 目的

用可重复 Editor API 把批准的 Sprite、Tile、UI 转换为切片、AnimationClip、Animator、Prefab 和固定 Scene。

### 前置条件

已完成美术门槛；导入脚本只允许写入 `Assets/AshenEcho`；Unity 自动管理 `.meta` 和 GUID。

### 导入基线

| 类型 | 单元尺寸 | 关键规则 |
|---|---:|---|
| Player | 120×80 | PPU 32、Point、脚底 Pivot |
| Orc/Soldier | 100×100 | 原型状态，切片与动作帧可重复生成 |
| NightBorne | 80×80 | 55 有效帧，Prefab 整数 3 倍 |
| Environment Tile | 32×32 | Pixel Perfect 640×360 |
| UI atlas | 不规则 | 仅切测量过的区域 |

### 逐步操作

1. 复制映射表指定文件并比对哈希。
2. 通过 TextureImporter 设置 Sprite、PPU 32、Point、无 Mipmap、Uncompressed、Alpha、Clamp。
3. 按确认的单元尺寸切片，过滤透明空格。
4. 创建 Sprite 曲线和动画；Animator 只表达视觉状态。
5. 创建 Prefab 和场景对象；玩法规则在 C# 控制器中。
6. 第二次运行 Builder，确认保留已有配置、Controller、Prefab 和 Scene。

![图 7：动画对比运行证据](Images/03-animation-comparison.png)

### 预期结果

像素画面清晰，脚底稳定；Builder 重跑不会重复资产或覆盖人工配置；所有生产资产位于 `Assets/AshenEcho`。

### 常见问题与恢复

模糊时检查 Filter/Mipmap/缩放；脚底抖动时修 Pivot/切片；脚本丢失时保证类名与文件名一致，让 Unity 重建引用，禁止手改 YAML 或 GUID。

---

## 4. 工程架构与运行流程

### 目的

保持依赖单向，隔离资源插件，区分静态配置、核心规则、运行状态和可中断表现。

### 程序集依赖图（架构图）

```mermaid
flowchart LR
    Core["Core"]
    Config["Config"]
    Infra["Infrastructure"]
    Gameplay["Gameplay"]
    UI["UI"]
    Editor["Editor"]
    Tests["Tests"]
    Yoo["YooAsset"]
    Tween["DOTween"]
    Config --> Core
    Infra --> Core
    Infra --> Config
    Infra --> Yoo
    Gameplay --> Core
    Gameplay --> Config
    Gameplay --> Infra
    Gameplay --> Tween
    UI --> Core
    UI --> Config
    UI --> Infra
    UI --> Gameplay
    UI --> Tween
    Editor --> Core
    Editor --> Config
    Editor --> Infra
    Editor --> Gameplay
    Editor --> UI
    Tests -.-> Core
    Tests -.-> Config
    Tests -.-> Infra
    Tests -.-> Gameplay
    Tests -.-> UI
```

### 启动与资源流程（流程图）

```mermaid
flowchart TD
    A["Bootstrap"] --> B["AssetServiceSettings"]
    B --> C{"EditorSimulate / Offline / Host"}
    C --> D["初始化 AshenEchoMain"]
    D --> E["版本与 Manifest"]
    E --> F["Downloader 和中文进度/重试"]
    F --> G["加载 ConfigCatalog 租约"]
    G --> H["CatalogConfigProvider"]
    H --> I["IAssetService 加载 Title/Loading/Room"]
    I --> J["Reset 释放目录租约和活动句柄"]
```

### 房间状态流（状态图）

```mermaid
stateDiagram-v2
    [*] --> Title
    Title --> Room01: 开始新局
    Room01 --> Room02: Orc 被击败，出口开放
    Room02 --> Wave1
    Wave1 --> Wave2: 第一波清零
    Wave2 --> Reward: 第二波清零
    Reward --> Room03: 领取一次奖励
    Room03 --> BossPhase1
    BossPhase1 --> BossPhase2: HP 低于 50%
    BossPhase2 --> Victory: Boss 死亡
    Victory --> Title
```

### 预期结果

M10 测试证明程序集无环，生产脚本不使用 `Resources.Load`。YooAsset 类型不暴露到 Gameplay；Tween 中断不会改变伤害、奖励或通关结果。

### 常见问题与恢复

出现循环依赖时将共享模型下沉到 Core；需要资源能力时扩展 `IAssetService`；需要共享运行数据时使用普通 C# 状态对象，不能通过反向引用 UI 或写回 ScriptableObject。

---

## 5. 玩家、房间、奖励与 Boss

### 目的

用有限内容构建可完成、可失败、可成长和可结算的战斗流程。

### 前置条件

Input System 已安装；玩家配置、攻击配置、技能配置、敌人配置和房间对象已生成。

### 逐步流程

1. `Room_01_Entrance` 教授移动、跳跃、下落、攻击、翻滚和灰烬斩；击败 Orc 后开放出口。
2. `Room_02_Ruins` 第一波生成两个 Orc，第二波生成一个 Orc 和一个 Soldier 精英。
3. Soldier 实际执行 light、combo、thrust 三种模式；两波清零后房间完成。
4. 使用固定种子从五种奖励中选择三个不重复选项；鼠标或 `[1][2][3]` 领取一次。
5. `Room_03_MoonAltar` 中 NightBorne 使用近战连击、突进和箭矢；生命低于 50% 进入第二阶段。
6. Boss 死亡后标记房间完成并显示中文胜利面板。

### 预期结果

房间完成与领奖幂等；重进第二关不会重复奖励；新局重置所有成长。NightBorne 配置生命 420、展示 3 倍、二阶段阈值 50%。

### 常见问题与恢复

出口提前开放时检查房间状态而不是只检查 UI；奖励重复时统一走 `TryClaimRoomReward`；Boss 阶段不切换时核对配置阈值和当前生命事件。

---

## 6. ScriptableObject 数据配置

### 目的

让可调定义进入 Inspector 和热更新管线，同时避免把本局状态写回资产。

### 配置集合

九个稳定配置 ID：`player.default`、`attacks.player.default`、`skill.ash-slash`、`enemy.orc.prototype`、`enemy.soldier.elite.prototype`、`boss.nightborne`、`rewards.room.default`、`room.01.entrance`、`balance.default`。

### 逐步操作

1. 创建正确的 `StableConfig` 类型并分配唯一小写点分 ID。
2. 填写正数参数、有效引用、场景地址和奖励条目。
3. 加入 `ConfigCatalog`。
4. 运行重复 ID、空引用、负数、错误地址和奖励合法性校验。
5. 通过 `IConfigProvider` 查询，运行时状态放入 `RunSessionState` 等普通对象。
6. 需要热更新时构建新 Config Bundle，用旧客户端 Host 模式验证。

![图 8：真实 NightBorne BossConfig Inspector](Images/05-nightborne-config-inspector.png)

### 预期结果

配置可编辑、可查找、可校验、可更新；进入/退出 Play Mode 不会污染资产。

### 常见问题与恢复

运行值不变时检查 Provider ID 和资源版本；新增代码语义不能只靠配置更新；Catalog 为空时重新加入资产并重建 Config 分组。

---

## 7. YooAsset 资源与配置热更新

### 目的

让资源、场景和 ScriptableObject 配置在不重新构建旧客户端的情况下更新。此能力不包含 C# 逻辑热更新。

### 前置条件

YooAsset `2.3.19`、Scriptable Build Pipeline `1.21.25`。Host 演示需要本地 HTTP 服务器；默认 Release 使用 Offline。

### 三种模式

| 模式 | 用途 |
|---|---|
| EditorSimulate | 编辑器快速验证 |
| Offline | 内置资源、无网络演示 |
| Host | 内置基线 + 缓存 + HTTP 更新 |

### 真实验证步骤

1. 构建 `1.0.0` 基线和旧客户端，RewardConfig 攻击强化为 `+20%`。
2. 修改为 `+30%`，构建 `1.1.0` 并部署本地 HTTP。
3. 用同一个旧客户端 Host 模式检查版本和 Manifest。
4. Downloader 下载 1 个新 Bundle，4,971 字节；未变化资源继续复用。
5. 加载新的 ConfigCatalog，界面显示 `+30%`。

![图 9：热更新前 +20%](Images/10-update-before.png)

![图 10：下载 1 个约 4.9 KB 更新文件](Images/11-update-download.png)

![图 11：热更新后 +30%](Images/12-update-after.png)

### 预期结果

Host 能显示文件数、字节数、总体进度、失败、重试和退出；目录租约从 1 个活动句柄在 Reset 后回到 0。

### 常见问题与恢复

404 时检查主/备用 URL 和服务器根目录；仍显示旧值时清点版本/Manifest/缓存；资源加载失败时保留中文错误并重试。现场演示失败可退回 Offline，不把 EditorSimulate 冒充真实 Host 验证。

---

## 8. DOTween 表现层

### 目的

增强标题、加载、血条、奖励、技能和 Boss 入场反馈，同时确保动画可中断且不承担核心规则。

### 前置条件

DOTween Free `1.3.030`，源压缩包 SHA256：`62A0ECECD274E1587EB0DEA15F3AFAB392FBDA5A0F8CAC7287FBF7F64925A1BA`。

### 生命周期规则

1. 组件保存自己创建的 Tween/Sequence。
2. 替换前 `Kill(false)`。
3. `OnDisable`/销毁路径清理。
4. 暂停界面使用 independent update。
5. 不在 `Update` 中逐帧创建 Tween。
6. 奖励、通关、伤害先由核心逻辑提交，不依赖 `OnComplete`。

### 预期结果

奖励界面在 `timeScale == 0` 时仍播放；连续五次中断打开/关闭后没有活动 Tween 泄漏；战斗状态不受动画中断影响。

### 常见问题与恢复

界面重复打开叠加动画时，检查旧引用是否 Kill；暂停后不动时检查 `SetUpdate(true)`；逻辑丢失时把状态提交移出回调。

---

## 9. 测试、Windows 构建与交付

### 目的

把工程验证转换为可复查的测试 XML、构建日志、可运行目录、ZIP、哈希和截图。

### 前置条件

Windows Standalone Build Support；正式六场景配置和 YooAsset Collector 有效；没有其他 Unity 进程占用项目。

### 已验证结果

| 项目 | 结果 |
|---|---|
| EditMode | 83/83 |
| PlayMode | 11/11 |
| Windows x86_64 Release | 成功，0 警告，0 错误 |
| Build report size | 73,706,674 bytes |
| ZIP size | 28,287,376 bytes |
| ZIP SHA256 | `43D07DAF152FB8872DAC4B6F5C038881903F0A763495E3A16469D2C24A4F4585` |

### 逐步操作

1. 运行 EditMode 和 PlayMode，保存 XML。
2. 运行 M10 Release Builder；它构建 YooAsset `1.2.0` 内置包，临时切 Player 为 Offline，只内置 Bootstrap。
3. 构建结束后恢复项目 AssetServiceSettings 为 Host。
4. 启动 Windows Player，检查中文、资源配置、日志和响应状态。
5. 将整个 Windows 目录压缩，记录大小和 SHA256。

### 预期结果

Release 双击可运行且无需服务器；项目配置在构建后仍为 Host；没有 Unity/Bee/dotnet/游戏进程残留。

### 常见问题与恢复

构建后配置未恢复时重新打开设置并运行 Builder 恢复逻辑；Player 缺资源时检查 StreamingAssets 内置包和 Collector；压缩包运行失败时确认完整目录层级。

---

## 10. 五分钟面试演示

1. 30 秒：中文标题、三关、奖励、Boss 结算。
2. 60 秒：只读源、美术清单、哈希映射、兼容性结论。
3. 60 秒：ConfigCatalog、稳定 ID、静态配置与运行状态分离。
4. 90 秒：旧客户端 `+20%` → 下载 1 个 Bundle → `+30%`。
5. 60 秒：架构图、83/83、11/11、Windows 构建。
6. 40 秒：固定地图、无 HybridCLR、原型敌人、无音频和下一步。

预期结果：先展示可玩结果，再展示证据和取舍；不在现场等待 Unity 导入或公网服务器。

---

## 11. 已知限制与公开发布检查

### 已知限制

- Orc/Soldier 仍是混合透视原型，需替换为正式侧视敌人。
- 没有音效和音乐。
- 未实现手柄、输入重绑定、联网、账号、复杂背包、程序化地图和代码热更新。
- Windows 包未签名、无安装器、无商店清单。
- 尚未完成多硬件、DPI、杀毒软件和可访问性矩阵。
- 若干 Editor 截图待人工补拍，见 `SCREENSHOT_CHECKLIST.md`。

### 公开发布前检查

1. 再次确认每个美术包、插件、字体和截图的公开再分发许可。
2. 删除个人绝对路径、账号、密钥和其他项目标识。
3. 决定公开源代码、只公开构建或只展示视频/截图的范围。
4. 补正式常规敌人、音频、版权说明和第三方 Notices。
5. 使用目标发布账号完成代码签名、安装器/商店页和隐私说明。
6. 在目标机上重跑完整流程和日志检查。

### 恢复方法

任何发布检查不通过时保留本地交付，不上传。回到最近通过的测试/构建记录，修复后重新生成 ZIP、哈希、截图和 PDF。

---

## 附录：详细指南与证据

- 分章指南：`Docs/Guide/00` 至 `09`
- 美术审计：`Docs/ArtAudit`
- 测试记录：`Docs/Tests`
- 里程碑记录：`Docs/Progress`
- 真实截图：`Docs/Images`
- 待补截图：`Docs/SCREENSHOT_CHECKLIST.md`

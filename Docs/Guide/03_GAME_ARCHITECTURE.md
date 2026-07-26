# 游戏架构

## 目的

说明《灰烬回响》的模块边界、启动资源流程和三关状态流。架构目标是让玩法规则、静态配置、运行状态、YooAsset 和 UI 表现可以独立测试，避免巨型 `GameManager` 或业务层直接散落 YooAsset API。

## 前置条件

阅读代码前先确认 `Assets/AshenEcho` 下的六个生产程序集和两个正式测试程序集。下图是根据实际 `.asmdef` 绘制的架构图，不是 Unity 编辑器截图。

## 程序集依赖图

```mermaid
flowchart LR
    Core["AshenEcho.Core\n运行模型与纯规则"]
    Config["AshenEcho.Config\nScriptableObject 定义与校验"]
    Infra["AshenEcho.Infrastructure\nIAssetService / YooAsset"]
    Gameplay["AshenEcho.Gameplay\n角色、敌人、房间、奖励"]
    UI["AshenEcho.UI\n启动、标题、HUD、奖励界面"]
    Editor["AshenEcho.Editor\n导入、生成、构建工具"]
    Tests["EditMode / PlayMode Tests"]
    Yoo["YooAsset"]
    Tween["DOTween"]
    Input["Input System"]

    Config --> Core
    Infra --> Core
    Infra --> Config
    Infra --> Yoo
    Gameplay --> Core
    Gameplay --> Config
    Gameplay --> Infra
    Gameplay --> Tween
    Gameplay --> Input
    UI --> Core
    UI --> Config
    UI --> Infra
    UI --> Gameplay
    UI --> Tween
    UI --> Input
    Editor --> Core
    Editor --> Config
    Editor --> Infra
    Editor --> Gameplay
    Editor --> UI
    Tests -. only test code depends on production .-> Core
    Tests -.-> Config
    Tests -.-> Infra
    Tests -.-> Gameplay
    Tests -.-> UI
```

实际 M10 EditMode 测试验证 AshenEcho 程序集图无环，生产程序集不依赖测试程序集。

## 各层职责

| 层 | 主要内容 | 禁止事项 |
|---|---|---|
| Core | 伤害、生命、冷却、加权选择、房间/本局运行状态 | 不引用 Gameplay/UI/YooAsset |
| Config | 稳定 ID ScriptableObject、目录、校验器 | 不保存本局生命、冷却、奖励领取状态 |
| Infrastructure | `IAssetService`、句柄租约、YooAsset 初始化和场景加载 | 不写具体战斗规则 |
| Gameplay | 玩家、Orc、Soldier、NightBorne、房间、奖励应用 | 不直接散落 YooAsset API；不把规则交给 Tween |
| UI | 启动、标题、加载、HUD、奖励、中文字体 | 不作为唯一的通关/伤害数据源 |
| Editor | 资源导入、Scene/Prefab/Config 生成、Collector、测试与 Release 构建 | 不在 Player 中运行 |

## 启动与资源流程图

```mermaid
flowchart TD
    A["Windows Player / Bootstrap"] --> B["读取 AssetServiceSettings"]
    B --> C{"运行模式"}
    C -->|EditorSimulate| D["编辑器模拟文件系统"]
    C -->|Offline| E["StreamingAssets 内置包"]
    C -->|Host| F["内置包 + 缓存 + HTTP 主/备用地址"]
    D --> G["初始化 AshenEchoMain"]
    E --> G
    F --> G
    G --> H["获取版本并更新 Manifest"]
    H --> I["创建 Downloader"]
    I --> J{"有更新文件?"}
    J -->|是| K["显示中文进度 / 失败重试"]
    K --> L["下载完成"]
    J -->|否| L
    L --> M["加载 ConfigCatalog 租约"]
    M --> N["创建 CatalogConfigProvider"]
    N --> O["通过 IAssetService 加载 Title"]
    O --> P["Title → Loading → Room 01"]
    P --> Q["场景切换继续走资源服务"]
    Q --> R["Reset / 生命周期结束释放租约和句柄"]
```

`HotUpdateRuntime` 持有资源服务与 `ConfigCatalog` 租约。目录加载后活动句柄为 1，`Reset()` 后为 0。正式资源入口不使用 `Resources.Load`。

## 房间与运行状态图

```mermaid
stateDiagram-v2
    [*] --> Bootstrap
    Bootstrap --> Title: 资源与配置就绪
    Title --> Loading: 开始新游戏并重置 RunSessionState
    Loading --> Room01
    Room01 --> Room01Clear: 击败 Orc 原型
    Room01Clear --> Room02: 进入出口
    Room02 --> Wave1
    Wave1 --> Intermission: 第一波清零
    Intermission --> Wave2
    Wave2 --> RewardChoice: 第二波清零并标记房间完成
    RewardChoice --> Room03: 领取一次奖励后开放出口
    Room03 --> BossPhase1
    BossPhase1 --> BossPhase2: NightBorne 生命低于 50%
    BossPhase2 --> Victory: Boss 死亡并标记第三关完成
    Victory --> Title: 返回标题
    Room01 --> Defeat: 玩家死亡
    Room02 --> Defeat
    Room03 --> Defeat
    Defeat --> Loading: 重新开始
```

房间完成集合、房间奖励领取集合和已选奖励保存在普通 C# `RunSessionState` 中。它们不会写回 ScriptableObject，因此退出 Play Mode 或开始新局不会污染配置资产。

## 关键设计说明

### 配置查询

配置资产继承 `StableConfig`，由 `ConfigCatalog` 收集，通过 `IConfigProvider` 按稳定 ID 获取。YooAsset 只负责把目录资产加载到内存；Gameplay 不需要知道 Bundle、Manifest 或 Handle 类型。

### 场景加载

Release 只直接内置 Bootstrap。标题、Loading 和三个房间都通过资源服务加载。未初始化资源服务的编辑器回退路径存在于部分组件中，但正式 Release 流程以 YooAsset 为入口。

### 表现与规则

DOTween 只处理可中断表现。奖励状态在退场动画开始前同步提交；房间完成在敌人状态机中提交；战斗伤害由碰撞/攻击逻辑计算。Tween 被 Kill 不会丢失核心结果。

## 预期结果

- 程序集依赖单向且无环。
- 替换 YooAsset 实现时，Gameplay/UI 的业务接口保持稳定。
- 配置可热更新，运行状态不会写回配置。
- 房间重入不会重复完成或重复领取奖励。
- UI/Tween 中断不改变核心规则。

## 常见问题与恢复

- 新程序集出现循环：把共享模型下沉到 Core 或接口层，不通过反向引用解决。
- Gameplay 需要 `AssetHandle`：扩展 `IAssetService`/`IAssetLease<T>`，不要直接引用 YooAsset 类型。
- 修改配置后运行结果不变：确认修改的是当前资源版本中的资产，并检查 `ConfigCatalog` 地址与 Provider 查询 ID。
- 重进房间重复领奖：所有领取入口必须调用 `RunSessionState.TryClaimRoomReward`，不能只依赖 UI 是否显示。
- Tween 中断导致逻辑丢失：先同步提交状态，再播放可中断表现；恢复时运行相关 PlayMode 生命周期测试。

# ScriptableObject 数据配置

## 目的

使用 ScriptableObject 保存可编辑、可校验、可通过 YooAsset 更新的静态定义，同时把本局生命、冷却、房间进度和奖励结果保存在普通 C# 对象中。

## 前置条件

- 配置代码位于 `Assets/AshenEcho/Scripts/Config`。
- 配置资产位于 `Assets/AshenEcho/Configs`。
- 配置由 `ConfigCatalog` 收集，并通过 `IConfigProvider` 查询。
- 修改正式热更新配置前先确认目标资源版本和 Collector 分组。

## 当前配置资产

| 资产 | 稳定 ID | 用途 |
|---|---|---|
| `PlayerConfig.asset` | `player.default` | 生命、移动、跳跃、翻滚和受伤参数 |
| `AttackConfig.asset` | `attacks.player.default` | 普通攻击段定义 |
| `AshSlashSkillConfig.asset` | `skill.ash-slash` | 灰烬斩伤害、冷却和位移 |
| `OrcEnemyConfig.asset` | `enemy.orc.prototype` | Orc 原型参数 |
| `SoldierEliteConfig.asset` | `enemy.soldier.elite.prototype` | Soldier 精英三种攻击参数 |
| `NightBorneBossConfig.asset` | `boss.nightborne` | 420 生命、3 倍展示、50% 二阶段等 |
| `RewardConfig.asset` | `rewards.room.default` | 五种奖励、权重与固定种子 |
| `Room01Config.asset` | `room.01.entrance` | 第一关场景地址 |
| `GameBalanceConfig.asset` | `balance.default` | 全局平衡定义 |

`ConfigCatalog.asset` 收集上述九项稳定配置。当前攻击强化的热更新值为 `+30%`。

## 新建或修改配置

### 1. 选择正确类型

- 新角色基础参数：`PlayerConfig` 或对应的 `EnemyConfig` 派生类型。
- 新技能：`SkillConfig`。
- 新 Boss：`BossConfig`。
- 新奖励池：`RewardConfig`。
- 新房间地址：`RoomConfig`。

不要为了临时运行数据新建 ScriptableObject；它们是项目定义，不是存档。

### 2. 分配稳定 ID

ID 使用小写、点分层的稳定字符串，例如 `enemy.wraith.elite`。资产改名或移动时 ID 不应随之改变。新增前搜索目录，确保没有重复 ID。

### 3. 填写合法值

- 生命、伤害、距离和时间必须为有效正值。
- `AttackConfig` 至少包含两段有效攻击定义。
- `RewardConfig` 至少包含三个奖励，奖励 ID 唯一、权重大于零、效果值大于零。
- `RoomConfig` 的场景地址不能为空。
- 引用资产必须存在并进入正确的 YooAsset Collector。

### 4. 加入 ConfigCatalog

把新资产加入 `ConfigCatalog`，保存并运行校验。运行时代码通过 `IConfigProvider.Get<T>(stableId)` 或 `TryGet<T>` 获取，不通过场景对象硬找路径。

### 5. 更新调用方

Prefab/Scene 可以持有默认 Inspector 引用；正式启动后优先使用已加载的目录配置。若引入新奖励类型，同时更新 `RunStatType`、应用逻辑、UI 文案和测试。

### 6. 运行校验和测试

使用项目 Editor 校验入口检查空 ID、重复 ID、无效数值、空场景地址、重复奖励和空引用。再运行 EditMode 的目录查询、伤害、奖励和冷却测试，以及相关 PlayMode 流程。

## 静态配置与运行状态

| 静态 ScriptableObject | 普通 C# 运行状态 |
|---|---|
| 最大生命基础值 | 当前生命 |
| 技能基础冷却 | 当前剩余冷却 |
| 奖励条目与效果值 | 已选奖励和叠加倍率 |
| 房间场景地址 | 已完成房间集合 |
| Boss 二阶段阈值 | 当前阶段和当前生命 |

本局状态由 `RunSessionState`、`HealthRuntime`、`CooldownRuntime` 和房间控制器维护。代码不把领取结果写回 `RewardConfig.asset`。

## 热更新步骤

1. 修改允许更新的配置资产。
2. 运行校验和测试。
3. 构建新的 YooAsset 资源版本。
4. 部署到测试 HTTP 根目录。
5. 用旧客户端 Host 模式下载并确认新值。
6. 保存更新前、下载中、更新后真实截图。

这只能更新资源与配置，不能修改 C# 逻辑或枚举结构。需要新增代码语义时必须重新构建 Player。

## 预期结果

- 每项配置具有唯一稳定 ID。
- Provider 可按类型和 ID 查询。
- 无效配置在进入 Player 前被校验发现。
- 新局重置运行状态而不改变资产。
- 允许的配置变化可由旧客户端通过 YooAsset 获取。

## 常见问题与恢复

- 重复 ID：停止构建，给新资产分配新的稳定 ID，并修复调用方。
- Inspector 数值正确但运行不生效：检查是否加载了旧资源版本或查错 ID。
- Play Mode 后资产变脏：查找任何写回 ScriptableObject 字段的运行代码，把状态移入普通对象。
- 新奖励导致旧客户端失败：旧代码不认识的新枚举/行为不属于配置热更新兼容范围，应重新构建客户端。
- Catalog 引用为空：重新加入资产、保存、构建 Config 分组并验证租约释放测试。

配置 Inspector 与校验窗口仍需补拍，见 `../SCREENSHOT_CHECKLIST.md`；现有 `../Images/05-nightborne-config-inspector.png` 是真实 NightBorne 配置证据。

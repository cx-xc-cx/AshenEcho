# DOTween 表现层工作流

最后更新：2026-07-26  
Unity：`2022.3.62f3c1`  
DOTween：`1.3.030`

## 安装与范围

DOTween Free 来自 `DOTween_1_3_030.zip`，源压缩包 SHA256 为：

`62A0ECECD274E1587EB0DEA15F3AFAB392FBDA5A0F8CAC7287FBF7F64925A1BA`

生产文件位于 `Assets/AshenEcho/ThirdParty/DOTween`。项目保留核心
`DOTween.dll`、XML 文档、上游说明、Unity 版本模块、ModuleUtils 以及
ModuleUtils 所需的 Physics/Physics2D 桥接模块。未使用的 Editor、Audio、
Sprite、UI 和 UI Toolkit 模块已移除。

业务代码使用核心 `DOTween.To` 与 `Sequence` getter/setter API，不依赖可选
UI 快捷扩展。安装明细见
`Assets/AshenEcho/ThirdParty/DOTween/ASHEN_ECHO_INSTALL.md`。

## 当前使用位置

| 场景 | 组件 | 表现 |
|---|---|---|
| 启动 | `BootstrapController` | 下载进度平滑 |
| 标题 | `TitleController` | 标题画布淡入、开始游戏淡出 |
| 加载 | `LoadingController` | 场景加载进度平滑 |
| 战斗 HUD | `PlayerHud`、`BossRoomController` | 玩家和 Boss 生命条平滑 |
| 奖励选择 | `RewardChoiceTweenView` | 面板淡入淡出、三张卡片错峰缩放 |
| 玩家技能 | `PlayerController2D.AfterimageFade` | 灰烬斩残影淡出 |
| 最终 Boss | `NightBorneBossController` | NightBorne 入场淡入 |

Tween 只在状态变化、事件、协程入口或对象启动时创建；没有在 `Update` 中逐帧
创建 Tween。

## 生命周期规则

1. 每个组件保存自己创建的 `Tween` 或 `Sequence` 引用。
2. 新动画开始前先对旧引用执行 `Kill(false)`，再创建替代动画。
3. `OnDisable` 或销毁路径必须停止未完成动画并清空引用。
4. 所有 Tween 设置明确的目标对象，便于测试和生命周期查询。
5. 奖励面板、标题和加载动画使用 `SetUpdate(true)`，在
   `Time.timeScale == 0` 时仍可完成。
6. 不使用 Tween 完成回调提交战斗伤害、奖励领取或房间完成状态。

奖励选择在启动退场动画前已经同步完成奖励领取、运行时属性写入、玩家属性刷新
和时间缩放恢复。退场回调仅负责隐藏面板。即使 Tween 被中断，核心游戏状态也不
会丢失或重复提交。

## 新增动画检查表

- 动画是否仅属于表现层。
- 是否由拥有该对象生命周期的组件保存引用。
- 重播、禁用和销毁路径是否均会 `Kill(false)`。
- 暂停界面是否需要 `SetUpdate(true)`。
- Tween 中断是否会影响核心状态提交。
- 是否避免在 `Update` 中重复创建 Tween。
- 是否为重复打开、关闭或场景切换添加生命周期测试。

验证记录见 `Docs/Tests/DOTWEEN_TEST_RECORD.md`。

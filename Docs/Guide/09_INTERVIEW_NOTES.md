# 面试演示与问答笔记

## 目的

用五分钟展示可玩的结果和三项工程重点：甲方美术管线、ScriptableObject 数据驱动、YooAsset 资源/配置热更新。演示内容只使用已验证功能，不把原计划当成完成结果。

## 前置条件

- 使用完整 Windows Release 或已完成导入的 Unity 项目。
- 默认演示用 Offline Release，避免现场网络风险。
- Host 热更新演示提前启动本地 HTTP 服务并准备旧客户端。
- 打开技术指南、架构图、测试 XML 和截图目录作为备用证据。

## 五分钟顺序

### 0:00-0:30 最终效果

从中文标题开始，快速展示第一关、第二关奖励和 NightBorne Boss/胜利。说明这是三个固定房间的完整垂直切片，而不是程序化地图。

### 0:30-1:30 美术接入

展示资产清单、路径映射和兼容性图。说明原始交付只读，正式资源复制到 `Assets/AshenEcho`，哈希可追溯。解释为什么 NightBorne 通过、为什么 Orc/Soldier 只作为原型：缩放能改体型，不能改透视。

### 1:30-2:30 ScriptableObject

展示 `ConfigCatalog`、`BossConfig` 或 `RewardConfig`。说明稳定 ID、校验器和 Provider；再指出 `RunSessionState` 是普通 C# 对象，房间完成和已选奖励不会写回资产。

### 2:30-4:00 YooAsset 热更新

展示更新前 `+20%`、下载 1 个约 4.9 KB Bundle、更新后 `+30%` 的三张真实截图。说明三种运行模式、`IAssetService` 隔离、句柄租约和失败重试。强调这不是 C# 热更新，HybridCLR 不在范围内。

### 4:00-4:40 架构与测试

展示 asmdef 依赖图和 M10 结果：EditMode `83/83`、PlayMode `11/11`、Windows Release 0 警告/0 错误。补充生产代码不使用 `Resources.Load`，程序集依赖无环。

### 4:40-5:00 取舍与下一步

说明取舍：三个固定房间用于保证完整度；DOTween 只做表现；不做 HybridCLR、联网、复杂背包和手柄；当前最大产品风险是常规敌人最终美术、音频、签名和公开许可复核。

## 三个重点回答模板

### 甲方美术管线

“我先把交付目录冻结为只读，生成尺寸、动作和哈希清单，再做同屏兼容性门槛。通过后只复制最小正式子集，用 Unity Editor API 生成切片、动画、Prefab 和场景。Builder 可重复执行且保护已有人工配置，源到项目路径可追溯。”

### ScriptableObject

“ScriptableObject 只放静态定义并使用稳定 ID，运行时通过 ConfigCatalog 和 IConfigProvider 查询。本局生命、冷却、房间完成、奖励领取和成长倍率放在普通 C# 对象中，因此热更新配置和运行状态不会互相污染。”

### YooAsset

“Gameplay 不直接调用 YooAsset，而是通过 IAssetService。启动覆盖初始化、版本、Manifest、Downloader、失败重试、ConfigCatalog 和场景加载。真实验证使用同一个旧客户端从本地 HTTP 下载一个新 Bundle，把奖励从 +20% 更新到 +30%，句柄在 Reset 后释放。”

## 可能问答

**为什么不用程序化地图？**  
项目目标是短周期作品集。三个固定房间更容易保证镜头、战斗节奏、测试和完整结算，且把时间留给资源管线和热更新重点。

**为什么不用 HybridCLR？**  
需求重点是资源与配置热更新。引入代码热更新会增加平台、AOT 泛型、构建和安全复杂度，超出当前垂直切片收益。

**为什么 Orc/Soldier 还能进入游戏？**  
它们被明确标记为 replaceable prototype，只验证 AI、波次和战斗。文档没有把它们宣称为最终美术。

**如何避免 Tween 影响逻辑？**  
核心状态同步提交，Tween 只做显示；组件保存 Tween 引用并在替换、禁用或销毁时 Kill。奖励面板重复开关有 PlayMode 生命周期测试。

**热更新失败怎么办？**  
UI 显示中文错误、重试和退出；Host 有主/备用地址。默认 Release 使用 Offline 内置包，因此作品演示不依赖服务器。

**性能做了什么？**  
使用 Pixel Perfect、Point 过滤、无 Mipmap、避免一资源一 Bundle、复用共享依赖、状态变化时创建 Tween 而不是在 Update 中创建。当前没有做大规模设备矩阵或 Profiler 长时间压力测试，因此不会声称完成全面性能优化。

**如何继续扩展？**  
优先替换常规敌人美术并补音频，然后补输入重绑定/手柄、可访问性、IL2CPP/签名、目标机兼容和自动化发布。新增玩法继续沿 Core/Config/Infrastructure/Gameplay/UI 边界扩展。

## 常见问题与恢复

- 现场服务器不稳定：切回默认 Offline Release，用三张真实截图说明 Host 验证。
- Unity 导入未完成：直接演示已验证 Windows 构建，不等待编辑器。
- 被问到缺失截图：打开 `Docs/SCREENSHOT_CHECKLIST.md`，明确区分已有运行证据和待人工补拍编辑器证据。
- 被问到未实现功能：直接说明范围和理由，不临时扩大声明。

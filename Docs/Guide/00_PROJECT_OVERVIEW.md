# 《灰烬回响》项目概览

最后更新：2026-07-26  
Unity：`2022.3.62f3c1`

## 目的

《灰烬回响 / Ashen Echo》是一个面向 Unity 客户端初级岗位的横版像素动作肉鸽作品集 Demo。交付重点不是内容体量，而是把甲方美术审计、自动导入、玩家闭环、三关流程、数据配置、资源热更新、表现层和 Windows 构建串成可验证的完整工程。

## 最终效果

游戏包含三个固定关卡：

1. `Room_01_Entrance`：移动、跳跃、下落穿台、攻击、翻滚和技能教学，击败 Orc 原型后开放出口。
2. `Room_02_Ruins`：两波敌人，第二波包含 Soldier 精英原型；清场后出现不重复的奖励三选一。
3. `Room_03_MoonAltar`：NightBorne 最终 Boss，包含追击、近战连击、突进、箭矢、第二阶段和胜利结算。

![图 1：Windows Release 启动并加载本地资源配置](../Images/13-m10-windows-release.png)

![图 2：第二关奖励三选一](../Images/07-room02-reward-choice-runtime.png)

![图 3：第三关 NightBorne 第二阶段](../Images/09-room03-nightborne-combat.png)

## 已验证能力

- 玩家：A/D 移动、跳跃缓冲、土狼时间、可变跳高、单向平台下落、普通连击、翻滚无敌、灰烬斩、受伤、死亡和重新开始。
- 敌人：Orc 近战追击原型、Soldier 三种攻击模式精英原型、NightBorne 两阶段 Boss。
- 成长：五种奖励类型，固定种子 `20260726`，每次显示三个不重复选项。
- 配置：九个稳定 ID 配置进入 `ConfigCatalog`；静态定义和本局运行状态分离。
- 资源：YooAsset 三种运行模式；真实本地 HTTP 更新把攻击强化从 `+20%` 更新为 `+30%`。
- 表现：DOTween 负责标题、加载、血条、奖励卡、技能残影和 Boss 入场，不承担核心规则提交。
- 中文：标题、加载、战斗 HUD、教学、房间、奖励、Boss 和结算均为简体中文。
- QA：EditMode `83/83`，PlayMode `11/11`，Windows x86_64 Release 构建 0 警告、0 错误。

## 前置条件

- Unity Hub 与 Unity `2022.3.62f3c1`。
- Windows Standalone Build Support。
- 完整项目目录，而不是只复制 `.exe` 或 `Assets`。
- 首次打开后等待 Package Manager 与资源导入完成。

## 快速运行

1. 在 Unity 打开 `<PROJECT_ROOT>`。
2. 打开 `Assets/AshenEcho/Scenes/Bootstrap.unity`。
3. 进入 Play Mode，等待本地资源配置加载。
4. 在标题界面开始游戏，依次完成三关。
5. 需要直接体验构建时，运行 `Builds/Windows/AshenEcho.exe`。

预期结果：默认 Windows Release 使用 Offline 模式，不需要启动 HTTP 服务；第三关击败 NightBorne 后出现中文胜利面板并可返回标题。

## 工程边界

没有实现联网、账号、手柄、复杂背包、程序化地图、长期养成、C# 逻辑热更新或 HybridCLR。当前 Orc/Soldier 是可替换原型美术，未被宣称为最终侧视角敌人。项目没有音频，因为原始交付中没有音效或音乐，且未获准下载替代资源。

## 常见问题与恢复

- 双击 `.exe` 报缺文件：从完整 `Builds/Windows` 目录运行，或重新解压 ZIP，不能单独复制可执行文件。
- 启动停在资源阶段：确认使用默认 Offline Release；Host 演示需要本地服务器和显式命令行参数。
- 中文字体异常：先确认目标 Windows 系统具有可用中文字体；项目不会复制受许可限制的系统字体。
- 场景或配置丢失：重新运行对应的可重复 Editor Builder，再运行 EditMode/PlayMode 测试；不要手改 `.meta` 或 GUID。

## 相关文档

详细导入、架构、配置、热更新、构建和面试演示分别见本目录的 `01` 至 `09` 指南。最终合并版见 `../PORTFOLIO_TECHNICAL_GUIDE.md` 和 `../Ashen_Echo_Technical_Guide.pdf`。

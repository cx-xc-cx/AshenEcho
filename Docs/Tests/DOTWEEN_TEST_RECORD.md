# DOTween 表现层测试记录

日期：2026-07-26  
结果：通过

## 自动化结果

| 测试 | 结果 | 证据 |
|---|---:|---|
| EditMode | 77/77 | `Docs/Tests/M9Dotween-EditMode.xml` |
| PlayMode | 11/11 | `Docs/Tests/M9Dotween-PlayMode.xml` |

EditMode 验证运行时版本为 `1.3.030`、核心 DLL 位于生产根目录、旧
`Assets/Plugins/Demigiant` 路径不存在，以及来源压缩包名称和 SHA256 已记录。

## 生命周期回归

`M9TweenLifecyclePlayModeTests` 在 `Time.timeScale = 0` 下连续执行五轮被中断的
奖励面板显示/隐藏，然后验证：

- 实时时钟驱动的显示动画能够完成。
- 面板透明度回到 `1`。
- 三张卡片缩放回到 `Vector3.one`。
- 退场动画中禁用面板后，组件不再持有活动 Sequence。
- `DOTween.IsTweening(view)` 返回 `false`。

该测试覆盖重复开关、暂停时间和禁用对象三种最容易遗留 Tween 的路径。

## 视觉验证

真实 PlayMode 截图：

`Docs/Images/07-room02-reward-choice-runtime.png`

截图等待 `0.35` 秒实时时间后采集，证明奖励界面在游戏暂停时仍能完成错峰入场。
最终截图为 `1280×720`，三张卡片、中文标题和本局生效提示均清晰；奖励面板使用
不透明背景，底层房间状态文字不再与标题重叠。

## 日志检查

最终 PlayMode 日志：`Logs/M9PlayMode-final2.log`

未发现 `error CS`、未处理异常、`AssertionException` 或 `DOTWEEN ►` 错误。
EditMode 最终日志见 `Logs/M9EditMode-final.log`。

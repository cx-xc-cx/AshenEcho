# M10 QA 与 Windows 本地发布构建

状态：完成  
完成日期：2026-07-26

## 交付

- 可重复执行的 `M10ReleaseBuilder`。
- Windows x86_64 本地 Release，默认 1280×720 窗口模式。
- YooAsset `1.2.0` 完整内置包，Player 默认 Offline。
- Release 后项目设置自动恢复 Host。
- 完整 Windows 文件夹、`BUILD_INFO.txt` 和本地分发 ZIP。
- 发布设置、场景、依赖、资源加载边界与禁止 `Resources.Load` 的自动检查。
- 死亡重开和 Boss 返回标题的 YooAsset 场景加载修复。
- 真实 Windows Player 截图与日志。

## 验证

- EditMode：83/83。
- PlayMode：11/11。
- Windows Build：成功，0 警告、0 错误。
- 构建报告大小：73,706,674 字节。
- ZIP SHA256：
  `43D07DAF152FB8872DAC4B6F5C038881903F0A763495E3A16469D2C24A4F4585`
- 默认 Offline Player 实际运行并加载 `+30%` RewardConfig。
- 项目 `AssetServiceSettings.playerMode` 最终恢复为 Host。

## 边界

M10 没有把项目上传或公开发布。输出只在 `E:\AshenEcho\Builds`。当前包未签名、
没有安装程序，也未在第二台 Windows 机器上完成兼容性矩阵测试；这些属于真正
公开发布前的人工工作。

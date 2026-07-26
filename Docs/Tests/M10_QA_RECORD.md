# M10 QA 与 Windows 构建测试记录

日期：2026-07-26  
结果：通过

## 自动化测试

| 测试 | 结果 | 证据 |
|---|---:|---|
| EditMode | 83/83 | `Docs/Tests/M10QA-EditMode.xml` |
| PlayMode | 11/11 | `Docs/Tests/M10QA-PlayMode.xml` |
| Windows Build | 成功，0 警告、0 错误 | `Logs/M10WindowsBuild-release.log` |

M10 新增 EditMode 覆盖：

- Player 产品名、版本、应用标识、1280×720 窗口与日志设置。
- 六个正式场景的 Build Settings 顺序。
- Release 只直接内置 Bootstrap，默认资源模式为 Offline。
- 生产脚本没有使用 `Resources.Load`。
- AshenEcho asmdef 内部依赖无环。
- 死亡重开与 Boss 返回标题使用 YooAsset 场景服务。

已有 PlayMode 继续覆盖三关关键流程、奖励、Boss、YooAsset 句柄释放和 DOTween
重复面板生命周期。

## Windows 构建

构建目录：`Builds/Windows`  
文件数：165  
构建报告大小：73,706,674 字节  
Player 版本：`1.0.0`  
资源版本：`1.2.0`

完整 ZIP：

`Builds/AshenEcho-Windows-1.0.0.zip`

ZIP 大小：28,287,376 字节  
ZIP 条目：171  
ZIP SHA256：

`43D07DAF152FB8872DAC4B6F5C038881903F0A763495E3A16469D2C24A4F4585`

ZIP 已检查包含 `AshenEcho.exe`、`AshenEcho_Data`、`MonoBleedingEdge`、
`UnityPlayer.dll`、Crash Handler 和 `BUILD_INFO.txt`，且没有零字节普通文件。

## 真实 Player 冒烟验证

最终 Player 未传 `-ashenEchoAssetMode` 覆盖参数，直接使用构建内的默认 Offline
配置启动。验证结果：

- 进程正常响应。
- 内置 YooAsset `1.2.0` 可初始化。
- 中文界面显示“本地资源配置已加载”。
- 当前 RewardConfig 显示攻击强化 `+30%`。
- Player 日志没有异常、空引用、`Failed` 或 `Error`。

证据：

- 截图：`Docs/Images/13-m10-windows-release.png`
- Player 日志：`Logs/M10WindowsPlayer-final.log`
- 构建信息：`Builds/Windows/BUILD_INFO.txt`

## QA 修复

- Boss 结算返回标题改为在资源服务初始化后使用
  `HotUpdateRuntime.LoadSceneAsync`。
- 玩家死亡重开当前场景使用同一资源加载路径。
- Release 构建临时 Offline 设置在构建后按资产路径重新加载并恢复，避免 Unity
  Player Build 刷新导致旧对象引用失效。
- Offline 与 Host 的资源加载完成文案分开显示。
- Unity 批处理会临时覆盖 `runInBackground`，测试改为验证磁盘中的持久化值。

EditMode 有一轮在报告写入 83/83 后卡在 Unity 关闭阶段，精确终止了已完成测试的
批处理 PID；最终复跑正常退出，因此最终记录不依赖该轮结果。

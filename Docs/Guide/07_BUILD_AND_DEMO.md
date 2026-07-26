# Windows 构建与演示

最后更新：2026-07-26  
Unity：`2022.3.62f3c1`  
Player 版本：`1.0.0`  
内置资源版本：`1.2.0`

## 构建边界

M10 生成的是保存在本机的 Windows x86_64 Release，不会自动上传到网站、
代码仓库、Steam、TapTap 或其他商店。构建输出位于：

`<PROJECT_ROOT>\Builds\Windows`

便于复制的完整压缩包位于：

`<PROJECT_ROOT>\Builds\AshenEcho-Windows-1.0.0.zip`

不能只复制 `AshenEcho.exe`。运行时还需要同目录下的 `AshenEcho_Data`、
`MonoBleedingEdge`、`UnityPlayer.dll` 和其他构建文件。

## 发布配置

- 默认窗口：1280×720、窗口模式、允许调整尺寸。
- 默认资源模式：`Offline`，双击运行不依赖本地 HTTP 服务器。
- Player 仅直接内置 `Bootstrap` 场景。
- 标题、加载和三个房间通过 YooAsset `1.2.0` 内置资源包加载。
- 项目编辑状态仍保留 `Host` 模式，便于继续 M8 热更新验证。
- Player 构建时临时切换为 `Offline`，结束后按资产路径重新加载并恢复设置。
- Player 使用当前项目的 Mono 脚本后端；M10 未切换 IL2CPP。

## 自动构建

Unity 菜单：

`Ashen Echo > Formal Development > M10 Build Windows Release`

批处理命令：

```powershell
Unity.exe -batchmode -force-d3d11 -projectPath <PROJECT_ROOT> `
  -executeMethod AshenEcho.Editor.Formal.M10ReleaseBuilder.ExecuteRelease `
  -logFile <PROJECT_ROOT>\Logs\M10WindowsBuild-release.log -quit
```

构建器按顺序执行：

1. 应用产品名、版本、窗口和日志设置。
2. 校验并保留 YooAsset Collector 与 Bootstrap。
3. 以 `ClearAndCopyAll` 生成 `1.2.0` 内置资源。
4. 临时把 Player 资源模式设为 `Offline`。
5. 只以 Bootstrap 为 Player 入口构建 Windows x86_64。
6. 写入 `Builds/Windows/BUILD_INFO.txt`。
7. 恢复项目的 Host 配置。

构建器只清理 `Builds/Windows` 和当前 M10 资源版本输出，不操作用户提供的
原始美术目录。

## 测试与运行

EditMode：

```powershell
Unity.exe -batchmode -force-d3d11 -projectPath <PROJECT_ROOT> `
  -runTests -testPlatform EditMode `
  -testResults <PROJECT_ROOT>\Docs\Tests\M10QA-EditMode.xml
```

PlayMode：

```powershell
Unity.exe -batchmode -force-d3d11 -projectPath <PROJECT_ROOT> `
  -runTests -testPlatform PlayMode `
  -testResults <PROJECT_ROOT>\Docs\Tests\M10QA-PlayMode.xml
```

直接运行：

`<PROJECT_ROOT>\Builds\Windows\AshenEcho.exe`

Release 默认从本地内置包启动。需要继续验证 Host 模式时，可显式传入
`-ashenEchoAssetMode=Host` 和远端主/备用地址；这不会改变 Release 的默认行为。

## 已验证结果

- EditMode：83/83。
- PlayMode：11/11。
- Windows Build：成功，0 警告、0 错误。
- 构建报告大小：73,706,674 字节。
- 默认 Offline Player 启动成功并加载攻击强化 `+30%`。
- Player 日志未发现异常、空引用或资源加载错误。
- 真实截图：`Docs/Images/13-m10-windows-release.png`。

完整记录见 `Docs/Tests/M10_QA_RECORD.md`。

## 公开发布前仍需完成

- 当前 ZIP 和可执行文件没有代码签名。
- 当前没有安装程序、自动更新器或商店清单。
- Orc/Soldier 仍是明确标记的可替换原型美术。
- 应在目标玩家机器上补充手柄、显卡、杀毒软件和不同 DPI 的人工兼容性检查。
- 发布到任何网站或商店前，需要用户明确选择平台、账号、页面信息和许可文本。

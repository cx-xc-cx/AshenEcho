# YooAsset 资源与配置热更新

最后更新：2026-07-26  
Unity：`2022.3.62f3c1`  
YooAsset：`2.3.19`  
Scriptable Build Pipeline：`1.21.25`

## 范围

本项目使用 YooAsset 更新美术、场景和 ScriptableObject 配置。
本里程碑不提供 C# 逻辑热更新，HybridCLR 不在项目范围内。

业务代码只通过 `IAssetService` 访问资源。YooAsset 的包、操作对象和
`AssetHandle` 不暴露到业务程序集；`IAssetLease<T>` 负责显式释放句柄。
正式入口不使用 `Resources.Load`。

## 模式

| 模式 | 用途 | 资源来源 |
|---|---|---|
| `EditorSimulate` | 编辑器快速验证 | YooAsset Editor 文件系统 |
| `Offline` | 无网络基线客户端 | `StreamingAssets/yoo/AshenEchoMain` |
| `Host` | 正式热更新流程 | 内置基线、缓存和配置的远端 HTTP 地址 |

可用命令行覆盖模式：

```text
-ashenEchoAssetMode=EditorSimulate
-ashenEchoAssetMode=Offline
-ashenEchoAssetMode=Host
```

Host 主地址和备用地址来自 `AssetServiceSettings`，也可用
`-ashenEchoRemoteMain=` 与 `-ashenEchoRemoteFallback=` 覆盖。项目不硬编码真实
CDN。

## 启动流程

1. 初始化 YooAsset 和 `AshenEchoMain` 资源包。
2. 获取远端版本并更新资源清单。
3. 创建下载器，显示文件数、总字节数和总体进度。
4. 下载失败时显示中文错误、重试与退出按钮。
5. 下载完成后通过 YooAsset 加载 `ConfigCatalog`。
6. 用 `CatalogConfigProvider` 提供稳定 ID 配置查询。
7. 通过资源服务加载目标场景。
8. 场景或运行时结束时释放租约和所有活动句柄。

`ConfigCatalog` 加载后活动句柄数为 1；调用 `HotUpdateRuntime.Reset()` 后为 0。

## 分组与补丁

Collector 分为 `Common`、`UI`、`Player`、`Enemies`、`Environment`、
`Config`、`Room01`、`Room02`、`Room03`。文件夹按目录边界打包，同名资源使用
文件夹加文件名地址，Config 保持稳定的文件名地址。场景单独打包，避免把每个
普通资源拆成独立 Bundle。

`1.0.0` 与 `1.1.0` 均为 20 个 Bundle，总 Bundle 大小分别为 887,019 和
887,025 字节。只修改 `RewardConfig` 的攻击强化后，旧客户端实际下载 1 个新
Bundle：`21ab8440cc7ae778cc4c0ad3f1ad5dfb.bundle`，大小 4,971 字节。共享依赖
继续复用，没有把未变化的角色、场景或 UI 重复放入补丁。

## 本地 Host 验证

以下命令把 `<PROJECT_ROOT>` 替换为本机项目目录。构建基线和旧客户端：

```powershell
Unity.exe -batchmode -quit -projectPath <PROJECT_ROOT> `
  -executeMethod AshenEcho.Editor.Formal.M8HotUpdateBuilder.ExecuteBaseline
```

构建 `1.1.0` 并部署：

```powershell
Unity.exe -batchmode -quit -projectPath <PROJECT_ROOT> `
  -executeMethod AshenEcho.Editor.Formal.M8HotUpdateBuilder.ExecuteUpdated
python -m http.server 8088 --bind 127.0.0.1 `
  --directory <PROJECT_ROOT>\HotUpdateServer
```

用同一个旧客户端执行 Host 更新：

```powershell
<PROJECT_ROOT>\Builds\M8HotUpdate\AshenEchoHotUpdateDemo.exe `
  -ashenEchoHotUpdateDemo -ashenEchoAssetMode=Host `
  -ashenEchoRemoteMain=http://127.0.0.1:8088 `
  -ashenEchoRemoteFallback=http://127.0.0.1:8088
```

旧客户端 SHA256：
`059C313352892718258A120B87BDC6FC7C23CE67181084ABE14F86F204F5DDDB`。

真实截图：

- 更新前：`Docs/Images/10-update-before.png`，攻击强化 `+20%`
- 下载中：`Docs/Images/11-update-download.png`，1 个文件、4.9 KB
- 更新后：`Docs/Images/12-update-after.png`，攻击强化 `+30%`

详细测试结果见 `Docs/Tests/HOT_UPDATE_TEST_RECORD.md`。

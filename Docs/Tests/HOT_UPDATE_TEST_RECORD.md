# YooAsset 热更新测试记录

日期：2026-07-26  
结果：通过

## 自动化测试

| 测试 | 结果 | 证据 |
|---|---:|---|
| EditMode | 75/75 | `Docs/Tests/M8HotUpdate-EditMode.xml` |
| PlayMode | 10/10 | `Docs/Tests/M8HotUpdate-PlayMode.xml` |
| 基础生成幂等性 | `Changes: 0` | `Logs/M8SetupUnity-Idempotent.log` |

覆盖内容：

- YooAsset `2.3.19` 与 SBP `1.21.25` 包版本。
- 九个 Collector 分组、唯一地址和 Bootstrap 中文更新 UI。
- `IAssetService` 不暴露 YooAsset 类型。
- EditorSimulate 实际加载 `ConfigCatalog`，目录至少 9 项。
- 通过 `IConfigProvider` 读取 `rewards.room.default`。
- 活动句柄从 1 释放到 0。
- Host 无效地址返回中文可操作错误。
- 失败界面提供重试和退出；`Retry()` 重新执行完整初始化流程。

## 真实 Host 演示

1. 构建基线资源 `1.0.0`，攻击强化 `+20%`。
2. 将基线复制到 StreamingAssets。
3. 构建旧 Windows 客户端。
4. 将 `RewardConfig` 改为 `+30%`，构建 `1.1.0`。
5. 部署到 `E:\AshenEcho\HotUpdateServer`。
6. 启动 `127.0.0.1:8088` 本地 HTTP 服务。
7. 同一个旧客户端发现并下载 1 个 4,971 字节 Bundle。
8. 旧客户端加载新 `ConfigCatalog` 并显示 `+30%`。
9. 客户端与临时 HTTP 服务均按精确 PID 停止。

截图均为真实 D3D11 Player 输出，1280×720：

- `Docs/Images/10-update-before.png`
- `Docs/Images/11-update-download.png`
- `Docs/Images/12-update-after.png`

## 失败与重试

PlayMode 使用不可连接的 Host 地址和缺失内置目录验证失败路径。资源服务保持
未初始化状态，状态进入 `Failed`，并返回包含“失败”的中文错误。Bootstrap
显示错误详情、重试和退出按钮；重试会重新初始化包、版本、清单和下载器。
YooAsset 预期的底层 Error 日志被精确匹配，其他未处理错误不会被屏蔽。

## 边界声明

本记录验证的是 YooAsset 资源和 ScriptableObject 配置热更新，不是 C# 逻辑
热更新。HybridCLR 未安装，也不在本项目范围内。

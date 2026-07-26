# M8 YooAsset 资源与配置热更新

状态：完成  
完成日期：2026-07-26

## 交付

- 本地 UPM YooAsset `2.3.19`，官方标签归档 SHA256：
  `D03EED5BEA8A307A856B4D3536FE23B1C68C48CBDA09977A489F883EB828A5AF`
- Scriptable Build Pipeline `1.21.25`
- `IAssetService`、三种运行模式、远端地址配置和命令行覆盖
- `ConfigCatalog` YooAsset 加载及 `IAssetLease<T>` 生命周期
- 九个资源分组与碰撞安全地址
- 中文进度、文件数、字节数、失败、重试和退出界面
- `1.0.0` 基线、旧 Windows 客户端、`1.1.0` 本地服务器内容
- 更新前、下载中、更新后三张真实截图

## 验证

- 基础生成第二次运行：`Changes: 0`
- EditMode：75/75
- PlayMode：10/10
- Offline：旧客户端显示攻击强化 `+20%`
- Host：HTTP 下载 1 个 4,971 字节 Bundle
- 更新后：同一旧客户端显示攻击强化 `+30%`
- 活动 ConfigCatalog 句柄：1；Reset 后：0

## 修复记录

- 文件夹地址规则改为 `AddressByFolderAndFileName`，消除同名图片与 Prefab 冲突。
- Bootstrap 查找限定到目标场景，避免编辑器全局查找写错对象。
- Collector 在打开场景前保存，避免 Unity 卸载未保存的设置对象。
- `RewardConfig` 使用真实字段 `rewards`，数值与中文描述同步更新。
- 同版本构建只清理精确的生成版本目录，构建可重复执行。
- 调整状态文本和进度条位置，三张截图无文本遮挡。

## 范围

M8 只实现资源与 ScriptableObject 配置热更新。C# 逻辑热更新和 HybridCLR 不在
项目范围内。

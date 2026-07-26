# 最终截图清单

最后更新：2026-07-26

规则：只接受当前项目的真实 Unity Editor、Game View 或 Windows Player 截图。架构图和流程图必须标注为概念图，不能替代 Editor 证据。截图前关闭包含账号、个人路径、许可证密钥或其他项目名称的窗口。

## 已有真实截图

| 编号 | 文件 | 内容 | 状态 |
|---:|---|---|---|
| 01 | `Images/01-art-compatibility-overview.png` | 美术兼容性总览 | 已检查，1280×720 |
| 02 | `Images/02-player-enemy-scale.png` | 主角/敌人比例 | 已检查，1280×720 |
| 03 | `Images/03-animation-comparison.png` | 动画对比 | 已检查，1280×720 |
| 04 | `Images/04-first-room-runtime.png` | 第一关运行 | 已检查，1280×720 |
| 05 | `Images/05-nightborne-config-inspector.png` | NightBorne 配置 Inspector | 已检查，1920×1080 |
| 06 | `Images/06-room02-wave2-runtime.png` | 第二关第二波 | 已检查，1280×720 |
| 07 | `Images/07-room02-reward-choice-runtime.png` | 奖励三选一 | 已检查，1280×720 |
| 08 | `Images/08-title-chinese-runtime.png` | 中文标题 | 已检查，1280×720 |
| 09a | `Images/09-room03-nightborne-combat.png` | Boss 第二阶段战斗 | 已检查，1280×720 |
| 09b | `Images/09-room03-nightborne-victory.png` | Boss 胜利结算 | 已检查，1280×720 |
| 10 | `Images/10-update-before.png` | 热更新前 +20% | 已检查，1280×720 |
| 11 | `Images/11-update-download.png` | 下载 1 个更新文件 | 已检查，1280×720 |
| 12 | `Images/12-update-after.png` | 热更新后 +30% | 已检查，1280×720 |
| 13 | `Images/13-m10-windows-release.png` | Windows Offline Release | 已检查，1280×720 |

## 待人工补拍的 Editor 证据

| 建议编号 | 截图 | 操作与验收点 | 建议文件名 |
|---:|---|---|---|
| 14 | Unity Project 目录 | Project 窗口展开 `Assets/AshenEcho`，隐藏绝对路径 | `14-editor-project-layout.png` |
| 15 | 主角 Import Settings | 选中主角 Sheet，显示 Sprite、PPU 32、Point、Mipmap Off、Uncompressed | `15-player-import-settings.png` |
| 16 | 主角 Sprite 切片 | Sprite Editor 显示 120×80 切片和 Pivot | `16-player-slicing.png` |
| 17 | Orc/Soldier 切片 | Sprite Editor 显示 100×100；可分别拍两张 | `17-enemy-slicing.png` |
| 18 | Animator Controller | 显示主角或 Boss 的实际状态与过渡 | `18-animator-controller.png` |
| 19 | Tile Palette | 显示 32×32 Tile Palette 和当前 Tilemap | `19-tile-palette.png` |
| 20 | 三个房间 Scene | Scene View 分别展示 Room 01、02、03，可做三张 | `20-room-scenes.png` |
| 21 | PlayerConfig Inspector | 显示稳定 ID 和核心移动/生命参数 | `21-player-config.png` |
| 22 | EnemyConfig Inspector | 显示 Orc/Soldier 原型标识和战斗参数 | `22-enemy-config.png` |
| 23 | RewardConfig Inspector | 显示五种奖励、固定种子与 +30% | `23-reward-config.png` |
| 24 | 配置校验工具 | 执行实际校验，窗口显示成功或问题列表 | `24-config-validation.png` |
| 25 | YooAsset Collector | 显示 Common/UI/Player/Enemies/Environment/Config/Room01-03 分组 | `25-yooasset-collector.png` |
| 26 | Test Runner | 显示 EditMode 83/83；PlayMode 11/11 可另拍 | `26-test-runner.png` |
| 27 | Windows 构建目录 | Explorer 显示 exe、Data、MonoBleedingEdge、UnityPlayer.dll，隐藏个人路径 | `27-windows-build-folder.png` |

## 拍摄步骤

1. 使用 Unity `2022.3.62f3c1` 打开项目并等待导入完成。
2. 统一窗口比例，保证 Inspector 字段和对象名可读。
3. 不裁掉关键上下文，不显示账号和个人绝对路径。
4. PNG 保存到 `Docs/Images`，按表中名称编号。
5. 在 Markdown 中使用相对路径，增加图号、标题和一句证据说明。
6. 重新运行链接检查并重新生成 PDF。

## 当前交付说明

现有运行截图已经足以证明三关、奖励、Boss、热更新和 Windows Release。上表缺失项仅影响“完整编辑器图文教程”的证据密度，不影响 M10 已记录的编译、测试和构建结果。未补拍前不得在文档中声称这些 Editor 界面截图已经存在。

# 美术资源导入管线

## 目的

把已审核的甲方 Sprite、Tile 和 UI 图集稳定地导入 Unity，并通过可重复 Editor 工具生成切片、AnimationClip、Animator Controller、Prefab 和场景。实际 Builder 位于 `Assets/AshenEcho/Editor/Formal`，变更范围限制在 `Assets/AshenEcho` 和必要的项目设置。

## 前置条件

- 已完成 `01_CLIENT_ART_INTAKE_SOP.md` 的许可、盘点和兼容性门槛。
- 目标 Unity 为 `2022.3.62f3c1`。
- 已确认每类 Sprite 的单帧尺寸和 Pivot 策略。
- 原始交付仍为只读，项目内副本可重新生成。

## 像素基线

| 设置 | 值 |
|---|---|
| Texture Type | Sprite (2D and UI) |
| Pixels Per Unit | 32 |
| Filter Mode | Point |
| Mip Maps | Off |
| Compression | Uncompressed |
| Alpha Is Transparency | On |
| NPOT Scale | None |
| Wrap Mode | Clamp |
| Pixel Perfect Reference | 640 × 360 |

切片尺寸：主角 `120×80`，Orc/Soldier `100×100`，NightBorne `80×80`，场景 Tile `32×32`。NightBorne 图集实际识别 55 个有效帧：Idle 9、Run 6、Attack 12、Hurt 5、Death 23。

## 逐步操作

### 1. 复制正式副本

从 `DELIVERY_ROOT` 只复制映射表中的批准文件到 `Assets/AshenEcho/Art`。复制后重新计算 SHA256，与 `FORMAL_ASSET_MAPPING.csv` 比对。

### 2. 设置 TextureImporter

通过 Editor API 设置 Sprite 类型、PPU、Point、无 Mipmap、无损压缩、透明、Clamp。工具先检查目标路径必须位于 `Assets/AshenEcho/Art`，再调用导入与重导入。

预期结果：Game View 中像素边缘清晰，缩放为整数时无过滤模糊。

### 3. 生成切片

- 角色 Sheet 按已确认画布尺寸切片，Pivot 以稳定脚底为目标。
- Tile 图集先验证 `32×32` 网格，再生成 Tile 资源。
- 不规则 UI 图集只创建测量过的 Rect，不做统一网格自动切割。
- 跳过全透明空单元；NightBorne 只保留 55 个有效帧。

### 4. 生成动画与 Animator

为每个动作创建 Sprite 曲线和合适帧率；Animator 只表达视觉状态。移动、伤害、冷却、房间通关等规则保留在 Gameplay/Core，不放入 `StateMachineBehaviour`。

Builder 重跑时保留现有 Controller，只补缺失状态，防止覆盖人工调参。

### 5. 生成 Prefab

Prefab 绑定 SpriteRenderer、Animator、Collider、Rigidbody2D 和对应控制器。NightBorne Prefab 使用用户批准的 `(3, 3, 3)` 整数缩放；这不会改变 PPU，也不会用于修正透视错误。

### 6. 场景与 Tilemap

固定三关，不做程序化地图。场景生成器创建背景、地面、高台、单向平台、阻挡门、出生点、摄像机边界和 UI，再保存为正式 Scene。Pixel Perfect Camera 以 640×360 为参考分辨率。

### 7. 重复执行验证

连续运行 Builder 两次。第二次应报告保留已有配置、Controller、Prefab 和 Scene，不应重复创建同名资产。随后运行测试并打开 Game View 比较脚底、轮廓、比例和动画稳定性。

## 预期结果

- 项目内正式资源位于 `Assets/AshenEcho`。
- 源副本哈希可追溯。
- Texture Import Settings 与切片规则一致。
- 动画、Prefab 和场景可重复生成。
- 运行画面在 1280×720 下保持像素清晰和 UI 可读。

![图 1：角色与敌人比例兼容性画面](../Images/02-player-enemy-scale.png)

![图 2：主角、敌人动画对比画面](../Images/03-animation-comparison.png)

## 常见问题

- 画面模糊：检查 Filter 是否 Point、是否启用 Mipmap、Transform 是否为非整数缩放。
- 动画脚底抖动：统一 Pivot，并检查每帧有效像素边界，不用 Transform 曲线补偿错误切片。
- Sheet 最后一列为空：按透明像素过滤，不把空格生成 Sprite。
- 重新运行后人工修改丢失：Builder 必须先查找现有资产，按“只补缺失”策略更新。
- MonoScript 丢失：类名与文件名必须匹配；用 Unity API 重建资产，不能直接猜 YAML/GUID。

## 恢复方法

保留有问题的项目副本作为恢复证据，修复脚本结构后由 Unity 重新导入并生成合法 `.meta`。若 Builder 变更范围超出 `Assets/AshenEcho`，立即停止并检查路径守卫。缺少的编辑器截图见 `../SCREENSHOT_CHECKLIST.md`，不得用示意图冒充真实 Inspector 或 Sprite Editor 截图。

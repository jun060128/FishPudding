# UserAssets — 你的自定义资产目录

这个目录专门用于存放你自己制作的资产（模型、贴图、材质、音频、动画、自定义 Prefab 等）。
请不要把脚本或自动生成的占位资源放在这里。

## 建议结构

- `Weapons/<武器名>/`：某一把武器的模型、贴图、材质、动画、音效和自定义 Prefab
  - `Weapons/Pistol/`：手枪
  - `Weapons/Shotgun/`：猎枪
- `Fish/<鱼名>/`：某一种鱼的模型、贴图、材质和自定义 Prefab
  - `Fish/Carp/`：鲤鱼
  - `Fish/Goldfish/`：金鱼
- 其他类型（后续按需创建）：如 `Textures/`、`Audio/`、`Materials/` 等

## 当前武器资源的位置

- 武器数据定义：`Assets/Data/Weapons/Pistol.asset`、`Assets/Data/Weapons/Shotgun.asset`
  - 其中的 `View Prefab` 字段决定第一人称视角中显示的武器预制体。
- 当前使用的是占位视图 Prefab：
  - `Assets/Prefabs/Weapons/PistolView.prefab`
  - `Assets/Prefabs/Weapons/ShotgunView.prefab`
- 占位材质：`Assets/Art/Weapons/Materials/`
- 武器逻辑脚本：`Assets/Scripts/Weapons/`

## 换成自己制作的武器模型

1. 把模型、贴图等放进对应的 `Assets/UserAssets/Weapons/<武器名>/` 目录。
2. 参考占位视图 Prefab 的层级和朝向，制作你自己的武器视图 Prefab（放在同一目录即可）。
3. 把新 Prefab 拖到对应的 `WeaponDefinition` 资产的 `View Prefab` 字段上。

武器的切换逻辑和手部位置由代码控制，替换视图 Prefab 不需要改脚本。

## 当前鱼资源的位置

- 鱼种数据定义：`Assets/Data/Fish/Carp.asset`、`Assets/Data/Fish/Goldfish.asset`
  - 其中的 `View Prefab` 字段决定该鱼种在鱼塘中显示的外观预制体。
- 当前使用的是占位视图 Prefab：
  - `Assets/Prefabs/Fish/CarpView.prefab`
  - `Assets/Prefabs/Fish/GoldfishView.prefab`
- 占位材质：`Assets/Art/Fish/Materials/`
- 鱼逻辑脚本：`Assets/Scripts/Fish/`

## 换成自己制作的鱼模型

1. 把模型、贴图等放进对应的 `Assets/UserAssets/Fish/<鱼名>/` 目录。
2. 参考占位视图 Prefab，制作纯展示的鱼视图 Prefab（不要挂脚本）；鱼头朝 `+Z` 方向作为前进方向。
3. 把新 Prefab 拖到对应的 `FishDefinition` 资产的 `View Prefab` 字段上。

鱼的最大数量、刷新间隔、游动范围和速度在场景 `Fish` 对象的 `FishSpawner` 组件上配置；替换视图 Prefab 不需要改脚本。

## 存档说明

- 存档记录的是当前武器和鱼群的状态，不是模型本身：
  - 当前武器按 `WeaponDefinition` 资产名保存（例如 `Pistol`、`Shotgun`）。
  - 每条鱼按 `FishDefinition` 资产名、位置、朝向、游动目标和重新选点计时保存，另外保存鱼群刷新计时。
- 替换 View Prefab 或修改模型不会影响旧存档；但**重命名已有的 WeaponDefinition / FishDefinition 资产**会让旧存档找不到对应项（武器会回退为默认武器，找不到的鱼会被跳过）。
- 旧版本 v1 存档会自动迁移；迁移后武器为默认武器，鱼群为空并在进入游戏后正常刷新。

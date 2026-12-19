# PerfectCurse v0.4.0-beta.1 状态说明

- 版本：`v0.4.0-beta.1`（第四阶段首个 Beta：常规/先古遗物、药水与全能力正式美术闭环）
- 方案设计：**龙娘无限好**
- Mod 实现：**tsymq（唐宋元明清）**
- 适配游戏版本：`v0.111.0 (public-beta)`，前置 `BaseLib 3.4.0+`

## 本版本新增内容（5 / 5）

### 1. 专属遗物轮廓与药水美术管线
- 扩展 [AssetPaths.cs](file:///d:/完美诅咒/PerfectCurseCode/Extensions/AssetPaths.cs) 新增 `RelicOutline` 与 `PotionIcon`，更新 [PerfectCurseRelic.cs](file:///d:/完美诅咒/PerfectCurseCode/Relics/PerfectCurseRelic.cs) 优先加载每个遗物的专属贴合轮廓图（`images/relics/outline/{name}.png`），未替换的旧遗物仍安全回退至通用轮廓图。
- 新增批处理美术管线脚本 [prepare_beta1_art.py](file:///d:/完美诅咒/tools/prepare_beta1_art.py)，自动完成去白底透明化、抗白边柔化、居中缩放（94×94 / 256×256 / 128×128 / 64×64）及专属轮廓生成。

### 2. 全部 20 件常规与事件遗物正式图标
- 战士：邪恶契约、唯一的契约、不屈冠冕
- 猎手：不稳定的毒剂、无声的舞鞋
- 故障机器人：加速电圈、建筑师设计手稿
- 储君：君王恩赐、君王之心、凡星种子
- 死灵契约师：牺牲卷轴、召唤秘籍、死亡之息、流言字条
- 通用与事件：害虫标本、色彩绘图、水晶球、塔罗牌、竞技场对决卷、冠冕

### 3. 全部 8 件先古遗物正式图标
- 捏奥心血、新约、佩尔之心、珍贵项链、甘茗、棱晶、利齿、木马

### 4. 药水与剩余能力独立图标
- 事件药水「高塔之死」（`DeathOfTheSpire`）接入专属瓶身与轮廓图。
- 聚焦（`PrismFocusPower`）、不屈无敌（`UnyieldingInvinciblePower`）、临时集中消退（`TemporaryFocusDownPower`）全部切换为独立 64×64 与 256×256 正式能力图标。

## 下一步计划（`v0.4.0-beta.2` & `beta.3`）
- 替换全部 40 件伪装诅咒遗物揭示后的正式腐化立绘（每版 20 件）。

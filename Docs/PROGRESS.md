# Phase 0 工程审查 · 2026-12-03

已审阅五个指定上游模块的相关实现、本地运行入口、主场景、Prefab、角色视图、平台输入、数据与测试。Phase 0 的审查结果已获确认。

|现有部分|审查结果|
|---|---|
|版本与入口|ProjectVersion 为 6000.0.25f1c1，Build Settings 仅启用 DesktopPet.unity。PetTest 和 URP2D 模板另存；GraphicsSettings 的管线引用为空。生产场景及 PetApp.prefab 各有入口对象，角色和正交相机运行时创建。|
|角色资源|PetView.Awake 动态生成一个 64×64 圆纹理，复用到身体、双耳、眼、鼻、腮红和爪。常态用暖橙椭圆组合；用户图集中为浅奶色、下垂耳、卷毛、胸星和卷尾。睡眠七张原图及 JSON 在 Art/SleepSource，运行副本在 Resources/Sleep。建议图集作为原型美术基准。|
|动画|已有呼吸式缩放、周期眨眼、走路和打字摆爪及开心跳动。睡眠按 0–6 准备、7–13 循环、14–25 醒来播放，每帧 0.14 秒。缺连续三维躯干、实时爪目标、拎起后的受力、落地和道具会话。|
|行为与输入|PetApp.Update 每 4–8 秒随机选活动，Scholar 可自主进入 Typing。DesktopWindow 每 0.1 秒对比系统最后输入时间，键鼠混合且会合并高频输入。PetInterface.OnInput 又能因练习文本变化发反馈。三条路径都须纳入仲裁。桌面现有左拖、单击互动、右键面板、置顶及按命中穿透可复用。|
|养成与数据|PetSimulation、GrowthRules、TypingSession、LocalFriendService 可继续使用。SaveStore 管理 pet-v1.json、临时文件替换、备份恢复及未来版本只读。换皮勿更换 PetData.id。|
|运行成本|PetApp 在后台设定目标 30 FPS。旧版命中逐个检查部件；睡眠帧在 Awake 加载排序。新模型需避免与旧视图同时常驻或重复加载；降频时保留输入消费及成长时钟。|

审查时确定的实施文件和风险见 IMPLEMENTATION_PLAN.md。

## Phase 1 · 参数化幽灵猫预览

独立 GhostCatPreview 场景已落盘。Momo、Lilac、Mint 通过同一连续三维身体生成器得出不同轮廓、耳型、五官、尾巴和花纹。Inspector 支持切换模板、复制模板供编辑，以及用 Lean、Stretch 检查同一基础形态上的姿态。外观校验、挂点和命中已纳入自动回归。

[实际截图](Validation/Phase1/comparison.png)包含图集第 001 帧、正交/22° 透视、转身压缩和另外两套配置。正交是场景默认设置，两个截图视野按原点平面匹配。默认模型保留核心特征，但画面对照显示头身比仍较修长，内耳、蓬松边缘与尾尖双色为简化处理。后续美术迭代可优先对齐这些差异。

Phase 2 的工作是建立弹簧、表情和次级运动，将形体参数用于动作范围与接触约束。现有预览姿态、命中与挂点是底层接口，本阶段只做静态姿态与换形校验。生产入口、旧睡眠图集与 Build Settings 仍用于原桌宠。


## Phase 1 整改

新增 DesktopPet 菜单，预览进入 Scene 默认正面构图，选中 Ghost Cat。原编辑器最初定位 PetTest，打开预览时旧 Scene 取景也可能让角色显示得很小。默认 Momo 增加两只曲线前爪，支持成对和独立编辑。正常体态、压伸及侧倾共享静止网格及动态挂点。

自有脚本与 asmdef 搬到 Scripts 并保留 meta，着色器置于 Art/Shaders、材质置于 Art/Materials、预设置于 Configs/Appearances。现有 Resources 保留引用位置。当前目录无 Git 元数据，迁移用已核对范围的成对移动。细节见 AGENTS.md 和 THIRD_PARTY_RESOURCES.md。


## 资产整理与验收室

已完成资产盘点、备份和四室启动回归。下一步按新手教程做交互接触与极端外观人工复核。 [测试与限制](Validation/Labs/验收结果.md) · [新手操作](Tutorials/新手操作.md) · [资产目录](AssetCatalog.md)

## PetCreator 图标化与装饰
入口为 Assets/DesktopPet/Scenes/PetCreator.unity，点击 Play。已有完成记录时点右上角铅笔返回编辑。左侧从上到下依次是脸型、体型、耳、尾、呆毛、眼、嘴、睫毛、胡须、腮红、花纹与颜色、装饰。按钮悬停可看提示，拖动模型旋转，滚轮缩放。花纹页先选预设，再点右上角主色、次色或花纹色并选色。装饰页上方切换槽位，右侧箭头移动，胸饰另可缩放和旋转。右上角勾保存并完成。验证图与日志见 [测试记录](TEST_REPORT.md)。

### 捏宠分类和调色
PetCreator 场景 Play 后点铅笔进入编辑，左栏看图标及中文类别，选部件后在右侧选色，颜色旁的回转箭头恢复原色。体型和脸型每组按钮显示参数名。取消待机播放键和音乐软件自动戴耳机。见 Docs/Validation/CreatorColors。


## 设备联动
开发前备份 91731fb，标签 backup-before-device-interaction。分支 feature/device-interaction。[初学者操作](Tutorials/设备验收.md) 和 [测试](TEST_REPORT.md)。正式入口 PetCreator，独立验收 InputInteractionLab。设备程序不保存输入或屏幕；只有显式启动编辑器验收时才对合成示例导出 Game 视图。

## 当前交付 · Windows 桌面陪伴测试版

以此段为准。[启动与验收](Tutorials/桌面陪伴.md) · [动作清单](ANIMATION_LIBRARY.md) · [测试结果](TEST_REPORT.md) · [相机实录](Validation/Companion/vanilla.gif)。

从 feature/device-interaction 的 0009f08 创建 backup-before-desktop-companion，后续位于 feature/desktop-companion。桌面入口改为捏宠完成后右击宠物。耳机只在受支持的音乐应用运行时自动出现，或在实验室手动模拟。保留旧场景和原始 Blender 文件。

核心提交按 git log 追溯。21d7f4e 代表动作，2faf0c9 窗口与托盘，d8b0dca 动态互动，9aef468 扩展轨道，36cb90c 菜单统计，087892a 书本和视频，d84bf0b 验收室和构建，e5a0190 卸载和取景修复，04856b5 多外观验收，bdd31cc 情绪计时和持笔修正。

004222b 修正小窗重启捏宠尺寸，已通过 --creator-smoke 与 --companion-smoke。c09b77e 包含实录和资源来源。测试版位于 Builds/Companion，已校验的本地压缩包为 Builds/DesktopPet-Win64.zip，未将编译包加入公开源码。

## 桌面小游戏

备份分支 backup-before-minigames-2026-12-27（89428ec），开发分支 feature/minigames。9a65d5b 入口与场景，3dd2df7 井字棋，a3ec094 数字炸弹，a362b83 水枪，d63c2bb 回合与抓现行，b6e8b4a 道具与声音，89ae412 桌面接入，6dfb856 验收与动作配置。见 [玩法](Tutorials/小游戏.md)、[实录](Validation/MiniGames/) 和 [回归结果](TEST_REPORT.md)。

## 爪印日常

备份 backup-before-daily-features-2026-12-28 d21576c。feature/daily-features 分支包括 6e35238 汇总，4ea0560 图表，8ba849e 抽签，d48edfe 饮食，0b33cf6 环境，face3f9 成长，44c5079 手账，5776d79 预览，298a3c2 窗口，61b6028 道具和天气测试。见 [教程](Tutorials/爪印日常.md) 和 [实录](Validation/Daily/)。

## 打字与开箱

backup-before-typing-rework-2026-12-28 b5a09ef 已核对远端。feature/typing-rework-and-chests 分支 2de9544 构图资产，c09c1fe 键盘，52fb554 双爪，f76e06d 失焦验证，0484aa5 规则和存档，8a0ce98 背包和装备，813f456 深度与预览。见 [操作教程](Tutorials/打字与宝箱.md)、[打字实录](Validation/Typing/) 和 [开箱实录](Validation/Chest/)。

4.2 构图参数在 Inspector 顶部直接显示，已验证播放中写盘和第二次启动恢复。


## 键盘朝向与低频律动

TypingReview 已通过，更新 Docs/Validation/Typing 中的预览图与合成输入动图。PetMedia 已重新编译，默认输出测试音实测通过。旧 Notepad 和 Edge 动图仅作历史记录。

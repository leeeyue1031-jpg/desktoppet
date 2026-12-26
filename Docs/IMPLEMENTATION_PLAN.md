# 分阶段实施与预计文件

下表路径以 Assets/DesktopPet 为根。阶段 1–4 仅使用隔离场景和测试数据。当前工作目录未发现 Git 仓库，接入生产前宜保留可还原的工程快照。

|阶段|新增或修改|交付与放行依据|
|---|---|---|
|1 形体|新增 Scenes/GhostCatPreview.unity、Presentation/GhostCatMesh.cs、PetAppearance.cs、Art/GhostCat.asset、Art/GhostFlat.mat|Inspector 改宽高、厚度、耳形、眼距后可预览。与睡眠图集第一帧同高叠图，记录耳尖、脸宽、眼距、胸纹与卷尾。等屏高比较正交与 22° 透视，正面和偏转 10° 各截图；检查浅深背景及真机色键边缘。|
|2 动画|新增 Animation/PetSpring.cs、PetPose.cs、GhostCatAnimator.cs，扩展 GhostCatMesh|预分配网格、共享静止坐标。捏压时检查鼻口与胸纹贴合；在 15/30/60 FPS 与单帧长停顿下重放相同输入，比回弹幅度、收敛时间和挂点漂移。|
|3 交互|新增 Behavior/PetBehaviorController.cs、Windows/KeyboardPulseSource.cs、Props/KeyboardProp.cs、Prefabs/Keyboard.prefab 和测试|独立测试单击、连打、短停、淡出重入、睡眠唤醒、抓取中输入、抚摸、请求行走。只有有效按下产生一爪冲量；释放/鼠标移动不触发。|
|4 替换|新增 Presentation/IPetAvatar.cs、GhostCatAvatar.cs、FloatingSpiritAvatar.cs、第二种角色配置|用无爪浮游幽灵以两侧身体俯冲表达打字；打字中换角 100 次，检查键盘实例、资源数、存档 id、经验和后续输入。|
|5 接入|修改 UI/PetApp.cs、PetInterface.cs、Windows/DesktopWindow.cs、生产场景及 Prefabs/PetApp.prefab；给 UI/PetView.cs 增加旧版适配。核对 Editor/PrototypeBuilder.cs 的场景生成路径|保持旧表现可选择，保留 26 帧睡眠资源。命中、拖动、坐标限制和透明穿透统一取活动适配器。用 v1 存档副本切换前后核对成长、离线、备份和好友记录。|
|6 验证|扩充 Tests/EditMode/PetTests.cs、Tests/PlayMode/RuntimeTests.cs；更新 Docs/Validation 与 TEST_REPORT.md|独立 Windows Player 测键鼠与透明窗口；Android 验证练习和布局。Profiler 对照旧版和新版，覆盖活跃、睡眠、隐藏、连续输入与反复换角。|

## 集成风险

- DesktopWindow 和 PetApp 使用正交坐标假设。若选择透视，须改为屏幕射线求交与视锥在活动平面的交线，同时更新水平边界。
- 洋红色键会放大抗锯齿边缘污染。用真桌面截图检查毛尖和透明空隙是否穿透；Game 视图无法验证窗口样式。
- GPU 形变不会自动改变 CPU 端 bounds 或碰撞体。极端姿态校验可见边缘及命中，预扩展 bounds，并将同一姿态应用到代理和附件。
- PetApp 的 Awake 在运行时创建角色和摄像机；只改 Prefab 或在场景中额外摆一只猫会出现旧入口或双角色。入口切换须由同一工厂负责。
- 旧 PlayMode 测试直接断言具体睡眠帧。保留该用例覆盖旧适配器，并为新适配器新增语义用例。

## 捏脸验收补充

- Phase 1 交付独立预览、Momo/Lilac/Mint 三套模板、版本化配置、形变与挂点合同、原图和两种投影截图。正式入口仍使用现有方案。
- Phase 2 重放最胖/最瘦、最大/最小眼睛、三种耳形、长尾/卷尾/无尾和混合极值。覆盖待机、睡眠、行走和跳跃。核对压伸后轮廓、表情、纹样、耳尾运动与接地。固定姿态反复重放须无累积误差。
- Phase 3 扩展打字、快速输入、抚摸、抓起、挣扎、下落和回弹，测道具锚点、爪接触、屏幕边缘和键盘消失。只有真实按键会话产生道具。
- Phase 4 用无耳、无尾或无爪适配器校验能力降级。在动作中替换配置，测试动画时钟、状态和存档连续性。循环换形并记录稳定后的网格、材质、碰撞体与托管分配。

## Phase 1 整改与后续放行

使用 DesktopPet 菜单打开预览并自动对准 Scene 视图。阶段验收包括默认双手、宽度/厚度截面、手部路径与截面控制、Undo、另存模板、真实图形截图，以及旧场景回归。高级编辑依次扩展耳、尾、卷毛、脸部和纹样路径。每种部件先验证静止形体和挂点，再加入 Phase 2 姿态矩阵与接触校验。


## 资产整理与验收室

保留既有目录和 GUID。按角色、设备、动作、试配顺序复查，暂停新增游戏功能。 [测试与限制](Validation/Labs/验收结果.md) · [新手操作](Tutorials/新手操作.md) · [资产目录](AssetCatalog.md)

## PetCreator 回归
保持现有阶段。每次调整图集验证各类别首尾项、空选项、三色覆盖、装饰移动与旋转、撤销重做和旧 v2 存档。后续补齐不同宽高比、全套花纹在不同动作下的遮挡和 Android 触控验证。

### 部件色回归
后续覆盖多材质配件配色、旧存档重新载入、非 Windows 字体及触屏操作。保持新增嘴型索引向后兼容，检查退出捏脸不自动戴耳机。


## 设备分支验收
完成 UI、时序层、键鼠、音乐、XInput / Unity 手柄、压感及前台降级、组合姿态和中文场景。下一步用带手柄、压感笔的 Windows 机器记录前后台差异，测试不同播放器的 GSMTC 会话、快速按键与不同外观的极端姿态，量化长期性能。纯模拟不算硬件通过。

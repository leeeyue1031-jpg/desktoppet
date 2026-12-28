# Phase 0 测试基线 · 2026-12-03

使用本机 D:/unity/6000.0.25f1c1/Editor/Unity.exe，依次执行 -batchmode -nographics -projectPath E:/unityproject/DesktopPet -runTests -testPlatform EditMode 或 PlayMode，分别指定 -testResults 与 -logFile。

|本轮实测|结果|覆盖|
|---|---|---|
|EditMode|11/11 通过|经验跨级、离线封顶及回拨、喂食、休息、练习准确率与重复领奖、Unicode、好友访问幂等、存档恢复与未来版本保护。|
|PlayMode|1/1 通过|加载 DesktopPet，创建 UI，互动、休息、睡眠帧进入循环及醒来、暂停经验、移动布局。测试使用隔离存档目录。|

原始结果见 [EditMode](Validation/dp-phase0-EditMode.xml) 和 [PlayMode](Validation/dp-phase0-PlayMode.xml)。启动日志出现 LicensingClient 校验和访问令牌提示，测试仍正常完成。历史构建日志单独保存在 Validation。本轮未构建新版 Player。

阶段 1–6 验收尚未执行。后续用 Window > Analysis > Profiler，连接同分辨率的 Windows Development Player，关闭 Deep Profile，分别记录空闲、睡眠、隐藏、持续打字和抚摸的 CPU Timeline、GC Alloc、GPU、帧时中位数与 P95。先取旧版基准，再以同配置采新版；记录硬件、分辨率、实际帧率与采样时长。建议持续运行至少一小时，对预热后、100 次换角后、运行结束的 Mesh、Material、Texture 数和托管内存做对照。GPU 模块不可用时单列缺项。无图形 batchmode 结果不足以判断外观、色键、真实键鼠或长期性能。

## Phase 1 · Unity 渲染与几何回归

用 Unity 6000.0.25f1c1 图形 batchmode 执行 DesktopPet.Editor.GhostCatPreviewCapture.Create，在 Built-In 相机输出 640×640 PNG。复核了三个模板的颜色、轮廓、耳尾差异，以及 Momo 正交、22° 透视和转身压缩的截图。原图按可见边界裁切，用于同屏比较。预览使用深色背景，桌面色键边缘留到 Windows Player 集成验证。

- EditMode 18/18。包含 11 项原测试和 7 项外观测试。覆盖缺字段旧配置、越界、未知版本、极端胖瘦与眼型组合、三种耳形和隐藏耳尾、有限网格顶点、形体调整后的挂点、压缩后的命中和换形时保留姿态。
- PlayMode 1/1。原生产场景、成长暂停、睡眠序列和移动布局通过。
- 当前碰撞体仅在生成或姿态变化时重建。持续动画的 CPU、GPU、GC 与资源长期测试留待 Phase 2–6。附加配件目前提供配置槽和挂点，真实输入会话与键盘道具留待 Phase 3。

[对照图](Validation/Phase1/comparison.png) · [EditMode XML](Validation/Phase1/EditMode.xml) · [PlayMode XML](Validation/Phase1/PlayMode.xml)

## Phase 1 整改实测

Unity 6000.0.25f1c1 打开已保存的 GhostCatPreview.unity。实际编辑器 Game 视图显示 Momo；旧 Scene 取景距离过远时角色只占十余像素。专用菜单现在重设 Scene 正面取景并选中 Ghost Cat。场景内一个摄像机，MonoBehaviour、模板和材质 GUID 与迁移后元文件一致。图形批处理直接加载同一场景，以 DX11 渲染十张 PNG，验证新版双手、三套模板和姿态。迁移时原编辑器曾命中旧脚本路径，后续导入编译成功。验证副本首次打开时 Unity API Updater 报旧 Pixel Perfect 包类型名，随后导入完成并正常出图；没有为此改动项目依赖。

- [三套角色同屏对照](Validation/Phase1/remediation-characters.png) · [正侧面、体型和姿态](Validation/Phase1/remediation-shapes.png) · [Unity 编辑器窗口](Validation/Phase1/unity-editor-window.png)
- [EditMode 19/19](Validation/Phase1/remediation-EditMode.xml) · [PlayMode 2/2](Validation/Phase1/remediation-PlayMode.xml)。PlayMode 含持久化预览场景生成双手并移动右手末端，以及原主场景回归。
- 完整自交检测、通用部件高级形状编辑、 Windows Player 透明窗口及完整动作接触仍待后续阶段验证。手姿态、命中与生成网格已测，完整外观极限组合仍分阶段回归。

在隔离验证副本的可见编辑器中拖动脸颊宽度和左手末端。Scene 与 Game 同时更新。Ctrl+Z 恢复手形，Ctrl+Y 重新应用。Save as New Template 生成 Custom Momo.asset，检查序列化脸颊和手部控制点，并与工作区内置 Momo 模板比较哈希，确认原模板内容一致。

[身体编辑实拍](Validation/Phase1/unity-width-handles.png) · [手部编辑实拍](Validation/Phase1/unity-hand-handles.png) · [Inspector 入口](Validation/Phase1/unity-editor-inspector.png)


## 资产整理与验收室

九场景短时播放检查通过。Renderer2D 遗留六项外部引用待查，单骨试配存在接触间距。 [测试与限制](Validation/Labs/验收结果.md) · [新手操作](Tutorials/新手操作.md) · [资产目录](AssetCatalog.md)

## PetCreator 图形选项回归（Unity 6000.0.25f1c1，Built-In）
使用临时副本，仅构建 PetCreator 场景，Windows x64 Mono，DX11，1280×720。隔离产品名及存档目录，采样脚本仅存在于副本。项目脚本、场景、着色器与两张图集已比对哈希。首次隐藏窗口采集全黑，改为正常窗口抓取。首轮预览底边露黑，修正相机坐标并重新构建，以下为最终运行截图。

- [嘴型](Validation/Creator/mouth.png) 显示八种透明底预览。
- [胸饰](Validation/Creator/decor.png) 将默认星星改为爱心并向右上移动，脚本执行撤销、重做后截图。
- [次色](Validation/Creator/secondary.png) 奶色预设新增蓝色肚皮、脚部。[再改花纹色](Validation/Creator/coat.png) 耳部与额头变紫，保留蓝色次色。
- [脸型](Validation/Creator/face.png) 使用模型缩略图。操作步骤见 PROGRESS.md。
- [运行日志](Validation/Creator/player.log) 和 [构建日志](Validation/Creator/build.filtered.log)。编辑器日志副本过滤授权、设备标识相关行，原始日志在本机临时目录 CreatorQA-70a2a0fc。
- 截图由脚本设置分类和外观后通过 ScreenCapture 获取，没有逐个模拟鼠标点击。未逐项检查全部花纹及配件在运动中的极限位置，未验证 Android、其他宽高比、用户本人存档和正式发行包。
- 最终独立复测 [EditMode 21/21](Validation/Creator/EditMode.xml) 含装饰偏移、旧空数组、15 种图案序列化及三色独立性。[PlayMode 2/2](Validation/Creator/PlayMode.xml) 为原有预览双手与生产场景交互回归。Windows QA 构建成功。

### PetCreator 部件色与可读性
Unity 6000.0.25f1c1 在原工程 Play Mode 运行。运行时程序集编译成功。[嘴型](Validation/CreatorColors/6.png)、[体型](Validation/CreatorColors/1.png)、[装饰](Validation/CreatorColors/11.png)、[毛色](Validation/CreatorColors/10.png)、[眼睛](Validation/CreatorColors/5.png)、[退出编辑](Validation/CreatorColors/finished.png)。临时采样脚本在内存设置外观并切页，JSON 往返通过，切换 editing=false 后等待 3.3 秒耳机仍关闭，见 [原始结果](Validation/CreatorColors/review.log)。未点保存、未写入玩家存档，未逐项点击所有配件，未重跑完整测试套件或构建发行包。画面左侧手柄来自现有预制体。[编辑器日志摘录](Validation/CreatorColors/editor-excerpt.log) 含未用 callback 和字体引用清理提示，运行截图中文可见。


## 设备交互与图标编辑器
- 本机 Unity 6000.0.25f1c1。独立运行时编译与 Tools/Checks/SessionCheck.cs 验证截止、并行、独占、防抖及断开恢复。最终 [EditMode 25/25](Validation/Devices/EditMode.xml)，[PlayMode 2/2](Validation/Devices/PlayMode.xml)，PlayMode 两项覆盖原有预览与主场景。原始编辑器日志保留本机 Logs/DeviceReview.log、Logs/*Mode-5ca582a.log。
- [模拟验收原始结果](Validation/Devices/review.log) 与 [键盘](Validation/Devices/keyboard.png)、[键鼠](Validation/Devices/combo.png)、[手柄](Validation/Devices/pad.png)、[数位板](Validation/Devices/pen.png)、[帽子](Validation/Devices/hat.png)、[调色](Validation/Devices/picker.png)、[装饰](Validation/Devices/decor.png)。首轮暴露手套 FBX 100 倍坐标换算和卸载时访问销毁对象，修正后 4 组默认姿态掌心参考点残差最大 0.096 单位，通过 0.17 阈值。不是碰撞体或全参数无穿模证明。
- 实机探针识别到支持的播放器，GSMTC 未获得播放状态，没有假定播放。未连接手柄，未验证失焦、真实压感、真实高速输入、各款播放器播放暂停、长时资源消耗或完整 Windows 发行包。Unity 授权更新网络提示未阻止执行。媒体桥编译有 System.Runtime 版本统一警告。
- 键盘模型只有 34 个键帽，多键映射到同一帽。后台使用 Windows 当前状态采样，极短事件可能漏掉，滚轮取决于 Unity 后台投递。XInput 取首台，其他手柄取 Unity 当前设备。现有模型无独立扳机，扳机与肩键共用行程。入耳式、头带和远端笔触可能需适配极端体型。画笔降级仅在白名单前台左键时触发，不能区分画布和工具栏。

## 桌面陪伴 Windows 测试版

**有条件通过**。Unity 6000.0.25f1c1，Blender 4.3.2，内置管线。原始日志保留本机 Logs，完整 Unity 日志可能包含本机路径和设备信息，不进入公开仓库。仅发布模拟 Game 截图、测试结果摘录及受控的运行记录。

- 编辑模式 25/25，播放模式 2/2，无跳过。套件和相机验收之后只修改了启动窗口恢复与测试开关，已重建并重跑两个独立窗口测试。小窗启动捏宠恢复到 1280×720，桌宠逻辑窗口 394×394。Windows 构建 0 警告、0 错误，压缩包校验通过。本机 Logs/EditMode-fc60901.xml、PlayMode-fc60901.xml 及同名日志。另有两个真实 Unity Play Mode 验收流程，独立于上述 NUnit 计数。运行命令入口为 CompanionReview.CommandLine、DeviceReview.CommandLine、CompanionBuild.Windows。见 [构建和套件摘要](Validation/Companion/results.txt)。
- 动作室 [运行记录](Validation/Companion/review.log)、[运行画面](Validation/Companion/library.png)、[菜单](Validation/Companion/menu.png)、[电视](Validation/Companion/video.png)、[119 帧演示](Validation/Companion/vanilla.gif)。42 个动作逐一进入，序列化外观前后一致。对三种变体在运行时更换脸型、体型、耳尾、眼睛和身体宽度极值。用模拟设备检查键鼠与耳机、手柄抢占、断开后绘画、书本和电视显示、临时表情过期、自主动作不拿键盘、键盘中断。三组笔姿参考残差最大值从 0.193 降至 0.145。没有逐顶点碰撞检测。
- [默认设备回归](Validation/Devices/review.log) 通过，最终默认掌心参考距离最大 0.041。音乐播放器进程能识别，GSMTC 播放状态未知时不律动。未发现可测游戏手柄，没有真机失焦或压感同步证据。该机键盘和鼠标未做真人高速输入和后台滚轮完整性测试。读书、视频的模型展示使用模拟动作，不代表真实播放器检测通过。
- 首轮曾出现 Unity 导入增量程序集未包含新脚本、卸载场景引用已销毁的书本、D3D11 毛色函数警告和跳跃裁头。修正卸载检查、着色器和取景后再跑。首轮及中间记录在 Logs/CompanionReview.initial.log、CompanionReview.firstMoodImport.log、CompanionBuild.initialMood.log。最终检查日志为 Logs/CompanionReview.log、DeviceReview.final.log、CompanionBuild.log、PetSmoke.log、WinSmokeFinal.txt。
- Windows 测试程序使用 --companion-smoke 跳过存档，显示真实分层窗口、庆祝和菜单后自行退出。外部 WindowFromPoint 探测稳定期透明角落穿透、中心命中。窗口样式包含置顶与不激活。未验证每一种显示比例、全屏游戏、异屏拖动、托盘每项点击、真实存档重启或全部系统焦点切换。色键边缘可能有色边。无长时 CPU、内存和 GPU 指标。
- 本次未制作完整食物道具、精确趴卧接地、足底锁定及每项独立 Blender 动画。部分动作共用姿态。镜头演示为现有模型的 Unity 相机输出，未拍摄用户桌面内容。

## 桌面小游戏 · Unity 6000.0.25f1c1

[运行记录](Validation/MiniGames/review.log) · [测试、构建与独立播放器日志摘录](Validation/MiniGames/results.txt) · [操作步骤](Tutorials/小游戏.md)

- 最终批次 eb07263，EditMode 32/32，PlayMode 2/2。包含双方先手的困难井字棋搜索、胜负线、区间、固定水仓、连局、误判和中断。早期测试 e10a4bb 对抓现行后的合法落子误判为空格，改为分别检查提交前后。旧睡眠测试首次加载时帧序号越界，未修改旧逻辑，两次后续通过，仍有时序波动风险。
- Logs/MiniPlay.log 图形验收通过，真实 Game View 自动事件输入 1 和 7，提交 17 仅走一手。其余流程使用模拟动作，三局结算、重开、退出、抓现行、三种外观、退出后模拟键盘恢复。保持对局直接停止 Play，未再出现销毁蒙皮访问异常。GIF 为实际渲染帧采样，无声音，非实时计速。外观检查不涵盖所有极值或逐帧接触误差。
- Logs/MiniBuild.log 构建零错误零警告。Logs/MiniPlayer.log 使用 --games-smoke，透明桌宠 394×394 → 有边框窗口 958×684 → 恢复透明，三局结束，退出码 0。Unity Curl 35 证书校验失败和 42 回调中止，未定位网络服务，未关闭校验。未逐一复测真实设备或其他 DPI。压缩包校验 181 项通过，SHA256 为 538DC3FC4F19E82C9151DE32753D57E17E496FD564F6D292196F1D2DF3B21F5F。

## 爪印日常 · 功能验收

[六页实录](Validation/Daily/) · [Unity 验收](Validation/Daily/review.log) · [原始日志摘录](Validation/Daily/results.txt) · [测试进程采样](Validation/Daily/bench.csv)

- Unity 6000.0.25f1c1，批次 48ee6a4 与 63cabc9 均为 EditMode 37/37，PlayMode 2/2。按键计数、鼠标按住、跨日、长间隔、代入事件的日记、签文概率、204 个餐饮候选、农历和损坏 JSON 回退均在隔离测试执行。最后一次套件后调整导出文字布局、日记短句索引和换一个去重，再跑图形与 Windows 测试。首次导入期间 Bee 使用旧文件列表出现 CS0103，刷新后重新编译成功。
- Unity 实际渲染六页与 365 天合成记录、三种外观有效性、独立相机卡片和抽签 GIF。上海示例城市与实况通过外部接口返回，Unity 实况结果见 review.log。使用不可用回环地址验证保留缓存，不代表所有代理、离线或驱动场景。没有拍摄用户工作桌面。
- Windows 独立程序以 --games-smoke 模拟操作检查三个游戏结算、六页、重复抽签和退出透明窗口。短测 17.0 秒，含启动和游戏，累计 CPU 时间 12.58 秒，进程工作集采样峰值 353.6 MiB，每 500 ms 取样。另有各页托管内存快照。未做长时间 CPU、GPU、GC 稳定性验证。
- 已有菜单入口、设备汇总、图表、日记、签文、饮食、天气、成长与清理。部分完成包括周月年动态摘要、图文卡、时段与天气动作、签筒和三种选择演出、徽章及三组动作。轮盘与纸团共用随机结果，尚未逐候选绘制。签文特殊事件以标签为主。日记用可组合的中文句式，未手写 200 条独立完整日记。尚缺历史造型快照、立体翻书、完整天气装备和大部分高阶奖励资源。
- 未完成真实后台键盘基准、锁屏/睡眠实机、连续高速物理多键、真笔与各设备对照、旧玩家真档迁移、全菜单手点、全部体型接触、不同 DPI、置顶与穿透专项回归。沿用按帧检测可能漏掉两帧之间的短击。自动测试只代入汇总与动作，不将其作为实机准确率。备份恢复回到上一次成功写入，崩溃可能损失最近检查点后的增量。日常页热力和食物过滤仍有临时分配。

## 打字与宝箱 · Unity 6000.0.25f1c1

[日志摘录](Validation/Typing/results.txt) · [旧版采样](Validation/Typing/baseline.txt) · [打字预览](Validation/Typing/review.log) · [开箱预览](Validation/Chest/review.log) · [性能记录](Validation/Typing/bench.csv)

- 旧版 Mitten 可用，但九帧内快速动作与按键展开重叠、无印字、左右区分与摄像机错位。一次试验在 Edge 已接收输入时桌宠读到 0。原路径根据 Unity 焦点选择 Input System 或系统轮询，be0af79 将 Windows 边沿独立出来，并在专用测试中按前台进程核验失焦。复验成功，不能反推旧版所有漏击均由焦点导致。
- 最终 Windows 独立测试用带 --typing-check 的 Player 和专用记事本、独立 Edge 本地输入框。用系统自动化发送两次长短按、六次交替及 Shift+A，总计 10 个按下边沿。两次各收到 10 次窗口失焦输入、获 10 测试点，计时约 8 秒，键盘出现并自动收回。使用内存余额，不修改正式存档。录像只取游戏帧，洋红为透明窗底色。GIF 为采样帧，非精确计时，未录其他应用或任何原文。测试环境保留引擎试用水印。此前几次浏览器焦点切换被中断，未计作通过。
- 图形测试合成了 2/5/12/24 次每秒目标节拍，验证会话与隐藏，不等于真实硬件吞吐保证。相同准备姿态对照三套构图。初次收起断言在设定新超时前已启动旧会话，测试改为提前设置。修复材质块创建时机、文字透过手爪、发饰偏低和宝箱退出键盘空引用。末轮图形日志未见上述错误。批量开箱、保底、合成、旧设备场景兼容、图鉴和装备通过部分自动检查。背包写读测试覆盖扣费、保底及二次存档。首次导入曾出现旧 Bee 列表缺新类型，最终构建 0 警告 0 错误。批次 3ecc621 EditMode 41/41，PlayMode 2/2。Windows 桌宠 394 方窗切到 958×684，三局小游戏结算、日常六页和透明恢复通过。
- 独立 Windows 冒烟含启动和游戏切页 15.9 秒，CPU 10.20 秒，工作集峰值 356.9 MiB，约 500ms 采样。未验证长时间 CPU/GPU/GC、中文输入法、实体键盘高速多键、失焦超短按、真实运行满 30 分钟、锁屏休眠、衰减中重触、所有脸型与手部接触、长期道具叠加或鼠标穿透专项。按帧轮询可能漏掉帧间短按。键位提示按映射键帽显示，非所有扩展键拥有独立键帽。动作采用包络、目标插值和有界骨骼伸长，尚无全身碰撞解算。宝箱弹出彩色纪念块，具体装备在背包预览。发饰和键盘为同类造型变体。当前单一礼箱，桌面仅有可选进度条，未制作常驻可点击礼物。统计暂停时输入不计点，正式余额按周期或退出保存，突发中断可能丢失未写入的增量。
- 本地 Builds/DesktopPet-Typing-Win64.zip 校验 181 项，SHA256 F3CC956912C2220C0E7D791A4CE9FEA2D56EA7AA71D84D5F73E234133ED88F26。

4.2 专项验收使用 TypingPersistenceCheck.Write 与 Reload 两个独立 Editor 进程。复制当前工程配置作为临时资产，在打字预览 Play 中通过 SerializedObject 修改构图，检查相机投影、俯角和键盘实测角度，调用与保存按钮相同的 SaveProfile。退出后重新启动 Unity，核对 5 个值全部一致。核对 GUID 后清理临时副本。正式资产未修改。验证走序列化与保存接口，未用鼠标逐个拖动滑块。原始结果见 [独立进程日志摘录](Validation/Typing/persistence.txt)。


## 键盘朝向与低频律动

Unity 6000.0.25f1c1 运行 TypingReview.CommandLine，合成输入原始结果见 Validation/Typing/review.log，本地 Logs/NewTyping.log。打开 TypingPreview 进入播放，交替按 A 和 L 查看键盘及爪色。PetMedia 编译有 CS1701 引用警告。Windows 默认输出 48 kHz 单声道测试音，约 40 ms 轮询，90 Hz [0,0,0,66,133,135,134,136,134,133,133,135,136,134]，3000 Hz [134,17,0,7,8,8,8,8,8,8,8,8,8,8]，静音 [8,1,0,0,0,0,0,0,0,0,0,0,0,0]。未复测真实按键与播放器端到端。打开设备实验室真实模式，播放支持的播放器并查看系统混音低频提示，暂停应回正。仅支持浮点混音，其他程序声音可干扰。

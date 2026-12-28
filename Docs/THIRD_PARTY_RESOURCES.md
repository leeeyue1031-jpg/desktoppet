# 第三方资源登记 · Phase 1 整改

| 来源 | 审查结果 | 本轮决定 |
|---|---|---|
| [Unity 6000.0 Handles](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Handles.html) | 原生位置、轴向滑块、半径和 Bézier 控件，Editor API | 实际使用 Handles、CustomEditor 和 Undo。随当前引擎分发，无额外包及源码修改。所用工具位于 Scripts/Editor。升级随编辑器版本验证。 |
| [Unity Splines](https://docs.unity3d.com/6000.0/Documentation/Manual/com.unity.splines.html) / [ProBuilder](https://docs.unity3d.com/6000.0/Documentation/Manual/com.unity.probuilder.html) | 官方 UPM 工具。前者适合通用路径，后者适合对现有网格直接建模 | 当前几何源是带语义挂点的参数配置，通用曲线或网格资产都需要额外同步层。当前复用原生交互 API。 |
| [Dreamteck Splines](https://assetstore.unity.com/packages/tools/utilities/dreamteck-splines-61926) | Asset Store 3.0.6，商店标注支持 Unity 6，标准 Asset Store EULA，含完整路径运行系统 | 未安装。当前只需要少量曲线控制点和与自有形体联动，整包集成成本更高。 |
| [Unity Spline Editor](https://github.com/vvrvvd/Unity-Spline-Editor) / [OpenUPM](https://openupm.com/packages/com.vvrvvd.spline-editor/) | MIT，OpenUPM 2.2.4，依赖 Burst。已有切线和 Mesh 示例，Unity 6 实机兼容未验证 | 未安装。其独立路径工作流仍需映射身体径向轮廓、对称手部与配置版本。 |
| [SplineMesh](https://github.com/methusalah/SplineMesh) | GitHub 提供现成曲线挤出与网格弯曲 | 未安装。用自己的静止顶点与挂点做统一姿态需要额外桥接。 |

KuroCat 仍作为技术参考，沿用现有 KUROCAT_REFERENCE.md。没有新增第三方运行依赖、复制第三方源码或改动 Packages。
 
## PetCreator 图形选项
使用 Tabler Icons 3.34.1（https://github.com/tabler/tabler-icons/tree/v3.34.1），MIT 授权，版权和许可见 Assets/DesktopPet/Resources/Creator/Tabler-LICENSE.txt。离线用 @resvg/resvg-js 2.6.2 将 SVG 栅格化到 Icons.png。图集前两行兼作胸饰透明度蒙版。Options.png 由项目自有模型和五官通道离线生成。沿用现有 IMGUI 和 Built-In，未新增运行时包、付费资产或原生依赖。Windows 实机验证范围见 TEST_REPORT，Android 未测试。


## Windows 设备联动
复核与选型。Unity 6000.0.25f1c1 Built-In。沿用项目已锁定的 com.unity.inputsystem 1.11.2、Unity 的包许可证与已有 .NET 框架。未安装外部输入 DLL 或付费资产。
- [ayangweb/BongoCat](https://github.com/ayangweb/BongoCat) Apache-2.0，延用已有输入与角色映射分离思路。[Mver](https://github.com/MMmmmoko/Bongo-Cat-Mver) MIT，C++ overlay 只作左右手响应参考。
- [qianyiai/KuroCat](https://github.com/qianyiai/KuroCat) MIT，见 KUROCAT_REFERENCE.md 关于 Spring1D/3D、独立动作与静止挂点的分析。不同于同名的 [chanke17/KuroCat](https://github.com/chanke17/KuroCat)。不复制模型或上游代码。
- [Vortice.Windows](https://github.com/amerkoleci/Vortice.Windows) MIT，维护中的 .NET 绑定，当前只需单个 XInput 调用。[OpenUPM HIDrogen](https://openupm.com/packages/com.thenathannator.hidrogen/) 与 [Asset Store Input Hub](https://assetstore.unity.com/packages/tools/input-management/input-hub-a-complete-input-management-system-for-unity-408138) 增加原生后端或控制框架，未确认全部目标版本与再分发条件，未引入。Windows 专用功能不声明 Android 支持。
- [Unity InputSettings](https://docs.unity3d.com/Packages/com.unity.inputsystem@1.11/api/UnityEngine.InputSystem.InputSettings.html) 与 [Windows Raw Input](https://learn.microsoft.com/windows/win32/api/winuser/nf-winuser-registerrawinputdevices)。避免抢占 Unity 已有窗口注册。使用 Unity 当前设备、现有 Win32 按下状态及 [XInputGetState](https://learn.microsoft.com/windows/win32/api/xinput/nf-xinput-xinputgetstate)，不用全局钩子。
- [GSMTC](https://learn.microsoft.com/uwp/api/windows.media.control.globalsystemmediatransportcontrolssession.getplaybackinfo) 经 Tools/Media/PetMedia.cs 构建的本地子进程读取白名单播放状态，无标题、歌词、封面或音频采集。Windows SDK 10.0.26100.0 和 .NET Framework 4.7.1 引用程序集可通过 Tools/Media/Build.ps1 重建。
- [WM_POINTERUPDATE](https://learn.microsoft.com/windows/win32/inputmsg/wm-pointerupdate) 与 [Wacom Wintab 压力示例](https://github.com/Wacom-Developer/wacom-device-kit-windows)（MIT 示例）。指针投递和驱动存在窗口限制，先用 Unity Pen，未安装驱动或 WinTab 运行库。

## 桌面陪伴资源复核

已在 Blender 4.3.2 导入 [KayKit Adventurers](https://github.com/KayKit-Game-Assets/KayKit-Character-Pack-Adventures-1.0/tree/672074b73ba276876a19e8816ecdc5241817ab47) 的 Knight.glb、spellbook_open.fbx。[原始许可](https://github.com/KayKit-Game-Assets/KayKit-Character-Pack-Adventures-1.0/blob/672074b73ba276876a19e8816ecdc5241817ab47/LICENSE.txt) 随文件保存在 ArtSource/KayKit。作者 Kay Lousberg，CC0，允许商业使用、修改、再分发，无强制署名。只取公开基础包，未引入收费包。游戏只加载 Vanilla 骨架的采样轨道和书本几何。小电视用项目材质自行组合。未导入第三方代码、额外 UPM 包或未经许可的贴图。

筛选依据是短肢双足动作、公开仓库可再分发、能在 Blender 批量提取、无需改变 Unity Generic Rig 和内置渲染。检索词包括卡通动物、双足、Chibi、Mascot、Low Poly Pet、Cartoon Animal、Procedural Animation、Animation Retargeting。以下为候选与排除记录，未下载项不授权本项目使用。

- [itch.io KayKit](https://kaylousberg.itch.io/kaykit-character-animations) 与 [Quaternius Universal Animation Library](https://quaternius.com/packs/universalanimationlibrary.html) 是可继续考察的动画来源。本轮固定到附许可、可直接取得 GLB 的 KayKit GitHub 快照。不同来源的额外包需另核。
- [Unity Asset Store Cartoon Cat](https://assetstore.unity.com/packages/3d/characters/animals/mammals/cartoon-cat-70180)、[Mixamo](https://www.mixamo.com/)、[Sketchfab 双足猫](https://sketchfab.com/3d-models/bipedal-cat-rigged-and-animated-0ca48b993335464d8ceeab27a75c4984)、[Superhive](https://superhivemarket.com/products/cartoon-dog-)、[Fab](https://www.fab.com/listings/cffb557b-de6e-4aee-ade0-01f933794d3f)、[CGTrader](https://www.cgtrader.com/3d-models/animal/mammal/dog-pack) 有购买、登录、物种或再发布适用范围问题，未确认全部源码再分发权，排除。
- [Mesh2Motion](https://mesh2motion.org/) 属重新绑定工具，现有绑定可用。[Hugging Face 动作集](https://huggingface.co/datasets/Kinemiq/free-game-animations) 未逐资产核授权。OpenGameArt、Kenney 家具页访问受限，BlenderKit 仅得到状态信息，均未导入。
- 对读 [VPet MainLogic](https://github.com/LorisYounger/VPet/blob/main/VPet-Simulator.Core/Display/MainLogic.cs) 与 [MainDisplay](https://github.com/LorisYounger/VPet/blob/main/VPet-Simulator.Core/Display/MainDisplay.cs) 的随机动作池、触摸和屏幕边界思路。与上文 KuroCat 和 BongoCat 一样仅参考设计。对比 [UniWindowController](https://github.com/kirurobo/UniWindowController) 和 [OpenUPM](https://openupm.com/packages/com.kirurobo.uniwinc/)，保留项目原有 Win32 色键技术，避免增加原生插件与平台维护面。
- [Unity Generic 动画](https://docs.unity3d.com/Manual/GenericAnimations.html) 适合原有非人形小骨架，单节手臂不适合直接挂双节 IK。沿用已有手掌目标解算器和已锁定的输入包，Blender 只用内置 glTF 和 FBX 导入器。Windows 64 位专用窗口与媒体桥不承诺 Android 兼容。

## 小游戏资源与依赖复核

已接入 [Kenney Interface Sounds 1.0 镜像](https://github.com/Calinou/kenney-interface-sounds/tree/4596a49eaf5a533948d49a47467f606bcdea70ff)，固定提交 4596a49，见 [许可证](../Assets/DesktopPet/Audio/MiniGames/LICENSE.txt)。原作者 Kenney，CC0，允许商用、修改与再分发，无强制署名。原站搜索受限，使用公开仓库附带的许可原文核实。只取 click_001、confirmation_001、drop_002、error_003、question_001、pluck_001 六段 WAV，按索引对应点击、获胜、水滴、失败、疑问、落子。未引入 Godot 插件。原始 PCM 经 Unity 音频导入，Windows 实测引用可加载。未引入第三方音乐。

- 逻辑检索覆盖 [Unity 井字棋](https://github.com/markaldo/TicTacToe-Unity)、[Minimax](https://github.com/pietrzakacper/tic-tac-toe-ai)、[数字炸弹](https://github.com/Logikinet/digital-bomb)、[轮盘](https://github.com/p-wojt/roulette-wheel) 和 [Turnable](https://github.com/angyan/Turnable)。部分项目标注 MIT，数字炸弹与 Turnable 未确认完整分发条款。未搬运第三方代码、图形或预制体。普通轮盘每回合重新抽样不符合固定水仓的要求。使用独立规则类、极小极大算法和基于公开区间的胜局数递推。
- 评估 [UnityHFSM](https://github.com/Inspiaaa/UnityHFSM) 的 UPM 接入及 [OpenUPM](https://openupm.com/packages/com.inspiaaa.unityhfsm/)，MIT，当前有限状态及延迟提交可直接接现有驱动，无需额外包。采用 Unity 内置 Playables 与原 [Unity Test Framework](https://docs.unity3d.com/6000.0/Documentation/Manual/com.unity.test-framework.html)，未更新依赖。参考 [AnimationPlayableUtilities.PlayClip](https://docs.unity3d.com/ScriptReference/Playables.AnimationPlayableUtilities.PlayClip.html)。
- 造型与动效筛选了 [Asset Store](https://assetstore.unity.com/packages/templates/packs/mobile-puzzle-game-kit-102344)、[Mixamo](https://www.mixamo.com/)、[Sketchfab](https://sketchfab.com/)、[itch.io](https://kytric.itch.io/board-game-assets)、[Poly Pizza](https://poly.pizza/)、[Fab](https://www.fab.com/listings/0738e34d-17b9-4e0f-8337-7e32fa35b305)，OpenGameArt 访问受限，BlenderKit 仅有状态页。未找到同时满足源文件公开再分发、短肢 Generic 骨架及手爪位置要求的整套资源。未采购付费候选，未把搜索命中当成授权。
- 复用项目 PetRig 的 11 骨、手套蒙皮、Idle 动画、Paper 着色器和临时五官接口。坐姿、接触、动作和特效使用叠加姿态与程序道具。Art/PlayTable.cs 提供可编辑模型生成源，棋子也可指定 Prefab。无新增 Blender 模型，原文件及 BlendShape 均不改动。仅验证 Unity 6000.0.25f1c1 内置管线、Windows x64，未做 Android 构建。

## 爪印日常资源筛选

- 搜索 [XCharts](https://github.com/XCharts-Team/XCharts)、[OpenUPM Gameframe.SQLite](https://openupm.com/packages/com.gameframe.sqlite/)、[Progress](https://github.com/spgar/Progress)、[Book Page Curl](https://assetstore.unity.com/packages/tools/animation/book-page-curl-55588)。未引入，避免额外 Canvas、持久层和许可证审核成本。复用现有 IMGUI、[JsonUtility](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/JsonUtility.html)、系统字体、MiniSettings CC0 音效、PetRig 和 PlayTable。无新 UPM、原生插件或字体分发。
- 美术检索覆盖 itch.io 电子手账、Sketchfab Lowpoly Sticks、[Poly Pizza 雨伞](https://poly.pizza/search/umbrellas)、[Fab Food LITE](https://www.fab.com/listings/aba3b173-f40d-4e13-824b-bc490a6f2dca)、Mixamo。Kenney、OpenGameArt 访问受限，BlenderKit 仅见状态页。未确认所有原始文件的公开再分发权，未下载入库。签筒、饭锅、转盘和纸团用项目已有圆角网格生成。仅测试 Built-In Windows，不推断移动端兼容性。
- [Open-Meteo 天气](https://open-meteo.com/en/docs) 与 [GeoNames 城市搜索](https://open-meteo.com/en/docs/geocoding-api) 通过 UnityWebRequest 调用。免费托管端点仅用于非商业测试，数据按 [服务条款](https://open-meteo.com/en/terms) 署名，商业发布前需换授权端点或自建。没有 API 密钥。

## 打字和宝箱

参考 [KuroCat 研究](References/KUROCAT_TYPING_RESEARCH.md)、[Unity ScriptableObject](https://docs.unity3d.com/6000.0/Documentation/Manual/class-ScriptableObject.html)。搜索 [Asset Store Simple Low Poly Keys](https://assetstore.unity.com/packages/3d/props/tools/simple-low-poly-keys-3digitalis-231162)、[OpenUPM Inventory System](https://openupm.com/packages/com.arman.inventory-system/)、[GitHub Scriptable Objects](https://github.com/chark/unity-scriptable-objects) 和 Unity UPM 方案。未完成所有候选的再分发授权与移动兼容确认，未导入。键盘、礼箱、花钿复用本工程 PlayTable 圆角网格和原有 CC0 提示音，无新增运行包、插件或外部分发字体。仅 Windows Built-In 测试。


## 键盘朝向与低频律动

现有媒体探针扩展参考 https://github.com/naudio/NAudio (MIT) 的 WASAPI loopback 与 https://github.com/keijiro/Lasp (Unlicense) 的音频响应思路。保留 Windows 系统 COM 接口与现有独立进程，未引入新包。

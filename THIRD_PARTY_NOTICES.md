# 第三方来源与授权记录

研究日期：2026-10-21。以下研究只借鉴架构思路，**没有复制源码、图片、模型、动画或音频进入本工程**。

| 项目 | 来源与已检查许可证 | 研究范围及本工程适配 |
|---|---|---|
| VPet / LorisYounger 及贡献者 | https://github.com/LorisYounger/VPet ，main/LICENSE，Apache-2.0 | MainWindow.xaml 的无边框透明宿主；Core/Display/MainLogic.cs 的定时自主行为；Core/Graph/GraphCore.cs 的状态与动画分离。本工程独立实现 Unity 状态枚举、定时决策、Sprite 动画和 Win32 适配，不引用 WPF。 |
| BongoCat / ayangweb 及贡献者 | https://github.com/ayangweb/BongoCat ，master/LICENSE，Apache-2.0 | crates/bongocat-input/src/input.rs 的输入状态边界，crates/bongocat-app/src/model_input.rs 的输入至模型动作映射。本工程使用匿名活动时间戳触发敲击动画，不移植 Rust/Tauri/Live2D。 |

若以后实际复用上述代码，须携带 Apache-2.0 许可证、保留版权和相关 NOTICE、标注修改；素材须单独确认，不因仓库代码许可证自动获得全部素材授权。本次无第三方素材复用。

## 实际运行依赖

- Unity Engine、内置模块及项目原有 Unity 包：遵循 Unity 对应条款和各包 LICENSE。新增运行代码直接使用 UnityEngine、UGUI；测试使用项目已有 Unity Test Framework/NUnit，均未从外部复制。
- 字体使用 Unity 内置 `LegacyRuntime.ttf`，通过 Unity 运行时资源接口加载，未单独下载或重新分发字体文件。
- Windows user32.dll：操作系统 API，不随本项目分发 DLL。参考微软 GetLastInputInfo 与 SetLayeredWindowAttributes 官方文档：
  - https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-getlastinputinfo
  - https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-setlayeredwindowattributes
- 宠物形状、UI、圆形贴图、互动正弦音效：本工程程序生成，无外部美术、品牌角色、音效资源。

现有 Packages/manifest.json 中原先已有的 URP、Input System、IDE、Visual Scripting 等未新增或移除。正式发行前按实际打包依赖整理对应 Unity 包声明。

## 用户提供的睡眠动画

- 来源：用户提供的 `E:/下载素材/desktoppet/sleep_sheet.zip`，2026-11-11 接入。
- 内容：26 帧 RGBA 宠物睡眠序列；1–7 帧入睡准备，8–14 帧睡眠循环，15–26 帧起床。
- 工程位置：原始图集和 FramePacker JSON 保存在 `Assets/DesktopPet/Art/SleepSource`；运行时切片副本位于 `Assets/DesktopPet/Resources/Sleep`。
- 授权状态：本工程没有从附件中取得可核验的作者、许可证或商业使用条款。发布或分发前，需要素材提供者确认版权归属及发行权限。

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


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

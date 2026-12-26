# DesktopPet 资产目录

路径相对 E:/unityproject/DesktopPet。按 Ctrl+F 搜索英文名。统计含所有隐藏换装件；导入顶点含法线与 UV 拆点。直接依赖来自 Unity，运行时按名称加载、系统 API 和脚本内隐式依赖需结合源码。通过只覆盖该行写明的验收范围。所有源文件均可编辑，建议先复制。

## Unity 项目文件

### 默认后处理 · DefaultVolumeProfile（VolumeProfile）

- 路径 [Assets/DefaultVolumeProfile.asset](../Assets/DefaultVolumeProfile.asset)
- 用途、操作与验收：默认后处理。配置，选中看 Inspector 引用和数值。
- 状态：已登记，未单项验证。需按用途复核。修改方式：可编辑，优先复制修改。
- 直接依赖：Packages/com.unity.render-pipelines.universal/Runtime/Overrides/LiftGammaGain.cs、Packages/com.unity.render-pipelines.universal/Runtime/Overrides/FilmGrain.cs、Packages/com.unity.render-pipelines.universal/Runtime/Overrides/SplitToning.cs、Packages/com.unity.render-pipelines.universal/Runtime/Overrides/MotionBlur.cs、Packages/com.unity.render-pipelines.universal/Runtime/Overrides/PaniniProjection.cs、Packages/com.unity.render-pipelines.universal/Runtime/Overrides/ChannelMixer.cs、Packages/com.unity.render-pipelines.universal/Runtime/Overrides/ChromaticAberration.cs、Packages/com.unity.render-pipelines.universal/Runtime/Overrides/WhiteBalance.cs、Packages/com.unity.render-pipelines.core/Runtime/Lighting/ProbeVolume/ProbeVolumesOptions.cs、Packages/com.unity.render-pipelines.universal/Runtime/Overrides/ShadowsMidtonesHighlights.cs、Packages/com.unity.render-pipelines.universal/Runtime/Overrides/DepthOfField.cs、Packages/com.unity.render-pipelines.universal/Runtime/Overrides/ColorLookup.cs、Packages/com.unity.render-pipelines.universal/Runtime/Overrides/Bloom.cs、Packages/com.unity.render-pipelines.core/Runtime/Volume/VolumeProfile.cs、Packages/com.unity.render-pipelines.universal/Runtime/Overrides/Tonemapping.cs、Packages/com.unity.render-pipelines.universal/Runtime/Overrides/ColorCurves.cs、Packages/com.unity.render-pipelines.universal/Runtime/Overrides/LensDistortion.cs、Packages/com.unity.render-pipelines.universal/Runtime/Overrides/Vignette.cs、Packages/com.unity.render-pipelines.universal/Runtime/Overrides/ScreenSpaceLensFlare.cs、Packages/com.unity.render-pipelines.universal/Runtime/Overrides/ColorAdjustments.cs

### 待机 · Idle（AnimationClip）

- 路径 [Assets/DesktopPet/Animations/Idle.anim](../Assets/DesktopPet/Animations/Idle.anim)
- 用途、操作与验收：待机。骨骼运动，在 03 选片并逐帧检查首尾。
- 状态：通过 03 采样。仅适配 Vanilla。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用
- 实测： Idle 2.00s 24fps 循环=True Vanilla 骨架，无必需道具

### 角色控制器 · Pet（AnimatorController）

- 路径 [Assets/DesktopPet/Animations/Pet.controller](../Assets/DesktopPet/Animations/Pet.controller)
- 用途、操作与验收：角色控制器。状态机，拖入 Animator 的 Controller，检查三状态与默认入口。
- 状态：已登记，未单项验证。需按用途复核。修改方式：可编辑，优先复制修改。
- 直接依赖：Assets/DesktopPet/Animations/Walk.anim、Assets/DesktopPet/Animations/Idle.anim、Assets/DesktopPet/Animations/Wave.anim

### 行走 · Walk（AnimationClip）

- 路径 [Assets/DesktopPet/Animations/Walk.anim](../Assets/DesktopPet/Animations/Walk.anim)
- 用途、操作与验收：行走。骨骼运动，在 03 选片并逐帧检查首尾。
- 状态：通过 03 采样。仅适配 Vanilla。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用
- 实测： Walk 1.00s 24fps 循环=True Vanilla 骨架，无必需道具

### 挥手 · Wave（AnimationClip）

- 路径 [Assets/DesktopPet/Animations/Wave.anim](../Assets/DesktopPet/Animations/Wave.anim)
- 用途、操作与验收：挥手。骨骼运动，在 03 选片并逐帧检查首尾。
- 状态：通过 03 采样。仅适配 Vanilla。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用
- 实测： Wave 1.50s 24fps 循环=True Vanilla 骨架，无必需道具

### 杏色材质 · Apricot（Material）

- 路径 [Assets/DesktopPet/Art/Materials/Apricot.mat](../Assets/DesktopPet/Art/Materials/Apricot.mat)
- 用途、操作与验收：杏色材质。表面着色，复制后拖至 Renderer，确认无洋红。
- 状态：已导入。共享材质会联动。修改方式：可编辑，优先复制修改。
- 直接依赖：Assets/DesktopPet/Art/Shaders/Paper.shader

### 可可材质 · Cocoa（Material）

- 路径 [Assets/DesktopPet/Art/Materials/Cocoa.mat](../Assets/DesktopPet/Art/Materials/Cocoa.mat)
- 用途、操作与验收：可可材质。表面着色，复制后拖至 Renderer，确认无洋红。
- 状态：已导入。共享材质会联动。修改方式：可编辑，优先复制修改。
- 直接依赖：Assets/DesktopPet/Art/Shaders/Paper.shader

### 珊瑚材质 · Coral（Material）

- 路径 [Assets/DesktopPet/Art/Materials/Coral.mat](../Assets/DesktopPet/Art/Materials/Coral.mat)
- 用途、操作与验收：珊瑚材质。表面着色，复制后拖至 Renderer，确认无洋红。
- 状态：已导入。共享材质会联动。修改方式：可编辑，优先复制修改。
- 直接依赖：Assets/DesktopPet/Art/Shaders/Paper.shader

### 奶油黄材质 · Macaron_Butter（Material）

- 路径 [Assets/DesktopPet/Art/Materials/Devices/Macaron_Butter.mat](../Assets/DesktopPet/Art/Materials/Devices/Macaron_Butter.mat)
- 用途、操作与验收：奶油黄材质。表面着色，复制后拖至 Renderer，确认无洋红。
- 状态：已导入。共享材质会联动。修改方式：可编辑，优先复制修改。
- 直接依赖：Assets/DesktopPet/Art/Shaders/Paper.shader

### 可可材质 · Macaron_Cocoa（Material）

- 路径 [Assets/DesktopPet/Art/Materials/Devices/Macaron_Cocoa.mat](../Assets/DesktopPet/Art/Materials/Devices/Macaron_Cocoa.mat)
- 用途、操作与验收：可可材质。表面着色，复制后拖至 Renderer，确认无洋红。
- 状态：已导入。共享材质会联动。修改方式：可编辑，优先复制修改。
- 直接依赖：Assets/DesktopPet/Art/Shaders/Paper.shader

### 奶油白材质 · Macaron_Cream（Material）

- 路径 [Assets/DesktopPet/Art/Materials/Devices/Macaron_Cream.mat](../Assets/DesktopPet/Art/Materials/Devices/Macaron_Cream.mat)
- 用途、操作与验收：奶油白材质。表面着色，复制后拖至 Renderer，确认无洋红。
- 状态：已导入。共享材质会联动。修改方式：可编辑，优先复制修改。
- 直接依赖：Assets/DesktopPet/Art/Shaders/Paper.shader

### 暖灰材质 · Macaron_Gray（Material）

- 路径 [Assets/DesktopPet/Art/Materials/Devices/Macaron_Gray.mat](../Assets/DesktopPet/Art/Materials/Devices/Macaron_Gray.mat)
- 用途、操作与验收：暖灰材质。表面着色，复制后拖至 Renderer，确认无洋红。
- 状态：已导入。共享材质会联动。修改方式：可编辑，优先复制修改。
- 直接依赖：Assets/DesktopPet/Art/Shaders/Paper.shader

### 雾蓝材质 · Macaron_Mist（Material）

- 路径 [Assets/DesktopPet/Art/Materials/Devices/Macaron_Mist.mat](../Assets/DesktopPet/Art/Materials/Devices/Macaron_Mist.mat)
- 用途、操作与验收：雾蓝材质。表面着色，复制后拖至 Renderer，确认无洋红。
- 状态：已导入。共享材质会联动。修改方式：可编辑，优先复制修改。
- 直接依赖：Assets/DesktopPet/Art/Shaders/Paper.shader

### 燕麦材质 · Macaron_Oat（Material）

- 路径 [Assets/DesktopPet/Art/Materials/Devices/Macaron_Oat.mat](../Assets/DesktopPet/Art/Materials/Devices/Macaron_Oat.mat)
- 用途、操作与验收：燕麦材质。表面着色，复制后拖至 Renderer，确认无洋红。
- 状态：已导入。共享材质会联动。修改方式：可编辑，优先复制修改。
- 直接依赖：Assets/DesktopPet/Art/Shaders/Paper.shader

### 蜜桃材质 · Macaron_Peach（Material）

- 路径 [Assets/DesktopPet/Art/Materials/Devices/Macaron_Peach.mat](../Assets/DesktopPet/Art/Materials/Devices/Macaron_Peach.mat)
- 用途、操作与验收：蜜桃材质。表面着色，复制后拖至 Renderer，确认无洋红。
- 状态：已导入。共享材质会联动。修改方式：可编辑，优先复制修改。
- 直接依赖：Assets/DesktopPet/Art/Shaders/Paper.shader

### 鼠尾草材质 · Macaron_Sage（Material）

- 路径 [Assets/DesktopPet/Art/Materials/Devices/Macaron_Sage.mat](../Assets/DesktopPet/Art/Materials/Devices/Macaron_Sage.mat)
- 用途、操作与验收：鼠尾草材质。表面着色，复制后拖至 Renderer，确认无洋红。
- 状态：已导入。共享材质会联动。修改方式：可编辑，优先复制修改。
- 直接依赖：Assets/DesktopPet/Art/Shaders/Paper.shader

### 香芋材质 · Macaron_Taro（Material）

- 路径 [Assets/DesktopPet/Art/Materials/Devices/Macaron_Taro.mat](../Assets/DesktopPet/Art/Materials/Devices/Macaron_Taro.mat)
- 用途、操作与验收：香芋材质。表面着色，复制后拖至 Renderer，确认无洋红。
- 状态：已导入。共享材质会联动。修改方式：可编辑，优先复制修改。
- 直接依赖：Assets/DesktopPet/Art/Shaders/Paper.shader

### 曲线猫平涂 · GhostFlat（Material）

- 路径 [Assets/DesktopPet/Art/Materials/GhostFlat.mat](../Assets/DesktopPet/Art/Materials/GhostFlat.mat)
- 用途、操作与验收：曲线猫平涂。表面着色，复制后拖至 Renderer，确认无洋红。
- 状态：已导入。共享材质会联动。修改方式：可编辑，优先复制修改。
- 直接依赖：Assets/DesktopPet/Art/Shaders/GhostFlat.shader

### 蜂蜜材质 · Honey（Material）

- 路径 [Assets/DesktopPet/Art/Materials/Honey.mat](../Assets/DesktopPet/Art/Materials/Honey.mat)
- 用途、操作与验收：蜂蜜材质。表面着色，复制后拖至 Renderer，确认无洋红。
- 状态：已导入。共享材质会联动。修改方式：可编辑，优先复制修改。
- 直接依赖：Assets/DesktopPet/Art/Shaders/Paper.shader

### 象牙材质 · Ivory（Material）

- 路径 [Assets/DesktopPet/Art/Materials/Ivory.mat](../Assets/DesktopPet/Art/Materials/Ivory.mat)
- 用途、操作与验收：象牙材质。表面着色，复制后拖至 Renderer，确认无洋红。
- 状态：已导入。共享材质会联动。修改方式：可编辑，优先复制修改。
- 直接依赖：Assets/DesktopPet/Art/Shaders/Paper.shader

### 湖绿材质 · Lagoon（Material）

- 路径 [Assets/DesktopPet/Art/Materials/Lagoon.mat](../Assets/DesktopPet/Art/Materials/Lagoon.mat)
- 用途、操作与验收：湖绿材质。表面着色，复制后拖至 Renderer，确认无洋红。
- 状态：已导入。共享材质会联动。修改方式：可编辑，优先复制修改。
- 直接依赖：Assets/DesktopPet/Art/Shaders/Paper.shader

### 皮革材质 · Leather（Material）

- 路径 [Assets/DesktopPet/Art/Materials/Leather.mat](../Assets/DesktopPet/Art/Materials/Leather.mat)
- 用途、操作与验收：皮革材质。表面着色，复制后拖至 Renderer，确认无洋红。
- 状态：已导入。共享材质会联动。修改方式：可编辑，优先复制修改。
- 直接依赖：Assets/DesktopPet/Art/Shaders/Paper.shader

### 蜜桃材质 · Peach（Material）

- 路径 [Assets/DesktopPet/Art/Materials/Peach.mat](../Assets/DesktopPet/Art/Materials/Peach.mat)
- 用途、操作与验收：蜜桃材质。表面着色，复制后拖至 Renderer，确认无洋红。
- 状态：已导入。共享材质会联动。修改方式：可编辑，优先复制修改。
- 直接依赖：Assets/DesktopPet/Art/Shaders/Paper.shader

### 梅紫材质 · Plum（Material）

- 路径 [Assets/DesktopPet/Art/Materials/Plum.mat](../Assets/DesktopPet/Art/Materials/Plum.mat)
- 用途、操作与验收：梅紫材质。表面着色，复制后拖至 Renderer，确认无洋红。
- 状态：已导入。共享材质会联动。修改方式：可编辑，优先复制修改。
- 直接依赖：Assets/DesktopPet/Art/Shaders/Paper.shader

### 香草材质 · Vanilla（Material）

- 路径 [Assets/DesktopPet/Art/Materials/Vanilla.mat](../Assets/DesktopPet/Art/Materials/Vanilla.mat)
- 用途、操作与验收：香草材质。表面着色，复制后拖至 Renderer，确认无洋红。
- 状态：已导入。共享材质会联动。修改方式：可编辑，优先复制修改。
- 直接依赖：Assets/DesktopPet/Art/Shaders/Paper.shader

### 数位板与压感笔 · DrawingTablet（GameObject）

- 路径 [Assets/DesktopPet/Art/Models/Devices/DrawingTablet.fbx](../Assets/DesktopPet/Art/Models/Devices/DrawingTablet.fbx)
- 用途、操作与验收：数位板与压感笔。源模型，拖入空场景，旋转检查轮廓及绑定。
- 状态：已导入，见验收截图。全组合贴合待复核。修改方式：编辑 Blender 后重新导出。
- 直接依赖：Assets/DesktopPet/Art/Materials/Devices/Macaron_Oat.mat、Assets/DesktopPet/Art/Materials/Devices/Macaron_Cocoa.mat、Assets/DesktopPet/Art/Materials/Devices/Macaron_Peach.mat、Assets/DesktopPet/Art/Materials/Devices/Macaron_Gray.mat、Assets/DesktopPet/Art/Materials/Devices/Macaron_Cream.mat、Assets/DesktopPet/Art/Materials/Devices/Macaron_Butter.mat
- 实测：全层级 3396 顶点 / 1876 三角形 / 6 材质 / 0 蒙皮骨 / 0 形变通道 / 缺材质 0。可动件 Stylus、Shortcut、Tip、Grip

### 入耳耳机与盒 · Earbuds（GameObject）

- 路径 [Assets/DesktopPet/Art/Models/Devices/Earbuds.fbx](../Assets/DesktopPet/Art/Models/Devices/Earbuds.fbx)
- 用途、操作与验收：入耳耳机与盒。源模型，拖入空场景，旋转检查轮廓及绑定。
- 状态：已导入，见验收截图。全组合贴合待复核。修改方式：编辑 Blender 后重新导出。
- 直接依赖：Assets/DesktopPet/Art/Materials/Devices/Macaron_Oat.mat、Assets/DesktopPet/Art/Materials/Devices/Macaron_Peach.mat、Assets/DesktopPet/Art/Materials/Devices/Macaron_Cream.mat、Assets/DesktopPet/Art/Materials/Devices/Macaron_Butter.mat
- 实测：全层级 5988 顶点 / 3268 三角形 / 4 材质 / 0 蒙皮骨 / 0 形变通道 / 缺材质 0。可动件 LidHinge、Bud_Left/Right

### 游戏手柄 · Gamepad（GameObject）

- 路径 [Assets/DesktopPet/Art/Models/Devices/Gamepad.fbx](../Assets/DesktopPet/Art/Models/Devices/Gamepad.fbx)
- 用途、操作与验收：游戏手柄。源模型，拖入空场景，旋转检查轮廓及绑定。
- 状态：已导入，见验收截图。全组合贴合待复核。修改方式：编辑 Blender 后重新导出。
- 直接依赖：Assets/DesktopPet/Art/Materials/Devices/Macaron_Oat.mat、Assets/DesktopPet/Art/Materials/Devices/Macaron_Cocoa.mat、Assets/DesktopPet/Art/Materials/Devices/Macaron_Peach.mat、Assets/DesktopPet/Art/Materials/Devices/Macaron_Cream.mat、Assets/DesktopPet/Art/Materials/Devices/Macaron_Butter.mat
- 实测：全层级 3634 顶点 / 2032 三角形 / 5 材质 / 0 蒙皮骨 / 0 形变通道 / 缺材质 0。可动件 Stick、DPad、Button、Shoulder、Menu

### 头戴耳机 · Headphones（GameObject）

- 路径 [Assets/DesktopPet/Art/Models/Devices/Headphones.fbx](../Assets/DesktopPet/Art/Models/Devices/Headphones.fbx)
- 用途、操作与验收：头戴耳机。源模型，拖入空场景，旋转检查轮廓及绑定。
- 状态：已导入，见验收截图。全组合贴合待复核。修改方式：编辑 Blender 后重新导出。
- 直接依赖：Assets/DesktopPet/Art/Materials/Devices/Macaron_Oat.mat、Assets/DesktopPet/Art/Materials/Devices/Macaron_Cocoa.mat、Assets/DesktopPet/Art/Materials/Devices/Macaron_Peach.mat、Assets/DesktopPet/Art/Materials/Devices/Macaron_Cream.mat
- 实测：全层级 5408 顶点 / 3000 三角形 / 4 材质 / 0 蒙皮骨 / 0 形变通道 / 缺材质 0。可动件 Headband、Hinge、CupPivot、Cushion

### 键盘 · Keyboard（GameObject）

- 路径 [Assets/DesktopPet/Art/Models/Devices/Keyboard.fbx](../Assets/DesktopPet/Art/Models/Devices/Keyboard.fbx)
- 用途、操作与验收：键盘。源模型，拖入空场景，旋转检查轮廓及绑定。
- 状态：已导入，见验收截图。全组合贴合待复核。修改方式：编辑 Blender 后重新导出。
- 直接依赖：Assets/DesktopPet/Art/Materials/Devices/Macaron_Oat.mat、Assets/DesktopPet/Art/Materials/Devices/Macaron_Peach.mat、Assets/DesktopPet/Art/Materials/Devices/Macaron_Cream.mat、Assets/DesktopPet/Art/Materials/Devices/Macaron_Butter.mat
- 实测：全层级 6832 顶点 / 3740 三角形 / 4 材质 / 0 蒙皮骨 / 0 形变通道 / 缺材质 0。可动件 34 键，Space 和 Key 行列

### 鼠标 · Mouse（GameObject）

- 路径 [Assets/DesktopPet/Art/Models/Devices/Mouse.fbx](../Assets/DesktopPet/Art/Models/Devices/Mouse.fbx)
- 用途、操作与验收：鼠标。源模型，拖入空场景，旋转检查轮廓及绑定。
- 状态：已导入，见验收截图。全组合贴合待复核。修改方式：编辑 Blender 后重新导出。
- 直接依赖：Assets/DesktopPet/Art/Materials/Devices/Macaron_Oat.mat、Assets/DesktopPet/Art/Materials/Devices/Macaron_Peach.mat、Assets/DesktopPet/Art/Materials/Devices/Macaron_Cream.mat
- 实测：全层级 1390 顶点 / 756 三角形 / 3 材质 / 0 蒙皮骨 / 0 形变通道 / 缺材质 0。可动件 Click_Left/Right、ScrollWheel

### 奶油星 · Vanilla（GameObject）

- 路径 [Assets/DesktopPet/Art/Models/Vanilla.fbx](../Assets/DesktopPet/Art/Models/Vanilla.fbx)
- 用途、操作与验收：奶油星。源模型，拖入空场景，旋转检查轮廓及绑定。
- 状态：已导入，见验收截图。内嵌动作可能覆盖形态键，优先用独立 anim。修改方式：编辑 Blender 后重新导出。
- 直接依赖：未报告外部资产引用
- 实测：全层级 17801 顶点 / 9494 三角形 / 10 材质 / 11 蒙皮骨 / 588 形变通道 / 缺材质 0 Idle 2.00s 24fps 循环=True Vanilla 骨架，无必需道具 Walk 1.00s 24fps 循环=True Vanilla 骨架，无必需道具 Wave 1.50s 24fps 循环=True Vanilla 骨架，无必需道具。可动件 11 骨，左右耳手脚、头、躯干、尾、呆毛

### 动物花纹函数 · AnimalCoat（ShaderInclude）

- 路径 [Assets/DesktopPet/Art/Shaders/AnimalCoat.cginc](../Assets/DesktopPet/Art/Shaders/AnimalCoat.cginc)
- 用途、操作与验收：动物花纹函数。由 Paper 引用，核对花纹切换。
- 状态：已登记，未单项验证。需按用途复核。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 曲线猫平涂 · GhostFlat（Shader）

- 路径 [Assets/DesktopPet/Art/Shaders/GhostFlat.shader](../Assets/DesktopPet/Art/Shaders/GhostFlat.shader)
- 用途、操作与验收：曲线猫平涂。材质着色，放到材质 Shader 槽，查看渲染及错误。
- 状态：已登记，未单项验证。需按用途复核。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 纸感着色 · Paper（Shader）

- 路径 [Assets/DesktopPet/Art/Shaders/Paper.shader](../Assets/DesktopPet/Art/Shaders/Paper.shader)
- 用途、操作与验收：纸感着色。材质着色，放到材质 Shader 槽，查看渲染及错误。
- 状态：已登记，未单项验证。需按用途复核。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 睡眠源图或帧表1 · spritesheet_1（TextAsset）

- 路径 [Assets/DesktopPet/Art/SleepSource/spritesheet_1.json](../Assets/DesktopPet/Art/SleepSource/spritesheet_1.json)
- 用途、操作与验收：睡眠源图或帧表1。配置或帧坐标，双击核对字段与对应资源。
- 状态：已登记，未单项验证。需按用途复核。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 睡眠源图或帧表1 · spritesheet_1（Texture2D）

- 路径 [Assets/DesktopPet/Art/SleepSource/spritesheet_1.png](../Assets/DesktopPet/Art/SleepSource/spritesheet_1.png)
- 用途、操作与验收：睡眠源图或帧表1。贴图或睡眠帧，选中查看 Inspector 预览和切片。
- 状态：已登记，未单项验证。需按用途复核。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 睡眠源图或帧表2 · spritesheet_2（TextAsset）

- 路径 [Assets/DesktopPet/Art/SleepSource/spritesheet_2.json](../Assets/DesktopPet/Art/SleepSource/spritesheet_2.json)
- 用途、操作与验收：睡眠源图或帧表2。配置或帧坐标，双击核对字段与对应资源。
- 状态：已登记，未单项验证。需按用途复核。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 睡眠源图或帧表2 · spritesheet_2（Texture2D）

- 路径 [Assets/DesktopPet/Art/SleepSource/spritesheet_2.png](../Assets/DesktopPet/Art/SleepSource/spritesheet_2.png)
- 用途、操作与验收：睡眠源图或帧表2。贴图或睡眠帧，选中查看 Inspector 预览和切片。
- 状态：已登记，未单项验证。需按用途复核。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 睡眠源图或帧表3 · spritesheet_3（TextAsset）

- 路径 [Assets/DesktopPet/Art/SleepSource/spritesheet_3.json](../Assets/DesktopPet/Art/SleepSource/spritesheet_3.json)
- 用途、操作与验收：睡眠源图或帧表3。配置或帧坐标，双击核对字段与对应资源。
- 状态：已登记，未单项验证。需按用途复核。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 睡眠源图或帧表3 · spritesheet_3（Texture2D）

- 路径 [Assets/DesktopPet/Art/SleepSource/spritesheet_3.png](../Assets/DesktopPet/Art/SleepSource/spritesheet_3.png)
- 用途、操作与验收：睡眠源图或帧表3。贴图或睡眠帧，选中查看 Inspector 预览和切片。
- 状态：已登记，未单项验证。需按用途复核。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 睡眠源图或帧表4 · spritesheet_4（TextAsset）

- 路径 [Assets/DesktopPet/Art/SleepSource/spritesheet_4.json](../Assets/DesktopPet/Art/SleepSource/spritesheet_4.json)
- 用途、操作与验收：睡眠源图或帧表4。配置或帧坐标，双击核对字段与对应资源。
- 状态：已登记，未单项验证。需按用途复核。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 睡眠源图或帧表4 · spritesheet_4（Texture2D）

- 路径 [Assets/DesktopPet/Art/SleepSource/spritesheet_4.png](../Assets/DesktopPet/Art/SleepSource/spritesheet_4.png)
- 用途、操作与验收：睡眠源图或帧表4。贴图或睡眠帧，选中查看 Inspector 预览和切片。
- 状态：已登记，未单项验证。需按用途复核。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 睡眠源图或帧表5 · spritesheet_5（TextAsset）

- 路径 [Assets/DesktopPet/Art/SleepSource/spritesheet_5.json](../Assets/DesktopPet/Art/SleepSource/spritesheet_5.json)
- 用途、操作与验收：睡眠源图或帧表5。配置或帧坐标，双击核对字段与对应资源。
- 状态：已登记，未单项验证。需按用途复核。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 睡眠源图或帧表5 · spritesheet_5（Texture2D）

- 路径 [Assets/DesktopPet/Art/SleepSource/spritesheet_5.png](../Assets/DesktopPet/Art/SleepSource/spritesheet_5.png)
- 用途、操作与验收：睡眠源图或帧表5。贴图或睡眠帧，选中查看 Inspector 预览和切片。
- 状态：已登记，未单项验证。需按用途复核。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 睡眠源图或帧表6 · spritesheet_6（TextAsset）

- 路径 [Assets/DesktopPet/Art/SleepSource/spritesheet_6.json](../Assets/DesktopPet/Art/SleepSource/spritesheet_6.json)
- 用途、操作与验收：睡眠源图或帧表6。配置或帧坐标，双击核对字段与对应资源。
- 状态：已登记，未单项验证。需按用途复核。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 睡眠源图或帧表6 · spritesheet_6（Texture2D）

- 路径 [Assets/DesktopPet/Art/SleepSource/spritesheet_6.png](../Assets/DesktopPet/Art/SleepSource/spritesheet_6.png)
- 用途、操作与验收：睡眠源图或帧表6。贴图或睡眠帧，选中查看 Inspector 预览和切片。
- 状态：已登记，未单项验证。需按用途复核。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 睡眠源图或帧表7 · spritesheet_7（TextAsset）

- 路径 [Assets/DesktopPet/Art/SleepSource/spritesheet_7.json](../Assets/DesktopPet/Art/SleepSource/spritesheet_7.json)
- 用途、操作与验收：睡眠源图或帧表7。配置或帧坐标，双击核对字段与对应资源。
- 状态：已登记，未单项验证。需按用途复核。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 睡眠源图或帧表7 · spritesheet_7（Texture2D）

- 路径 [Assets/DesktopPet/Art/SleepSource/spritesheet_7.png](../Assets/DesktopPet/Art/SleepSource/spritesheet_7.png)
- 用途、操作与验收：睡眠源图或帧表7。贴图或睡眠帧，选中查看 Inspector 预览和切片。
- 状态：已登记，未单项验证。需按用途复核。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 五官遮罩 · Features（Texture2D）

- 路径 [Assets/DesktopPet/Art/Textures/Features.png](../Assets/DesktopPet/Art/Textures/Features.png)
- 用途、操作与验收：五官遮罩。贴图或睡眠帧，选中查看 Inspector 预览和切片。
- 状态：已登记，未单项验证。需按用途复核。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 香芋猫 · Lilac（PetAppearance）

- 路径 [Assets/DesktopPet/Configs/Appearances/Lilac.asset](../Assets/DesktopPet/Configs/Appearances/Lilac.asset)
- 用途、操作与验收：香芋猫。配置，选中看 Inspector 引用和数值。
- 状态：已登记，未单项验证。需按用途复核。修改方式：可编辑，优先复制修改。
- 直接依赖：Assets/DesktopPet/Scripts/Presentation/PetAppearance.cs

### 薄荷猫 · Mint（PetAppearance）

- 路径 [Assets/DesktopPet/Configs/Appearances/Mint.asset](../Assets/DesktopPet/Configs/Appearances/Mint.asset)
- 用途、操作与验收：薄荷猫。配置，选中看 Inspector 引用和数值。
- 状态：已登记，未单项验证。需按用途复核。修改方式：可编辑，优先复制修改。
- 直接依赖：Assets/DesktopPet/Scripts/Presentation/PetAppearance.cs

### 默认曲线猫 · Momo（PetAppearance）

- 路径 [Assets/DesktopPet/Configs/Appearances/Momo.asset](../Assets/DesktopPet/Configs/Appearances/Momo.asset)
- 用途、操作与验收：默认曲线猫。配置，选中看 Inspector 引用和数值。
- 状态：已登记，未单项验证。需按用途复核。修改方式：可编辑，优先复制修改。
- 直接依赖：Assets/DesktopPet/Scripts/Presentation/PetAppearance.cs

### 默认捏脸数据 · Default（TextAsset）

- 路径 [Assets/DesktopPet/Configs/Default.json](../Assets/DesktopPet/Configs/Default.json)
- 用途、操作与验收：默认捏脸数据。配置或帧坐标，双击核对字段与对应资源。
- 状态：已登记，未单项验证。需按用途复核。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 数位板与压感笔 · DrawingTablet（GameObject）

- 路径 [Assets/DesktopPet/Prefabs/Devices/DrawingTablet.prefab](../Assets/DesktopPet/Prefabs/Devices/DrawingTablet.prefab)
- 用途、操作与验收：数位板与压感笔。装配实例，拖到 Hierarchy，Play 核对引用。
- 状态：已导入，见验收截图。全组合贴合待复核。修改方式：可编辑，优先复制修改。
- 直接依赖：Assets/DesktopPet/Art/Models/Devices/DrawingTablet.fbx
- 实测：全层级 3396 顶点 / 1876 三角形 / 6 材质 / 0 蒙皮骨 / 0 形变通道 / 缺材质 0。可动件 Stylus、Shortcut、Tip、Grip

### 入耳耳机与盒 · Earbuds（GameObject）

- 路径 [Assets/DesktopPet/Prefabs/Devices/Earbuds.prefab](../Assets/DesktopPet/Prefabs/Devices/Earbuds.prefab)
- 用途、操作与验收：入耳耳机与盒。装配实例，拖到 Hierarchy，Play 核对引用。
- 状态：已导入，见验收截图。全组合贴合待复核。修改方式：可编辑，优先复制修改。
- 直接依赖：Assets/DesktopPet/Art/Models/Devices/Earbuds.fbx
- 实测：全层级 5988 顶点 / 3268 三角形 / 4 材质 / 0 蒙皮骨 / 0 形变通道 / 缺材质 0。可动件 LidHinge、Bud_Left/Right

### 游戏手柄 · Gamepad（GameObject）

- 路径 [Assets/DesktopPet/Prefabs/Devices/Gamepad.prefab](../Assets/DesktopPet/Prefabs/Devices/Gamepad.prefab)
- 用途、操作与验收：游戏手柄。装配实例，拖到 Hierarchy，Play 核对引用。
- 状态：已导入，见验收截图。全组合贴合待复核。修改方式：可编辑，优先复制修改。
- 直接依赖：Assets/DesktopPet/Art/Models/Devices/Gamepad.fbx
- 实测：全层级 3634 顶点 / 2032 三角形 / 5 材质 / 0 蒙皮骨 / 0 形变通道 / 缺材质 0。可动件 Stick、DPad、Button、Shoulder、Menu

### 头戴耳机 · Headphones（GameObject）

- 路径 [Assets/DesktopPet/Prefabs/Devices/Headphones.prefab](../Assets/DesktopPet/Prefabs/Devices/Headphones.prefab)
- 用途、操作与验收：头戴耳机。装配实例，拖到 Hierarchy，Play 核对引用。
- 状态：已导入，见验收截图。全组合贴合待复核。修改方式：可编辑，优先复制修改。
- 直接依赖：Assets/DesktopPet/Art/Models/Devices/Headphones.fbx
- 实测：全层级 5408 顶点 / 3000 三角形 / 4 材质 / 0 蒙皮骨 / 0 形变通道 / 缺材质 0。可动件 Headband、Hinge、CupPivot、Cushion

### 键盘 · Keyboard（GameObject）

- 路径 [Assets/DesktopPet/Prefabs/Devices/Keyboard.prefab](../Assets/DesktopPet/Prefabs/Devices/Keyboard.prefab)
- 用途、操作与验收：键盘。装配实例，拖到 Hierarchy，Play 核对引用。
- 状态：已导入，见验收截图。全组合贴合待复核。修改方式：可编辑，优先复制修改。
- 直接依赖：Assets/DesktopPet/Art/Models/Devices/Keyboard.fbx
- 实测：全层级 6832 顶点 / 3740 三角形 / 4 材质 / 0 蒙皮骨 / 0 形变通道 / 缺材质 0。可动件 34 键，Space 和 Key 行列

### 鼠标 · Mouse（GameObject）

- 路径 [Assets/DesktopPet/Prefabs/Devices/Mouse.prefab](../Assets/DesktopPet/Prefabs/Devices/Mouse.prefab)
- 用途、操作与验收：鼠标。装配实例，拖到 Hierarchy，Play 核对引用。
- 状态：已导入，见验收截图。全组合贴合待复核。修改方式：可编辑，优先复制修改。
- 直接依赖：Assets/DesktopPet/Art/Models/Devices/Mouse.fbx
- 实测：全层级 1390 顶点 / 756 三角形 / 3 材质 / 0 蒙皮骨 / 0 形变通道 / 缺材质 0。可动件 Click_Left/Right、ScrollWheel

### 养成主程序 · PetApp（GameObject）

- 路径 [Assets/DesktopPet/Prefabs/PetApp.prefab](../Assets/DesktopPet/Prefabs/PetApp.prefab)
- 用途、操作与验收：养成主程序。装配实例，拖到 Hierarchy，Play 核对引用。
- 状态：已登记，未单项验证。运行时生成角色，零静态网格属预期。修改方式：可编辑，优先复制修改。
- 直接依赖：Assets/DesktopPet/Resources/GrowthConfig.asset、Assets/DesktopPet/Scripts/UI/PetApp.cs
- 实测：全层级 0 顶点 / 0 三角形 / 0 材质 / 0 蒙皮骨 / 0 形变通道 / 缺材质 0

### 奶油星 · Vanilla（GameObject）

- 路径 [Assets/DesktopPet/Prefabs/Vanilla.prefab](../Assets/DesktopPet/Prefabs/Vanilla.prefab)
- 用途、操作与验收：奶油星。装配实例，拖到 Hierarchy，Play 核对引用。
- 状态：已导入，见验收截图。全组合贴合待复核。修改方式：可编辑，优先复制修改。
- 直接依赖：Assets/DesktopPet/Art/Materials/Vanilla.mat、Assets/DesktopPet/Art/Materials/Plum.mat、Assets/DesktopPet/Art/Materials/Apricot.mat、Assets/DesktopPet/Art/Materials/Peach.mat、Assets/DesktopPet/Art/Materials/Honey.mat、Assets/DesktopPet/Art/Models/Vanilla.fbx、Assets/DesktopPet/Art/Materials/Cocoa.mat、Assets/DesktopPet/Art/Materials/Lagoon.mat、Assets/DesktopPet/Art/Materials/Leather.mat、Assets/DesktopPet/Art/Textures/Features.png、Assets/DesktopPet/Art/Materials/Coral.mat、Assets/DesktopPet/Art/Materials/Ivory.mat、Assets/DesktopPet/Scripts/PetPreview.cs、Assets/DesktopPet/Animations/Pet.controller
- 实测：全层级 17801 顶点 / 9494 三角形 / 10 材质 / 11 蒙皮骨 / 588 形变通道 / 缺材质 0。可动件 11 骨，左右耳手脚、头、躯干、尾、呆毛

### 养成配置 · GrowthConfig（GrowthConfig）

- 路径 [Assets/DesktopPet/Resources/GrowthConfig.asset](../Assets/DesktopPet/Resources/GrowthConfig.asset)
- 用途、操作与验收：养成配置。配置，选中看 Inspector 引用和数值。
- 状态：已登记，未单项验证。需按用途复核。修改方式：可编辑，优先复制修改。
- 直接依赖：Assets/DesktopPet/Scripts/Data/GrowthConfig.cs

### 睡眠运行图1 · spritesheet_1（Texture2D）

- 路径 [Assets/DesktopPet/Resources/Sleep/spritesheet_1.png](../Assets/DesktopPet/Resources/Sleep/spritesheet_1.png)
- 用途、操作与验收：睡眠运行图1。贴图或睡眠帧，选中查看 Inspector 预览和切片。
- 状态：已登记，未单项验证。需按用途复核。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 睡眠运行图2 · spritesheet_2（Texture2D）

- 路径 [Assets/DesktopPet/Resources/Sleep/spritesheet_2.png](../Assets/DesktopPet/Resources/Sleep/spritesheet_2.png)
- 用途、操作与验收：睡眠运行图2。贴图或睡眠帧，选中查看 Inspector 预览和切片。
- 状态：已登记，未单项验证。需按用途复核。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 睡眠运行图3 · spritesheet_3（Texture2D）

- 路径 [Assets/DesktopPet/Resources/Sleep/spritesheet_3.png](../Assets/DesktopPet/Resources/Sleep/spritesheet_3.png)
- 用途、操作与验收：睡眠运行图3。贴图或睡眠帧，选中查看 Inspector 预览和切片。
- 状态：已登记，未单项验证。需按用途复核。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 睡眠运行图4 · spritesheet_4（Texture2D）

- 路径 [Assets/DesktopPet/Resources/Sleep/spritesheet_4.png](../Assets/DesktopPet/Resources/Sleep/spritesheet_4.png)
- 用途、操作与验收：睡眠运行图4。贴图或睡眠帧，选中查看 Inspector 预览和切片。
- 状态：已登记，未单项验证。需按用途复核。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 睡眠运行图5 · spritesheet_5（Texture2D）

- 路径 [Assets/DesktopPet/Resources/Sleep/spritesheet_5.png](../Assets/DesktopPet/Resources/Sleep/spritesheet_5.png)
- 用途、操作与验收：睡眠运行图5。贴图或睡眠帧，选中查看 Inspector 预览和切片。
- 状态：已登记，未单项验证。需按用途复核。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 睡眠运行图6 · spritesheet_6（Texture2D）

- 路径 [Assets/DesktopPet/Resources/Sleep/spritesheet_6.png](../Assets/DesktopPet/Resources/Sleep/spritesheet_6.png)
- 用途、操作与验收：睡眠运行图6。贴图或睡眠帧，选中查看 Inspector 预览和切片。
- 状态：已登记，未单项验证。需按用途复核。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 睡眠运行图7 · spritesheet_7（Texture2D）

- 路径 [Assets/DesktopPet/Resources/Sleep/spritesheet_7.png](../Assets/DesktopPet/Resources/Sleep/spritesheet_7.png)
- 用途、操作与验收：睡眠运行图7。贴图或睡眠帧，选中查看 Inspector 预览和切片。
- 状态：已登记，未单项验证。需按用途复核。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 角色验收室 · 01_CharacterLab（SceneAsset）

- 路径 [Assets/DesktopPet/Scenes/01_CharacterLab.unity](../Assets/DesktopPet/Scenes/01_CharacterLab.unity)
- 用途、操作与验收：角色验收室。双击打开，Play 查看层级、画面和 Console。
- 状态：通过场景启动检查。未覆盖全部交互。修改方式：可编辑，优先复制修改。
- 直接依赖：Assets/DesktopPet/Scripts/PetPreview.cs、Assets/DesktopPet/Scripts/Labs/InspectionLab.cs、Assets/DesktopPet/Animations/Walk.anim、Assets/DesktopPet/Animations/Idle.anim、Assets/DesktopPet/Prefabs/Vanilla.prefab、Assets/DesktopPet/Animations/Wave.anim

### 道具验收室 · 02_PropLab（SceneAsset）

- 路径 [Assets/DesktopPet/Scenes/02_PropLab.unity](../Assets/DesktopPet/Scenes/02_PropLab.unity)
- 用途、操作与验收：道具验收室。双击打开，Play 查看层级、画面和 Console。
- 状态：通过场景启动检查。未覆盖全部交互。修改方式：可编辑，优先复制修改。
- 直接依赖：Assets/DesktopPet/Prefabs/Devices/Headphones.prefab、Assets/DesktopPet/Art/Materials/Devices/Macaron_Oat.mat、Assets/DesktopPet/Prefabs/Devices/Mouse.prefab、Assets/DesktopPet/Art/Materials/Devices/Macaron_Cocoa.mat、Assets/DesktopPet/Art/Materials/Devices/Macaron_Peach.mat、Assets/DesktopPet/Art/Materials/Devices/Macaron_Sage.mat、Assets/DesktopPet/Art/Materials/Devices/Macaron_Gray.mat、Assets/DesktopPet/Prefabs/Devices/Earbuds.prefab、Assets/DesktopPet/Art/Materials/Devices/Macaron_Cream.mat、Assets/DesktopPet/Prefabs/Devices/DrawingTablet.prefab、Assets/DesktopPet/Scripts/Labs/InspectionLab.cs、Assets/DesktopPet/Art/Materials/Devices/Macaron_Mist.mat、Assets/DesktopPet/Animations/Walk.anim、Assets/DesktopPet/Art/Materials/Devices/Macaron_Taro.mat、Assets/DesktopPet/Animations/Idle.anim、Assets/DesktopPet/Prefabs/Devices/Gamepad.prefab、Assets/DesktopPet/Prefabs/Devices/Keyboard.prefab、Assets/DesktopPet/Animations/Wave.anim、Assets/DesktopPet/Art/Materials/Devices/Macaron_Butter.mat

### 动画实验室 · 03_AnimationLab（SceneAsset）

- 路径 [Assets/DesktopPet/Scenes/03_AnimationLab.unity](../Assets/DesktopPet/Scenes/03_AnimationLab.unity)
- 用途、操作与验收：动画实验室。双击打开，Play 查看层级、画面和 Console。
- 状态：通过场景启动检查。未覆盖全部交互。修改方式：可编辑，优先复制修改。
- 直接依赖：Assets/DesktopPet/Scripts/PetPreview.cs、Assets/DesktopPet/Scripts/Labs/InspectionLab.cs、Assets/DesktopPet/Animations/Walk.anim、Assets/DesktopPet/Animations/Idle.anim、Assets/DesktopPet/Prefabs/Vanilla.prefab、Assets/DesktopPet/Animations/Wave.anim

### 交互试配 · 04_InteractionLab（SceneAsset）

- 路径 [Assets/DesktopPet/Scenes/04_InteractionLab.unity](../Assets/DesktopPet/Scenes/04_InteractionLab.unity)
- 用途、操作与验收：交互试配。双击打开，Play 查看层级、画面和 Console。
- 状态：部分完成。单骨对准，目标可能超出臂长。修改方式：可编辑，优先复制修改。
- 直接依赖：Assets/DesktopPet/Prefabs/Devices/Headphones.prefab、Assets/DesktopPet/Art/Materials/Devices/Macaron_Oat.mat、Assets/DesktopPet/Prefabs/Devices/Mouse.prefab、Assets/DesktopPet/Art/Materials/Devices/Macaron_Cocoa.mat、Assets/DesktopPet/Art/Materials/Devices/Macaron_Peach.mat、Assets/DesktopPet/Art/Materials/Devices/Macaron_Sage.mat、Assets/DesktopPet/Art/Materials/Devices/Macaron_Gray.mat、Assets/DesktopPet/Prefabs/Devices/Earbuds.prefab、Assets/DesktopPet/Art/Materials/Devices/Macaron_Cream.mat、Assets/DesktopPet/Prefabs/Devices/DrawingTablet.prefab、Assets/DesktopPet/Scripts/PetPreview.cs、Assets/DesktopPet/Scripts/Labs/InspectionLab.cs、Assets/DesktopPet/Art/Materials/Devices/Macaron_Mist.mat、Assets/DesktopPet/Animations/Walk.anim、Assets/DesktopPet/Art/Materials/Devices/Macaron_Taro.mat、Assets/DesktopPet/Animations/Idle.anim、Assets/DesktopPet/Prefabs/Devices/Gamepad.prefab、Assets/DesktopPet/Prefabs/Vanilla.prefab、Assets/DesktopPet/Prefabs/Devices/Keyboard.prefab、Assets/DesktopPet/Animations/Wave.anim、Assets/DesktopPet/Art/Materials/Devices/Macaron_Butter.mat

### 桌宠主场景 · DesktopPet（SceneAsset）

- 路径 [Assets/DesktopPet/Scenes/DesktopPet.unity](../Assets/DesktopPet/Scenes/DesktopPet.unity)
- 用途、操作与验收：桌宠主场景。双击打开，Play 查看层级、画面和 Console。
- 状态：通过场景启动检查。未覆盖全部交互。修改方式：可编辑，优先复制修改。
- 直接依赖：Assets/DesktopPet/Resources/GrowthConfig.asset、Assets/DesktopPet/Scripts/UI/PetApp.cs

### 曲线猫预览 · GhostCatPreview（SceneAsset）

- 路径 [Assets/DesktopPet/Scenes/GhostCatPreview.unity](../Assets/DesktopPet/Scenes/GhostCatPreview.unity)
- 用途、操作与验收：曲线猫预览。双击打开，Play 查看层级、画面和 Console。
- 状态：通过场景启动检查。未覆盖全部交互。修改方式：可编辑，优先复制修改。
- 直接依赖：Assets/DesktopPet/Art/Materials/Apricot.mat、Assets/DesktopPet/Art/Models/Vanilla.fbx、Assets/DesktopPet/Art/Materials/Cocoa.mat、Assets/DesktopPet/Art/Materials/GhostFlat.mat、Assets/DesktopPet/Configs/Appearances/Momo.asset、Assets/DesktopPet/Scripts/Presentation/GhostCatPreview.cs

### 捏脸预览 · Preview（SceneAsset）

- 路径 [Assets/DesktopPet/Scenes/Preview.unity](../Assets/DesktopPet/Scenes/Preview.unity)
- 用途、操作与验收：捏脸预览。双击打开，Play 查看层级、画面和 Console。
- 状态：通过场景启动检查。未覆盖全部交互。修改方式：可编辑，优先复制修改。
- 直接依赖：Assets/DesktopPet/Prefabs/Vanilla.prefab

### 好友接口 · Friends（MonoScript）

- 路径 [Assets/DesktopPet/Scripts/Core/Friends.cs](../Assets/DesktopPet/Scripts/Core/Friends.cs)
- 用途、操作与验收：好友接口。实现对应职责，双击读源码，Editor 与测试脚本无需挂载；看 Console 和对应入口。
- 状态：编译通过。编译不证明逻辑覆盖。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 养成模拟 · PetModel（MonoScript）

- 路径 [Assets/DesktopPet/Scripts/Core/PetModel.cs](../Assets/DesktopPet/Scripts/Core/PetModel.cs)
- 用途、操作与验收：养成模拟。实现对应职责，双击读源码，Editor 与测试脚本无需挂载；看 Console 和对应入口。
- 状态：编译通过。编译不证明逻辑覆盖。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 成长参数 · GrowthConfig（MonoScript）

- 路径 [Assets/DesktopPet/Scripts/Data/GrowthConfig.cs](../Assets/DesktopPet/Scripts/Data/GrowthConfig.cs)
- 用途、操作与验收：成长参数。实现对应职责，双击读源码，Editor 与测试脚本无需挂载；看 Console 和对应入口。
- 状态：编译通过。编译不证明逻辑覆盖。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 存档 · SaveStore（MonoScript）

- 路径 [Assets/DesktopPet/Scripts/Data/SaveStore.cs](../Assets/DesktopPet/Scripts/Data/SaveStore.cs)
- 用途、操作与验收：存档。实现对应职责，双击读源码，Editor 与测试脚本无需挂载；看 Console 和对应入口。
- 状态：编译通过。编译不证明逻辑覆盖。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 程序集 DesktopPet.Runtime · DesktopPet.Runtime（AssemblyDefinitionAsset）

- 路径 [Assets/DesktopPet/Scripts/DesktopPet.Runtime.asmdef](../Assets/DesktopPet/Scripts/DesktopPet.Runtime.asmdef)
- 用途、操作与验收：程序集 DesktopPet.Runtime。限定程序集，Inspector 核对平台和引用。
- 状态：已登记，未单项验证。需按用途复核。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 资产浏览器 · AssetBrowser（MonoScript）

- 路径 [Assets/DesktopPet/Scripts/Editor/AssetBrowser.cs](../Assets/DesktopPet/Scripts/Editor/AssetBrowser.cs)
- 用途、操作与验收：资产浏览器。实现对应职责，双击读源码，Editor 与测试脚本无需挂载；看 Console 和对应入口。
- 状态：编译通过。编译不证明逻辑覆盖。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 角色导入 · BuildPreview（MonoScript）

- 路径 [Assets/DesktopPet/Scripts/Editor/BuildPreview.cs](../Assets/DesktopPet/Scripts/Editor/BuildPreview.cs)
- 用途、操作与验收：角色导入。实现对应职责，双击读源码，Editor 与测试脚本无需挂载；看 Console 和对应入口。
- 状态：编译通过。编译不证明逻辑覆盖。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 程序集 DesktopPet.Editor · DesktopPet.Editor（AssemblyDefinitionAsset）

- 路径 [Assets/DesktopPet/Scripts/Editor/DesktopPet.Editor.asmdef](../Assets/DesktopPet/Scripts/Editor/DesktopPet.Editor.asmdef)
- 用途、操作与验收：程序集 DesktopPet.Editor。限定程序集，Inspector 核对平台和引用。
- 状态：已登记，未单项验证。需按用途复核。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 道具导入 · DeviceImport（MonoScript）

- 路径 [Assets/DesktopPet/Scripts/Editor/DeviceImport.cs](../Assets/DesktopPet/Scripts/Editor/DeviceImport.cs)
- 用途、操作与验收：道具导入。实现对应职责，双击读源码，Editor 与测试脚本无需挂载；看 Console 和对应入口。
- 状态：编译通过。编译不证明逻辑覆盖。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 曲线猫截图 · GhostCatPreviewCapture（MonoScript）

- 路径 [Assets/DesktopPet/Scripts/Editor/GhostCatPreviewCapture.cs](../Assets/DesktopPet/Scripts/Editor/GhostCatPreviewCapture.cs)
- 用途、操作与验收：曲线猫截图。实现对应职责，双击读源码，Editor 与测试脚本无需挂载；看 Console 和对应入口。
- 状态：编译通过。编译不证明逻辑覆盖。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 曲线编辑器 · GhostCatShapeEditor（MonoScript）

- 路径 [Assets/DesktopPet/Scripts/Editor/GhostCatShapeEditor.cs](../Assets/DesktopPet/Scripts/Editor/GhostCatShapeEditor.cs)
- 用途、操作与验收：曲线编辑器。实现对应职责，双击读源码，Editor 与测试脚本无需挂载；看 Console 和对应入口。
- 状态：编译通过。编译不证明逻辑覆盖。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 场景回归 · LabReview（MonoScript）

- 路径 [Assets/DesktopPet/Scripts/Editor/LabReview.cs](../Assets/DesktopPet/Scripts/Editor/LabReview.cs)
- 用途、操作与验收：场景回归。实现对应职责，双击读源码，Editor 与测试脚本无需挂载；看 Console 和对应入口。
- 状态：编译通过。编译不证明逻辑覆盖。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 旧预览菜单 · PetPreviewMenu（MonoScript）

- 路径 [Assets/DesktopPet/Scripts/Editor/PetPreviewMenu.cs](../Assets/DesktopPet/Scripts/Editor/PetPreviewMenu.cs)
- 用途、操作与验收：旧预览菜单。实现对应职责，双击读源码，Editor 与测试脚本无需挂载；看 Console 和对应入口。
- 状态：编译通过。编译不证明逻辑覆盖。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 动作回归 · PlayReview（MonoScript）

- 路径 [Assets/DesktopPet/Scripts/Editor/PlayReview.cs](../Assets/DesktopPet/Scripts/Editor/PlayReview.cs)
- 用途、操作与验收：动作回归。实现对应职责，双击读源码，Editor 与测试脚本无需挂载；看 Console 和对应入口。
- 状态：编译通过。编译不证明逻辑覆盖。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 外观截图 · PreviewProof（MonoScript）

- 路径 [Assets/DesktopPet/Scripts/Editor/PreviewProof.cs](../Assets/DesktopPet/Scripts/Editor/PreviewProof.cs)
- 用途、操作与验收：外观截图。实现对应职责，双击读源码，Editor 与测试脚本无需挂载；看 Console 和对应入口。
- 状态：编译通过。编译不证明逻辑覆盖。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 原型构建 · PrototypeBuilder（MonoScript）

- 路径 [Assets/DesktopPet/Scripts/Editor/PrototypeBuilder.cs](../Assets/DesktopPet/Scripts/Editor/PrototypeBuilder.cs)
- 用途、操作与验收：原型构建。实现对应职责，双击读源码，Editor 与测试脚本无需挂载；看 Console 和对应入口。
- 状态：编译通过。编译不证明逻辑覆盖。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 睡眠帧导入 · SleepSpriteImporter（MonoScript）

- 路径 [Assets/DesktopPet/Scripts/Editor/SleepSpriteImporter.cs](../Assets/DesktopPet/Scripts/Editor/SleepSpriteImporter.cs)
- 用途、操作与验收：睡眠帧导入。实现对应职责，双击读源码，Editor 与测试脚本无需挂载；看 Console 和对应入口。
- 状态：编译通过。编译不证明逻辑覆盖。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 验收室控制 · InspectionLab（MonoScript）

- 路径 [Assets/DesktopPet/Scripts/Labs/InspectionLab.cs](../Assets/DesktopPet/Scripts/Labs/InspectionLab.cs)
- 用途、操作与验收：验收室控制。实现对应职责，双击读源码，Editor 与测试脚本无需挂载；看 Console 和对应入口。
- 状态：编译通过。编译不证明逻辑覆盖。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 打字计分 · TypingSession（MonoScript）

- 路径 [Assets/DesktopPet/Scripts/Mobile/TypingSession.cs](../Assets/DesktopPet/Scripts/Mobile/TypingSession.cs)
- 用途、操作与验收：打字计分。实现对应职责，双击读源码，Editor 与测试脚本无需挂载；看 Console 和对应入口。
- 状态：编译通过。编译不证明逻辑覆盖。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 外观与色板 · PetLook（MonoScript）

- 路径 [Assets/DesktopPet/Scripts/PetLook.cs](../Assets/DesktopPet/Scripts/PetLook.cs)
- 用途、操作与验收：外观与色板。实现对应职责，双击读源码，Editor 与测试脚本无需挂载；看 Console 和对应入口。
- 状态：编译通过。编译不证明逻辑覆盖。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 捏脸面板 · PetPreview（MonoScript）

- 路径 [Assets/DesktopPet/Scripts/PetPreview.cs](../Assets/DesktopPet/Scripts/PetPreview.cs)
- 用途、操作与验收：捏脸面板。实现对应职责，双击读源码，Editor 与测试脚本无需挂载；看 Console 和对应入口。
- 状态：编译通过。编译不证明逻辑覆盖。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 形状数据 · AppearanceData（MonoScript）

- 路径 [Assets/DesktopPet/Scripts/Presentation/AppearanceData.cs](../Assets/DesktopPet/Scripts/Presentation/AppearanceData.cs)
- 用途、操作与验收：形状数据。实现对应职责，双击读源码，Editor 与测试脚本无需挂载；看 Console 和对应入口。
- 状态：编译通过。编译不证明逻辑覆盖。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 程序化几何 · GhostCatGeometry（MonoScript）

- 路径 [Assets/DesktopPet/Scripts/Presentation/GhostCatGeometry.cs](../Assets/DesktopPet/Scripts/Presentation/GhostCatGeometry.cs)
- 用途、操作与验收：程序化几何。实现对应职责，双击读源码，Editor 与测试脚本无需挂载；看 Console 和对应入口。
- 状态：编译通过。编译不证明逻辑覆盖。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 曲线猫预览 · GhostCatPreview（MonoScript）

- 路径 [Assets/DesktopPet/Scripts/Presentation/GhostCatPreview.cs](../Assets/DesktopPet/Scripts/Presentation/GhostCatPreview.cs)
- 用途、操作与验收：曲线猫预览。实现对应职责，双击读源码，Editor 与测试脚本无需挂载；看 Console 和对应入口。
- 状态：编译通过。编译不证明逻辑覆盖。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 宠物外观 · PetAppearance（MonoScript）

- 路径 [Assets/DesktopPet/Scripts/Presentation/PetAppearance.cs](../Assets/DesktopPet/Scripts/Presentation/PetAppearance.cs)
- 用途、操作与验收：宠物外观。实现对应职责，双击读源码，Editor 与测试脚本无需挂载；看 Console 和对应入口。
- 状态：编译通过。编译不证明逻辑覆盖。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 轮廓曲线 · ShapeCurve（MonoScript）

- 路径 [Assets/DesktopPet/Scripts/Presentation/ShapeCurve.cs](../Assets/DesktopPet/Scripts/Presentation/ShapeCurve.cs)
- 用途、操作与验收：轮廓曲线。实现对应职责，双击读源码，Editor 与测试脚本无需挂载；看 Console 和对应入口。
- 状态：编译通过。编译不证明逻辑覆盖。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 外观测试 · AppearanceTests（MonoScript）

- 路径 [Assets/DesktopPet/Scripts/Tests/EditMode/AppearanceTests.cs](../Assets/DesktopPet/Scripts/Tests/EditMode/AppearanceTests.cs)
- 用途、操作与验收：外观测试。实现对应职责，双击读源码，Editor 与测试脚本无需挂载；看 Console 和对应入口。
- 状态：编译通过。编译不证明逻辑覆盖。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 程序集 DesktopPet.Tests · DesktopPet.Tests（AssemblyDefinitionAsset）

- 路径 [Assets/DesktopPet/Scripts/Tests/EditMode/DesktopPet.Tests.asmdef](../Assets/DesktopPet/Scripts/Tests/EditMode/DesktopPet.Tests.asmdef)
- 用途、操作与验收：程序集 DesktopPet.Tests。限定程序集，Inspector 核对平台和引用。
- 状态：已登记，未单项验证。需按用途复核。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 模拟测试 · PetTests（MonoScript）

- 路径 [Assets/DesktopPet/Scripts/Tests/EditMode/PetTests.cs](../Assets/DesktopPet/Scripts/Tests/EditMode/PetTests.cs)
- 用途、操作与验收：模拟测试。实现对应职责，双击读源码，Editor 与测试脚本无需挂载；看 Console 和对应入口。
- 状态：编译通过。编译不证明逻辑覆盖。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 程序集 DesktopPet.PlayTests · DesktopPet.PlayTests（AssemblyDefinitionAsset）

- 路径 [Assets/DesktopPet/Scripts/Tests/PlayMode/DesktopPet.PlayTests.asmdef](../Assets/DesktopPet/Scripts/Tests/PlayMode/DesktopPet.PlayTests.asmdef)
- 用途、操作与验收：程序集 DesktopPet.PlayTests。限定程序集，Inspector 核对平台和引用。
- 状态：已登记，未单项验证。需按用途复核。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 运行测试 · RuntimeTests（MonoScript）

- 路径 [Assets/DesktopPet/Scripts/Tests/PlayMode/RuntimeTests.cs](../Assets/DesktopPet/Scripts/Tests/PlayMode/RuntimeTests.cs)
- 用途、操作与验收：运行测试。实现对应职责，双击读源码，Editor 与测试脚本无需挂载；看 Console 和对应入口。
- 状态：编译通过。编译不证明逻辑覆盖。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 主程序 · PetApp（MonoScript）

- 路径 [Assets/DesktopPet/Scripts/UI/PetApp.cs](../Assets/DesktopPet/Scripts/UI/PetApp.cs)
- 用途、操作与验收：主程序。实现对应职责，双击读源码，Editor 与测试脚本无需挂载；看 Console 和对应入口。
- 状态：编译通过。编译不证明逻辑覆盖。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 游戏面板 · PetInterface（MonoScript）

- 路径 [Assets/DesktopPet/Scripts/UI/PetInterface.cs](../Assets/DesktopPet/Scripts/UI/PetInterface.cs)
- 用途、操作与验收：游戏面板。实现对应职责，双击读源码，Editor 与测试脚本无需挂载；看 Console 和对应入口。
- 状态：编译通过。编译不证明逻辑覆盖。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 角色显示 · PetView（MonoScript）

- 路径 [Assets/DesktopPet/Scripts/UI/PetView.cs](../Assets/DesktopPet/Scripts/UI/PetView.cs)
- 用途、操作与验收：角色显示。实现对应职责，双击读源码，Editor 与测试脚本无需挂载；看 Console 和对应入口。
- 状态：编译通过。编译不证明逻辑覆盖。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 运行冒烟 · RuntimeSmoke（MonoScript）

- 路径 [Assets/DesktopPet/Scripts/UI/RuntimeSmoke.cs](../Assets/DesktopPet/Scripts/UI/RuntimeSmoke.cs)
- 用途、操作与验收：运行冒烟。实现对应职责，双击读源码，Editor 与测试脚本无需挂载；看 Console 和对应入口。
- 状态：编译通过。编译不证明逻辑覆盖。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 桌面窗口 · DesktopWindow（MonoScript）

- 路径 [Assets/DesktopPet/Scripts/Windows/DesktopWindow.cs](../Assets/DesktopPet/Scripts/Windows/DesktopWindow.cs)
- 用途、操作与验收：桌面窗口。实现对应职责，双击读源码，Editor 与测试脚本无需挂载；看 Console 和对应入口。
- 状态：编译通过。编译不证明逻辑覆盖。修改方式：可编辑，优先复制修改。
- 直接依赖：未报告外部资产引用

### 输入动作表 · InputSystem_Actions（InputActionAsset）

- 路径 [Assets/InputSystem_Actions.inputactions](../Assets/InputSystem_Actions.inputactions)
- 用途、操作与验收：输入动作表。输入映射，双击看绑定。
- 状态：已登记，未单项验证。需按用途复核。修改方式：可编辑，优先复制修改。
- 直接依赖：Packages/com.unity.inputsystem/InputSystem/Actions/InputActionAsset.cs、Packages/com.unity.inputsystem/InputSystem/Editor/AssetImporter/InputActionImporter.cs、Packages/com.unity.inputsystem/InputSystem/Actions/InputActionReference.cs

### 旧版测试场景 · PetTest（SceneAsset）

- 路径 [Assets/Scenes/PetTest.unity](../Assets/Scenes/PetTest.unity)
- 用途、操作与验收：旧版测试场景。双击打开，Play 查看层级、画面和 Console。
- 状态：通过场景启动检查。未覆盖全部交互。修改方式：可编辑，优先复制修改。
- 直接依赖：Packages/com.unity.render-pipelines.universal/Runtime/UniversalAdditionalCameraData.cs、Assets/DesktopPet/Art/Models/Vanilla.fbx、Packages/com.unity.render-pipelines.universal/Runtime/2D/Light2D.cs

### 二维光照模板 · Lit2DSceneTemplate（SceneTemplateAsset）

- 路径 [Assets/Settings/Lit2DSceneTemplate.scenetemplate](../Assets/Settings/Lit2DSceneTemplate.scenetemplate)
- 用途、操作与验收：二维光照模板。模板，File > New Scene 检查模板依赖。
- 状态：已登记，未单项验证。需按用途复核。修改方式：可编辑，优先复制修改。
- 直接依赖：Packages/com.unity.render-pipelines.universal/Editor/2D/Resources/InspectorIcons/PointLight.png、Assets/Settings/Scenes/URP2DSceneTemplate.unity

### 二维渲染器 · Renderer2D（Renderer2DData）

- 路径 [Assets/Settings/Renderer2D.asset](../Assets/Settings/Renderer2D.asset)
- 用途、操作与验收：二维渲染器。配置，选中看 Inspector 引用和数值。
- 状态：存在问题。探针调试资源有六个未解析 GUID，见 Validation/Labs/Changes.md。修改方式：可编辑，优先复制修改。
- 直接依赖：Packages/com.unity.render-pipelines.universal/Runtime/2D/Data/Textures/FalloffLookupTexture.png、Packages/com.unity.render-pipelines.universal/Shaders/Debug/ProbeVolumeSamplingDebugPositionNormal.compute、Packages/com.unity.render-pipelines.universal/Shaders/2D/Shadow2D-Projected.shader、Packages/com.unity.render-pipelines.universal/Shaders/Debug/HDRDebugView.shader、Packages/com.unity.render-pipelines.universal/Shaders/2D/Shadow2D-Shadow-Geometry.shader、Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Unlit-Default.mat、Packages/com.unity.render-pipelines.universal/Runtime/Materials/SpriteMask-Default.mat、Packages/com.unity.render-pipelines.universal/Shaders/2D/Light2D.shader、Packages/com.unity.render-pipelines.universal/Shaders/Utils/Sampling.shader、Packages/com.unity.render-pipelines.universal/Shaders/Debug/DebugReplacement.shader、Packages/com.unity.render-pipelines.universal/Shaders/2D/Shadow2D-Shadow-Sprite.shader、Packages/com.unity.render-pipelines.universal/Runtime/Data/PostProcessData.asset、Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Lit-Default.mat、Packages/com.unity.render-pipelines.universal/Shaders/2D/Shadow2D-Unshadow-Geometry.shader、Packages/com.unity.render-pipelines.universal/Shaders/Utils/FallbackError.shader、Packages/com.unity.render-pipelines.universal/Shaders/Utils/CoreBlitColorAndDepth.shader、Packages/com.unity.render-pipelines.universal/Runtime/2D/Renderer2DData.cs、Packages/com.unity.render-pipelines.universal/Shaders/Utils/CoreBlit.shader、Packages/com.unity.render-pipelines.universal/Shaders/Utils/BlitHDROverlay.shader、Packages/com.unity.render-pipelines.universal/Shaders/2D/Shadow2D-Unshadow-Sprite.shader

### 二维场景模板 · URP2DSceneTemplate（SceneAsset）

- 路径 [Assets/Settings/Scenes/URP2DSceneTemplate.unity](../Assets/Settings/Scenes/URP2DSceneTemplate.unity)
- 用途、操作与验收：二维场景模板。双击打开，Play 查看层级、画面和 Console。
- 状态：通过场景启动检查。未覆盖全部交互。修改方式：可编辑，优先复制修改。
- 直接依赖：Packages/com.unity.render-pipelines.universal/Runtime/UniversalAdditionalCameraData.cs、Packages/com.unity.render-pipelines.universal/Runtime/2D/Light2D.cs

### 通用渲染管线 · UniversalRP（UniversalRenderPipelineAsset）

- 路径 [Assets/Settings/UniversalRP.asset](../Assets/Settings/UniversalRP.asset)
- 用途、操作与验收：通用渲染管线。配置，选中看 Inspector 引用和数值。
- 状态：已登记，未单项验证。需按用途复核。修改方式：可编辑，优先复制修改。
- 直接依赖：Packages/com.unity.render-pipelines.universal/Textures/BlueNoise64/L/LDR_LLL1_0.png、Packages/com.unity.render-pipelines.universal/Runtime/Data/UniversalRenderPipelineAsset.cs、Assets/Settings/Renderer2D.asset、Packages/com.unity.render-pipelines.universal/Textures/BayerMatrix.png

### 通用管线全局设置 · UniversalRenderPipelineGlobalSettings（UniversalRenderPipelineGlobalSettings）

- 路径 [Assets/UniversalRenderPipelineGlobalSettings.asset](../Assets/UniversalRenderPipelineGlobalSettings.asset)
- 用途、操作与验收：通用管线全局设置。配置，选中看 Inspector 引用和数值。
- 状态：已登记，未单项验证。需按用途复核。修改方式：可编辑，优先复制修改。
- 直接依赖：Packages/com.unity.render-pipelines.core/Editor/Lighting/ProbeVolume/VoxelizeScene.shader、Packages/com.unity.render-pipelines.core/Editor/Lighting/ProbeVolume/RenderingLayerMask/TraceRenderingLayerMask.urtshader、Packages/com.unity.render-pipelines.universal/Shaders/Nature/SpeedTree7.shader、Packages/com.unity.render-pipelines.universal/Shaders/XR/XRMirrorView.shader、Packages/com.unity.render-pipelines.universal/Shaders/XR/XRMotionVector.shader、Packages/com.unity.render-pipelines.core/Runtime/RenderPipelineResources/GPUDriven/OcclusionCullingDebug.compute、Packages/com.unity.render-pipelines.universal/Shaders/Utils/CopyDepth.shader、Packages/com.unity.render-pipelines.universal/Shaders/Debug/HDRDebugView.shader、Packages/com.unity.render-pipelines.core/Runtime/RenderPipelineResources/GPUDriven/InstanceTransformUpdateKernels.compute、Packages/com.unity.render-pipelines.universal/Shaders/2D/Shadow2D-Shadow-Geometry.shader、Packages/com.unity.render-pipelines.core/Runtime/Debug/ProbeVolumeOffsetDebug.shader、Packages/com.unity.render-pipelines.core/Runtime/Debug/ProbeVolumeFragmentationDebug.shader、Packages/com.unity.render-pipelines.universal/Runtime/Materials/SpriteMask-Default.mat、Packages/com.unity.render-pipelines.universal/Shaders/Nature/SpeedTree9_URP.shadergraph、Packages/com.unity.render-pipelines.universal/Shaders/2D/Light2D.shader、Packages/com.unity.render-pipelines.universal/Shaders/Utils/Sampling.shader、Packages/com.unity.render-pipelines.core/Editor/Lighting/ProbeVolume/ProbeVolumeSubdivide.compute、Packages/com.unity.render-pipelines.core/Runtime/Lighting/ProbeVolume/ProbeVolumeUploadDataL2.compute、Packages/com.unity.render-pipelines.universal/Shaders/Nature/SpeedTree8_PBRLit.shadergraph、Packages/com.unity.render-pipelines.universal/Shaders/XR/XROcclusionMesh.shader、Packages/com.unity.render-pipelines.universal/Shaders/Utils/StencilDeferred.shader、Packages/com.unity.render-pipelines.universal/Shaders/Terrain/TerrainDetailLit.shader、Packages/com.unity.render-pipelines.core/Editor/Lighting/ProbeVolume/ProbeVolumeCellDilation.compute、Packages/com.unity.render-pipelines.core/Editor/Lighting/ProbeVolume/VirtualOffset/TraceVirtualOffset.urtshader、Packages/com.unity.render-pipelines.core/Shaders/CoreCopy.shader、Packages/com.unity.render-pipelines.universal/Shaders/Utils/FallbackError.shader、Packages/com.unity.render-pipelines.universal/Runtime/Materials/Decal.mat、Packages/com.unity.render-pipelines.universal/Shaders/Utils/CoreBlitColorAndDepth.shader、Packages/com.unity.render-pipelines.core/Runtime/Debug/ProbeVolumeSamplingDebug.shader、Packages/com.unity.render-pipelines.universal/Shaders/2D/Shadow2D-Unshadow-Sprite.shader、Packages/com.unity.render-pipelines.universal/Shaders/Utils/CoreBlit.shader、Packages/com.unity.render-pipelines.universal/Textures/BayerMatrix.png、Packages/com.unity.render-pipelines.core/Runtime/Debug/ProbeSamplingDebugMesh.fbx、Packages/com.unity.render-pipelines.universal/Runtime/2D/Data/Textures/FalloffLookupTexture.png、Packages/com.unity.render-pipelines.core/Runtime/RenderPipelineResources/GPUDriven/InstanceDataBufferUploadKernels.compute、Packages/com.unity.render-pipelines.core/Runtime/RenderPipelineResources/GPUDriven/OccluderDepthPyramidKernels.compute、Packages/com.unity.render-pipelines.core/Runtime/Debug/ProbeVolumeNumbersDisplayTex.png、Packages/com.unity.render-pipelines.core/Runtime/RenderPipelineResources/GPUDriven/InstanceWindDataUpdateKernels.compute、Packages/com.unity.render-pipelines.universal/Shaders/Debug/ProbeVolumeSamplingDebugPositionNormal.compute、Packages/com.unity.render-pipelines.universal/Shaders/AutodeskInteractive/AutodeskInteractiveTransparent.shadergraph、Packages/com.unity.render-pipelines.universal/Textures/BlueNoise64/L/LDR_LLL1_0.png、Packages/com.unity.render-pipelines.universal/Runtime/UniversalRenderPipelineGlobalSettings.cs、Packages/com.unity.render-pipelines.universal/Shaders/AutodeskInteractive/AutodeskInteractive.shadergraph、Packages/com.unity.render-pipelines.universal/Shaders/2D/Shadow2D-Projected.shader、Packages/com.unity.render-pipelines.universal/Shaders/Terrain/WavingGrassBillboard.shader、Packages/com.unity.render-pipelines.core/Runtime/Debug/ProbeVolumeDebug.shader、Packages/com.unity.render-pipelines.core/Runtime/STP/StpSetup.compute、Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Unlit-Default.mat、Packages/com.unity.render-pipelines.core/Runtime/RenderPipelineResources/GPUDriven/DebugOcclusionTest.shader、Packages/com.unity.render-pipelines.universal/Shaders/2D/Shadow2D-Shadow-Sprite.shader、Packages/com.unity.render-pipelines.universal/Textures/DebugFont.tga、Packages/com.unity.render-pipelines.universal/Shaders/Debug/DebugReplacement.shader、Packages/com.unity.render-pipelines.universal/Runtime/Materials/TerrainLit.mat、Packages/com.unity.render-pipelines.universal/Runtime/Materials/ParticlesUnlit.mat、Packages/com.unity.render-pipelines.core/Editor/Lighting/ProbeVolume/DynamicGI/DynamicGISkyOcclusion.urtshader、Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Lit-Default.mat、Assets/DefaultVolumeProfile.asset、Packages/com.unity.render-pipelines.universal/Runtime/Decal/DBuffer/DBufferClear.shader、Packages/com.unity.render-pipelines.core/Runtime/RenderPipelineResources/GPUDriven/InstanceOcclusionCullingKernels.compute、Packages/com.unity.render-pipelines.universal/Shaders/2D/Shadow2D-Unshadow-Geometry.shader、Packages/com.unity.render-pipelines.core/Runtime/RenderPipelineResources/GPUDriven/DebugOccluder.shader、Packages/com.unity.render-pipelines.core/Runtime/STP/StpPreTaa.compute、Packages/com.unity.render-pipelines.core/Runtime/STP/StpTaa.compute、Packages/com.unity.render-pipelines.universal/Shaders/AutodeskInteractive/AutodeskInteractiveMasked.shadergraph、Packages/com.unity.render-pipelines.universal/Shaders/CameraMotionVectors.shader、Packages/com.unity.render-pipelines.universal/Runtime/Materials/Lit.mat、Packages/com.unity.render-pipelines.universal/Shaders/Utils/BlitHDROverlay.shader、Packages/com.unity.render-pipelines.core/Runtime/RenderPipelineResources/GPUDriven/InstanceDataBufferCopyKernels.compute、Packages/com.unity.render-pipelines.core/Runtime/Lighting/ProbeVolume/ProbeVolumeUploadData.compute、Packages/com.unity.render-pipelines.universal/Shaders/Terrain/WavingGrass.shader、Packages/com.unity.render-pipelines.core/Runtime/Lighting/ProbeVolume/ProbeVolumeBlendStates.compute

## Blender 源文件与动作

### 恢复版奶油星 · Vanilla_Recovered

[ArtSource/Blender/Character/Vanilla_Recovered.blend](../ArtSource/Blender/Character/Vanilla_Recovered.blend) · 可编辑 Blender 工程 · 依赖 Blender 4.3.2。打开检查网格与挂点，Unity 中使用对应 FBX。由当前脚本恢复，非原始手改文件。Action Editor 中 Idle 2 秒、Walk 1 秒、Wave 1.5 秒，均为 Vanilla 循环动作，无道具依赖。

{'网格': 60, '顶点': 5041, '三角面': 9494, '材质': 10, '骨骼': 11, '形态键': 588, '动作': ['Idle', 'Walk', 'Wave']}。可动件 11 骨，左右耳手脚、头、躯干、尾、呆毛。

### 六件合集 · Collection

[ArtSource/Blender/Devices/Collection.blend](../ArtSource/Blender/Devices/Collection.blend) · 可编辑 Blender 工程 · 依赖 Blender 4.3.2。打开检查网格与挂点，Unity 中使用对应 FBX。已核对实模文件；合集为摆拍副本，单件修改后需重建合集。

{'网格': 120, '顶点': 7562, '三角面': 14672, '材质': 26, '骨骼': 0, '形态键': 0, '动作': []}。可动件 见六件独立文件。

### 数位板与压感笔 · DrawingTablet

[ArtSource/Blender/Devices/DrawingTablet.blend](../ArtSource/Blender/Devices/DrawingTablet.blend) · 可编辑 Blender 工程 · 依赖 Blender 4.3.2。打开检查网格与挂点，Unity 中使用对应 FBX。已核对实模文件；合集为摆拍副本，单件修改后需重建合集。

{'网格': 16, '顶点': 970, '三角面': 1876, '材质': 6, '骨骼': 0, '形态键': 0, '动作': []}。可动件 Stylus、Shortcut、Tip、Grip。

### 入耳耳机与盒 · Earbuds

[ArtSource/Blender/Devices/Earbuds.blend](../ArtSource/Blender/Devices/Earbuds.blend) · 可编辑 Blender 工程 · 依赖 Blender 4.3.2。打开检查网格与挂点，Unity 中使用对应 FBX。已核对实模文件；合集为摆拍副本，单件修改后需重建合集。

{'网格': 20, '顶点': 1664, '三角面': 3268, '材质': 4, '骨骼': 0, '形态键': 0, '动作': []}。可动件 LidHinge、Bud_Left/Right。

### 游戏手柄 · Gamepad

[ArtSource/Blender/Devices/Gamepad.blend](../ArtSource/Blender/Devices/Gamepad.blend) · 可编辑 Blender 工程 · 依赖 Blender 4.3.2。打开检查网格与挂点，Unity 中使用对应 FBX。已核对实模文件；合集为摆拍副本，单件修改后需重建合集。

{'网格': 17, '顶点': 1050, '三角面': 2032, '材质': 5, '骨骼': 0, '形态键': 0, '动作': []}。可动件 Stick、DPad、Button、Shoulder、Menu。

### 头戴耳机 · Headphones

[ArtSource/Blender/Devices/Headphones.blend](../ArtSource/Blender/Devices/Headphones.blend) · 可编辑 Blender 工程 · 依赖 Blender 4.3.2。打开检查网格与挂点，Unity 中使用对应 FBX。已核对实模文件；合集为摆拍副本，单件修改后需重建合集。

{'网格': 20, '顶点': 1536, '三角面': 3000, '材质': 4, '骨骼': 0, '形态键': 0, '动作': []}。可动件 Headband、Hinge、CupPivot、Cushion。

### 键盘 · Keyboard

[ArtSource/Blender/Devices/Keyboard.blend](../ArtSource/Blender/Devices/Keyboard.blend) · 可编辑 Blender 工程 · 依赖 Blender 4.3.2。打开检查网格与挂点，Unity 中使用对应 FBX。已核对实模文件；合集为摆拍副本，单件修改后需重建合集。

{'网格': 41, '顶点': 1952, '三角面': 3740, '材质': 4, '骨骼': 0, '形态键': 0, '动作': []}。可动件 34 键，Space 和 Key 行列。

### 鼠标 · Mouse

[ArtSource/Blender/Devices/Mouse.blend](../ArtSource/Blender/Devices/Mouse.blend) · 可编辑 Blender 工程 · 依赖 Blender 4.3.2。打开检查网格与挂点，Unity 中使用对应 FBX。已核对实模文件；合集为摆拍副本，单件修改后需重建合集。

{'网格': 6, '顶点': 390, '三角面': 756, '材质': 3, '骨骼': 0, '形态键': 0, '动作': []}。可动件 Click_Left/Right、ScrollWheel。

## 逐网格骨骼、形态键与工具

以下数据直接读取导入的 SkinnedMeshRenderer。形态键可在 Head、Body 等对象的 BlendShapes 调节，动作用 03 检查。每一行依次为网格、骨骼、形态键。

~~~
Acc_back_pack | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | BodyWidth,BodyDepth,BodyHeight,Belly
Acc_back_pack_flap | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | BodyWidth,BodyDepth,BodyHeight,Belly
Acc_back_wings_Ivory | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | BodyWidth,BodyDepth,BodyHeight,Belly
Acc_chest_star | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | BodyWidth,BodyDepth,BodyHeight,Belly
Acc_clip_barrette_Apricot | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | HeadWidth,HeadHeight,HeadDepth,Dome,Forehead,CheekWidth,CheekVolume,HeadRatio,BodyHeight
Acc_face_glasses_Leather | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | HeadWidth,HeadHeight,HeadDepth,Dome,Forehead,CheekWidth,CheekVolume,ChinWidth,ChinLength,HeadRatio,BodyHeight
Acc_hat_crown | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | HeadWidth,HeadHeight,HeadDepth,Dome,Forehead,CheekWidth,CheekVolume,HeadRatio,BodyHeight
Acc_hat_witch_Plum | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | HeadWidth,HeadHeight,HeadDepth,Dome,Forehead,CheekWidth,CheekVolume,HeadRatio,BodyHeight
Acc_hat_witch_ribbon | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | HeadWidth,HeadHeight,HeadDepth,Dome,Forehead,CheekWidth,CheekVolume,HeadRatio,BodyHeight
Acc_hat_wreath_Apricot | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | HeadWidth,HeadHeight,HeadDepth,Dome,Forehead,CheekWidth,CheekVolume,HeadRatio,BodyHeight
Acc_hat_wreath_Honey | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | HeadWidth,HeadHeight,HeadDepth,Dome,Forehead,CheekWidth,CheekVolume,HeadRatio,BodyHeight
Acc_hat_wreath_Ivory | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | HeadWidth,HeadHeight,HeadDepth,Dome,Forehead,CheekWidth,CheekVolume,HeadRatio,BodyHeight
Acc_neck_bell | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | BodyWidth,BodyDepth,BodyHeight,Belly
Acc_neck_bell_charm | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | BodyWidth,BodyDepth,BodyHeight,Belly
Acc_neck_bow_Coral | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | BodyWidth,BodyDepth,BodyHeight,Belly
Acc_neck_scarf_Lagoon | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | BodyWidth,BodyDepth,BodyHeight,Belly
Blush-1 | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | HeadWidth,HeadHeight,HeadDepth,CheekWidth,CheekVolume,ChinWidth,ChinLength,HeadRatio,BodyHeight
Blush1 | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | HeadWidth,HeadHeight,HeadDepth,CheekWidth,CheekVolume,ChinWidth,ChinLength,HeadRatio,BodyHeight
Body | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | BodyWidth,BodyDepth,BodyHeight,Belly
Ear_cat_L | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | HeadWidth,HeadHeight,HeadDepth,Dome,Forehead,CheekWidth,CheekVolume,HeadRatio,BodyHeight,ModuleSize,ModuleX,ModuleY,ModuleZ
Ear_cat_L_inner | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | HeadWidth,HeadHeight,HeadDepth,Dome,Forehead,CheekWidth,CheekVolume,HeadRatio,BodyHeight,ModuleSize,ModuleX,ModuleY,ModuleZ
Ear_cat_R | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | HeadWidth,HeadHeight,HeadDepth,Dome,Forehead,CheekWidth,CheekVolume,HeadRatio,BodyHeight,ModuleSize,ModuleX,ModuleY,ModuleZ
Ear_cat_R_inner | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | HeadWidth,HeadHeight,HeadDepth,Dome,Forehead,CheekWidth,CheekVolume,HeadRatio,BodyHeight,ModuleSize,ModuleX,ModuleY,ModuleZ
Ear_dog_L | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | HeadWidth,HeadHeight,HeadDepth,Dome,Forehead,CheekWidth,CheekVolume,ChinWidth,ChinLength,HeadRatio,BodyHeight,ModuleSize,ModuleX,ModuleY,ModuleZ
Ear_dog_L_inner | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | HeadWidth,HeadHeight,HeadDepth,Dome,Forehead,CheekWidth,CheekVolume,ChinWidth,ChinLength,HeadRatio,BodyHeight,ModuleSize,ModuleX,ModuleY,ModuleZ
Ear_dog_R | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | HeadWidth,HeadHeight,HeadDepth,Dome,Forehead,CheekWidth,CheekVolume,ChinWidth,ChinLength,HeadRatio,BodyHeight,ModuleSize,ModuleX,ModuleY,ModuleZ
Ear_dog_R_inner | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | HeadWidth,HeadHeight,HeadDepth,Dome,Forehead,CheekWidth,CheekVolume,ChinWidth,ChinLength,HeadRatio,BodyHeight,ModuleSize,ModuleX,ModuleY,ModuleZ
Ear_panda_L | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | HeadWidth,HeadHeight,HeadDepth,Dome,Forehead,CheekWidth,CheekVolume,HeadRatio,BodyHeight,ModuleSize,ModuleX,ModuleY,ModuleZ
Ear_panda_L_inner | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | HeadWidth,HeadHeight,HeadDepth,Dome,Forehead,CheekWidth,CheekVolume,HeadRatio,BodyHeight,ModuleSize,ModuleX,ModuleY,ModuleZ
Ear_panda_R | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | HeadWidth,HeadHeight,HeadDepth,Dome,Forehead,CheekWidth,CheekVolume,HeadRatio,BodyHeight,ModuleSize,ModuleX,ModuleY,ModuleZ
Ear_panda_R_inner | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | HeadWidth,HeadHeight,HeadDepth,Dome,Forehead,CheekWidth,CheekVolume,HeadRatio,BodyHeight,ModuleSize,ModuleX,ModuleY,ModuleZ
Ear_rabbit_L | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | HeadWidth,HeadHeight,HeadDepth,Dome,Forehead,CheekWidth,CheekVolume,HeadRatio,BodyHeight,ModuleSize,ModuleX,ModuleY,ModuleZ
Ear_rabbit_L_inner | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | HeadWidth,HeadHeight,HeadDepth,Dome,Forehead,CheekWidth,CheekVolume,HeadRatio,BodyHeight,ModuleSize,ModuleX,ModuleY,ModuleZ
Ear_rabbit_R | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | HeadWidth,HeadHeight,HeadDepth,Dome,Forehead,CheekWidth,CheekVolume,HeadRatio,BodyHeight,ModuleSize,ModuleX,ModuleY,ModuleZ
Ear_rabbit_R_inner | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | HeadWidth,HeadHeight,HeadDepth,Dome,Forehead,CheekWidth,CheekVolume,HeadRatio,BodyHeight,ModuleSize,ModuleX,ModuleY,ModuleZ
Eye-1 | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | HeadWidth,HeadHeight,HeadDepth,Dome,Forehead,CheekWidth,CheekVolume,ChinWidth,ChinLength,HeadRatio,BodyHeight
Eye1 | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | HeadWidth,HeadHeight,HeadDepth,Dome,Forehead,CheekWidth,CheekVolume,ChinWidth,ChinLength,HeadRatio,BodyHeight
Foot.L | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | BodyWidth,BodyDepth,BodyHeight,Belly,FootSize
Foot.R | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | BodyWidth,BodyDepth,BodyHeight,Belly,FootSize
Head | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | HeadWidth,HeadHeight,HeadDepth,Dome,Forehead,CheekWidth,CheekVolume,ChinWidth,ChinLength,HeadRatio,BodyHeight
Mitten.L | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | BodyWidth,BodyDepth,BodyHeight,Belly,ArmLength,ArmGirth
Mitten.R | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | BodyWidth,BodyDepth,BodyHeight,Belly,ArmLength,ArmGirth
Smile | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | HeadWidth,HeadHeight,HeadDepth,CheekWidth,CheekVolume,ChinWidth,ChinLength,HeadRatio,BodyHeight
Tail_ball | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | BodyWidth,BodyDepth,BodyHeight,Belly,ModuleSize,ModuleX,ModuleY,ModuleZ
Tail_cat | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | BodyWidth,BodyDepth,BodyHeight,Belly,ModuleSize,ModuleX,ModuleY,ModuleZ
Tail_curl | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | BodyWidth,BodyDepth,BodyHeight,Belly,ModuleSize,ModuleX,ModuleY,ModuleZ
Tail_dog | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | BodyWidth,BodyDepth,BodyHeight,Belly,ModuleSize,ModuleX,ModuleY,ModuleZ
Tail_short | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | BodyWidth,BodyDepth,BodyHeight,Belly,ModuleSize,ModuleX,ModuleY,ModuleZ
Tuft_curl | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | HeadWidth,HeadHeight,HeadDepth,Dome,Forehead,CheekWidth,CheekVolume,HeadRatio,BodyHeight,ModuleSize,ModuleX,ModuleY,ModuleZ
Tuft_double_0 | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | HeadWidth,HeadHeight,HeadDepth,Dome,Forehead,CheekWidth,CheekVolume,HeadRatio,BodyHeight,ModuleSize,ModuleX,ModuleY,ModuleZ
Tuft_double_1 | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | HeadWidth,HeadHeight,HeadDepth,Dome,Forehead,CheekWidth,CheekVolume,HeadRatio,BodyHeight,ModuleSize,ModuleX,ModuleY,ModuleZ
Tuft_leaf | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | HeadWidth,HeadHeight,HeadDepth,Dome,Forehead,CheekWidth,CheekVolume,HeadRatio,BodyHeight,ModuleSize,ModuleX,ModuleY,ModuleZ
Tuft_single_0 | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | HeadWidth,HeadHeight,HeadDepth,Dome,Forehead,CheekWidth,CheekVolume,HeadRatio,BodyHeight,ModuleSize,ModuleX,ModuleY,ModuleZ
Tuft_triple_0 | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | HeadWidth,HeadHeight,HeadDepth,Dome,Forehead,CheekWidth,CheekVolume,HeadRatio,BodyHeight,ModuleSize,ModuleX,ModuleY,ModuleZ
Tuft_triple_1 | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | HeadWidth,HeadHeight,HeadDepth,Dome,Forehead,CheekWidth,CheekVolume,HeadRatio,BodyHeight,ModuleSize,ModuleX,ModuleY,ModuleZ
Tuft_triple_2 | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | HeadWidth,HeadHeight,HeadDepth,Dome,Forehead,CheekWidth,CheekVolume,HeadRatio,BodyHeight,ModuleSize,ModuleX,ModuleY,ModuleZ
Whisker | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | HeadWidth,HeadHeight,HeadDepth,CheekWidth,CheekVolume,ChinWidth,ChinLength,HeadRatio,BodyHeight
Whisker.001 | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | HeadWidth,HeadHeight,HeadDepth,CheekWidth,CheekVolume,ChinWidth,ChinLength,HeadRatio,BodyHeight
Whisker.002 | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | HeadWidth,HeadHeight,HeadDepth,CheekWidth,CheekVolume,ChinWidth,ChinLength,HeadRatio,BodyHeight
Whisker.003 | Root,Spine,Head,Tuft,Ear.L,Ear.R,Tail,Arm.L,Arm.R,Foot.L,Foot.R | HeadWidth,HeadHeight,HeadDepth,CheekWidth,CheekVolume,ChinWidth,ChinLength,HeadRatio,BodyHeight

~~~

- 自动化工具 · Tools\Audit\blend_inventory.py · 可编辑，按 README 或脚本入口执行，重建前另存。
- 自动化工具 · Tools\Audit\catalog.py · 可编辑，按 README 或脚本入口执行，重建前另存。
- 自动化工具 · Tools\Audit\check.py · 可编辑，按 README 或脚本入口执行，重建前另存。
- 自动化工具 · Tools\Audit\recover.py · 可编辑，按 README 或脚本入口执行，重建前另存。
- 自动化工具 · Tools\Blender\build.py · 可编辑，按 README 或脚本入口执行，重建前另存。
- 自动化工具 · Tools\Blender\device_check.py · 可编辑，按 README 或脚本入口执行，重建前另存。
- 自动化工具 · Tools\Blender\device_sheets.py · 可编辑，按 README 或脚本入口执行，重建前另存。
- 自动化工具 · Tools\Blender\device_studio.py · 可编辑，按 README 或脚本入口执行，重建前另存。
- 自动化工具 · Tools\Blender\devices.py · 可编辑，按 README 或脚本入口执行，重建前另存。
- 自动化工具 · Tools\Blender\face_atlas.py · 可编辑，按 README 或脚本入口执行，重建前另存。
- 自动化工具 · Tools\Blender\modules.py · 可编辑，按 README 或脚本入口执行，重建前另存。
- 自动化工具 · Tools\Blender\morphs.py · 可编辑，按 README 或脚本入口执行，重建前另存。
- 自动化工具 · Tools\Blender\review_sheets.py · 可编辑，按 README 或脚本入口执行，重建前另存。
- 自动化工具 · Tools\Blender\stage_proofs.py · 可编辑，按 README 或脚本入口执行，重建前另存。
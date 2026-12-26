# Vanilla · 奶油数码系列

[六件同场景等比例渲染](Collection.png) · [角色试配](Use.jpg) · [拆件](Parts.jpg) · [回读后调姿](Articulation.jpg) · [逐件数据](Roundtrip.json)

以第二阶段角色的头宽 1.53、手掌最大宽度 0.33 为基准。尺寸为 Blender 世界坐标 X 宽、Y 深、Z 高，单位米，前方 −Y。耳机盒按初始打开状态计量。网格数包括可独立编辑的色块和操作件，不计空物体、相机。Unity 会按法线和 UV 边界拆点，导入后顶点数可能增加。

|设备|宽 × 深 × 高|网格|顶点|三角面|实模检查|
|---|---|---:|---:|---:|---|
|键盘|1.520 × 0.681 × 0.223|41|1952|3740|[六面板](Keyboard/Views.jpg) · [拆件](Keyboard/Parts.png) · [接触](Keyboard/Use.png)|
|鼠标|0.452 × 0.611 × 0.299|6|390|756|[六面板](Mouse/Views.jpg) · [拆件](Mouse/Parts.png) · [接触](Mouse/Use.png)|
|手柄|1.191 × 0.625 × 0.290|17|1050|2032|[六面板](Gamepad/Views.jpg) · [拆件](Gamepad/Parts.png) · [持握](Gamepad/Use.png)|
|头戴耳机|2.068 × 0.496 × 1.293|20|1536|3000|[六面板](Headphones/Views.jpg) · [拆件](Headphones/Parts.png) · [佩戴](Headphones/Use.png)|
|入耳耳机和盒|0.753 × 0.746 × 0.694|20|1664|3268|[六面板](Earbuds/Views.jpg) · [拆件](Earbuds/Parts.png) · [佩戴](Earbuds/Use.png) · [合盖](Earbuds/Closed.png)|
|数位板与压感笔|1.440 × 0.973 × 0.296|16|970|1876|[六面板](DrawingTablet/Views.jpg) · [拆件](DrawingTablet/Parts.png) · [执笔](DrawingTablet/Use.png)|

各设备目录包含 ThreeQuarter、Front、Side、Back、Top、Bottom 原图。六面板按上述顺序排列，每格单独取景。Collection.blend 为摆拍副本，修改单件后重新运行 device_studio.py 更新。

## 装配与运动

Blender 用小键盘 0 退出相机视图，打开 Overlays 可见挂点。以下轴向按 Blender 局部空间描述。所有回弹建议先保存初始局部变换，再从按下状态插值复位。FBX 交付的是可动层级与初始姿态，调姿示范见各子目录的 Articulation.png。

- Keyboard 的 SlopedDeck 预倾 4°，34 个独立按键。Key_行_列 从前排开始，Space 是独立空格。沿键盘斜面法向的反方向移动约 0.025，两个 PawContact 定位双手。道具独立存放，游戏接入时按真实打字事件显隐。
- Mouse 的 Click_Left / Right 沿自身 X 轴转约 −5°，ScrollWheel 绕自身 Z 轴滚动。PawContact 标记手掌位置。
- Gamepad 的 Grip_Left / Right 对准掌心，Stick_Left / Right 在根部绕 X、Y 倾斜。Button、Menu 和 Shoulder 分别控制面键、中央键和肩键，DPad 可绕中心轻摆。
- Headphones 的 Headband 和 SoftLining 同步缩放 X、Z，Hinge_Left / Right 的横向位置乘以相同宽度系数。CupPivot 单独控制两侧耳罩及耳垫，EarContact 指向内侧。Wear、Carry、Neck 为定位参考。试配图有[猫耳](Headphones/Fit-cat.png)、[兔耳](Headphones/Fit-rabbit.png)、[狗耳](Headphones/Fit-dog.png)、[熊猫耳](Headphones/Fit-panda.png)、[手持](Headphones/Carry.png)、[挂颈](Headphones/Neck.png)和[摘下](Headphones/Off.png)。试配使用静态变换，狗耳示例增加横宽，挂颈和手持示例缩至 72%。其他脸型仍需结合耳朵位置调整。
- Earbuds 的 LidHinge 在盒后沿，局部 X 从 −107° 打开姿态转回 0° 闭合。Bud_Left / Right 均有 Fit 挂点。取出前记录在盒内的局部变换，改挂耳骨后按耳型调节，放回时恢复。
- DrawingTablet 的 Stylus 可整体独立取放，Grip 位于握持段，Tip 对准笔尖，SurfaceCenter 标示画区。四个 Shortcut 可单独下压。笔架固定在板后沿。

## 美术与复验

九个 Macaron 材质使用指定的 sRGB 色卡。物件共用同名材质，独立换肤可替换对象材质槽，或复制材质后再调色。Blender 材质使用低反光 Principled BSDF。FBX 包含 UV 和材质，贴图依赖为零。Unity 的独立 .mat 复用项目 Paper Shader。浅米色布景、环境明暗和轮廓来自 Blender Workbench，未写入底色。

源文件在 ArtSource/Blender/Devices，输出在 Assets/DesktopPet/Art/Models/Devices，材质在 Assets/DesktopPet/Art/Materials/Devices。用 Blender 4.3.2 从工程根目录按顺序运行下列命令。生成会覆盖同名文件，请先另存手改版本。

    $blender = 'C:/Program Files/Blender Foundation/Blender 4.3/blender.exe'
    & $blender -b --factory-startup --python-exit-code 1 -P Tools/Blender/devices.py
    & $blender -b --factory-startup --python-exit-code 1 -P Tools/Blender/device_studio.py
    & $blender -b --factory-startup --python-exit-code 1 -P Tools/Blender/device_check.py
    python Tools/Blender/device_sheets.py

本轮 Blender 回读 6/6，通过对象名、原点、尺寸、三角面、UV 与材质存在性检查并重新调姿渲染。角色图由 build.py 在内存中恢复第二阶段 Vanilla 后试配，未覆盖角色 FBX。拼图使用本机 Pillow。Unity 6000.0.25f1c1 两次启动均报告缺少有效编辑器许可证。DeviceImport.cs 已使用该版本 Roslyn 和工程引用独立编译。Unity 实际导入、材质映射及 Prefab 仍待编辑器验证。许可证可用时通过 Desktop Pet → Import device collection 生成并检查六个 Prefab，同时输出 Unity.txt 和各目录的 Unity、UnityPose 截图。

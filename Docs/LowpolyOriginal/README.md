# Vanilla 模块化角色工作室

Unity Hub 添加本目录，使用 6000.0.25f1c1 打开 Assets/DesktopPet/Scenes/Preview.unity。进入 Play，左侧选择脸型、体型、部件、花纹或装饰，右侧实时查看。推荐使用横向 Game 视图。旋转、缩放以及正侧背面按钮位于面板底部。动画页可切换 Idle、Wave、Walk，或触发持续 1.5 秒的开心表情。

## 编辑和存档

- 六个脸型预设写入头部滑杆，六个体型预设写入身体滑杆。头身比例是两个页面共用的同一个参数。各项可在 −1 到 +1 之间连续调整。
- 耳、尾、呆毛均可选 none。各槽位可单独调颜色、大小和三个方向的位置。五官支持位置、角度、大小和颜色。水平调整双侧五官时改变间距。腮红、睫毛、胡须可选 none。
- 花纹页会载入该毛色的三色调色板，颜色页可继续修改。胸星在装饰页 chest 槽选择 none 即可摘下。帽、脸、发夹、颈、背有独立槽位。
- 随机和默认均支持撤销。读取外观也支持撤销。保存写入 Application.persistentDataPath 下的 Vanilla-v2.json，复制该 JSON 即可转移外观。默认文件格式见 Assets/DesktopPet/Configs/Default.json。临时表情与播放进度只存在于运行状态。

## Blender 源资产

Blender 4.3.2 打开 ArtSource/Blender/Vanilla.blend，选择 Head 或 Body 后按 Tab 编辑网格。对象数据面板中编辑相对 Shape Keys。PetRig 的 Pose Mode 可编辑骨架姿态，Weight Paint 可检查身体的 Root / Spine 权重，Action Editor 内有三个原始动作。默认五官留有可编辑的贴面网格，Unity 预览使用头部 UV 上的五层五官遮罩。Blender 形变试戴时，对相应部件的同名键设置相同权重。

Ear_、Tail_、Tuft_ 和 Acc_ 前缀区分可选模块。Outliner 同步打开某款的视口和渲染开关，关闭同槽的其他款式。装饰按 Acc_槽位_款式_材质 命名，复合配饰可能包含多个材质件。

第一阶段备份为 ArtSource/Archive/Stage1.zip，包含原始 .blend、FBX、生成脚本、预览脚本、场景、Prefab 和四视图。要比较原文件，可先解压到独立目录。

## 重建与复验

在项目根目录运行下列命令会覆盖现有生成资产，手改资产请先另存。

    python Tools/Blender/face_atlas.py
    & 'C:/Program Files/Blender Foundation/Blender 4.3/blender.exe' -b --factory-startup --python-exit-code 1 -P Tools/Blender/build.py

随后在 Unity 运行 Desktop Pet → Rebuild Preview。该菜单导入模型、构建材质、提取三个骨骼动作、更新预制件与场景、生成静态预览。动作提取时移除 FBX 中控制外观的 blendShape 曲线。生成脚本和材质选择代码在 Tools/Blender 和 Assets/DesktopPet/Scripts/Editor。

关闭当前项目的编辑器后，可用本机编辑器从 PowerShell 运行 Play Mode 回归。PlayReview 会自行退出。

    Start-Process 'D:/unity/6000.0.25f1c1/Editor/Unity.exe' -Wait -ArgumentList "-batchmode -projectPath `"$pwd`" -executeMethod PlayReview.Run -logFile `"$env:TEMP/PetPlayReview.log`""
    python Tools/Blender/review_sheets.py

五官遮罩与拼图工具使用 Python 3.11 和 Pillow。Blender 建模只需随安装提供的 bpy、bmesh 和 mathutils。阶段记录与原图索引见 Docs/Validation/Stage2.md。

# 参考与依赖

耳型板的大幅垂耳角色确定默认轮廓，多视角与尾发合板补充侧面厚度和卷尾。脸型板提供竖眼、双弧嘴和短须；饰品板用于规划颈、头、脸、背槽位；配色板用于规划遮罩。视角间尾巴方向有差异，统一在后腰一侧。默认卷尾与卷呆毛单独建模。

|来源、版本|许可、依赖及使用范围|
|---|---|
|[Blender Python 4.3](https://docs.blender.org/api/4.3/) / 本机 4.3.2|Blender GPL，使用内置 bpy、bmesh、FBX 导出器。模型、材质和动作均在本工程生成。|
|[Blender MCP](https://github.com/ahujasid/mcp-for-blender)|仅评估默认分支，需插件、uv 与客户端；直接批处理 bpy 可重建，无需安装或分发 MCP。|
|[Rigify 0.6.12](https://extensions.blender.org/add-ons/rigify/versions/)|GPL-2.0-or-later，条目标注 Blender 4.2+。本轮以显式骨架和归一化权重适配短肢。未引入插件。|
|[Unity Asset Store 动物资产](https://assetstore.unity.com/popular-assets--low-poly)|仅比较成品轮廓和模块范围，按各条目 EULA。未购买、下载或分发资产。|
|[Unity Animation Rigging 1.4.0](https://docs.unity3d.com/6000.0/Documentation/Manual/com.unity.animation.rigging.html)|官方 UPM，利用 Animation Jobs，许可随包。后续加前臂链再接 Two Bone IK。本轮未安装。|
|[OpenUPM UniVRM](https://openupm.com/packages/com.vrmc.univrm/) / [仓库](https://github.com/vrm-c/UniVRM)|MIT，VRM 0.x 工具链。仅评估 Spring Bone，未锁定或安装包版本。|
|[Unity Generic](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/ModelImporterAnimationType.Generic.html)|本机 6000.0.25f1c1，适用 Unity 编辑器软件条款。共用骨架和动作，使用自有 Paper Shader。|

固定拓扑形变通过 Shape Keys → FBX Blend Shapes 调整胖瘦和脸宽，独立身体部件在运行时同步参数。后续骨骼偏移层承担长度、位置和非对称编辑。临时表情单独覆盖眼嘴，花纹通过共享 UV 和分区颜色遮罩切换。装饰按槽位挂接。分享配置拟保存 schemaVersion、部件 ID、颜色和连续参数。本轮只实现基础外观预览。
 
## 第二阶段实际复用

Unity 6000.0.25f1c1 使用编辑器内置 MaterialPropertyBlock 将调色、遮罩和五官参数传给各角色，运行时保存使用官方 JsonUtility，启用随编辑器分发的 com.unity.modules.jsonserialize 1.0.0。依赖及许可沿用 Unity 软件条款。[MaterialPropertyBlock](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/MaterialPropertyBlock.html) · [JsonUtility](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/JsonUtility.html)

离线图集与审图拼版使用本机 Pillow 11.1.0，Pillow 采用 HPND 许可证，仅工具侧依赖。工程内图案由本项目绘制。[Pillow 许可证](https://github.com/python-pillow/Pillow/blob/11.1.0/LICENSE)

第二阶段沿用参考目录的五官板和自然动物配色板。美术以已有图和新增文字要求为依据，本轮未收到额外的独立图片附件。

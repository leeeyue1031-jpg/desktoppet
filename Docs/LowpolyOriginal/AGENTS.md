# 桌宠开发约定

固定 Unity 6000.0.25f1c1、Blender 4.3。源工程归 ArtSource/Blender，生成脚本归 Tools/Blender。Unity 导入 FBX。自有 C# 归 Assets/DesktopPet/Scripts；编辑器工具放 Editor 子目录。模型、纹理、材质、Shader、动画、Prefab、配置与场景分别管理。第三方资产归 Assets/ThirdParty，记录版本、依赖、许可、来源与分发范围。

改造型后保留实模多视角、拓扑、骨架权重、换耳和同帧动作对照。用户评审后再扩展模块库。耳型标识 dog、cat、rabbit、panda 保持稳定。外观以版本号、部件 ID 和参数保存，临时表情独立处理。未来键盘道具仅在真实打字时出现，停止后结束动作并收起。

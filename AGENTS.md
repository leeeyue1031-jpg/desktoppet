# DesktopPet 工程规范

- 开工先读本文件和 Docs/PROGRESS.md，再按任务读取相关源码与文档。按确认的阶段推进，保护当前生产场景、旧动画和玩家存档。
- 使用 Unity 6000.0.25f1c1、Built-In 和现有平台目标。升级引擎、切换管线或增加付费依赖前取得用户授权。
- 自有 C# 放 Assets/DesktopPet/Scripts 并按职责分类。Editor 和 Tests 保留各自 asmdef。场景和 Prefab 分别放 Scenes、Prefabs，模板及配置放 Configs，着色器和材质放 Art/Shaders、Art/Materials。已有 Resources 加载路径须先评估调用后迁移。第三方内容用 UPM 或 ThirdParty。
- 迁移先核对 Git 工作区及未提交修改。没有 Git 时记录限制。优先 AssetDatabase.MoveAsset；文件系统移动须成对保留元文件并核对 GUID、程序集和引用。禁止删除资产再重建以冒充迁移。
- 新模块先实际搜索 Asset Store、GitHub、UPM、OpenUPM 和 Unity 官方资料。核对来源、维护、许可证、源码、依赖、Unity 6、管线、Windows/Android 和集成成本。优先复用满足约束的轻量工具并固定版本。未知脚本、需登录领取、付费和特殊授权的素材按用户要求处理。选型与实际安装记录写入 Docs/THIRD_PARTY_RESOURCES.md。
- Appearance 保存版本化的静止形状。Geometry、Anchors、Pose、Animation、Behavior 和 Props 分开。可选部件声明能力，适配器消费行为而非具体节点。普通捏脸保持经过验证的范围；高级工具编辑同一配置，支持 Undo、模板另存和实时检查。静止网格、部件与锚点先重建，再应用当前姿态。保持颜色、花纹、命中、接地、手部接触和道具锚点随形。
- 键盘独立于角色，仅由真实按下会话驱动。鼠标、随机行为和内部 Typing 不产生道具。桌宠核心目标是三维模型和二维卡通观感。
- 视觉功能的交付包括可操作入口、实际场景或 Prefab 引用、真实图形运行截图和可复现步骤。验证编译、相关交互与原有功能。把未测项、限制以及原始日志写入 TEST_REPORT，维护 ARCHITECTURE、IMPLEMENTATION_PLAN、PROGRESS；禁止虚构测试、渲染或覆盖范围。

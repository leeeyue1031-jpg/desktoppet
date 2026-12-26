# Unity 项目上下文（2026-10-21）
已确认路径 E:/unityproject/DesktopPet，Unity 6000.0.25f1c1。初始项目只有 PetTest 场景，无自有 C#；原构建列表引用不存在的 SampleScene。原 GraphicsSettings 使用 URP，Quality 未覆盖，输入 Both。已安装 UGUI 2、Input System 1.11.2、Test Framework 1.4.5。无可用 Unity MCP。编辑器 D:/unity/6000.0.25f1c1/Editor/Unity.exe，可用批处理验证。现有资源保留；原设置备份位于 Docs/OriginalSettings。新增代码统一放 Assets/DesktopPet，领域规则与 Unity/Win32/UI 分离。平台功能仅编入 Windows Player。新增原型使用 Built-In 和程序生成美术，不引入外部宠物资源。

实施后：输入设为 Input Manager（0），解决 Android Both 警告，未移除原 Input System 资源。主场景 Assets/DesktopPet/Scenes/DesktopPet.unity；Runtime/Editor/EditMode/PlayMode 四个程序集。Android 沿用 IL2CPP + ARM64。Windows D3D11、非 Flip Model、窗口模式。三个 ProjectSettings 文件变更已备份。11 项 EditMode 与 1 项 PlayMode 已通过；最终平台构建证据见 Docs/Validation 与 DEVELOPMENT_STATUS.md。

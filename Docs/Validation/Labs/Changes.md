# 整理前后对照
备份 ../DesktopPet_before_labs_20261220_184859.zip，CRC 首个损坏项 无。Assets 含 meta 从 260 到 275。仅比较备份覆盖的目录，排除 Unity 缓存。
- 原 Assets 路径缺失 []
- 原 Assets 字节发生变化 ['Assets/DesktopPet/Scripts/PetPreview.cs']
- 未进入主资产表的非 meta 文件 []
- Unity 主资产类型 {'Texture2D': 15, 'SceneAsset': 9, 'ShaderInclude': 1, 'Material': 20, 'SceneTemplateAsset': 1, 'MonoScript': 32, 'GameObject': 15, 'Renderer2DData': 1, 'Shader': 2, 'UniversalRenderPipelineGlobalSettings': 1, 'AnimationClip': 3, 'TextAsset': 8, 'AnimatorController': 1, 'AssemblyDefinitionAsset': 4, 'UniversalRenderPipelineAsset': 1, 'PetAppearance': 3, 'InputActionAsset': 1, 'GrowthConfig': 1, 'VolumeProfile': 1}
- 未解析的外部 GUID 共 6 项。检查场景、预制体、材质、控制器、动画、asset 与 meta 的文本引用，对照 Assets、Packages 和包缓存，跳过引擎内置标识。未验证内部 fileID、运行时拼接路径与二进制内容。

~~~
Assets/Settings/Renderer2D.asset 03cfc4915c15d504a9ed85ecc404e607
Assets/Settings/Renderer2D.asset 24ec0e140fb444a44ab96ee80844e18e
Assets/Settings/Renderer2D.asset 53a11f4ebaebf4049b3638ef78dc9664
Assets/Settings/Renderer2D.asset 57d7c4c16e2765b47a4d2069b311bffe
Assets/Settings/Renderer2D.asset 8f96cd657dc40064aa21efcc7e50a2e7
Assets/Settings/Renderer2D.asset e5c6678ed2aaa91408dd3df699057aae
~~~

## 整理前有文件的目录
~~~
ArtSource
ArtSource/Archive
ArtSource/Blender/Devices
Assets
Assets/DesktopPet
Assets/DesktopPet/Animations
Assets/DesktopPet/Art
Assets/DesktopPet/Art/Materials
Assets/DesktopPet/Art/Materials/Devices
Assets/DesktopPet/Art/Models
Assets/DesktopPet/Art/Models/Devices
Assets/DesktopPet/Art/Shaders
Assets/DesktopPet/Art/SleepSource
Assets/DesktopPet/Art/Textures
Assets/DesktopPet/Configs
Assets/DesktopPet/Configs/Appearances
Assets/DesktopPet/Prefabs
Assets/DesktopPet/Prefabs/Devices
Assets/DesktopPet/Resources
Assets/DesktopPet/Resources/Sleep
Assets/DesktopPet/Scenes
Assets/DesktopPet/Scripts
Assets/DesktopPet/Scripts/Core
Assets/DesktopPet/Scripts/Data
Assets/DesktopPet/Scripts/Editor
Assets/DesktopPet/Scripts/Mobile
Assets/DesktopPet/Scripts/Presentation
Assets/DesktopPet/Scripts/Tests
Assets/DesktopPet/Scripts/Tests/EditMode
Assets/DesktopPet/Scripts/Tests/PlayMode
Assets/DesktopPet/Scripts/UI
Assets/DesktopPet/Scripts/Windows
Assets/Scenes
Assets/Settings
Assets/Settings/Scenes
Docs
Docs/AI
Docs/LowpolyOriginal
Docs/LowpolyOriginal/Assets
Docs/LowpolyOriginal/Assets/DesktopPet
Docs/LowpolyOriginal/Assets/DesktopPet/Art
Docs/LowpolyOriginal/Assets/DesktopPet/Scripts
Docs/LowpolyOriginal/Assets/DesktopPet/Scripts/Editor
Docs/LowpolyOriginal/Packages
Docs/LowpolyOriginal/ProjectSettings
Docs/LowpolyOriginal/UserSettings
Docs/OriginalSettings
Docs/References/Character
Docs/Validation
Docs/Validation/B1
Docs/Validation/B2
Docs/Validation/B3
Docs/Validation/B4
Docs/Validation/B5
Docs/Validation/Devices
Docs/Validation/Devices/DrawingTablet
Docs/Validation/Devices/Earbuds
Docs/Validation/Devices/Gamepad
Docs/Validation/Devices/Headphones
Docs/Validation/Devices/Keyboard
Docs/Validation/Devices/Mouse
Docs/Validation/Phase1
Tools/Blender
~~~
## 整理后有文件的目录
~~~
ArtSource
ArtSource/Archive
ArtSource/Blender/Character
ArtSource/Blender/Devices
Assets
Assets/DesktopPet
Assets/DesktopPet/Animations
Assets/DesktopPet/Art
Assets/DesktopPet/Art/Materials
Assets/DesktopPet/Art/Materials/Devices
Assets/DesktopPet/Art/Models
Assets/DesktopPet/Art/Models/Devices
Assets/DesktopPet/Art/Shaders
Assets/DesktopPet/Art/SleepSource
Assets/DesktopPet/Art/Textures
Assets/DesktopPet/Configs
Assets/DesktopPet/Configs/Appearances
Assets/DesktopPet/Prefabs
Assets/DesktopPet/Prefabs/Devices
Assets/DesktopPet/Resources
Assets/DesktopPet/Resources/Sleep
Assets/DesktopPet/Scenes
Assets/DesktopPet/Scripts
Assets/DesktopPet/Scripts/Core
Assets/DesktopPet/Scripts/Data
Assets/DesktopPet/Scripts/Editor
Assets/DesktopPet/Scripts/Labs
Assets/DesktopPet/Scripts/Mobile
Assets/DesktopPet/Scripts/Presentation
Assets/DesktopPet/Scripts/Tests
Assets/DesktopPet/Scripts/Tests/EditMode
Assets/DesktopPet/Scripts/Tests/PlayMode
Assets/DesktopPet/Scripts/UI
Assets/DesktopPet/Scripts/Windows
Assets/Scenes
Assets/Settings
Assets/Settings/Scenes
Docs
Docs/AI
Docs/LowpolyOriginal
Docs/LowpolyOriginal/Assets
Docs/LowpolyOriginal/Assets/DesktopPet
Docs/LowpolyOriginal/Assets/DesktopPet/Art
Docs/LowpolyOriginal/Assets/DesktopPet/Scripts
Docs/LowpolyOriginal/Assets/DesktopPet/Scripts/Editor
Docs/LowpolyOriginal/Packages
Docs/LowpolyOriginal/ProjectSettings
Docs/LowpolyOriginal/UserSettings
Docs/OriginalSettings
Docs/References/Character
Docs/Tutorials
Docs/Validation
Docs/Validation/B1
Docs/Validation/B2
Docs/Validation/B3
Docs/Validation/B4
Docs/Validation/B5
Docs/Validation/Devices
Docs/Validation/Devices/DrawingTablet
Docs/Validation/Devices/Earbuds
Docs/Validation/Devices/Gamepad
Docs/Validation/Devices/Headphones
Docs/Validation/Devices/Keyboard
Docs/Validation/Devices/Mouse
Docs/Validation/Labs
Docs/Validation/Phase1
Tools/Audit
Tools/Blender
Tools/Blender/__pycache__
~~~

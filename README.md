# Momo 跨平台宠物原型

Unity **6000.0.25f1c1**，2D Built-In。Windows 桌宠与手机打字练习共用领域模型和存档格式。本地模拟好友，不含联网与云同步。

## 直接运行

1. Unity Hub 添加此目录，用指定版本打开。
2. 打开 `Assets/DesktopPet/Scenes/DesktopPet.unity`，点击顶部 ▶ Play。
3. 普通窗口中拖动/点击宠物，右侧面板喂食、休息、练习、模拟拜访。`PC / phone preview` 切换界面；Game 视图设为 480×900 可检查竖屏。
4. 真正桌面悬浮仅在 Windows 独立构建启用。使用菜单 `Desktop Pet > Build Windows prototype`，运行 `Builds/Windows/Momo.exe`。右键宠物打开/关闭面板，左键拖动或抚摸，Quit 退出，Alt+F4 也可退出。
5. 原生透明异常时，用 `Momo.exe --pet-preview` 启动普通窗口。程序启动失败时不要删除存档，先查看 Player.log。

## 操作与规则

- 喂食消耗 2 金币；抚摸每秒最多一次；休息 20 秒。Pause 停止在线成长及反馈，存档仍工作。
- 程序化待机、行走、玩耍、开心、敲击动画；睡眠使用用户提供的 26 帧 RGBA 动画：1–7 帧入睡一次、8–14 帧循环、15–26 帧起床一次。无 Live2D 或外部模型。
- 英文练习文本支持手机系统输入法。准确率为最终输入与目标逐位置匹配数 / 两者较长文本元素数；不是历史击键错误率。完全匹配才发奖励，每次练习只能领取一次。输入文本不存盘，允许粘贴（当前无反作弊）。
- `Input feedback: toggle` 默认关闭。Windows 使用 GetLastInputInfo 的活动时间戳，键盘/鼠标活动共用反馈，不统计精确击键数，不读取内容，不上传。
- 每小时默认消耗 3 饱食、2 心情、4 精力；休息恢复精力。挂机每小时 12 XP、6 金币；离线上限 8 小时，负时间差按零处理。
- 学习、亲密、休息倾向决定 Scholar / Friendly / Dreamer，影响自主行为权重。外观进化留作扩展。
- 本地好友 Mochi / Luna 均为离线模拟，拜访记录最多保留 50 条，不会通知真实用户。
- Volume 循环调节互动音效音量；无背景音乐。

## 工程结构

`Assets/DesktopPet/Scripts/Core`：纯 C# 属性、成长规则、行为枚举、好友接口。

`Data`：JSON 存档、迁移、备份恢复及 GrowthConfig。

`Mobile`：Unicode 文本元素计分和防重复领取。

`Windows`：仅 Windows Player 编译的 Win32 窗口与活动适配。

`UI`：生命周期组合入口、UGUI 手机输入框、程序化 Sprite 与动画。

`Editor`：幂等生成缺失资源、Windows 构建菜单。`Tests`：EditMode 与 PlayMode 测试。

场景的 PetApp 引用 `Resources/GrowthConfig.asset`，在 Inspector 修改成长速率。无需手工挂脚本。运行时创建视觉和 UI；Prefab 是可复用启动入口，不是美术预制体。

## 存档与同步边界

存档路径 `Application.persistentDataPath/pet-v1.json`，Windows 默认位于 `%USERPROFILE%/AppData/LocalLow/DesktopPetPrototype/Momo Desktop Pet/`。每 30 秒、应用暂停、退出及完成练习时保存；临时文件加原子替换，上一版 `.bak`，损坏文件保留 `.damaged-*`。未来版本只读，不覆盖。

Windows 与 Android **只有相同格式，没有自动同步**。未来引入账号、服务端时间、冲突合并、访问控制及异步 IFriendService。当前接口为同步本地接口，接服务端时应改成异步并加取消/重试。

## 构建

Windows：菜单自动使用 x64、D3D11、窗口模式，关闭 Flip Model 以支持色键透明；保留默认脚本后端。当前为 Development 原型。

Android：菜单 `Desktop Pet > Build Android prototype` 输出 `Builds/Android/Momo.apk`。也可在 File > Build Profiles 添加 Android，切换平台，只选择 DesktopPet 场景，Portrait。保留原工程 IL2CPP + ARM64，使用已安装的 Android Build Support / SDK / NDK / JDK。输入模式统一为 Input Manager（传统输入），避免 Android 不支持的 Both；原 Input System 包与资源保留。当前 APK 为开发测试包，正式发布需配置自己的包名与签名；真机验证系统键盘、返回键、安全区、前后台和存档。编辑器手机预览不是 Android 真机验证。

测试：Window > General > Test Runner，运行 DesktopPet.Tests 和 DesktopPet.PlayTests。批处理证据在 `Docs/Validation`。独立 Player 支持 `--pet-smoke` 自动渲染截图、记录启动状态并退出（开发诊断，不验证用户点击）。

## 已有项目保护

原 `Assets/Scenes/PetTest.unity` 与所有原资源保留。原工程实际是 URP；按任务要求将 GraphicsSettings 切换 Built-In，未卸载 URP。修改了 GraphicsSettings、EditorBuildSettings、ProjectSettings，原文件备份在 `Docs/OriginalSettings`。构建列表移除了失效的 SampleScene 引用，新增原型入口。

更多限制见 DEVELOPMENT_STATUS.md；参考及许可证见 THIRD_PARTY_NOTICES.md。

Windows EXE 依赖同目录的 Momo_Data、UnityPlayer.dll、MonoBleedingEdge 等文件，请保留整个 Windows 构建目录；不要仅复制 EXE。BurstDebugInformation_DoNotShip 为开发调试产物，不应纳入正式发行包。



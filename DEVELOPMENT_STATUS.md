# 开发与验证状态（2026-10-21）

状态：Windows 与 Android 构建通过，原型可继续开发；平台交互验收尚未完成，非发布候选版本。

## 实现范围

| 阶段 | 已写入的功能 | 当前证据 |
|---|---|---|
| 一 | 程序化 2D 宠物、六种动画状态、自主行为、点击/拖动、喂食休息、存档 | Unity 场景已生成；PlayMode 启动/互动/暂停测试通过 |
| 二 | Windows 无边框、色键透明、置顶、按宠物形状和面板命中穿透、右键菜单、匿名活动反馈、失败降级 | Windows x64 最终构建通过；隐藏窗口降级验证通过；跨应用点击、真实透明和多显示器未验证 |
| 三 | 竖屏 UGUI、手机 InputField、准确率、计时、有效字符、统一成长奖励 | 核心计分和单次奖励测试通过；真机软键盘未验证 |
| 四 | 三种成长倾向影响自主行为、挂机与离线封顶、本地离线好友与拜访日志 | 成长、离线与幂等拜访测试通过 |

### 睡眠动画更新（2026-11-11）

- 接入用户提供的 26 帧透明图集；原始 FramePacker 图集/JSON 保存在 `Assets/DesktopPet/Art/SleepSource`，运行时切片位于 `Assets/DesktopPet/Resources/Sleep`。
- `PetView` 在进入 Sleep 时播放 1–7 帧一次，再循环 8–14 帧；退出 Sleep 时播放 15–26 帧一次，之后恢复当前普通状态外观。
- 原成长和精力恢复仍由 `PetSimulation.Activity == Sleep` 决定；美术播放不反向控制游戏规则。
- PlayMode 自动测试覆盖三个帧段和起床完成，1/1 通过；Windows Player 已构建、运行并检查 960×720 与 480×900 睡眠截图。
- 素材包未附可核验许可证，正式分发前需确认素材版权及商业发行权限。

## 已通过测试

- EditMode：11/11，0 失败。结果 Docs/Validation/editmode-final.xml。
- PlayMode：1/1，0 失败。结果 Docs/Validation/playmode-final.xml。
- 使用真实 Unity 6000.0.25f1c1，不是模拟 Unity API 编译。
- 初次资源生成过程中曾在拆分 GrowthConfig 文件时出现瞬时 CS0246；后续同轮重新编译并成功生成，后续测试编译通过。原始 setup.log 保留。
- 编辑器有许可证客户端签名/令牌诊断，但已成功获取本机授权并执行测试；有原缓存 immutable package 恢复警告及无图形模式 shader 警告，未因此改包或隐藏日志。

## 已知限制与后续工作

- 当前界面为英文，关键代码注释和文档中文；尚未做中文字体及正式本地化。
- 本地存档不等于跨设备同步；尚无账号、云端存储、真实好友、推送、支付或服务器部署。
- Windows 使用色键透明而非每像素 alpha。边缘可能带洋红细边；需在目标 GPU、缩放比、多显示器、任务栏和全屏应用环境验证。只定位主显示器，不承诺多屏漫游。
- 系统输入反馈只是会话活动采样，鼠标移动也会反馈，不是精确击键计数。无键盘钩子，无输入内容记录。
- 手机练习统计的是最终文本匹配率，纠错后不会保留历史错误率。无粘贴作弊检测；成长不能作为真实经济资产。
- 离线时间来自本机 UTC，有封顶但不防系统时间作弊；暂停只暂停在线模拟，关闭应用仍按离线规则结算。
- 原型没有外观进化、完整美术、音频包、任务系统、食物背包、后台通知或可编辑好友资料。
- 无真实 iOS、TapTap 小游戏支持及构建验证。
- 场景和预制体是组合入口，运行时生成宠物与 UI。后续美术迭代可以替换 PetView，不必修改领域规则。

## 手动验收

1. 打开 Assets/DesktopPet/Scenes/DesktopPet.unity，Play，验证喂食/休息/练习/退出再加载。
2. Windows EXE：宠物外点击桌面图标，宠物内拖动，右键菜单按钮；开启输入活动反馈，切到其他程序打字，再关闭反馈；检查置顶与 Alt+F4。
3. Android 真机：竖屏、输入法弹出/收起、英文练习、切后台再返回、安全区、重启保存。
4. 发布前准备自己的 Android 签名、包名、隐私说明和完整兼容性测试。

## 最终交付与验证记录

- Windows：Builds/Windows/Momo.exe 及同目录依赖，x64 / D3D11 / Development。windows-final.log 包含 DESKTOP_PET_WINDOWS_BUILD_OK，批处理自然退出码 0。
- Android：Builds/Android/Momo.apk，51,097,094 字节，ARM64 / IL2CPP / Development。android-final.log 包含 DESKTOP_PET_ANDROID_BUILD_OK，批处理自然退出码 0。已消除 Both 输入模式警告，未升级 Unity、Gradle 或插件。
- 最终 EditMode：11/11 Passed。编辑器写出成功 XML 后在退出清理阶段持续占用 CPU，结束了本次测试进程；保留退出码 -1 的说明，不能把它解释成自然退出成功。
- 最终 PlayMode：1/1 Passed，测试进程自然退出码 0。验证实际场景加载、宠物/按钮创建、互动、休息、暂停不增长经验、手机模式位置切换。
- Windows Player 实际启动：player-final.log 中 PET_SMOKE_APP_READY，未检出 C# 异常。使用独立临时存档，不影响正常游戏存档。
- 视觉检查：Docs/Validation/windows-preview.png（960×720）、phone-preview.png（480×900）。实际 Player 主动离屏渲染；已人工查看图像，宠物、输入框和按钮正常显示，无明显遮挡。不代表手机真机或 OS 桌面合成测试。
- 原生窗口：最初隐藏运行未按时完成，结束了测试进程。增加隐藏窗口检测与退出恢复保护后，player-native-final.log 确认隐藏模式安全降级，并正常完成 smoke。可见窗口的透明、置顶、穿透和其他 App 输入反馈仍未验证。
- Android 未安装到实体设备；输入法、触控、前后台、性能与保存权限未做真机验收。未运行 iOS/TapTap 构建。
- 原生平台、UI 及领域代码均保留在项目中，无云端服务和真实跨设备同步。不能宣称已可正式发布。
- Gradle 有 compileSdk 35 对应插件兼容范围警告和 Unity Java API 弃用提示，构建成功；没有为隐藏警告擅自升级工具链。

## 重要文件

- 场景：Assets/DesktopPet/Scenes/DesktopPet.unity。
- 启动预制体：Assets/DesktopPet/Prefabs/PetApp.prefab。
- 成长参数：Assets/DesktopPet/Resources/GrowthConfig.asset。
- Core/PetModel.cs、Core/Friends.cs：成长和社交规则。
- Data/SaveStore.cs：存档及恢复。
- Mobile/TypingSession.cs：计分及奖励幂等。
- UI/PetApp.cs、PetView.cs、PetInterface.cs：组合、动画和界面。
- Windows/DesktopWindow.cs：Win32 平台边界。
- Editor/PrototypeBuilder.cs：资源生成及双平台构建。
- Tests/EditMode/PetTests.cs、Tests/PlayMode/RuntimeTests.cs：自动测试。
- ProjectSettings 修改：GraphicsSettings.asset、EditorBuildSettings.asset、ProjectSettings.asset，原文件在 Docs/OriginalSettings。

## 产物 SHA-256

Windows 启动 EXE（不代表整个依赖目录）：79FE547AC133BD71F1C6532F369A7352A3D1E9F6D5FD4679364295EF9AF47753

Android APK：A21BF2439DB5B7BEF6E5BFDE985A6E09B2EFE7A380AD3DE9E577E2ADE4673FD6

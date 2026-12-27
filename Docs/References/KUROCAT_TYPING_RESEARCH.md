# 真实输入与打字表现复核

读取 [KuroCat](https://github.com/qianyiai/KuroCat) README、LICENSE、仓库目录、docs/hero-demo.webp 演示预览、下列源码。目录查询时 main 为 308580cccf71f14d99ff1cb9dd119b55164b51c8。MIT，未复制美术、音频或代码。演示中角色保持正面，宽键盘独立呈现，亮色标出少量按键。未逐帧测量上游速度。

| 上游源码 | 对照结果与采用方式 |
|---|---|
| [input_hook.rs](https://github.com/qianyiai/KuroCat/blob/main/src-tauri/src/input_hook.rs#L4144) 和 [main.ts](https://github.com/qianyiai/KuroCat/blob/main/src/main.ts#L11335) | Windows 宿主接收全局按下、抬起与系统键，前端传 vk 和 repeat。桌宠继续共用原有 Unity Input System 与失焦 GetAsyncKeyState 边沿，未移植全局钩子。短于采样窗的敲击可能遗漏。没有增加键值日志或文本记录。 |
| [catEngine3d.ts](https://github.com/qianyiai/KuroCat/blob/main/src/catEngine3d.ts#L8113) | 按几何中心划分屏幕左右，F/J 可作分界。鼠标占手和尾巴有特殊分支。每次从当前爪位出发，到 keyTop 世界点的距离决定 60–95ms 行程，伴随身体冲量、可选气泡。释放清除 down。约 12300 行爪子以 sin 弧线抬高，悬停有弹簧。这里改用可配置左右表、四段包络、平滑目标和骨骼伸长限幅，不叠加过期队列。保留原有手柄、绘画、鼠标优先级，未复制尾巴按键。 |
| [keyboard3d.ts](https://github.com/qianyiai/KuroCat/blob/main/src/keyboard3d.ts#L1003) | boardGroup 独立变换，约 0.06 弧度俯仰和 -0.042 弧度偏航。2546 行按键状态更新 activeKeys 集合。此处采用独立键帽与接触点，按压沿板面法向。原程序用 22 度透视，本站姿用正交和独立头部补偿，保留原本眨眼、鼠标视线与耳尾反馈。 |
| 关联实现 | [BongoCat](https://github.com/ayangweb/BongoCat) 仅对照真实操作驱动的视觉节拍。对照 [Windows Raw Input](https://learn.microsoft.com/en-us/windows/win32/inputdev/using-raw-input) 和 Unity 当前窗口的输入所有权，本轮不更改窗口注册。Unity 短肢骨架、捏脸权重、隐私降级和 Player 存档都需工程内验证。 |

## 旧版复测

PetCreator 场景相机已挂 DesktopInputActivity，lab 与 simulate 为 0，devices 六个引用。PetCreatorUI.Update 设置相机，DesktopInputActivity.Update 恢复骨骼，LateUpdate 在 Animator 之后执行。旧版隔离场景实测两个 Mitten 都存在，触发后第 2 帧展开权重 0.267，第 8 帧才完全展开。旧动作长 65–170 ms，展开需 125 ms，目标本身又随缩放移动，短击容易发生在准备尚未完成时。旧键盘没有可读字母，同一键帽承担多键，浅色爪与身体对比弱。另一个问题是按虚拟键序号而非屏幕方向分手。未发现所有环境统一失效的证据。旧记录见 [基线](../Validation/Typing/baseline.txt)。捏宠未点完成、设备开关关闭、模拟状态或其它双手设备占用均可能让键盘不出现。

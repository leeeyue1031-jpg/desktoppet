# Vanilla 动作目录

以下 42 个是动作入口，其中 10 个取自 KayKit，3 个使用原工程动画。其余为运行时程序化姿态、表情及组合，共用部分运动曲线。缩略图来自本项目模型的实际相机画面。

![动作联系表](../Assets/DesktopPet/Resources/MotionSheet.png)

| 序号 | 动作 | 来源或原 Action | 适配情况与限制 |
|---|---|---|---|
| 1 | Idle | 工程原动画 | 已在动作库播放 |
| 2 | Walk | 工程原动画 | 移动，无足底锁定 |
| 3 | Run | KayKit · Running_A_Rig | 移动，无足底锁定 |
| 4 | Jump | KayKit · Jump_Full_Short_Rig | 有限通道转移，叠加姿态 |
| 5 | Land | KayKit · Jump_Land_Rig | 有限通道转移，叠加姿态 |
| 6 | SitDown | KayKit · Sit_Floor_Down_Rig | 缩放和躯干适配，非完整伏地接触 |
| 7 | SitIdle | KayKit · Sit_Floor_Idle_Rig | 缩放和躯干适配，非完整伏地接触 |
| 8 | StandUp | KayKit · Sit_Floor_StandUp_Rig | 有限通道转移，叠加姿态 |
| 9 | LieDown | KayKit · Lie_Down_Rig | 缩放和躯干适配，非完整伏地接触 |
| 10 | RollOver | 工程程序姿态 | 已在动作库播放 |
| 11 | Sleep | KayKit · Lie_Idle_Rig | 缩放和躯干适配，非完整伏地接触 |
| 12 | WakeUp | KayKit · Lie_StandUp_Rig | 有限通道转移，叠加姿态 |
| 13 | Stretch | 工程程序姿态 | 已在动作库播放 |
| 14 | Yawn | 工程程序姿态 | 已在动作库播放 |
| 15 | GroomFace | 工程程序姿态 | 共用手部动作，未配食物和杯具 |
| 16 | ScratchHead | 工程程序姿态 | 共用手部动作，未配食物和杯具 |
| 17 | Think | 工程程序姿态 | 共用手部动作，未配食物和杯具 |
| 18 | Read | 工程程序姿态 | CC0 书本与页片，手部目标 |
| 19 | TurnPage | 工程程序姿态 | CC0 书本与页片，手部目标 |
| 20 | Eat | 工程程序姿态 | 共用手部动作，未配食物和杯具 |
| 21 | Drink | 工程程序姿态 | 共用手部动作，未配食物和杯具 |
| 22 | WatchVideo | 工程程序姿态 | 小电视与摆腿，未制作爆米花 |
| 23 | Wave | 工程原动画 | 已在动作库播放 |
| 24 | PetReaction | 工程程序姿态 | 已在动作库播放 |
| 25 | PokeReaction | 工程程序姿态 | 已在动作库播放 |
| 26 | PickedUp | 工程程序姿态 | 已测动作入口，拖动过程需实机走查 |
| 27 | Dangling | 工程程序姿态 | 已测动作入口，拖动过程需实机走查 |
| 28 | Struggle | 工程程序姿态 | 已测动作入口，拖动过程需实机走查 |
| 29 | PutDown | 工程程序姿态 | 已在动作库播放 |
| 30 | LandingBounce | 工程程序姿态 | 已测动作入口，拖动过程需实机走查 |
| 31 | Happy | 工程情绪层 | 临时表情和姿态，部分共用曲线 |
| 32 | Excited | 工程情绪层 | 临时表情和姿态，部分共用曲线 |
| 33 | Sad | 工程情绪层 | 临时表情和姿态，部分共用曲线 |
| 34 | Cry | 工程情绪层 | 临时表情和姿态，部分共用曲线 |
| 35 | Angry | 工程情绪层 | 临时表情和姿态，部分共用曲线 |
| 36 | Surprised | 工程情绪层 | 临时表情和姿态，部分共用曲线 |
| 37 | Shy | 工程情绪层 | 临时表情和姿态，部分共用曲线 |
| 38 | Sleepy | 工程情绪层 | 临时表情和姿态，部分共用曲线 |
| 39 | Curious | 工程情绪层 | 临时表情和姿态，部分共用曲线 |
| 40 | Bored | 工程情绪层 | 临时表情和姿态，部分共用曲线 |
| 41 | Celebrate | KayKit · Cheer_Rig | 有限通道转移，叠加姿态 |
| 42 | Dance | 工程情绪层 | 临时表情和姿态，部分共用曲线 |

- KayKit 版本及授权见 [来源](THIRD_PARTY_RESOURCES.md)。原始路径 ArtSource/KayKit/Knight.glb，书本同目录 spellbook_open.fbx。CC0。Tools/Blender/retarget.py 先支持 --pilot 三段，再批量转移。输出 ArtSource/Blender/Character/Companion.blend 内 Companion_ 前缀 Action，以及 Assets/DesktopPet/Resources/CompanionMotion.json。书本采样由 Tools/Blender/book.py 生成 OpenBook.json。运行数据可由源素材重建，手动编辑后的 Blender Action 不会自动同步回 JSON。
- 工程原动画由 ArtSource/Blender/Character/Vanilla_Recovered.blend 与 Assets/DesktopPet/Animations/Pet.controller 对应。工程程序姿态位于 Assets/DesktopPet/Scripts/Devices/CompanionLife.cs、CompanionMood.cs、CompanionPastime.cs。沿用本工程原有权属，不对外宣称 CC0。
- 设备动作按事件播放，无固定频率动画片段。按键、键帽和双手分工由 PawKeyboard 实现。点击、滚轮、移动由 PawMouse 实现。耳机出现、收起与律动由 PlayerConnection、PropMotion、PetDevicePose 叠加。PadSampler 和 PetDevicePose 管理握柄、摇杆、按键、肩键与扳机。DrawingInput 管理持笔、压感与抬笔。眼睛跟踪、呼吸、眨眼、头耳尾和呆毛分别由 PetPreview、PetDevicePose 和 CompanionLife 提供。均为工程内实现，验证边界见 TEST_REPORT。

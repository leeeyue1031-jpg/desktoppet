# KuroCat 源码研究 · Phase 0

范围为上游 main 的五个指定模块及其互相调用的建模、输入和渲染路径。行号对应本次读取的版本。桌面宿主、AI 服务、音频和影片扩展不属于移植范围。

|源码与定位|实际机制|在 Momo 中的取舍|
|---|---|---|
|[catEngine3d.ts](https://github.com/qianyiai/KuroCat/blob/main/src/catEngine3d.ts#L1634) 构造器、deformCatBody、placeHeadAndCollar|从腹底到头顶共用一条向心 Catmull–Rom 母线，48 段弧长采样、56 份环向细分，另保留高密度轮廓供查询。深度系数烘进顶点，随后计算法线并复制静止位置。脸部挂点按同一脊柱权重移动，项圈用局部半径和弯曲斜率调整。|以自家图集的轮廓标出脸颊、肩、下摆高度。截面取 (rx cos θ, y, rz sin θ)，允许下摆随 θ 起伏。封闭上下极点、统一绕序，耳根嵌入头部，正面及小角度转头检查交界。|
|[keyboard3d.ts](https://github.com/qianyiai/KuroCat/blob/main/src/keyboard3d.ts#L22) Spring1D/3D、TaperTube3D、mergeStaticGeometries|角频率 ω=2πf，加速度为 ω²(target−x)−2ζωv。每帧分为 ceil(240Δt) 个子步，先更新速度再积分位置；kick 直接增加速度。管体预先分配中心点和环向三角函数表，沿曲线用切线及两个垂向量铺设可变半径环。静态几何合并以减少提交。|尾巴与垂耳复用管体缓冲；打字脉冲改变爪的目标与冲量。底座合批、可动键帽单独更新，道具独立管理。长暂停后重置时间基准，限制追帧成本。|
|[furShader3d.ts](https://github.com/qianyiai/KuroCat/blob/main/src/furShader3d.ts#L479) createMaterial、applyPalette|材质按部位编译，rest 和 along 提供随身体运动的花纹坐标。腹部横向膨胀、脊柱侧移、压低及绕头心的 YXZ 旋转依高度平滑混合，局部法线随动。片元用 uShade 控制遮蔽、边缘和明暗的贡献。|先用 Built-In 不透明 Unlit 和深度测试，眼睛用纯色，胸前星形用静止坐标遮罩。Windows 的透明由背景色键负责。仅在 CPU 原型测出瓶颈后比较 GPU 路径。|
|[catSkins.ts](https://github.com/qianyiai/KuroCat/blob/main/src/catSkins.ts#L183) resolveCatContour|外观输入解析为明确的脸形、耳形、瞳孔、鼻嘴类型，缺省值或未识别值走默认分支。3D 端另有轮廓更新路径，色板可单独应用。|配置保存形体、色板和挂件，生成前归一化。颜色变化只改渲染属性，形体变化才重建几何。不同拓扑另选角色适配器。|
|[catEngine.ts](https://github.com/qianyiai/KuroCat/blob/main/src/catEngine.ts#L4008) idle 动作与耳部绘制|打盹、哈欠以归一化动作时间计算眼睑、点头和倾斜目标。例如哈欠用两段 smoothstep 的乘积形成起落包络，耳朵单独接受冲量；Canvas 在局部坐标画 Bézier、椭圆及内耳，再恢复坐标。|基础行为只选一个，呼吸、眨眼、耳尾惯性按连续权重叠加；用模型局部锚点表达相同关系。|

3D 引擎采用 22° 透视。渲染循环区分活跃与空闲唤醒，resize 对像素倍率设上限。Unity 需分别测量角色更新和全屏透明窗口的成本，WebGL 侧的数字不能用作 Windows Player 的性能数据。

上游仓库标注 [MIT](https://github.com/qianyiai/KuroCat/blob/main/LICENSE)。本阶段仅作源码研究。后续若实际移植代码，在 THIRD_PARTY_NOTICES.md 和分发包中保留相应版权及许可证文本。皮肤、字体、音效、影片须按各自来源核验。现有睡眠图集的授权记录见工程根目录 THIRD_PARTY_NOTICES.md。

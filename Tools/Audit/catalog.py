"""Generate a bilingual inventory from AssetDatabase and Blender evidence."""
from pathlib import Path
import hashlib,json,re,zipfile,collections
root=Path(__file__).resolve().parents[2]
out=root/'Docs/Validation/Labs'
rows=[r.split('\t') for r in (out/'Inventory.tsv').read_text(encoding='utf-8-sig').splitlines()]
scripts=dict(zip('PetLook PetPreview TypingSession SaveStore GrowthConfig PetModel Friends SleepSpriteImporter PrototypeBuilder PreviewProof PlayReview PetPreviewMenu GhostCatShapeEditor GhostCatPreviewCapture DeviceImport BuildPreview ShapeCurve PetAppearance GhostCatPreview GhostCatGeometry AppearanceData RuntimeSmoke PetView PetInterface PetApp RuntimeTests AppearanceTests PetTests DesktopWindow InspectionLab AssetBrowser LabReview'.split(),'外观与色板 捏脸面板 打字计分 存档 成长参数 养成模拟 好友接口 睡眠帧导入 原型构建 外观截图 动作回归 旧预览菜单 曲线编辑器 曲线猫截图 道具导入 角色导入 轮廓曲线 宠物外观 曲线猫预览 程序化几何 形状数据 运行冒烟 角色显示 游戏面板 主程序 运行测试 外观测试 模拟测试 桌面窗口 验收室控制 资产浏览器 场景回归'.split()))
names={'01_CharacterLab':'角色验收室','02_PropLab':'道具验收室','03_AnimationLab':'动画实验室','04_InteractionLab':'交互试配','PetTest':'旧版测试场景','URP2DSceneTemplate':'二维场景模板','Default':'默认捏脸数据','GhostFlat':'曲线猫平涂','Paper':'纸感着色','AnimalCoat':'动物花纹函数','Momo':'默认曲线猫','Mint':'薄荷猫','Lilac':'香芋猫','GrowthConfig':'养成配置','Pet':'角色控制器','Vanilla':'奶油星','InputSystem_Actions':'输入动作表','DefaultVolumeProfile':'默认后处理','UniversalRenderPipelineGlobalSettings':'通用管线全局设置','Renderer2D':'二维渲染器','UniversalRP':'通用渲染管线','Lit2DSceneTemplate':'二维光照模板'}
moving={'Keyboard':'34 键，Space 和 Key 行列','Mouse':'Click_Left/Right、ScrollWheel','Gamepad':'Stick、DPad、Button、Shoulder、Menu','Headphones':'Headband、Hinge、CupPivot、Cushion','Earbuds':'LidHinge、Bud_Left/Right','DrawingTablet':'Stylus、Shortcut、Tip、Grip','Vanilla':'11 骨，左右耳手脚、头、躯干、尾、呆毛'}
use={'.cs':'实现对应职责，双击读源码，Editor 与测试脚本无需挂载；看 Console 和对应入口','.mat':'表面着色，复制后拖至 Renderer，确认无洋红','.png':'贴图或睡眠帧，选中查看 Inspector 预览和切片','.json':'配置或帧坐标，双击核对字段与对应资源','.fbx':'源模型，拖入空场景，旋转检查轮廓及绑定','.prefab':'装配实例，拖到 Hierarchy，Play 核对引用','.anim':'骨骼运动，在 03 选片并逐帧检查首尾','.controller':'状态机，拖入 Animator 的 Controller，检查三状态与默认入口','.unity':'双击打开，Play 查看层级、画面和 Console','.asset':'配置，选中看 Inspector 引用和数值','.shader':'材质着色，放到材质 Shader 槽，查看渲染及错误','.cginc':'由 Paper 引用，核对花纹切换','.asmdef':'限定程序集，Inspector 核对平台和引用','.inputactions':'输入映射，双击看绑定','.scenetemplate':'模板，File > New Scene 检查模板依赖'}
lines=['# DesktopPet 资产目录','', '路径相对 E:/unityproject/DesktopPet。按 Ctrl+F 搜索英文名。统计含所有隐藏换装件；导入顶点含法线与 UV 拆点。直接依赖来自 Unity，运行时按名称加载、系统 API 和脚本内隐式依赖需结合源码。通过只覆盖该行写明的验收范围。所有源文件均可编辑，建议先复制。','', '## Unity 项目文件','']
for path,cn,kind,details,deps in sorted(rows):
 f=Path(path);k=f.stem;e=f.suffix
 title=scripts.get(k,k) if e=='.cs' else names.get(k,cn)
 if k.startswith('spritesheet'):title=('睡眠运行图' if 'Resources' in path else '睡眠源图或帧表')+k[-1]
 if e=='.asmdef':title='程序集 '+k
 if e=='.mat' and k=='Vanilla':title='香草材质'
 status='已登记，未单项验证';issue='需按用途复核'
 if e=='.unity':status='通过场景启动检查';issue='未覆盖全部交互'
 if e=='.anim':status='通过 03 采样';issue='仅适配 Vanilla'
 if e in ['.fbx','.prefab'] and k in moving:status='已导入，见验收截图';issue='全组合贴合待复核'
 if e=='.cs':status='编译通过';issue='编译不证明逻辑覆盖'
 if e=='.mat':status='已导入';issue='共享材质会联动'
 if k=='Renderer2D':status='存在问题';issue='探针调试资源有六个未解析 GUID，见 Validation/Labs/Changes.md'
 if k=='PetApp' and e=='.prefab':issue='运行时生成角色，零静态网格属预期'
 if 'InteractionLab' in k:status='部分完成';issue='单骨对准，目标可能超出臂长'
 if e=='.fbx' and k=='Vanilla':issue='内嵌动作可能覆盖形态键，优先用独立 anim'
 lines.extend([f'### {title} · {k}（{kind}）','',f'- 路径 [{path}](../{path})',f'- 用途、操作与验收：{title}。{use.get(e,"在 Project 选中查看 Inspector")}。',f'- 状态：{status}。{issue}。修改方式：'+('编辑 Blender 后重新导出' if e=='.fbx' else '可编辑，优先复制修改')+'。',f'- 直接依赖：{deps or "未报告外部资产引用"}'])
 if details:lines.append('- 实测：'+details+('。可动件 '+moving[k] if k in moving else ''))
 lines.append('')
lines.extend(['## Blender 源文件与动作',''])
for path in sorted((root/'ArtSource').rglob('*.blend')):
 k=path.stem
 title=next((a[1] for a in rows if a[0].endswith('/'+k+'.fbx')),'六件合集' if k=='Collection' else '恢复版奶油星')
 lines.extend([f'### {title} · {k}', '',f'[{path.relative_to(root).as_posix()}](../{path.relative_to(root).as_posix()}) · 可编辑 Blender 工程 · 依赖 Blender 4.3.2。打开检查网格与挂点，Unity 中使用对应 FBX。'+('由当前脚本恢复，非原始手改文件。Action Editor 中 Idle 2 秒、Walk 1 秒、Wave 1.5 秒，均为 Vanilla 循环动作，无道具依赖。' if k=='Vanilla_Recovered' else '已核对实模文件；合集为摆拍副本，单件修改后需重建合集。'), ''])
 if (out/'blender.json').exists():lines.append(str(json.loads((out/'blender.json').read_text())[k])+'。可动件 '+moving.get(k,moving['Vanilla'] if 'Vanilla' in k else '见六件独立文件')+'。\n')
lines.extend(['## 逐网格骨骼、形态键与工具','', '以下数据直接读取导入的 SkinnedMeshRenderer。形态键可在 Head、Body 等对象的 BlendShapes 调节，动作用 03 检查。每一行依次为网格、骨骼、形态键。','', '~~~', (out/'Vanilla-fbx.txt').read_text(encoding='utf-8-sig'),'~~~',''])
for f in sorted((root/'Tools').rglob('*.py')):lines.append('- 自动化工具 · '+str(f.relative_to(root))+' · 可编辑，按 README 或脚本入口执行，重建前另存。')
(root/'Docs/AssetCatalog.md').write_text('\n'.join(lines),encoding='utf8')
dups=collections.defaultdict(list)
for path,*_ in rows:dups[hashlib.sha256((root/path).read_bytes()).hexdigest()].append(path)
groups=[g for g in dups.values() if len(g)>1]
(out/'Duplicates.md').write_text('# 重复与待复核文件\n\n'+('\n'.join('- 同内容：'+' / '.join(g) for g in groups) or 'Unity 主资产无相同 SHA-256。')+'\n\nSleepSource 与 Resources/Sleep 分别用于源帧和运行时加载。原型 PetTest、URP2DSceneTemplate 及 Settings 下管线设置需确认模板用途。Vanilla 内嵌动作与独立动作同名，独立版本去除了恒定形变曲线。ArtSource 中的 ZIP 是归档。均保留。',encoding='utf8')
print(len(rows),len(groups))


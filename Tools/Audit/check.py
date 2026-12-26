from pathlib import Path
import zipfile,re,collections,hashlib,os
os.chdir(Path(__file__).resolve().parents[2])
d=Path('Docs/Validation/Labs')
z=zipfile.ZipFile('../DesktopPet_before_labs_20261220_184859.zip')
before={p for p in z.namelist() if not p.endswith('/')}
after={p.as_posix() for p in Path('Assets').rglob('*') if p.is_file()}
old={p for p in before if p.startswith('Assets/')}
changed=sorted(p for p in old&after if z.read(p)!=Path(p).read_bytes())
rows=[l.split('\t') for l in (d/'Inventory.tsv').read_text(encoding='utf-8-sig').splitlines()]
missing=sorted(p for p in after-{r[0] for r in rows} if not p.endswith('.meta'))
def tree(paths):
 return '\n'.join(sorted(set('/'.join(p.split('/')[:-1]) for p in paths if p.startswith(('Assets/','Tools/','Docs/','ArtSource/')))))
ids=set()
for root in ['Assets','Library/PackageCache','Packages']:
 for p in Path(root).rglob('*.meta'):
  m=re.search(rb'(?m)^guid: (\w{32})',p.read_bytes()[:512])
  if m:ids.add(m[1])
bad=set()
for p in after:
 if Path(p).suffix in ['.unity','.prefab','.mat','.controller','.anim','.asset','.meta']:
  for g in re.findall(rb'guid: ([0-9a-f]{32})',Path(p).read_bytes()):
   if g not in ids and not g.startswith(b'0000000000000000'):bad.add(p+' '+g.decode())
print(len(old),len(after),changed,missing,len(bad),collections.Counter(r[2] for r in rows))
report=f"""# 整理前后对照
备份 {z.filename}，CRC 首个损坏项 {z.testzip() or '无'}。Assets 含 meta 从 {len(old)} 到 {len(after)}。仅比较备份覆盖的目录，排除 Unity 缓存。
- 原 Assets 路径缺失 {sorted(old-after)}
- 原 Assets 字节发生变化 {changed}
- 未进入主资产表的非 meta 文件 {missing}
- Unity 主资产类型 {dict(collections.Counter(r[2] for r in rows))}
- 未解析的外部 GUID 共 {len(bad)} 项。检查场景、预制体、材质、控制器、动画、asset 与 meta 的文本引用，对照 Assets、Packages 和包缓存，跳过引擎内置标识。未验证内部 fileID、运行时拼接路径与二进制内容。

~~~
{chr(10).join(sorted(bad))}
~~~

## 整理前有文件的目录
~~~
{tree(before)}
~~~
## 整理后有文件的目录
~~~
{tree({p.as_posix() for root in ['Assets','Tools','Docs','ArtSource'] for p in Path(root).rglob('*') if p.is_file()})}
~~~
"""
(d/'Changes.md').write_text(report,encoding='utf8')

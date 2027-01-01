from pathlib import Path
import re,json
scene=Path('Assets/Scenes/SampleScene.unity').read_text(encoding='utf-8-sig')
objects={int(m[2]):(int(m[1]),m[3]) for m in re.finditer(r'^--- !u!(\d+) &(-?\d+)\r?\n(.*?)(?=^--- !u!|\Z)',scene,re.M|re.S)}
names={}; scripts={}
for p in Path('Assets/Scripts').glob('*.cs.meta'):
 m=re.search('guid: (\w+)',p.read_text());scripts[m[1]]=p.stem if m else '?'
def field(s,k):
 m=re.search(r'^  '+re.escape(k)+r': (.*)$',s,re.M);return m[1] if m else None
def ref(s,k):
 v=field(s,k);m=re.search('fileID: (-?\d+)',v or '');return int(m[1]) if m else 0
def name(i):return field(objects[i][1],'m_Name') if i in objects else '?'
def children(s):
 m=re.search(r'  m_Children:\s*\n((?:  - .*\n)*)',s);return [int(n) for n in re.findall('fileID: (\d+)',m[1])] if m else []
def comps(go):return [int(n) for n in re.findall('component: {fileID: (\d+)}',objects[go][1])]
def describe(c):
 ty,s=objects[c];m=re.search(r'm_Script: .*guid: (\w+)',s);return scripts.get(m[1],m[1]) if m else str(ty)
uis=[(i,s) for i,(t,s) in objects.items() if t==114 and 'guid: 8c3e4970774ddf446a1952e4f776fca4' in s]
for i,s in uis:
 print('UIManager',i,'GO',ref(s,'m_GameObject'));print(s)
 menu=ref(s,'mainMenuPanel');canvas=ref(s,'m_GameObject');print('CANVAS COMPONENTS',[(n,describe(n)) for n in comps(canvas)])
 def tree(i,d=0):
  ty,s=objects[i];go=ref(s,'m_GameObject');print('  '*d+f'{i} {name(go)} active={field(objects[go][1],"m_IsActive")} '+str({k:field(s,k) for k in ['m_AnchorMin','m_AnchorMax','m_Pivot','m_AnchoredPosition','m_SizeDelta','m_LocalScale']}));
  if d<2:
   for n in children(s):tree(n,d+1)
 print('MENU TREE');tree(menu)
 for n in comps(canvas):
  if describe(n) in ['SceneUILayout','ShopUI','ProgressUI','1','223'] or 'm_UiScaleMode:' in objects[n][1]: print('COMPONENT',describe(n),n,objects[n][1][:1700])

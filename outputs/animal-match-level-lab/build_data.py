import re,json,base64,io,hashlib
from pathlib import Path
import openpyxl
from PIL import Image

root=Path(__file__).resolve().parents[2]
out=Path(__file__).resolve().parent
asset=root/'Assets/Resources/LevelDatabase.asset'
text=asset.read_text(encoding='utf-8-sig')
head,body=text.split('  levels:\n',1)
def value(s):
 s=s.strip().strip('"')
 try:return float(s) if '.' in s else int(s)
 except ValueError:return s
levels=[]
for block in re.split(r'(?m)^  - id: ',body)[1:]:
 lines=block.splitlines();lv={'id':lines[0].strip(),'challenge':{},'cells':[]}
 in_cells=False;challenge=False;cell=None
 for line in lines[1:]:
  if line.strip()=='cells:':in_cells=True;continue
  if in_cells:
   m=re.match(r'    - empty: (\d+)',line)
   if m:cell={'empty':bool(int(m[1]))};lv['cells'].append(cell);continue
   m=re.match(r'      (animalID|state): (\d+)',line)
   if m and cell is not None:cell[m[1]]=int(m[2])
   continue
  if line.strip()=='challenge:':challenge=True;continue
  m=re.match(r'      (\w+): (.*)',line)
  if challenge and m:lv['challenge'][m[1]]=value(m[2]);continue
  m=re.match(r'    (\w+): (.*)',line)
  if m:challenge=False;lv[m[1]]=value(m[2])
 lv['number']=len(levels)+1;levels.append(lv)
assert len(levels)==50
source=Path(r'C:\Users\ADMIN\Downloads\Game thực hiện.xlsx')
w=openpyxl.load_workbook(source,data_only=True)
ws=w['50 Levels'];layout=w['Xếp level'];model=w['Mô hình độ khó']
headers={}
for row in layout:
 if isinstance(row[0].value,str):
  m=re.match(r'LEVEL\s+(\d+)\s+(\d+)×(\d+)',row[0].value)
  if m:headers[int(m[1])]=(row[0].row,int(m[2]),int(m[3]))
roles={str(model.cell(r,1).value):float(model.cell(r,2).value) for r in range(35,40)}
diffs=[]
for i,lv in enumerate(levels):
 r=i+2;start,h,cols=headers[i+1];ec=[]
 for y in range(h):
  for x in range(cols):
   s=str(layout.cell(start+2+y,2+x).value or '')
   if s=='VOID':ec.append({'empty':True,'animalID':0,'state':0})
   else:
    m=re.match(r'([A-P])\d+([~#]?)$',s)
    assert m,(i+1,y,x,s)
    ec.append({'empty':False,'animalID':ord(m[1])-65,'state':{'':0,'~':1,'#':3}[m[2]]})
 same=(lv['rows']==h and lv['columns']==cols and all(a['empty']==b['empty'] and (a['empty'] or (a['animalID']==b['animalID'] and a['state']==b['state'])) for a,b in zip(lv['cells'],ec)))
 assert same,('board mismatch',i+1)
 goal={'Combo':4,'Nước':1,'Đất':2,'Nước và đất':3}[ws.cell(r,33).value]
 excel={'timer':ws.cell(r,16).value,'gravity':{'None':0,'Down':1,'Up':2,'Left':3,'Right':4}[ws.cell(r,11).value], 'challenge':{'timeRemainingFraction':ws.cell(r,31).value,'goal':goal,'turnLimit':int(ws.cell(r,34).value),'comboTarget':int(ws.cell(r,35).value)}}
 lv['role']=ws.cell(r,3).value;lv['focus']=ws.cell(r,4).value;lv['stage']=ws.cell(r,2).value
 lv['excel']=excel;lv['reference']={k:ws.cell(r,c).value for k,c in [('L',12),('angle',13),('shift',15),('D1',27),('Tref',40),('B',45),('D2',46),('D3',49)]}
 if abs(lv['timeLimit']-excel['timer'])>.01:diffs.append({'level':i+1,'unity':lv['timeLimit'],'excel':excel['timer']})
guids=re.findall(r'guid: ([0-9a-f]{32})',head.split('animalSprites:',1)[1])
lookup={}
for p in (root/'Assets').rglob('*.meta'):
 try:
  m=re.search(r'(?m)^guid: ([0-9a-f]{32})',p.read_text(encoding='utf-8-sig'))
  if m and m[1] in guids:lookup[m[1]]=Path(str(p)[:-5])
 except UnicodeError:pass
icons=[]
names=['Chó','Cáo','Mèo','Gấu trúc','Ếch','Thỏ','Voi','Hổ','Sư tử','Khỉ','Heo','Gấu','Cừu','Bò','Gà','Cánh cụt']
for i,g in enumerate(guids):
 p=lookup[g];im=Image.open(p).convert('RGBA');im.thumbnail((144,144),Image.Resampling.LANCZOS);bio=io.BytesIO();im.save(bio,format='PNG',optimize=True)
 icons.append({'id':i,'name':p.stem,'src':'data:image/png;base64,'+base64.b64encode(bio.getvalue()).decode()})
pack={'format':'animal-match-lab-v1','title':'Animal Match Level Lab','source':{'unity':'Assets/Resources/LevelDatabase.asset','excel':source.name,'boardMatchCount':50,'timerDifferences':diffs,'assetSha256':hashlib.sha256(asset.read_bytes()).hexdigest()},'weights':[model.cell(r,2).value for r in range(2,9)],'parameters':{str(r):model.cell(r,2).value for r in range(11,30)},'roles':roles,'icons':icons,'levels':levels}
(out/'data.json').write_text(json.dumps(pack,ensure_ascii=False,separators=(',',':')),encoding='utf-8')
print('Extracted',len(levels),'levels;',len(icons),'icons;',len(diffs),'timer differences. All layouts match Excel.')

from pathlib import Path
from PIL import Image
from io import BytesIO
import base64,html,math

root=Path(__file__).parent
groups=[('BUTTONS AND TABS',['Assets/Art/CacaoUI/Button__Primary.png','Assets/Art/CacaoUI/Button__Secondary.png','Assets/Art/Resources/TabButtons/Blue.png','Assets/Art/Resources/TabButtons/Green.png','Assets/Art/CacaoUI/TabAccessoriesBlue.png','Assets/Art/Resources/ReviewedUI/VioletBlue.png']),
('ICONS',sorted(str(p.relative_to(root)) for p in (root/'Assets/Art/CacaoUI').glob('Icon__*.png'))),
('PANELS AND HEADERS',sorted(str(p.relative_to(root)) for p in (root/'Assets/Art/CacaoUI').glob('Panel__*.png'))+['Assets/Art/CacaoUI/Plate__Status.png','Assets/Art/CacaoUI/Frame__BoardAdaptive.png']),
('FEATURE FRAMES',sorted(str(p.relative_to(root)) for p in (root/'Assets/Art/Resources/CafeFrames').glob('*.png'))),
('REWARD CARDS',sorted(str(p.relative_to(root)) for p in (root/'Assets/Art/Resources/RewardFrames').glob('*.png'))),
('PROGRESS AND STATUS',sorted(str(p.relative_to(root)) for p in (root/'Assets/Art/Resources/StarBar').glob('*.png'))+sorted(str(p.relative_to(root)) for p in (root/'Assets/Art/Resources/CafeUIDetails').glob('*.png'))),
('SPECIAL EVENT AND RANKING',['Assets/Art/Resources/ReviewedUI/'+s+'.png' for s in ['VioletActivities','VioletMilestone','RankGold','RankSilver','RankBronze','Milestone','Common','Tray','LoadingCoffee']])]
body=[];y=160;count=0
for heading,files in groups:
 body.append(f'<g id="section-{count}"><text x="60" y="{y}" font-size="27" font-weight="bold" fill="#65391f">{heading}</text>')
 y+=24
 for i,file in enumerate(files):
  path=root/file
  if not path.exists():continue
  x=60+i%6*280;top=y+i//6*225
  with Image.open(path) as im:
   original=im.size
   im=im.convert('RGBA');im.thumbnail((560,320))
   stream=BytesIO();im.save(stream,format='PNG')
  encoded=base64.b64encode(stream.getvalue()).decode()
  label=html.escape(path.stem.replace('__',' / ').replace('_',' '))
  body.append(f'<g id="component-{count}"><title>{html.escape(file)}</title><rect x="{x}" y="{top}" width="260" height="207" rx="14" fill="#fffaf0" stroke="#ddc7a4"/><image x="{x+14}" y="{top+12}" width="232" height="145" preserveAspectRatio="xMidYMid meet" href="data:image/png;base64,{encoded}"/><text x="{x+130}" y="{top+178}" text-anchor="middle" font-size="14" fill="#65391f">{label}</text><text x="{x+130}" y="{top+195}" text-anchor="middle" font-size="11" fill="#967856">{original[0]} × {original[1]} px source</text></g>')
  count+=1
 y+=math.ceil(len(files)/6)*225+48
 body.append('</g>')
svg=f'<svg xmlns="http://www.w3.org/2000/svg" width="1800" height="{y+20}" viewBox="0 0 1800 {y+20}" font-family="Arial, sans-serif"><title>Animal Match UI Component Library</title><rect width="1800" height="{y+20}" fill="#f4e6cc"/><text x="60" y="70" font-size="42" font-weight="bold" fill="#65391f">ANIMAL MATCH · UI COMPONENTS</text><text x="60" y="110" font-size="19" fill="#896341">Game artwork / individual image layers / original aspect ratios</text>'+''.join(body)+'</svg>'
out=root/'Figma Export';out.mkdir(exist_ok=True)
target=out/'Animal Match - UI Components.svg';target.write_text(svg,encoding='utf-8')
print(target);print('Components:',count,'Canvas:',1800,y+20)

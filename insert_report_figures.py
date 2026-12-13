from pathlib import Path
from docx import Document
from docx.shared import Inches
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.oxml import OxmlElement
from docx.text.paragraph import Paragraph

root=Path(__file__).parent
folder=root/'Report Output'
d=Document(folder/'Bao_cao_Game_UI_Animal_Match_Da_chinh.docx')
art=Path(r'C:\Users\ADMIN\Downloads\AnimalMatch_TaiLieu_ThietKe_BaoCao\UI Previews\Animal Match SVG Review')
mapping={
'Hình 1-1':['Main - Main Menu'],
'Hình 1-2':['Gameplay - Gameplay Water And Stone'],
'Hình 2-2':['wireframes'],
'Hình 3-2':['Loading - Startup Loading','Loading - Play Loading','Main - Main Menu'],
'Hình 3-3':['Main - Select Level','Tutorials - Medal Goals Popup'],
'Hình 3-4':['Gameplay - Gameplay'],
'Hình 3-5':['Gameplay - Victory Gold','Gameplay - Level Failed','Gameplay - No More Moves'],
'Hình 3-6':['Shop - Boosters','Decorate - PLANTS','Achievements - All','Character - Characters'],
'Hình 3-7':['Activities - Daily Tasks','Activities - First Seven Days','Rewards - Daily Check In','Main - Settings'],
'Hình 3-8':['Tutorials - Water Mechanic Popup','Tutorials - First Hint Reward','Shop - Purchase Successful']}
count=0
for p in list(d.paragraphs):
 # The list of figures uses a period; actual caption paragraphs use a colon.
 for label,files in mapping.items():
  if p.text.startswith(label+':'):
   section=d.sections[0]
   width=section.page_width-section.left_margin-section.right_margin
   for file in files:
    path=folder/'figures'/(file+'.png')
    if not path.exists():raise FileNotFoundError(path)
    node=OxmlElement('w:p');p._p.addprevious(node)
    imagep=Paragraph(node,p._parent);imagep.alignment=WD_ALIGN_PARAGRAPH.CENTER
    imagep.paragraph_format.keep_with_next=False
    imagep.add_run().add_picture(str(path),width=width)
    count+=1
   p.paragraph_format.keep_with_next=False
   break
target=folder/'Bao_cao_Game_UI_Animal_Match_Anh_SVG_Moi.docx'
d.save(target)
print(target);print('Inserted images:',count)

from pathlib import Path
p=Path(__file__).resolve().parent
template=(p/'template.html').read_text(encoding='utf-8')
for name,filename in [('PACK','data.json'),('ENGINE','engine.js'),('APP','app.js')]:
 text=(p/filename).read_text(encoding='utf-8').replace('</script',r'<\/script')
 template=template.replace('__'+name+'__',text)
(p/'Animal_Match_Level_Lab.html').write_text(template,encoding='utf-8')
print('Created offline HTML:',len(template.encode('utf-8')),'bytes')

import pathlib,json,shutil
root=pathlib.Path.cwd().resolve();manifest_path=root/'docs/organization/asset-map.json';data=json.loads(manifest_path.read_text())
def move(a,b):
 src=(root/a).resolve();dst=(root/b).resolve()
 if not src.is_relative_to(root) or not dst.is_relative_to(root):raise RuntimeError('Outside workspace')
 if not src.exists():return
 if dst.exists():raise RuntimeError('Occupied destination '+str(dst))
 dst.parent.mkdir(parents=True,exist_ok=True);shutil.move(str(src),str(dst))
for entry in data['external']:move(entry['original'],entry['destination'])
changes=[]
for p in list(pathlib.Path('tools').rglob('*')):
 if not p.is_file() or any(k in p.parts for k in ['Organization','Archive','Validation','Environment']):continue
 old=p.as_posix();name=p.name
 if p.parent==pathlib.Path('tools'):
  group='Validation' if name.startswith(('validate_','compare_')) else 'Art' if name.startswith('generate_') else 'Archive'
  dest='tools/'+group+'/'+name
 elif p.parts[1]=='Environment32':
  group='Environment' if name=='ImportPalette.cs' else 'Validation' if name.startswith('Validate') else 'Archive'
  dest='tools/'+group+'/Environment32/'+name
 else:continue
 move(old,dest);changes.append(dict(original=old,destination=dest))
for entry in changes:
 if not any(e['original']==entry['original'] for e in data['external']):data['external'].append(entry)
if pathlib.Path('old').exists():
 move('old','Backups/Imports/old');data['external'].append(dict(original='old',destination='Backups/Imports/old'))
manifest_path.write_text(json.dumps(data,indent=2),encoding='utf-8')
print('Production sources and staging relocated; tools moved:',len(changes))

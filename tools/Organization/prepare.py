import pathlib,json,re,zipfile,datetime,hashlib
root=pathlib.Path.cwd();backup=root/'Backups/Organization-20261027-001320';backup.mkdir(parents=True,exist_ok=True)
with zipfile.ZipFile(backup/'project-source.zip','a',zipfile.ZIP_DEFLATED,compresslevel=1) as z:
 for folder in []:
  for p in (root/folder).rglob('*'):
   if p.is_file():z.write(p,p.relative_to(root).as_posix())
 for name in []:
  if (root/name).exists():z.write(root/name,name)
print('Backup:',backup)
def family(name):
 n=name.lower()
 if any(s in n for s in ['collis','boundary','blocked']):return 'Collisions'
 if any(s in n for s in ['river','rio','pond','ocean','shore','lago','playa','cascada']):return 'Water'
 if any(s in n for s in ['mountain','rockextra','escalera','stairs']):return 'Rocks'
 if any(s in n for s in ['flower','flor','grass','tree','reeds','dais','lili','hierba','bellflower']):return 'Vegetation'
 if any(s in n for s in ['path','sidewalk','coldgrass']):return 'Terrain'
 m=re.fullmatch(r'Pallete1_(\d+)',name)
 if m:
  i=int(m[1])
  if 104<=i<=175 or i in [190,191,207]:return 'Rocks'
  if 200<=i<=223 or 296<=i<=349:return 'Water' if not 296<=i<=301 else 'Terrain'
  if i in [1,2,224] or 280<=i<=295:return 'Terrain'
  if 470<=i<=487 or i==380:return 'Vegetation'
 return 'Library'
def destination(p):
 s=p.as_posix();name=p.name;ext=p.suffix.lower();rel=s.split('/',2)[2] if s.count('/')>=2 else name
 if s.startswith('Assets/AstarPathfindingProject/') or s.startswith('Assets/_Project/') or s.startswith('Assets/_Archive/'):return s
 if s.startswith('Assets/Resources/'):return s.replace('Assets/Resources/','Assets/_Project/Resources/',1)
 if s.startswith('Assets/Editor/'):return 'Assets/_Project/Editor/'+('Validation/' if 'Validation' in name or 'Audit' in name else 'Authoring/')+name
 if s.startswith('Assets/Scripts/'):
  group='Tiles' if '/Tiles/' in s or 'ReactiveTiles' in name else 'World' if any(x in name for x in ['Grid','Shore','River','Exploration','FirstRoom','Room']) else 'Story' if any(x in name for x in ['ForestChapter','ForestInteract','DemoAdventure','DemoCourse','DemoWorld','DemoEncounter','IDemoEncounter']) else 'Characters' if any(x in name for x in ['Player','Partner','Controller','Pokemon','Creature','Combat','Battle','Projectile','Animator','Camera']) else 'Core'
  return 'Assets/_Project/Scripts/'+group+'/'+name
 if s.startswith('Assets/Scenes/'):
  if '/Reference/' in s:return 'Assets/_Archive/Scenes/'+rel
  group='Playable' if name in ['DemoMenu.unity','DemoLevel1.unity','SampleScene.unity','Visual32BosqueDelCauce.unity'] else 'Reference' if name=='Visual32Reference.unity' or '/Creatures/' in s else 'Prototypes'
  return ('Assets/_Archive/Scenes/' if group=='Prototypes' else 'Assets/_Project/Scenes/'+group+'/')+name
 if s.startswith('Assets/Temp/') or s.startswith('Assets/_Recovery/'):return 'Assets/_Archive/'+('Captures/' if '/Temp/' in s else 'Recovery/')+rel
 if s.startswith('Assets/URPDefaultResources/') or name in ['UniversalRenderPipelineGlobalSettings.asset','DefaultVolumeProfile.asset']:return 'Assets/_Project/Settings/Rendering/'+name
 if '/GraphCaches/' in s:return 'Assets/_Project/Data/Navigation/'+name
 if s.startswith('Assets/Pallete/') and ext=='.prefab':return 'Assets/_Archive/Palettes/'+('Flowers/' if '/Flowers/' in s else '')+name
 if ext=='.cs':return 'Assets/_Project/Scripts/Core/'+name
 if ext in ['.anim','.controller','.overridecontroller']:
  group=rel.rsplit('/',1)[0].replace('Animations/','').replace('animations/','')
  return 'Assets/_Project/Animations/'+s.split('/')[1]+'/'+group+'/'+name
 if ext=='.prefab':return 'Assets/_Project/Prefabs/'+('Creatures/' if '/Creatures/' in s else 'ForestChapter/' if '/ForestChapter/' in s else 'Characters/' if any(x.lower() in s.lower() for x in ['pokemon','player','machop','Visual32/Prefabs']) else 'World/')+rel
 if ext=='.asset':
  if '/Species/' in s:return 'Assets/_Project/Data/Species/'+name
  if 'Pond32Frames' in name:return 'Assets/_Project/Art/Environment/Water/'+name
  if name in ['NeoPalette.asset','Relay.asset']:return 'Assets/_Project/Data/World/'+name
  if '/Board/' in s:return 'Assets/_Project/Tiles/Board/'+name
  if '/Pallete/Tilesets/' in s:return 'Assets/_Project/Tiles/Library/Safari/'+name
  f=family(p.stem)
  return 'Assets/_Project/Tiles/'+f+'/'+('Visual32/' if '/Visual32/' in s else '')+name
 if ext=='.png' and s.startswith('Assets/animations/'):return 'Assets/_Project/Art/Characters/OriginalAnimations/'+rel
 if ext in ['.png','.jpg','.jpeg','.psd','.aseprite','.tga','.mat','.shader','.shadergraph','.hlsl','.compute']:
  if ext in ['.shader','.shadergraph','.hlsl','.compute']:return 'Assets/_Project/Art/Shaders/'+name
  if ext=='.mat':return 'Assets/_Project/Art/Materials/'+name
  if any(x in s for x in ['/Characters/','/Creatures/','/Attacks/','/HealthBar/']):return 'Assets/_Project/Art/'+('UI/' if '/HealthBar/' in s else 'Characters/')+rel
  if '/Visual32/Art/' in s:return 'Assets/_Project/Art/Visual32/'+name
  return 'Assets/_Project/Art/Environment/'+('Shared/' if 'Pallete' in name or 'safari' in name else 'Sheets/')+name
 if ext=='.md':return 'Assets/_Archive/Notes/'+s.split('/')[1]+'/'+name
 return 'Assets/_Project/Data/Misc/'+s.split('/')[1]+'/'+rel
moves=[];destinations={}
for p in sorted(pathlib.Path('Assets').rglob('*')):
 if not p.is_file() or p.name.endswith('.meta') or p.name.startswith('.'):continue
 old=p.as_posix();new=destination(p)
 if old==new:continue
 if new in destinations:new=str(pathlib.PurePosixPath(new).parent/'Sources'/str(pathlib.PurePosixPath(old).parent).replace('/','_')/p.name)
 destinations[new]=old
 meta=pathlib.Path(old+'.meta');m=re.search(r'^guid: (\w+)',meta.read_text(),re.M) if meta.exists() else None
 if not m:raise Exception('Missing GUID '+old)
 moves.append(dict(original=old,destination=new,guid=m[1],sha256=hashlib.sha256(p.read_bytes()).hexdigest()))
folders=[('Assets/Pallete','Assets/_Project/Tiles'),('Assets/Sprites/AniamtedTiles/River','Assets/_Project/Tiles/Water'),('Assets/Sprites/AniamtedTiles/Shore','Assets/_Project/Tiles/Water'),('Assets/Sprites/AniamtedTiles','Assets/_Project/Art/Environment/Sheets'),('Assets/Sprites/Creatures','Assets/_Project/Art/Characters/Creatures'),('Assets/Sprites/Characters','Assets/_Project/Art/Characters/Characters'),('Assets/Sprites','Assets/_Project/Art'),('Assets/Prefabs','Assets/_Project/Prefabs'),('Assets/Demo/ForestChapter','Assets/_Project/Prefabs/ForestChapter/ForestChapter'),('Assets/Demo','Assets/_Project/Data/World'),('Assets/Visual32/Art','Assets/_Project/Art/Visual32'),('Assets/Visual32','Assets/_Project/Art/Visual32'),('Assets/Creatures','Assets/_Project/Data/Species'),('Assets/Resources','Assets/_Project/Resources'),('Assets/Scenes','Assets/_Project/Scenes'),('Assets/Editor','Assets/_Project/Editor'),('Assets/Temp','Assets/_Archive/Captures')]
external=[('docs/design/environment32/'+n,'ArtSources/Environment32/'+n) for n in ['generated-terrain.png','generated-bridge.png','rock-complete-reference.png','layout.json']]
external.append(('docs/design/environment32/staged','Temp/Environment32/staged'))
plan=dict(backup=backup.relative_to(root).as_posix(),moves=moves,folders=[dict(original=a,destination=b) for a,b in folders],external=[dict(original=a,destination=b) for a,b in external])
pathlib.Path('docs/organization').mkdir(parents=True,exist_ok=True);pathlib.Path('docs/organization/asset-map.json').write_text(json.dumps(plan,indent=2),encoding='utf8')
print('Planned moves:',len(moves));print('Asset families:',sorted(set(m['destination'].split('/')[2] for m in moves)))

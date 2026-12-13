from pathlib import Path
for p in Path('Assets/_Project/Editor').rglob('*.cs'):
 if 'Organization' in p.parts:continue
 s=p.read_text(encoding='utf-8-sig');old=s
 for name in ['ScenePath','NeoVisual32Reference.ScenePath']:
  s=s.replace('.path != '+name,'.path != NeoAssetCatalog.Resolve('+name+')').replace('.path=='+name,'.path==NeoAssetCatalog.Resolve('+name+')')
 for literal in ['Assets/Scenes/Visual32BosqueDelCauce.unity','Assets/Scenes/DemoLevel1.unity','Assets/Scenes/DemoMenu.unity']:
  s=s.replace('.path!="'+literal+'"','.path!=NeoAssetCatalog.Resolve("'+literal+'")')
 s=s.replace('new EditorBuildSettingsScene(ScenePath,true)','new EditorBuildSettingsScene(NeoAssetCatalog.Resolve(ScenePath),true)')
 if s!=old:p.write_text(s,encoding='utf-8')
print('Updated active-scene guards without changing historical inventory paths')

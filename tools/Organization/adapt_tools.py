import pathlib,re
changed=[]
for folder in ['Assets/Editor','tools']:
 for p in pathlib.Path(folder).rglob('*'):
  if p.suffix not in ['.cs','.csx'] or 'Organization' in p.parts:continue
  s=p.read_text(encoding='utf-8-sig');old=s
  for original,replacement in [('UnityEditor.AssetDatabase.','NeoOrganizedAssets.'),('System.IO.File.','NeoOrganizedFiles.'),('System.IO.Directory.','NeoOrganizedDirectories.'),('UnityEditor.AssetImporter.GetAtPath','NeoAssetCatalog.ImporterAtPath'),('AssetImporter.GetAtPath','NeoAssetCatalog.ImporterAtPath')]:s=s.replace(original,replacement)
  s=re.sub(r'(?<![\w.])AssetDatabase\.', 'NeoOrganizedAssets.',s)
  s=re.sub(r'(?<![\w.])File\.', 'NeoOrganizedFiles.',s)
  s=re.sub(r'(?<![\w.])Directory\.', 'NeoOrganizedDirectories.',s)
  for method in ['OpenScene','SaveScene','GetSceneByPath']:
   s=s.replace('UnityEditor.SceneManagement.EditorSceneManager.'+method,'NeoOrganizedScenes.'+method)
   s=re.sub(r'(?<![\w.])EditorSceneManager\.'+method,r'NeoOrganizedScenes.'+method,s)
  for method in ['LoadPrefabContents','SaveAsPrefabAsset']:
   s=s.replace('UnityEditor.PrefabUtility.'+method,'NeoOrganizedPrefabs.'+method)
   s=re.sub(r'(?<![\w.])PrefabUtility\.'+method,r'NeoOrganizedPrefabs.'+method,s)
  if s!=old:p.write_text(s,encoding='utf-8');changed.append(str(p))
print('Adapted',len(changed),'authoring/validation tools. Historical asset strings remain intact.')

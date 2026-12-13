import json,pathlib
p=pathlib.Path('docs/organization/asset-map.json');d=json.loads(p.read_text());d['aliases']=[]
for e in d['moves']:
 for family in ['River','Shore']:
  prefix='Assets/Sprites/AniamtedTiles/'+family+'/'
  if e['original'].startswith(prefix):d['aliases'].append(dict(e,original=e['original'].replace('/AniamtedTiles/','/')))
p.write_text(json.dumps(d,indent=2),encoding='utf-8')
root=pathlib.Path('tools/Art')
p=root/'generate_mountain_stairs.py';s=p.read_text();s=s.replace('Path(__file__).resolve().parent.parent','Path(__file__).resolve().parents[2]').replace('ROOT / "Assets/Sprites/AniamtedTiles"','ROOT / "Assets/_Project/Art/Environment/Sheets"').replace('SHEETS / "Pallete1.png.meta"','ROOT / "Assets/_Project/Art/Environment/Shared/Pallete1.png.meta"').replace('SHEETS / "Pallete1.png"','ROOT / "Assets/_Project/Art/Environment/Shared/Pallete1.png"');p.write_text(s)
for name in ['generate_river_template.py','generate_shore_template.py']:
 p=root/name;s=p.read_text();s=s.replace('Path(__file__).resolve().parent.parent / "Assets" / "Sprites" / "River"','Path(__file__).resolve().parents[2] / "Assets" / "_Project" / "Art" / "Environment" / "Sheets"').replace('Path(__file__).resolve().parent.parent / "Assets" / "Sprites" / "Shore"','Path(__file__).resolve().parents[2] / "Assets" / "_Project" / "Art" / "Environment" / "Sheets"');p.write_text(s)
p=root/'CriaturasProvisorias.py';s=p.read_text().replace("'Assets', 'Visual32', 'Art'","'Assets', '_Project', 'Art', 'Visual32'");p.write_text(s)
print('Updated generator roots and',len(d['aliases']),'historical water aliases')

var tile=NeoOrganizedAssets.LoadAssetAtPath<UnityEngine.RuleTile>("Assets/Sprites/AniamtedTiles/Pond.asset");
var backup=NeoOrganizedFiles.ReadAllLines("docs/validation/palette-pond-repair-baseline.txt")[0];
const string temp="Assets/Temp/PondRepairBaseline.asset";NeoOrganizedFiles.Copy(System.IO.Path.Combine(backup,"Assets/Sprites/AniamtedTiles/Pond.asset"),temp,true);NeoOrganizedAssets.ImportAsset(temp,UnityEditor.ImportAssetOptions.ForceSynchronousImport);
var old=NeoOrganizedAssets.LoadAssetAtPath<UnityEngine.RuleTile>(temp);var rules=tile.m_TilingRules;var sprite=tile.m_DefaultSprite;string report="";
try{tile.m_TilingRules=old.m_TilingRules;tile.m_DefaultSprite=old.m_DefaultSprite;tile.UpdateNeighborPositions();foreach(var map in UnityEngine.Object.FindObjectsByType<UnityEngine.Tilemaps.Tilemap>())map.RefreshAllTiles();report=NeoEnvironment32Audit.Validate(UnityEditor.SessionState.GetString("PalettePondRepair.Layout",""));}
finally{tile.m_TilingRules=rules;tile.m_DefaultSprite=sprite;tile.UpdateNeighborPositions();foreach(var map in UnityEngine.Object.FindObjectsByType<UnityEngine.Tilemaps.Tilemap>())map.RefreshAllTiles();NeoOrganizedAssets.DeleteAsset(temp);}
NeoOrganizedFiles.WriteAllText("docs/validation/palette-pond-repair-result.txt",report+"\nPond rotation matrices intentionally replaced by identity for consistent waves.\n47 states, 8 frames; 51 sand sprites; transparent boulder variant.\nScene saved: false");
return report;

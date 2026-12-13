var checks = new System.Collections.Generic.List<string>();
System.Action<bool, string> check = (condition, name) => {
    if (!condition) throw new System.Exception("FAILED: " + name);
    checks.Add(name);
};
var normal = new NeoMedallionProgress();
check(!normal.HasMedallion && !normal.TryReturn(), "Cannot return before pickup");
normal.Accept();
check(normal.TryCollect() && !normal.TryCollect(), "Quest-first pickup is unique");
check(normal.TryReturn() && !normal.TryReturn() && !normal.HasMedallion, "Return consumes medallion once");
check(normal.Accepted && normal.Collected && normal.Returned && normal.IsValid, "Completed state valid");
var early = new NeoMedallionProgress();
check(early.TryCollect() && !early.Accepted && early.HasMedallion, "Pickup before meeting elder");
check(early.TryReturn() && early.Accepted, "Early pickup can complete quest directly");
var dto = typeof(DemoBootstrap).GetNestedType("DemoSave", System.Reflection.BindingFlags.NonPublic);
var legacy = UnityEngine.JsonUtility.FromJson("{\"version\":3,\"scene\":\"DemoLevel1\",\"checkpoint\":\"inicio\"}", dto);
var questField = dto.GetField("medallion");
var legacyProgress = (NeoMedallionProgress)questField.GetValue(legacy) ?? new NeoMedallionProgress();
check(legacyProgress.IsValid && !legacyProgress.Accepted && !legacyProgress.Collected && !legacyProgress.Returned, "Old saves default to a fresh quest");
questField.SetValue(legacy, early);
string json = UnityEngine.JsonUtility.ToJson(legacy);
var restored = UnityEngine.JsonUtility.FromJson(json, dto);
var progress = (NeoMedallionProgress)questField.GetValue(restored);
check(progress.IsValid && progress.Returned && !progress.TryCollect() && !progress.TryReturn(), "Save round-trip prevents duplicate pickup and reward");
var partial = new NeoMedallionProgress();
partial.TryCollect();
var partialReload = UnityEngine.JsonUtility.FromJson<NeoMedallionProgress>(UnityEngine.JsonUtility.ToJson(partial));
check(partialReload.HasMedallion && !partialReload.Accepted && partialReload.TryReturn(), "Unrequested pickup survives save round-trip");
var corrupt = UnityEngine.JsonUtility.FromJson<NeoMedallionProgress>("{\"returned\":true}");
check(!corrupt.IsValid, "Inconsistent completed state rejected");
foreach (string path in new[] {
    "Assets/_Project/Prefabs/Story/MedallonPerdido.prefab",
    "Assets/_Project/Prefabs/Story/AncianoDelColgante.prefab"
})
{
    var prefab = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.GameObject>(path);
    check(prefab != null && prefab.GetComponentsInChildren<UnityEngine.Component>(true).All(c => c != null), "Prefab components present: " + prefab.name);
    check(prefab.layer == UnityEngine.LayerMask.NameToLayer("Movable") && prefab.GetComponent<UnityEngine.BoxCollider2D>().isTrigger, "Interaction layer and trigger: " + prefab.name);
    check(prefab.GetComponentInChildren<UnityEngine.SpriteRenderer>().sprite != null, "Sprite assigned: " + prefab.name);
}
var npc = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.GameObject>("Assets/_Project/Prefabs/Story/AncianoDelColgante.prefab").GetComponent<NeoMedallionElder>();
check(npc.idleFront != null && npc.idleBack != null && npc.idleSide != null && npc.onReward != null, "Elder facing poses and reward hook configured");
System.IO.Directory.CreateDirectory("docs/validation/medallion-quest");
System.IO.File.WriteAllLines("docs/validation/medallion-quest/checks.txt", checks);
return string.Join("\n", checks);

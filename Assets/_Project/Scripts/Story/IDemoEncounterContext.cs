public interface IDemoEncounterContext
{
    PartnerAI GetEnemyTarget();
    bool CanRunEncounter(DemoBattleEnemy enemy);
    void ShowHint(string message);
    void CapturePikachu(DemoBattleEnemy enemy);
    void BossDefeated(DemoBattleEnemy enemy);
}

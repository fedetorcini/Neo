using UnityEngine;

public sealed class NeoCreatureLoan : MonoBehaviour
{
    public NeoForestStoryDirector director;
    public PartnerAI creature;
    public Transform spawnPoint;
    [TextArea(2, 5)] public string[] loanLines = {
        "¿Cruzas el bosque sin una criatura? Te prestaré a mi compañera para que llegues a salvo.",
        "Puede desplazar troncos y piedras. Pulsa ESPACIO para controlarla y E junto a un obstáculo para empujarlo. Tu cuerpo esperará donde lo dejes."
    };

    public void Offer()
    {
        if (!director.Ready || director.Progress.creatureLoaned || director.Busy) return;
        director.Flow.ShowRoomDialogue(loanLines, () => {
            if (!Activate()) return;
            director.Progress.creatureLoaned = true;
            director.Commit();
        }, "ANCIANO");
    }

    public void Restore()
    {
        creature.gameObject.SetActive(false);
        if (director.Progress.creatureLoaned) Activate();
    }

    bool Activate()
    {
        var board = director.human.GetComponent<NeoGridMotor>().board;
        Vector2Int center = director.human.GetComponent<NeoGridMotor>().Cell;
        Vector2Int desired = director.Progress.creatureLoaned ? center + Vector2Int.left : NeoGridBoard.Cell(spawnPoint.position);
        bool Available(Vector2Int c)
        {
            if (c == center || !board.CanEnter(c, creature)) return false;
            foreach (var actor in board.actors)
                if (actor != null && actor.gameObject.activeInHierarchy && actor.gameObject != creature.gameObject)
                    foreach (var occupied in actor.CellsAt(actor.Cell)) if (occupied == c) return false;
            return true;
        }
        if (!Available(desired))
        {
            bool found = false;
            for (int r = 1; r <= 6 && !found; r++)
                for (int x = -r; x <= r && !found; x++)
                    for (int y = -r; y <= r && !found; y++)
                    {
                        var c = center + new Vector2Int(x, y);
                        if (Available(c)) { desired = c; found = true; }
                    }
            if (!found) { director.Flow.ShowToast("No hay espacio libre para la criatura. Aléjate un poco y vuelve a hablar."); return false; }
        }
        creature.gameObject.SetActive(true);
        creature.GetComponent<NeoGridMotor>().Teleport(NeoGridBoard.Center(desired));
        creature.master = director.human.transform;
        director.controller.RegisterPartner(creature);
        return true;
    }
}

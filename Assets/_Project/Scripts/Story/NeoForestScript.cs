/// <summary>Diálogos y cierres del primer tramo del Bosque del Cauce.</summary>
public static class NeoForestScript
{
    public static readonly string[] Intro = {
        "¡Por fin abres los ojos! Te encontré al pie de ese árbol, con la carta de la academia en la mano.",
        "¿Oíste el estruendo? Hasta aquí llegaron piedras de la ladera. Vamos, te acompaño un trecho."
    };

    public static readonly string[] Farewell = {
        "¡La señal de auxilio del puesto! Tengo que volver.",
        "Sigue el camino amarillo. Al este vive un anciano que conoce bien este bosque.",
        "Y escúchame bien. Si te cruzas con problemas, agacha la cabeza y sigue adelante."
    };

    public static readonly string[] Loan = {
        "¿También vas a la academia? Hace un rato pasó una chica a toda carrera. Ni vio la roca.",
        "Llévate a Granugo. Conoce el camino de vuelta y le encanta mover cosas. A veces hasta mi casa.",
        "Pulsa ESPACIO para guiarlo. A la izquierda de la roca, mira hacia ella y pulsa E para empujar.",
        "Quédate cerca para que no se canse. Ah, antes de irte... quería pedirte un favor."
    };

    public static readonly string[] Earthquake = {
        "¡Junquin, atrás! ¡Esa criatura ha partido la ladera de un golpe!",
        "Los árboles nos cierran el paso. Si empujas las dos piedras hacia aquí, podremos salir por el sur."
    };

    public static readonly string[] RescueDialogue = {
        "¡Junquin! Despacio, que ya estamos a salvo. Gracias por quedarte.",
        "Soy Draconia. Si llegas tarde a la academia por mi culpa, te guardo un sitio en primera fila."
    };

    public static readonly string[] PendantRequest = {
        "Perdí un medallón de piedra verde cerca de la escalera del puente. Lo talló mi hija antes de irse a estudiar.",
        "Llevo años esperando que vuelva. ¿Me lo traerías si lo ves?"
    };

    public static readonly string[] PendantReturned = {
        "¡Ahí está! Mira, en el reverso grabó las curvas del río. Era su mapa para volver a casa."
    };

    public static readonly string[] RiverHint = {
        "Si el camino se pierde, sigue el río corriente arriba. Nace junto a la academia."
    };

    // Cada desenlace consta de dos frases y queda por debajo de 120 caracteres.
    public static string Rescue(NeoStoryDecision d)
    {
        switch (d)
        {
            case NeoStoryDecision.Positive:
                return "Draconia salió del derrumbe. Te espera un sitio en primera fila.";
            case NeoStoryDecision.Negative:
                return "Draconia quedó atrás en el derrumbe. Seguiste río arriba hacia la academia.";
            default:
                return "El viento se calma en el estrecho. El bosque guarda silencio.";
        }
    }

    public static string Medallion(NeoStoryDecision d)
    {
        switch (d)
        {
            case NeoStoryDecision.Positive:
                return "El anciano recuperó su colgante. Te indicó seguir el río hacia la academia.";
            case NeoStoryDecision.Negative:
                return "Guardas el medallón en el bolsillo. El anciano sigue buscando en la orilla.";
            default:
                return "El anciano vuelve a su casa. Una luz se enciende junto al río.";
        }
    }
}

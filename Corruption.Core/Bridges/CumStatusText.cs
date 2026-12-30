namespace Corruption.Core;

/// The title and description of the Marked and creampie statuses Corruption shows through Moodles. They never name a
/// partner, since Moodles show to everyone synced.
public static class CumStatusText
{
    /// While Slappy & Grabby reports fluid on the character.
    public static (string Title, string Description) Marked => ("Marked", "A fresh, sticky load clings to their skin.");

    /// By the filled holes, as MoodlesPlan's mask: pussy, ass, or both.
    public static (string Title, string Description) Creampie(int holes) => holes switch
    {
        MoodlesPlan.DrippingPussy => ("Creampied", "Their pussy was just filled, and a thick, warm load keeps seeping out."),
        MoodlesPlan.DrippingAss => ("Ass Creampied", "Their ass was just filled, and cum keeps trickling out of it."),
        _ => ("Double Creampied", "Stuffed in both holes, with cum leaking from their pussy and their ass."),
    };
}

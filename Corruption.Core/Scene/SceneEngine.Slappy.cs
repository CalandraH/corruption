namespace Corruption.Core;

/// What shows a climax: Slappy & Grabby, Cummy, or both.
public enum ClimaxEffect
{
    Slappy,
    Cummy,
    Both,
}

/// What Slappy's heart says, as bits, and how long Corruption waits for it.
public static class SlappyRules
{
    /// The heart's climax can be pressed now.
    public const int CanClimax = 1;

    /// There's fluid on the player.
    public const int Dirty = 4;

    /// One of the player's holes is filled.
    public const int Filled = 8;

    /// A creampie Slappy hasn't shown as filled within this long was never shown.
    public static readonly TimeSpan ShownWithin = TimeSpan.FromSeconds(60);
}

/// The holes Corruption has counted a creampie in while Slappy is the judge's eyes: Slappy says whether the player is
/// filled, never which hole, so the holes are kept here. They're forgotten when Slappy stops reporting the player
/// filled (pushed out, cleaned up), or never started to.
public sealed class SlappyFill
{
    private readonly HashSet<string> holes = new(StringComparer.Ordinal);
    private DateTime since;
    private bool shown;

    public IReadOnlyCollection<string> Holes => holes;

    /// Counts a creampie in that hole: "creampied", or "refreshed" when it's still counted as filled.
    public string Creampie(DateTime now, string hole)
    {
        if (holes.Count == 0) shown = false;
        since = now;
        return holes.Add(hole) ? "creampied" : "refreshed";
    }

    /// Each second, with whether Slappy reports the player filled.
    public void Update(DateTime now, bool filled)
    {
        if (holes.Count == 0) return;
        if (filled) shown = true;
        else if (shown || now - since >= SlappyRules.ShownWithin) holes.Clear();
    }

    public void Clear() => holes.Clear();
}

public sealed partial class SceneEngine
{
    /// "Climax effects", from Settings.
    public ClimaxEffect ClimaxEffect { get; set; } = ClimaxEffect.Slappy;

    /// "Start Slappy links in scenes", from Settings.
    public bool StartSlappyLinks { get; set; } = true;

    /// Creampies Corruption judges itself can land in the pussy, or the ass, from Settings.
    public bool TakePussyCreampies { get; set; } = true;
    public bool TakeAssCreampies { get; set; } = true;

    /// Slappy's heart bits from the last sample. Null while Slappy isn't available.
    private int? slappyHeart;

    private readonly SlappyFill slappyFill = new();

    /// Slappy is chosen and available.
    public bool SlappyInUse => ClimaxEffect != ClimaxEffect.Cummy && slappyHeart is not null;

    /// Cummy is chosen, or stands in for a Slappy that's chosen alone and isn't available.
    public bool CummyInUse => ClimaxEffect != ClimaxEffect.Slappy || slappyHeart is null;

    /// Slappy shows climaxes and Cummy isn't asked: Corruption judges creampies itself, and nothing is layered.
    public bool SlappyOnly => SlappyInUse && !CummyInUse;

    /// The holes Corruption counts as filled while it judges creampies itself.
    public IReadOnlyCollection<string> SlappyFilledHoles => slappyFill.Holes;

    /// The least stages the marked factor counts: a flat step while Slappy reports fluid on or in the character.
    private int SlappyMarkedStages
        => SlappyInUse && (slappyHeart & (SlappyRules.Dirty | SlappyRules.Filled)) != 0 ? balance.SlappyMarkedStages : 0;

    /// Each sample: what having Slappy in use unlocks, and whether the player is still filled.
    private void NoteSlappy(DateTime now)
    {
        if (SlappyInUse && !save.HadSlappy && save.Setup is not null)
        {
            save.HadSlappy = true;
            dirty = true;
        }
        if (slappyHeart is { } heart) slappyFill.Update(now, (heart & SlappyRules.Filled) != 0);
        else slappyFill.Clear();
    }

    private bool TakesCreampie(string hole) => hole == CreampieAim.Pussy ? TakePussyCreampies : TakeAssCreampies;

    // ── Links ──────────────────────────────────────────────────────────────────

    /// Partner and hole Slappy has been asked for in this scene, so a refusal or a declined prompt isn't asked again.
    private readonly HashSet<(string Partner, string Hole)> askedLinks = [];

    /// The links Corruption started, which are the only ones it ends.
    private readonly List<(PeerRecord Partner, string Hole)> ownLinks = [];

    /// Each verified second with a partner: a link from this character into the hole their penis is inside, by bones.
    /// Only the giver asks, so the partner is never prompted for something their own client started.
    private void UpdateLinks(PeerRecord partner)
    {
        if (!SlappyInUse || !StartSlappyLinks || save.Paused || host.IsExcluded(partner)) return;
        if (host.InsideOnto(partner, save.Anatomy, BodyOf(partner)?.Anatomy ?? Anatomy.NotSet) is not { } hole) return;
        // Moved to the other hole: the link Corruption started at the first one ends.
        foreach (var other in ownLinks.Where(l => l.Partner.Key == partner.Key && l.Hole != hole).ToList()) EndLink(other);
        if (!askedLinks.Add((partner.Key, hole))) return;
        // Null: that link was going already, by the player's own hand, and stays theirs.
        if (host.SlappyStartLink(partner, hole) is { Length: 0 }) ownLinks.Add((partner, hole));
    }

    /// A link that was really going can be asked for again in this scene; one that never started was refused.
    private void EndLink((PeerRecord Partner, string Hole) link)
    {
        ownLinks.Remove(link);
        if (host.SlappyEndLink(link.Partner, link.Hole)) askedLinks.Remove((link.Partner.Key, link.Hole));
    }

    /// The scene is over, or the safeword was used: every link Corruption started ends.
    private void EndLinks()
    {
        foreach (var link in ownLinks.ToList()) EndLink(link);
        askedLinks.Clear();
    }
}

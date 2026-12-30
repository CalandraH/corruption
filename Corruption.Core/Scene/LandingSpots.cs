namespace Corruption.Core;

/// The places a climax can be chosen to land: inside a hole. Outside isn't a choice, since Slappy can't be aimed.
public static class LandingSpots
{
    public static bool IsHole(string spot) => spot is CreampieAim.Pussy or CreampieAim.Ass;

    /// The outside places a partner on a version from before Slappy was required can still pick. They count as
    /// outside: nothing lands here.
    private static readonly HashSet<string> OldOutside =
        ["mo", "ch", "bk", "st", "bt", "gr", "al", "ar", "hl", "hr", "ll", "lr", "bl", "br", "fl", "fr"];

    public static bool IsSpot(string spot) => IsHole(spot) || OldOutside.Contains(spot);

    /// What the picker offers. Inside needs the giver's penis, by their own anatomy, and a hole the partner's body tag
    /// allows. Nothing with a partner whose client has no body tag.
    public static IReadOnlyList<string> Offered(Anatomy giver, bool giverHasPenisBones, BodyTag? partner)
        => partner is { } body ? CreampieAim.Holes(body.Anatomy, giver, giverHasPenisBones) : [];

    /// Whether this character can take a chosen hole from that giver, judged on the receiver's side.
    public static bool CanTake(string hole, Anatomy giver, Anatomy own) => CreampieAim.Holes(own, giver, giver == Anatomy.NotSet).Contains(hole);
}

/// What the picker is showing: whose climax, which climax, the places, and when it closes.
public sealed record LandingPick(PeerRecord? Partner, int Count, IReadOnlyList<string> Spots, DateTime ClosesAt);

/// The giver's side: the picker after the player's own climax, and the landing tag it leads to. Nothing here lands
/// anything on a partner; the partner's own client does that from the tag.
public sealed class ClimaxPicker
{
    public static readonly TimeSpan OpenFor = TimeSpan.FromSeconds(10);
    public static readonly TimeSpan TagFor = TimeSpan.FromSeconds(30);

    private (string Hash, int Count, string Spot, DateTime Until)? said;

    /// The picker as it stands, or null when it's closed.
    public LandingPick? Open { get; private set; }

    /// Opens the picker for a climax. With a partner, the tag says a place is coming until one is chosen.
    public void Start(DateTime now, LandingPick pick)
    {
        Open = pick;
        said = pick.Partner is { } partner ? (BondHashes.Of(partner.Key), pick.Count, LandingTag.Choosing, now + OpenFor + TagFor) : null;
    }

    /// No picker this time, such as with it turned off: the partner is told at once that it lands by itself.
    public void Skip(DateTime now, PeerRecord? partner, int count)
    {
        Open = null;
        said = partner is null ? null : (BondHashes.Of(partner.Key), count, LandingTag.ByItself, now + TagFor);
    }

    /// The player's choice, or null to let it land by itself. Returns the closed pick, or null when none was open or that
    /// place wasn't offered.
    public LandingPick? Choose(DateTime now, string? spot)
    {
        if (Open is not { } pick || (spot is not null && !pick.Spots.Contains(spot))) return null;
        Close(now, spot ?? LandingTag.ByItself);
        return pick;
    }

    /// The pick that closed by itself just now, if any, which lands by itself.
    public LandingPick? Update(DateTime now)
    {
        if (Open is not { } pick || now < pick.ClosesAt) return null;
        Close(now, LandingTag.ByItself);
        return pick;
    }

    private void Close(DateTime now, string spot)
    {
        if (said is { } tag) said = tag with { Spot = spot, Until = now + TagFor };
        Open = null;
    }

    /// Closes the picker and says nothing more: the safeword, hiding and logout.
    public void Reset()
    {
        Open = null;
        said = null;
    }

    public LandingTag? Tag(DateTime now) => said is { } s && now < s.Until ? new LandingTag(s.Hash, s.Count, s.Spot) : null;
}

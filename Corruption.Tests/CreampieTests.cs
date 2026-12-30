using Corruption.Core;

namespace Corruption.Tests;

/// A partner's climax inside this character: what it pays and what it's remembered as. How it's judged is in SlappyTests.
public class CreampieTests
{
    /// A duo scene with Bob, whose tip is inside the pussy, and nothing left to earn for the first time.
    private static EngineRig Inside(string? hole = CreampieAim.Pussy)
    {
        var r = new EngineRig(balance: new Balance().WithoutMoon());
        r.Save.Goals.Achievements.UnionWith(GoalCatalog.Achievements.Select(a => a.Id));
        r.Save.SeenActs.Add(r.Act.Key);
        r.Save.SeenPartners.Add(r.Bob.Key);
        r.Host.InsideHole = hole;
        r.Run(11);
        return r;
    }

    internal static double TotalXp(EngineRig r)
    {
        var total = r.Save.Xp;
        for (var level = 1; level < r.Save.Level; level++) total += Progression.XpToNext(level, r.Balance);
        return total;
    }

    /// XP from Bob's climax inside, less the same climax with the hole refusing it.
    internal static double CreampieXp(Func<EngineRig> make)
    {
        var on = make();
        var before = TotalXp(on);
        on.BobClimaxes();
        var off = make();
        off.Engine.TakePussyCreampies = false;
        var offBefore = TotalXp(off);
        off.BobClimaxes();
        return TotalXp(on) - before - (TotalXp(off) - offBefore);
    }

    [Fact]
    public void InsideIsACreampieAndSaysSo()
    {
        var r = Inside();
        r.BobClimaxes();
        Assert.Equal([CreampieAim.Pussy], r.Engine.DrippingHoles);
        Assert.Contains($"{r.Bob.Name} came inside your pussy.", r.Host.Notes);
    }

    [Fact]
    public void OutsideIsNoCreampie()
    {
        var r = Inside(hole: null);
        r.BobClimaxes();
        Assert.Empty(r.Engine.DrippingHoles);
        Assert.Contains($"{r.Bob.Name} climaxed.", r.Host.Notes);
    }

    [Fact]
    public void AnOlderPartnerClientNeverCreampies()
    {
        var r = Inside();
        r.BobBody = null;
        r.Run(2);
        r.BobClimaxes();
        r.Run(10);
        Assert.Empty(r.Engine.DrippingHoles);
    }

    [Fact]
    public void ACreampiePaysFiftyXp() => Assert.Equal(CreampieRules.Xp, CreampieXp(() => Inside()), 6);

    [Fact]
    public void PartnersAreKeptAsDistinctHashes()
    {
        var r = Inside();
        r.BobClimaxes();
        r.Run(70);
        r.BobClimaxes();
        Assert.Equal([BondHashes.Of(r.Bob.Key)], r.Save.CreampiePartners);
        Assert.Equal(2, r.Save.Goals.Stats["Creampies"]);
    }

    [Fact]
    public void BothHolesFilledIsNoted()
    {
        var r = Inside();
        r.BobClimaxes();
        r.SlappyHeart = SlappyRules.Filled;
        Assert.Equal(0, r.Save.BothWays);
        r.Host.InsideHole = CreampieAim.Ass;
        r.Run((int)r.Balance.PartnerClimaxLimitSeconds);
        r.BobClimaxes();
        r.Run(1);
        Assert.Equal(1, r.Save.BothWays);
    }
}

public class CreampieCravingTests
{
    private static EngineRig Craving(CravingKind kind)
    {
        var r = new EngineRig(balance: new Balance().WithoutMoon());
        r.Save.Goals.Achievements.UnionWith(GoalCatalog.Achievements.Select(a => a.Id));
        PregnancyBook.Enable(r.Save.Pregnancy, true, false, 2, r.Now);
        KnownPregnancy.Conceive(r.Save.Pregnancy, r.Now, "Someone@W");
        r.Save.Pregnancy.Craving = kind;
        r.Save.Pregnancy.CravingDay = r.Now.Date.ToString("yyyy-MM-dd");
        r.Host.InsideHole = CreampieAim.Ass;
        r.Run(11);
        return r;
    }

    [Theory]
    [InlineData(CravingKind.Creampie)]
    [InlineData(CravingKind.Layer)]
    public void ACreampieMeetsTheCraving(CravingKind kind)
    {
        var r = Craving(kind);
        r.BobClimaxes();
        Assert.True(r.Save.Pregnancy.CravingMet);
    }

    private static IEnumerable<CravingKind> Rolled(bool creampies) => Enumerable.Range(0, 300).Select(seed =>
    {
        var p = new PregnancyState();
        PregnancyBook.Enable(p, true, false, 2, EngineRig.T0);
        KnownPregnancy.Conceive(p, EngineRig.T0, "Someone@W");
        return CravingBook.Roll(p, EngineRig.T0, seed, true, creampies)!.Value;
    });

    [Fact]
    public void NeverCravedWithoutSlappy() => Assert.DoesNotContain(CravingKind.Creampie, Rolled(creampies: false));

    [Fact]
    public void CravedOnceSlappyWasSeen() => Assert.Contains(CravingKind.Creampie, Rolled(creampies: true));

    [Fact]
    public void BeingPaintedIsCravedOnlyWithSlappy()
    {
        Assert.DoesNotContain(CravingKind.Layer, Rolled(creampies: false));
        Assert.Contains(CravingKind.Layer, Rolled(creampies: true));
    }
}

public class CreampieGoalTests
{
    [Fact]
    public void FilledAfterTwentyFiveCreampies()
    {
        var save = new CharacterSave();
        var book = new GoalBook(save);
        book.Record(GoalKind.Creampies, 24);
        book.TakeRewards();
        Assert.DoesNotContain("filled", save.Goals.Achievements);
        book.Record(GoalKind.Creampies);
        book.TakeRewards();
        Assert.Contains("filled", save.Goals.Achievements);
    }

    private static EngineRig Fresh()
    {
        var r = new EngineRig(balance: new Balance().WithoutMoon());
        r.Save.SeenActs.Add(r.Act.Key);
        r.Save.SeenPartners.Add(r.Bob.Key);
        r.Host.InsideHole = CreampieAim.Pussy;
        r.Run(11);
        return r;
    }

    [Fact]
    public void BothWaysFromBothHolesFilled()
    {
        var r = Fresh();
        r.BobClimaxes();
        r.SlappyHeart = SlappyRules.Filled;
        r.Run(2);
        Assert.DoesNotContain("both_ways", r.Save.Goals.Achievements);
        r.Host.InsideHole = CreampieAim.Ass;
        r.Run((int)r.Balance.PartnerClimaxLimitSeconds);
        r.BobClimaxes();
        r.Run(2);
        Assert.Contains("both_ways", r.Save.Goals.Achievements);
    }

    [Fact]
    public void SecondsFromARefresh()
    {
        var r = Fresh();
        r.BobClimaxes();
        r.SlappyHeart = SlappyRules.Filled;
        r.Run((int)r.Balance.PartnerClimaxLimitSeconds);
        Assert.DoesNotContain("seconds", r.Save.Goals.Achievements);
        r.BobClimaxes();
        r.Run(1);
        Assert.Contains("seconds", r.Save.Goals.Achievements);
    }

    [Fact]
    public void WellBredAfterFiveDifferentPartners()
    {
        var r = new EngineRig { Playing = false };
        for (var i = 0; i < 4; i++) r.Save.CreampiePartners.Add($"hash{i}");
        r.Run(2);
        Assert.DoesNotContain("well_bred", r.Save.Goals.Achievements);
        r.Save.CreampiePartners.Add("hash4");
        r.Run(2);
        Assert.Contains("well_bred", r.Save.Goals.Achievements);
    }

    [Theory]
    [InlineData("cleanup_crew")]
    [InlineData("drenched")]
    [InlineData("head_to_toe")]
    [InlineData("glazed")]
    public void ARetiredAchievementIsOnlyShownToWhoeverHasIt(string id)
    {
        var save = new CharacterSave();
        Assert.DoesNotContain(GoalCatalog.Shown(save), a => a.Id == id);
        save.Goals.Achievements.Add(id);
        Assert.Contains(GoalCatalog.Shown(save), a => a.Id == id);
        Assert.True(GoalCatalog.IsRetired(id));
    }

    [Fact]
    public void LickGoalsAreGone() => Assert.DoesNotContain(GoalCatalog.Daily.Concat(GoalCatalog.Weekly), g => g.Kind == GoalKind.Licks);
}

public class CreampieTitleTests
{
    private static EngineRig Wearing(string title)
    {
        var r = new EngineRig(new FixedRandom(0.99), new Balance().WithoutMoon());
        r.Save.Goals.Achievements.UnionWith(GoalCatalog.Achievements.Select(a => a.Id));
        r.Save.SeenActs.Add(r.Act.Key);
        r.Save.SeenPartners.Add(r.Bob.Key);
        r.Save.Titles.Unlocked.Add(title);
        r.Save.Titles.Equipped = title;
        r.Host.InsideHole = CreampieAim.Pussy;
        r.Run(11);
        return r;
    }

    private static Modifiers Of(string id) => TitleCatalog.Find(id)!.Bonus;

    [Theory]
    [InlineData("filled", 75)]
    [InlineData("both_ways", 55)]
    public void ACreampieTitlePaysMore(string title, double xp)
        => Assert.Equal(xp, CreampieTests.CreampieXp(() => Wearing(title)), 6);

    /// Arousal after a second creampie while still filled.
    private static double ArousalAfterARefresh(string title)
    {
        var r = Wearing(title);
        r.BobClimaxes();
        r.SlappyHeart = SlappyRules.Filled;
        r.Run((int)r.Balance.PartnerClimaxLimitSeconds);
        r.Save.Arousal = 20;
        r.BobClimaxes();
        return r.Save.Arousal;
    }

    [Fact]
    public void SecondsGivesArousalOnARefresh()
        => Assert.Equal(10, ArousalAfterARefresh("seconds") - ArousalAfterARefresh("filled"), 6);

    [Fact]
    public void WellBredRaisesTheChanceToTwentySevenAndAHalf()
    {
        var save = new CharacterSave { Setup = new ProfileSetup() };
        PregnancyBook.Enable(save.Pregnancy, true, false, 4, EngineRig.T0);
        Assert.Equal(0.275, PregnancyBook.ConceptionChance(save, EngineRig.T0.AddHours(1), false, 0, false, Of("well_bred").ConceptionOwn), 6);
    }

    [Fact]
    public void MouthfulRaisesClimaxXp() => Assert.Equal(1.05, Of("mouthful").ClimaxXp, 6);
}

public class DrippingMoodleTests
{
    private static MoodlesInput Base => new(true, 0, false, false, 0, false, false, false);

    [Fact]
    public void NamesTheFilledHoles()
    {
        Assert.Equal(MoodlesPlan.DrippingAss, MoodlesPlan.Plan(Base with { Dripping = [CreampieAim.Ass] })[MoodleKind.Dripping]);
        Assert.Equal(MoodlesPlan.DrippingPussy | MoodlesPlan.DrippingAss,
            MoodlesPlan.Plan(Base with { Dripping = [CreampieAim.Pussy, CreampieAim.Ass] })[MoodleKind.Dripping]);
    }

    [Fact]
    public void GoneWhenNothingIsFilled()
    {
        Assert.False(MoodlesPlan.Plan(Base with { Dripping = [] }).ContainsKey(MoodleKind.Dripping));
        Assert.Empty(MoodlesPlan.Plan(Base with { Visible = false, Dripping = [CreampieAim.Pussy] }));
    }

    [Fact]
    public void MarkedWhileSlappyShowsFluid()
    {
        Assert.Equal(1, MoodlesPlan.Plan(Base with { Marked = true })[MoodleKind.Marked]);
        Assert.False(MoodlesPlan.Plan(Base).ContainsKey(MoodleKind.Marked));
    }
}

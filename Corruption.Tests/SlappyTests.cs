using Corruption.Core;

namespace Corruption.Tests;

/// Slappy & Grabby shows climaxes: creampies Corruption judges itself, the link's hole, the picker, the
/// heart press and the links.
public class SlappyTests
{
    /// A duo scene with Bob, Slappy available, and nothing left to earn for the first time.
    private static EngineRig Scene(string? inside = null, int? heart = 0, Random? random = null)
    {
        var r = new EngineRig(random, new Balance().WithoutMoon()) { SlappyHeart = heart };
        r.Save.Goals.Achievements.UnionWith(GoalCatalog.Achievements.Select(a => a.Id));
        r.Save.SeenActs.Add(r.Act.Key);
        r.Save.SeenPartners.Add(r.Bob.Key);
        r.Host.InsideHole = inside;
        r.Run(11);
        return r;
    }

    /// Bob climaxes again, once the limit on crediting him has passed.
    private static void BobClimaxesAgain(EngineRig r)
    {
        r.Run((int)r.Balance.PartnerClimaxLimitSeconds);
        r.BobClimaxes();
    }

    private static long Creampies(EngineRig r) => r.Save.Goals.Stats.GetValueOrDefault("Creampies");

    // ── What having used it unlocks ─────────────────────────────────────────

    [Fact]
    public void ASampleWithSlappyInUseMarksIt()
    {
        var r = new EngineRig { Playing = false, SlappyHeart = null };
        r.Run(1);
        Assert.False(r.Save.HadSlappy);
        r.SlappyHeart = 0;
        r.Run(1);
        Assert.True(r.Save.HadSlappy);
    }

    [Fact]
    public void CreampieGoalsAreOfferedOnceSlappyWasUsed()
    {
        var save = new CharacterSave { Setup = new ProfileSetup() };
        save.Goals.Seed = 7;
        var book = new GoalBook(save);
        for (var day = 0; day < 300; day++)
        {
            book.Roll(EngineRig.T0.AddDays(day));
            Assert.DoesNotContain(save.Goals.Daily.Concat(save.Goals.Weekly), g => g.Id is "d_creampie" or "w_creampie");
        }
        save.HadSlappy = true;
        var seen = new HashSet<string>();
        for (var day = 300; day < 1200; day++)
        {
            book.Roll(EngineRig.T0.AddDays(day));
            foreach (var goal in save.Goals.Daily.Concat(save.Goals.Weekly)) seen.Add(goal.Id);
        }
        Assert.Contains("d_creampie", seen);
        Assert.Contains("w_creampie", seen);
    }

    [Fact]
    public void ACreampieCanBeCravedOnceSlappyWasUsed()
    {
        var kinds = new HashSet<CravingKind>();
        for (var seed = 0; seed < 300; seed++)
        {
            // Slappy was in use on an earlier day: the craving is rolled before the day's first sample is read.
            var r = new EngineRig { Playing = false };
            r.Save.HadSlappy = true;
            r.Save.Goals.Seed = seed;
            PregnancyBook.Enable(r.Save.Pregnancy, true, false, 2, r.Now);
            KnownPregnancy.Conceive(r.Save.Pregnancy, r.Now, "Someone@W");
            r.Run(2);
            if (r.Save.Pregnancy.Craving is { } kind) kinds.Add(kind);
        }
        Assert.Contains(CravingKind.Creampie, kinds);
    }

    // ── The marked step ─────────────────────────────────────────────────────

    [Theory]
    [InlineData(SlappyRules.Dirty)]
    [InlineData(SlappyRules.Filled)]
    public void FluidOnOrInYouGivesTheStepAndCleaningUpEndsIt(int bit)
    {
        var r = Scene(heart: bit);
        Assert.Equal(1.09, r.Engine.Status.Factors.Marked, 6);
        r.SlappyHeart = 0;
        r.Run(11);
        Assert.Equal(1.0, r.Engine.Status.Factors.Marked, 6);
    }

    [Fact]
    public void TheShippedBalanceHasTheStep() => Assert.Equal(3, new Balance().SlappyMarkedStages);

    // ── Creampies Corruption judges ─────────────────────────────────────────

    [Fact]
    public void InsideIsACreampie()
    {
        var r = Scene(CreampieAim.Pussy);
        r.BobClimaxes();
        Assert.Equal(1, Creampies(r));
        Assert.Equal(0, r.Save.CreampieRefreshes);
        Assert.Contains($"{r.Bob.Name} came inside your pussy.", r.Host.Notes);
    }

    [Fact]
    public void AgainWhileStillFilledIsARefresh()
    {
        var r = Scene(CreampieAim.Ass);
        r.BobClimaxes();
        r.SlappyHeart = SlappyRules.Filled;
        BobClimaxesAgain(r);
        Assert.Equal((2, 1), (Creampies(r), r.Save.CreampieRefreshes));
    }

    [Fact]
    public void AfterPushingOutItIsAFreshCreampie()
    {
        var r = Scene(CreampieAim.Ass);
        r.BobClimaxes();
        r.SlappyHeart = SlappyRules.Filled;
        r.Run(5);
        r.SlappyHeart = 0;
        BobClimaxesAgain(r);
        Assert.Equal((2, 0), (Creampies(r), r.Save.CreampieRefreshes));
    }

    [Fact]
    public void ACreampieSlappyNeverShowedIsForgottenAfterAMinute()
    {
        var r = Scene(CreampieAim.Ass);
        r.BobClimaxes();
        Assert.Equal([CreampieAim.Ass], r.Engine.DrippingHoles);
        r.Run(60);
        Assert.Empty(r.Engine.DrippingHoles);
    }

    [Fact]
    public void TheOtherHoleIsItsOwnCreampie()
    {
        var r = Scene(CreampieAim.Ass);
        r.BobClimaxes();
        r.SlappyHeart = SlappyRules.Filled;
        r.Host.InsideHole = CreampieAim.Pussy;
        BobClimaxesAgain(r);
        Assert.Equal(0, r.Save.CreampieRefreshes);
        Assert.Equal(2, r.Engine.DrippingHoles.Count);
    }

    [Theory]
    [InlineData(CreampieAim.Pussy)]
    [InlineData(CreampieAim.Ass)]
    public void ARefusedHoleIsNoCreampie(string hole)
    {
        var r = Scene(hole);
        r.Engine.TakePussyCreampies = hole != CreampieAim.Pussy;
        r.Engine.TakeAssCreampies = hole != CreampieAim.Ass;
        r.BobClimaxes();
        Assert.Equal(0, Creampies(r));
        Assert.Empty(r.Engine.DrippingHoles);
    }

    [Fact]
    public void AGiverWithAVaginaDoesntCreampie()
    {
        var r = Scene();
        r.BobBody = BodyTag.Empty with { Flags = Anatomies.Flags(Anatomy.Vagina) };
        r.Links = [EngineRig.Into(r.Bob, CreampieAim.Pussy)];
        r.BobClimaxes();
        Assert.Equal(0, Creampies(r));
    }

    [Fact]
    public void APussyCreampieRollsForConception()
    {
        var r = new EngineRig(new FixedRandom(0.1)) { SlappyHeart = 0 };
        r.Save.Level = 50;
        r.Save.Goals.Achievements.UnionWith(GoalCatalog.Achievements.Select(a => a.Id));
        PregnancyBook.Enable(r.Save.Pregnancy, true, false, 5, r.Now);
        r.BobBody = new BodyTag(BodyFlags.CanBreed, PregnancyStage.None, null);
        r.Host.InsideHole = CreampieAim.Pussy;
        r.Run(11);
        r.BobClimaxes();
        Assert.True(PregnancyBook.IsSecret(r.Save.Pregnancy));
    }

    [Fact]
    public void ARefusedPussyDoesntRoll()
    {
        var r = new EngineRig(new FixedRandom(0.1)) { SlappyHeart = 0 };
        r.Save.Level = 50;
        PregnancyBook.Enable(r.Save.Pregnancy, true, false, 5, r.Now);
        r.BobBody = new BodyTag(BodyFlags.CanBreed, PregnancyStage.None, null);
        r.Host.InsideHole = CreampieAim.Pussy;
        r.Engine.TakePussyCreampies = false;
        r.Run(11);
        r.BobClimaxes();
        Assert.False(PregnancyBook.IsPregnant(r.Save.Pregnancy));
    }

    // ── Being painted ───────────────────────────────────────────────────────

    private static long Painted(EngineRig r) => r.Save.Goals.Stats.GetValueOrDefault("LayersReceived");

    [Fact]
    public void FluidAppearingInASceneIsBeingPainted()
    {
        var r = Scene();
        r.SlappyHeart = SlappyRules.Dirty;
        r.Run(3);
        Assert.Equal(1, Painted(r));
    }

    [Fact]
    public void ASecondLoadIsOnlySeenAfterCleaningUp()
    {
        var r = Scene();
        r.SlappyHeart = SlappyRules.Dirty;
        r.Run(20);
        Assert.Equal(1, Painted(r));
        r.SlappyHeart = 0;
        r.Run(2);
        r.SlappyHeart = SlappyRules.Dirty;
        r.Run(2);
        Assert.Equal(2, Painted(r));
    }

    [Fact]
    public void FluidAlreadyThereWhenSlappyLoadsIsntCounted()
    {
        var r = Scene(heart: null);
        r.SlappyHeart = SlappyRules.Dirty;
        r.Run(3);
        Assert.Equal(0, Painted(r));
    }

    [Fact]
    public void YourOwnClimaxIsntBeingPainted()
    {
        var r = Scene();
        r.Save.Arousal = 80;
        Assert.Null(r.Engine.TryManualClimax(r.Now));
        r.SlappyHeart = SlappyRules.Dirty;
        r.Run(3);
        Assert.Equal(0, Painted(r));
    }

    [Fact]
    public void APartnersClimaxCountsEvenRightAfterYourOwn()
    {
        var r = Scene();
        r.Save.Arousal = 80;
        Assert.Null(r.Engine.TryManualClimax(r.Now));
        r.BobClimaxes();
        r.SlappyHeart = SlappyRules.Dirty;
        r.Run(3);
        Assert.Equal(1, Painted(r));
    }

    [Fact]
    public void AloneItIsntBeingPainted()
    {
        var r = new EngineRig { BobVisible = false };
        r.Act.Solo = true;
        r.Run(30);
        r.SlappyHeart = SlappyRules.Dirty;
        r.Run(3);
        Assert.Equal(0, Painted(r));
    }

    // ── Without Slappy ──────────────────────────────────────────────────────

    [Fact]
    public void WithoutSlappyNoCreampieIsCounted()
    {
        var r = Scene(CreampieAim.Pussy, heart: null);
        r.BobClimaxes();
        Assert.Equal(0, Creampies(r));
        Assert.Contains($"{r.Bob.Name} climaxed.", r.Host.Notes);
    }

    [Fact]
    public void TheHeartIsntPressedWithoutSlappy()
    {
        var r = Scene(heart: null);
        r.Save.Arousal = 80;
        Assert.Null(r.Engine.TryManualClimax(r.Now));
        Assert.Equal(0, r.Host.HeartPresses);
    }

    // ── The hole from a link ────────────────────────────────────────────────

    [Fact]
    public void ALinkDecidesTheHoleWithoutTheBones()
    {
        var r = Scene();
        r.Links = [EngineRig.Into(r.Bob, CreampieAim.Ass)];
        r.BobClimaxes();
        Assert.Contains($"{r.Bob.Name} came inside your ass.", r.Host.Notes);
    }

    [Fact]
    public void ALinkComesBeforeTheBones()
    {
        var r = Scene(CreampieAim.Pussy);
        r.Links = [EngineRig.Into(r.Bob, CreampieAim.Ass)];
        r.BobClimaxes();
        Assert.Equal([CreampieAim.Ass], r.Engine.DrippingHoles);
    }

    [Fact]
    public void WithoutALinkTheBonesDecide()
    {
        var r = Scene(CreampieAim.Pussy);
        r.BobClimaxes();
        Assert.Equal([CreampieAim.Pussy], r.Engine.DrippingHoles);
    }

    [Fact]
    public void AChosenPartComesBeforeALink()
    {
        var r = Scene();
        r.Links = [EngineRig.Into(r.Bob, CreampieAim.Pussy)];
        r.BobPicks = false;
        r.BobTag = r.BobTag with { ClimaxCount = r.BobTag.ClimaxCount + 1 };
        r.BobLanding = new LandingTag(BondHashes.Of(r.SelfKey!), r.BobTag.ClimaxCount, "mo");
        r.Run(1);
        Assert.Equal(0, Creampies(r));
    }

    // ── The picker ──────────────────────────────────────────────────────────

    private static EngineRig Picking(Anatomy own, bool alone = false)
    {
        var r = new EngineRig { BobBody = BodyTag.Empty with { Flags = Anatomies.Flags(Anatomy.Vagina) }, SlappyHeart = 0, BobVisible = !alone };
        r.Act.Solo = alone;
        r.Save.Anatomy = own;
        r.Engine.ChooseLanding = true;
        r.Run(2);
        r.Save.Arousal = 99.9;
        r.Run(10);
        Assert.Contains("You climaxed.", r.Host.Notes);
        return r;
    }

    [Fact]
    public void APenisIsOfferedOnlyInside()
        => Assert.Equal([CreampieAim.Pussy, CreampieAim.Ass], Picking(Anatomy.Penis).Engine.Picker!.Spots);

    [Fact]
    public void AVaginaGetsNoPickerAndThePartnerIsToldItLandsByItself()
    {
        var r = Picking(Anatomy.Vagina);
        Assert.Null(r.Engine.Picker);
        Assert.Equal(LandingTag.ByItself, LandingTag.Parse(r.Host.LandingTags[^1])!.Value.Spot);
    }

    [Fact]
    public void AloneThereIsNoPicker() => Assert.Null(Picking(Anatomy.Penis, alone: true).Engine.Picker);

    // ── Pressing the heart ──────────────────────────────────────────────────

    [Fact]
    public void TheHeartIsPressedOncePerClimax()
    {
        var r = Scene();
        r.Save.Arousal = 80;
        Assert.Null(r.Engine.TryManualClimax(r.Now));
        Assert.Equal(1, r.Host.HeartPresses);
        r.Run(5);
        Assert.Equal(1, r.Host.HeartPresses);
    }

    [Fact]
    public void TheClimaxPaysTheSameWithOrWithoutSlappy()
    {
        double Paid(int? heart)
        {
            var r = Scene(heart: heart);
            r.Save.Arousal = 80;
            var before = r.Save.Xp;
            Assert.Null(r.Engine.TryManualClimax(r.Now));
            return r.Save.Xp - before;
        }
        Assert.Equal(Paid(null), Paid(0));
    }

    [Fact]
    public void NoClimaxAndNoPressAfterTheSafeword()
    {
        var r = Scene();
        r.Save.Arousal = 80;
        r.Engine.Pause();
        Assert.NotNull(r.Engine.TryManualClimax(r.Now));
        Assert.Equal(0, r.Host.HeartPresses);
    }

    // ── Links ───────────────────────────────────────────────────────────────

    private static EngineRig Linking(string? onto = CreampieAim.Pussy, Action<EngineRig>? setup = null)
    {
        var r = new EngineRig { SlappyHeart = 0 };
        r.Host.InsideOntoHole = onto;
        setup?.Invoke(r);
        r.Run(5);
        return r;
    }

    [Fact]
    public void TheGiverAsksOncePerPartnerAndHole()
    {
        var r = Linking();
        Assert.Equal([(r.Bob.Key, CreampieAim.Pussy)], r.Host.LinksAsked);
    }

    [Fact]
    public void ARefusalIsntAskedAgainInThatScene()
    {
        var r = Linking(setup: r => r.Host.LinkAnswer = "They aren't a pair of yours.");
        r.Run(30);
        Assert.Single(r.Host.LinksAsked);
        Assert.Empty(r.Host.LinksEnded);
    }

    [Fact]
    public void TheReceiverNeverAsks() => Assert.Empty(Linking(onto: null).Host.LinksAsked);

    [Fact]
    public void NoLinksWithTheSettingOff() => Assert.Empty(Linking(setup: r => r.Engine.StartSlappyLinks = false).Host.LinksAsked);

    [Fact]
    public void NoLinkWithAnExcludedPlayer() => Assert.Empty(Linking(setup: r => r.Host.ExcludedPlayers.Add(r.Bob.Key)).Host.LinksAsked);

    [Fact]
    public void MovingToTheOtherHoleEndsTheLinkAndAsksForTheNewOne()
    {
        var r = Linking();
        r.Host.InsideOntoHole = CreampieAim.Ass;
        r.Run(2);
        Assert.Equal([(r.Bob.Key, CreampieAim.Pussy)], r.Host.LinksEnded);
        Assert.Equal([(r.Bob.Key, CreampieAim.Pussy), (r.Bob.Key, CreampieAim.Ass)], r.Host.LinksAsked);
    }

    [Fact]
    public void ALinkThatWasGoingCanBeAskedForAgainAfterMovingBack()
    {
        var r = Linking();
        r.Host.InsideOntoHole = CreampieAim.Ass;
        r.Run(2);
        r.Host.InsideOntoHole = CreampieAim.Pussy;
        r.Run(2);
        Assert.Equal(3, r.Host.LinksAsked.Count);
    }

    [Fact]
    public void PullingOutBetweenThrustsEndsNothing()
    {
        var r = Linking();
        r.Host.InsideOntoHole = null;
        r.Run(5);
        Assert.Empty(r.Host.LinksEnded);
    }

    [Fact]
    public void TheSceneEndingEndsTheLink()
    {
        var r = Linking();
        r.Playing = false;
        r.Run((int)r.Balance.SceneEndSeconds + 2);
        Assert.Equal([(r.Bob.Key, CreampieAim.Pussy)], r.Host.LinksEnded);
    }

    [Fact]
    public void TheSafewordEndsTheLinkAtOnce()
    {
        var r = Linking();
        r.Engine.Pause();
        Assert.Equal([(r.Bob.Key, CreampieAim.Pussy)], r.Host.LinksEnded);
        r.Run(5);
        Assert.Single(r.Host.LinksAsked);
    }

    [Fact]
    public void ALinkThePlayerStartedByHandIsNeverEnded()
    {
        var r = Linking(setup: r => r.Host.LinkAnswer = null);
        r.Playing = false;
        r.Run((int)r.Balance.SceneEndSeconds + 2);
        r.Engine.Pause();
        Assert.Empty(r.Host.LinksEnded);
    }
}

using Corruption.Core;

namespace Corruption.Tests;

public class CumStatusTextTests
{
    [Fact]
    public void MarkedIsOneStatus() => Assert.Equal("Marked", CumStatusText.Marked.Title);

    [Theory]
    [InlineData(MoodlesPlan.DrippingPussy, "Creampied")]
    [InlineData(MoodlesPlan.DrippingAss, "Ass Creampied")]
    [InlineData(MoodlesPlan.DrippingPussy | MoodlesPlan.DrippingAss, "Double Creampied")]
    public void CreampieByHoles(int holes, string title) => Assert.Equal(title, CumStatusText.Creampie(holes).Title);

    [Fact]
    public void EveryTextFitsMoodles()
    {
        var all = new[] { 1, 2, 3 }.Select(CumStatusText.Creampie).Append(CumStatusText.Marked);
        Assert.All(all, t => Assert.InRange(t.Description.Length, 1, 80));
    }
}

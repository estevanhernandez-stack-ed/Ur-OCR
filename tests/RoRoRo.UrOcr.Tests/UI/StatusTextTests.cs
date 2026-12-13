using Xunit;
using RoRoRo.UrOcr.UI;

namespace RoRoRo.UrOcr.Tests.UI;

public class StatusTextTests
{
    [Theory]
    [InlineData(false, false, "Watching")]
    [InlineData(false, true, "Dry run")]
    [InlineData(true, false, "Paused")]
    [InlineData(true, true, "Paused")] // Paused stops everything, so it wins.
    public void Header_shows_the_state_that_decides_what_fires(bool paused, bool dryRun, string expected)
        => Assert.Equal(expected, MainViewModel.StatusFor(paused, dryRun));
}

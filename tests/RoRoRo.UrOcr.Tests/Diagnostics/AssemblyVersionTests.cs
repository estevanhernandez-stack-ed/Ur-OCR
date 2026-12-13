using System.IO;
using System.Text.Json;
using Xunit;

namespace RoRoRo.UrOcr.Tests.Diagnostics;

/// <summary>
/// The crash log's session header prints the assembly version. With assembly-info
/// generation switched off it printed v0.0.0 for every build (#17), so a user's log
/// could not say which release was running.
/// </summary>
public class AssemblyVersionTests
{
    [Fact]
    public void Assembly_version_is_stamped()
    {
        var v = typeof(RoRoRo.UrOcr.App).Assembly.GetName().Version;
        Assert.NotNull(v);
        Assert.NotEqual(new System.Version(0, 0, 0, 0), v);
    }

    [Fact]
    public void Assembly_version_matches_the_manifest()
    {
        var dir = new DirectoryInfo(System.AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "manifest.json"))) dir = dir.Parent;
        Assert.NotNull(dir);

        using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(dir!.FullName, "manifest.json")));
        var manifestVersion = doc.RootElement.GetProperty("version").GetString();

        var v = typeof(RoRoRo.UrOcr.App).Assembly.GetName().Version!;
        Assert.Equal(manifestVersion, v.ToString(3));
    }
}

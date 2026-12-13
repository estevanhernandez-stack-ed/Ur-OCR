using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using RoRoRo.UrOcr.Storage;

namespace RoRoRo.UrOcr.Tests.Storage;

/// <summary>
/// The replace step failed for a moment on Windows with "Access to the path is
/// denied" when something still held the file just written. Seen in this suite;
/// in the app it would have crashed Ur OCR from an edit.
/// </summary>
public class AtomicFileTests : IDisposable
{
    private readonly string _path = Path.Combine(Path.GetTempPath(), $"urocr-atomic-{Guid.NewGuid()}.json");

    public void Dispose()
    {
        foreach (var p in new[] { _path, _path + ".tmp" })
            if (File.Exists(p)) File.Delete(p);
    }

    [Fact]
    public void Writes_and_leaves_no_temp_file()
    {
        AtomicFile.WriteAllText(_path, "one");
        AtomicFile.WriteAllText(_path, "two");
        Assert.Equal("two", File.ReadAllText(_path));
        Assert.False(File.Exists(_path + ".tmp"));
    }

    [Fact]
    public async Task Waits_out_a_brief_lock_on_the_target()
    {
        File.WriteAllText(_path, "old");
        var locked = new ManualResetEventSlim();
        var holder = Task.Run(() =>
        {
            using var hold = new FileStream(_path, FileMode.Open, FileAccess.Read, FileShare.None);
            locked.Set();
            Thread.Sleep(150);
        });
        locked.Wait();

        AtomicFile.WriteAllText(_path, "new");

        await holder;
        Assert.Equal("new", File.ReadAllText(_path));
    }
}

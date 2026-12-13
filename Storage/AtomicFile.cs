using System;
using System.IO;
using System.Threading;

namespace RoRoRo.UrOcr.Storage;

/// <summary>
/// Write a file through a temp file and a replace, so a crash never leaves it
/// half-written. On Windows the replace can fail for a moment when antivirus
/// or the indexer still holds the file just written ("Access to the path is
/// denied"), so it retries briefly before giving up.
/// </summary>
internal static class AtomicFile
{
    internal const int Attempts = 8;

    public static void WriteAllText(string path, string contents)
    {
        var tmp = path + ".tmp";
        for (var attempt = 1; ; attempt++)
        {
            try
            {
                File.WriteAllText(tmp, contents);
                File.Move(tmp, path, overwrite: true);
                return;
            }
            catch (Exception ex) when (attempt < Attempts && ex is IOException or UnauthorizedAccessException)
            {
                // 10, 20, 40 … ms: about 1.3 s in all before the last try.
                Thread.Sleep(10 << Math.Min(attempt - 1, 6));
            }
        }
    }
}

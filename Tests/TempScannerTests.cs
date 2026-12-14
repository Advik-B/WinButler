using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using WinButler.Models;
using WinButler.Services;
using Xunit;

namespace WinButler.Tests;

/// <summary>
/// Temp is fair game, but not everything parked there is junk: the NVIDIA App keeps unsaved
/// gameplay highlights in <c>%TEMP%\Highlights</c> (tens of GB of clips). As a Safe target they
/// were pre-selected and deleted permanently. A caution path fragment must make them opt-in.
/// </summary>
public sealed class TempScannerTests : IDisposable
{
    private readonly string _root;

    public TempScannerTests()
    {
        _root = Path.Combine(Path.GetTempPath(), "WinButlerTemp_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_root);
    }

    [Fact]
    public void Nvidia_highlights_in_temp_are_caution_while_other_temp_stays_safe()
    {
        // The fragment is "\Temp\Highlights", so the fixture root has to be named Temp.
        var temp = Path.Combine(_root, "Temp");
        Directory.CreateDirectory(Path.Combine(temp, "Highlights", "Fortnite"));
        File.WriteAllText(Path.Combine(temp, "Highlights", "Fortnite", "clip.mp4"), "video");
        File.WriteAllText(Path.Combine(temp, "junk.tmp"), "junk");

        var results = new List<CleanupTarget>();
        new TempScanner().ScanRoot(temp, results, default);

        var highlights = Assert.Single(results, t => t.FullPath.EndsWith("Highlights", StringComparison.OrdinalIgnoreCase));
        Assert.Equal(RiskLevel.Caution, highlights.Risk);

        var junk = Assert.Single(results, t => t.FullPath.EndsWith("junk.tmp", StringComparison.OrdinalIgnoreCase));
        Assert.Equal(RiskLevel.Safe, junk.Risk);
    }

    public void Dispose()
    {
        try { if (Directory.Exists(_root)) Directory.Delete(_root, recursive: true); }
        catch { }
    }
}

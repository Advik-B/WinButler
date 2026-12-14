using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using WinButler.Models;

namespace WinButler.Services;

/// <summary>
/// Flags the contents of the well-known temp directories. Each direct child (file or
/// folder) of a temp root becomes its own target so the user can deselect anything in use.
/// </summary>
public sealed class TempScanner : IScanner
{
    private readonly SafeCaches _safeCaches;

    public TempScanner(SafeCaches safeCaches) => _safeCaches = safeCaches;

    /// <summary>Convenience overload using the bundled definitions (tests/standalone).</summary>
    public TempScanner() : this(SafeCaches.FromBundled()) { }

    public CleanupCategory Category => CleanupCategory.Temp;
    public string Title => "Temporary files";

    public Task<IReadOnlyList<CleanupTarget>> ScanAsync(CancellationToken ct = default)
        => Task.Run<IReadOnlyList<CleanupTarget>>(() => Scan(ct), ct);

    private IReadOnlyList<CleanupTarget> Scan(CancellationToken ct)
    {
        var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var windir = Environment.GetFolderPath(Environment.SpecialFolder.Windows);

        // Use a set to avoid double-counting when %TEMP% already resolves to LocalAppData\Temp.
        var roots = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            Path.GetTempPath().TrimEnd('\\'),
            Path.Combine(localAppData, "Temp"),
            Path.Combine(windir, "Temp"), // requires admin
        };

        var results = new List<CleanupTarget>();
        foreach (var root in roots)
        {
            ct.ThrowIfCancellationRequested();
            ScanRoot(root, results, ct);
        }
        return results;
    }

    /// <summary>One temp root (internal as the test seam — the real roots are fixed).</summary>
    internal void ScanRoot(string root, List<CleanupTarget> results, CancellationToken ct)
    {
        if (!Directory.Exists(root))
            return;

        var rootLabel = Path.GetFileName(Path.GetDirectoryName(root) ?? root) is { Length: > 0 } p
            ? $"{p}\\Temp"
            : root;

        foreach (var entry in SafeEnumerateEntries(root))
        {
            ct.ThrowIfCancellationRequested();

            // The deny-list holds on EVERY code path: credential/secret-shaped material is
            // never offered, even parked in a temp root where everything else is fair game.
            if (_safeCaches.IsDenied(entry))
                continue;

            long size;
            try
            {
                size = Directory.Exists(entry)
                    ? DirectorySizeCalculator.GetSize(entry, ct)
                    : new FileInfo(entry).Length;
            }
            catch { continue; }

            // Temp is regenerable by definition — except where an app parks user content there
            // (NVIDIA's unsaved highlights). Those stay offered, but opt-in, never pre-selected.
            var keepable = _safeCaches.IsCautionPath(entry);

            results.Add(new CleanupTarget
            {
                FullPath = entry,
                DisplayName = $"{rootLabel}\\{Path.GetFileName(entry)}",
                Category = CleanupCategory.Temp,
                SizeBytes = size,
                Risk = keepable ? RiskLevel.Caution : RiskLevel.Safe,
                Reason = keepable
                    ? "Lives in Temp but may hold files you want — review before deleting"
                    : "Temporary file/folder",
            });
        }
    }

    private static IEnumerable<string> SafeEnumerateEntries(string path)
    {
        try { return Directory.EnumerateFileSystemEntries(path); }
        catch { return Enumerable.Empty<string>(); }
    }
}

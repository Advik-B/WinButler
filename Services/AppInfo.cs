using System.Reflection;

namespace WinButler.Services;

/// <summary>
/// Assembly-derived version info, so UI version strings track the csproj <c>&lt;Version&gt;</c>
/// (overridden by <c>-p:Version</c> from the release tag) instead of drifting as literals.
/// </summary>
public static class AppInfo
{
    /// <summary>"v{major}.{minor}.{patch}", e.g. "v1.0.3": the sidebar wordmark tag. The full
    /// three-part version, because releases differ by patch (v1.0.1 → v1.0.3) and a two-part
    /// "v1.0" would read the same for all of them.</summary>
    public static string ShortVersion { get; } = Compute();

    private static string Compute()
    {
        var assembly = Assembly.GetExecutingAssembly();

        // The informational version is exactly what <Version> / -p:Version set, including any
        // prerelease suffix ("1.1.0-beta.2"); the SDK appends "+<commit>" metadata, which we drop.
        var info = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;
        if (!string.IsNullOrWhiteSpace(info))
        {
            var plus = info.IndexOf('+');
            return "v" + (plus >= 0 ? info[..plus] : info);
        }

        var v = assembly.GetName().Version;
        return v is null ? "v?" : $"v{v.Major}.{v.Minor}.{v.Build}";
    }
}

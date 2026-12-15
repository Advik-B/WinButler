using WinButler.Services;
using Xunit;

namespace WinButler.Tests;

public sealed class AppInfoTests
{
    /// <summary>The sidebar must show the full release version (v1.0.3), not a two-part
    /// "v1.0" that reads the same for every patch release, and never the SDK's "+commit" tail.</summary>
    [Fact]
    public void ShortVersion_is_the_full_three_part_version_without_build_metadata()
    {
        Assert.Matches(@"^v\d+\.\d+\.\d+(-[0-9A-Za-z.-]+)?$", AppInfo.ShortVersion);
    }
}

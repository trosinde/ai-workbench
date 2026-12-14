using AiWorkbench.Core;

namespace AiWorkbench.Tests;

public class AppInfoTests
{
    [Theory]
    [InlineData("1.2.3+abc123", "1.2.3")]
    [InlineData("1.2.3-rc.1+abc123", "1.2.3-rc.1")]
    [InlineData("1.2.3", "1.2.3")]
    [InlineData(null, "0.0.0-dev")]
    [InlineData("", "0.0.0-dev")]
    [InlineData("  ", "0.0.0-dev")]
    public void FormatVersion_strips_source_revision(string? informational, string expected) =>
        Assert.Equal(expected, AppInfo.FormatVersion(informational));

    [Fact]
    public void GetVersion_reads_the_informational_version_of_the_assembly()
    {
        var version = AppInfo.GetVersion(typeof(AppInfo).Assembly);

        Assert.False(string.IsNullOrWhiteSpace(version));
        Assert.DoesNotContain("+", version, StringComparison.Ordinal);
    }

    [Fact]
    public void GetVersion_rejects_null() =>
        Assert.Throws<ArgumentNullException>(() => AppInfo.GetVersion(null!));

    [Theory]
    [InlineData("1.2.3", "AI Workbench 1.2.3")]
    [InlineData("", "AI Workbench")]
    public void WindowTitle_contains_product_name_and_version(string version, string expected) =>
        Assert.Equal(expected, AppInfo.WindowTitle(version));
}

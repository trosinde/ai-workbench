using System.Reflection;

namespace AiWorkbench.Core;

/// <summary>Product name and version shown in the window title and on the "About" page.</summary>
public static class AppInfo
{
    /// <summary>Product name as the user sees it.</summary>
    public const string ProductName = "AI Workbench";

    /// <summary>
    /// Informational version of the given assembly without the source revision suffix
    /// ("1.2.3+abc123" becomes "1.2.3"). Falls back to "0.0.0-dev" when the attribute is missing.
    /// </summary>
    public static string GetVersion(Assembly assembly)
    {
        ArgumentNullException.ThrowIfNull(assembly);
        var informational = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;
        return FormatVersion(informational);
    }

    internal static string FormatVersion(string? informational)
    {
        if (string.IsNullOrWhiteSpace(informational))
        {
            return "0.0.0-dev";
        }

        var plus = informational.IndexOf('+', StringComparison.Ordinal);
        return plus < 0 ? informational : informational[..plus];
    }

    /// <summary>Window title, e.g. "AI Workbench 1.2.3".</summary>
    public static string WindowTitle(string version) =>
        string.IsNullOrWhiteSpace(version) ? ProductName : $"{ProductName} {version}";
}

using Avalonia;
using Avalonia.Media;
using Avalonia.Styling;

namespace WinButler.Services;

/// <summary>
/// C#-side access to the Purrimer theme tokens (Purrimer/Purrimer.axaml, generated). Colours
/// live in per-variant ThemeDictionaries (Light = Blanc, Dark = Noir), so a lookup must name
/// the variant: <c>TryGetResource(key, null, …)</c> skips the theme dictionaries entirely.
/// </summary>
public static class ThemeService
{
    /// <summary>
    /// Resolves a theme brush for C# call sites (custom-drawn controls) under
    /// <paramref name="variant"/>, or the application's current variant when null. The hex
    /// fallback (a Blanc value) only exists so headless/unit contexts without the theme stay
    /// functional; the XAML token is the single source of truth. Callers that cache the result
    /// must re-resolve on <c>ActualThemeVariantChanged</c> — the OS can switch Blanc/Noir live.
    /// </summary>
    public static IBrush Brush(string key, string fallbackHex, ThemeVariant? variant = null)
    {
        if (Application.Current is { } app
            && app.TryGetResource(key, variant ?? app.ActualThemeVariant, out var value))
        {
            if (value is IBrush brush)
                return brush;
            if (value is Color color)
                return new SolidColorBrush(color);
        }
        return new SolidColorBrush(Color.Parse(fallbackHex));
    }
}

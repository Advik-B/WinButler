using System;
using System.Globalization;
using Avalonia.Data.Converters;
using WinButler.Models;

namespace WinButler.Converters;

/// <summary>
/// How a <see cref="RiskLevel"/> reads in the UI: a Purrimer Chip tone, an Octicon and a word.
/// Status never rides on colour alone, so all three always travel together (see
/// Views/Shared/RiskBadgeView). Tones are Chip tone names, resolved per theme by the Chip itself,
/// so the badge follows Blanc/Noir live without any brush lookups here.
/// </summary>
public static class RiskPresentation
{
    public static string Tone(RiskLevel risk) => risk switch
    {
        RiskLevel.Safe => "success",
        RiskLevel.Caution => "attention",
        RiskLevel.Risky => "danger",
        _ => "neutral",
    };

    public static string Icon(RiskLevel risk) => risk switch
    {
        RiskLevel.Safe => "check-circle",
        RiskLevel.Caution => "eye",
        RiskLevel.Risky => "lock",
        _ => "dot-fill",
    };

    public static string Label(RiskLevel risk) => risk switch
    {
        RiskLevel.Safe => "Safe",
        RiskLevel.Caution => "Review",
        RiskLevel.Risky => "Locked",
        _ => "",
    };
}

/// <summary>Maps a <see cref="RiskLevel"/> to its Chip tone (success / attention / danger).</summary>
public sealed class RiskToneConverter : IValueConverter
{
    public static readonly RiskToneConverter Instance = new();

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is RiskLevel r ? RiskPresentation.Tone(r) : "neutral";

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}

/// <summary>Maps a <see cref="RiskLevel"/> to its Octicon name.</summary>
public sealed class RiskIconConverter : IValueConverter
{
    public static readonly RiskIconConverter Instance = new();

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is RiskLevel r ? RiskPresentation.Icon(r) : "dot-fill";

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}

/// <summary>Maps a <see cref="RiskLevel"/> to its sentence-case word (Safe / Review / Locked).</summary>
public sealed class RiskLabelConverter : IValueConverter
{
    public static readonly RiskLabelConverter Instance = new();

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is RiskLevel r ? RiskPresentation.Label(r) : "";

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}

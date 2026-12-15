using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using WinButler.Converters;
using WinButler.Models;
using WinButler.ViewModels;
using WinButler.Views.Shared;
using WinButler.Views.Shell;
using Xunit;

namespace WinButler.Tests.Headless;

/// <summary>
/// Guards the Purrimer integration where failures are silent: a misspelt token resolves to
/// nothing (an invisible brush), a misspelt Octicon name draws nothing, and a page that only
/// breaks under one theme variant looks fine on the developer's machine. These read the real
/// .axaml/.cs sources, so a new key or icon is covered without touching this file.
/// </summary>
[Collection(HeadlessCollection.Name)]
public sealed class PurrimerThemeTests : MessengerIsolatedTest
{
    private static readonly ThemeVariant[] Variants = { ThemeVariant.Light, ThemeVariant.Dark };

    [AvaloniaFact]
    public void Every_Pm_token_the_app_uses_resolves_in_Blanc_and_Noir()
    {
        var keys = new SortedSet<string>(StringComparer.Ordinal);
        foreach (var file in SourceFiles("*.axaml", "Views", "Themes").Append(Path.Combine(RepoRoot, "App.axaml")))
            foreach (Match m in Regex.Matches(File.ReadAllText(file), @"(?:Dynamic|Static)Resource (Pm[A-Za-z0-9]+)"))
                keys.Add(m.Groups[1].Value);
        foreach (var file in SourceFiles("*.cs", "Controls", "Services", "Views", "ViewModels"))
            foreach (Match m in Regex.Matches(File.ReadAllText(file), "\"(Pm[A-Z][A-Za-z0-9]+)\""))
                keys.Add(m.Groups[1].Value);

        Assert.NotEmpty(keys);
        var app = Application.Current!;
        var missing = (from key in keys
                       from variant in Variants
                       where !app.TryGetResource(key, variant, out _)
                       select $"{key} ({variant})").ToList();
        Assert.True(missing.Count == 0, "Unresolved Purrimer tokens: " + string.Join(", ", missing));
    }

    [AvaloniaFact]
    public void Every_Octicon_name_the_app_uses_exists()
    {
        var names = new SortedSet<string>(StringComparer.Ordinal);
        var attr = new Regex(@"(?:IconName|LeadingIcon|TrailingIcon)=""([a-z0-9-]+)""");
        foreach (var file in SourceFiles("*.axaml", "Views", "Themes"))
            foreach (Match m in attr.Matches(File.ReadAllText(file)))
                names.Add(m.Groups[1].Value);

        // Names chosen in code: dashboard cards, risk chips, the tree's disclosure chevrons.
        foreach (Match m in Regex.Matches(
                     File.ReadAllText(Path.Combine(RepoRoot, "ViewModels", "DashboardPageViewModel.cs")),
                     @"AddCard\(""([a-z0-9-]+)"""))
            names.Add(m.Groups[1].Value);
        foreach (var risk in Enum.GetValues<RiskLevel>())
            names.Add(RiskPresentation.Icon(risk));
        names.Add("chevron-down");
        names.Add("chevron-right");

        Assert.True(names.Count > 10, "The icon scan found suspiciously few names.");
        var app = Application.Current!;
        var missing = names.Where(n => !app.TryGetResource(Purrimer.Icon.ResourceKey(n, 16), null, out _)).ToList();
        Assert.True(missing.Count == 0, "Unknown Octicons: " + string.Join(", ", missing));
    }

    [AvaloniaTheory]
    [InlineData("dashboard")]
    [InlineData("electron")]
    [InlineData("temp")]
    [InlineData("cache")]
    [InlineData("apps")]
    [InlineData("steam")]
    [InlineData("devjunk")]
    [InlineData("redirect")]
    [InlineData("disk")]
    [InlineData("system")]
    public void Every_page_renders_in_Blanc_and_Noir(string navTag)
    {
        var shell = new MainWindowViewModel();
        shell.Navigate(navTag);
        var app = Application.Current!;
        try
        {
            foreach (var variant in Variants)
            {
                app.RequestedThemeVariant = variant;
                var view = new ViewLocator().Build(shell.CurrentPage)!;
                Assert.IsNotType<TextBlock>(view); // ViewLocator's "not found" fallback
                view.DataContext = shell.CurrentPage;
                var window = new Window { Content = view, Width = 1100, Height = 760 };
                window.Show();
                Dispatcher.UIThread.RunJobs();

                Assert.Equal(variant, window.ActualThemeVariant);
                Assert.True(view.IsVisible);
                window.Close();
            }
        }
        finally
        {
            app.RequestedThemeVariant = ThemeVariant.Default;
        }
    }

    /// <summary>The Dialog's buttons live in its Footer, presented inside the Purrimer template.
    /// If the DataContext didn't flow there, Confirm and Cancel would render but do nothing.</summary>
    [AvaloniaFact]
    public void Confirm_dialog_footer_buttons_reach_the_view_model()
    {
        bool confirmed = false, cancelled = false;
        var vm = new ConfirmDialogViewModel("Delete 3 item(s)?", 3, 4096,
            onConfirmed: () => confirmed = true, onCancelled: () => cancelled = true,
            detail: "3 deleted permanently", isDestructive: true, confirmText: "Delete");
        var view = new ConfirmDialogView { DataContext = vm };
        var window = new Window { Content = view, Width = 800, Height = 600 };
        window.Show();
        view.IsOpen = true;
        Dispatcher.UIThread.RunJobs();

        var buttons = window.GetVisualDescendants().OfType<Button>().ToList();
        var confirm = buttons.Single(b => (b.Content as string) == "Delete");
        var cancel = buttons.Single(b => (b.Content as string) == "Cancel");
        Assert.Contains("danger", confirm.Classes);   // destructive: Primer's danger button
        Assert.DoesNotContain("primary", confirm.Classes);

        confirm.Command!.Execute(null);
        Assert.True(confirmed);
        cancel.Command!.Execute(null);
        Assert.True(cancelled);
        window.Close();
    }

    /// <summary>Closing the Dialog itself (X, Escape, backdrop) must answer "no", or the page
    /// awaiting the confirm would hang forever.</summary>
    [AvaloniaFact]
    public void Dismissing_the_confirm_dialog_cancels()
    {
        bool cancelled = false;
        var vm = new ConfirmDialogViewModel("Run Reset WMI?", 0, 0,
            onConfirmed: () => { }, onCancelled: () => cancelled = true, confirmText: "Run");
        var view = new ConfirmDialogView { DataContext = vm };
        var window = new Window { Content = view, Width = 800, Height = 600 };
        window.Show();
        view.IsOpen = true;
        Dispatcher.UIThread.RunJobs();

        window.GetVisualDescendants().OfType<Purrimer.Dialog>().Single().Close();
        Dispatcher.UIThread.RunJobs();

        Assert.True(cancelled);
        window.Close();
    }

    /// <summary>The nav items get their theme, group and command from a typed style in the
    /// sidebar; a broken setter binding would leave every item dead.</summary>
    [AvaloniaFact]
    public void Sidebar_nav_items_are_wired_and_navigate()
    {
        var shell = new MainWindowViewModel();
        var window = new Window { Content = new SidebarView { DataContext = shell }, Width = 320, Height = 900 };
        window.Show();
        Dispatcher.UIThread.RunJobs();

        var items = window.GetVisualDescendants().OfType<RadioButton>().ToList();
        Assert.Equal(10, items.Count);
        Assert.All(items, i => Assert.NotNull(i.Command));
        Assert.All(items, i => Assert.Equal("Nav", i.GroupName));

        var cache = items.Single(i => (i.CommandParameter as string) == "cache");
        cache.Command!.Execute(cache.CommandParameter);
        Dispatcher.UIThread.RunJobs();
        Assert.IsType<CachePageViewModel>(shell.CurrentPage);
        Assert.True(cache.IsChecked);
        window.Close();
    }

    // ---- source discovery --------------------------------------------------------------------

    private static string? _repoRoot;

    /// <summary>The app's project folder, found by walking up from the test binaries.</summary>
    private static string RepoRoot => _repoRoot ??= FindRepoRoot();

    private static string FindRepoRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
            if (File.Exists(Path.Combine(dir.FullName, "WinButler.csproj")))
                return dir.FullName;
        throw new InvalidOperationException("Couldn't find WinButler.csproj above " + AppContext.BaseDirectory);
    }

    private static IEnumerable<string> SourceFiles(string pattern, params string[] folders) =>
        folders.SelectMany(f => Directory.EnumerateFiles(Path.Combine(RepoRoot, f), pattern, SearchOption.AllDirectories));
}

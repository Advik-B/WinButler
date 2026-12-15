using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;

namespace WinButler.Views.Shared;

/// <summary>The shared empty/loading state for every scan-backed list: scanning, never scanned
/// (a prompt with the Scan action), or scanned with nothing found. Pages set the copy; the
/// three-way switch lives here so each page doesn't re-implement it.</summary>
public partial class EmptyStateView : UserControl
{
    public static readonly StyledProperty<bool> IsBusyProperty =
        AvaloniaProperty.Register<EmptyStateView, bool>(nameof(IsBusy));
    public static readonly StyledProperty<bool> HasScannedProperty =
        AvaloniaProperty.Register<EmptyStateView, bool>(nameof(HasScanned));
    public static readonly StyledProperty<string?> IconNameProperty =
        AvaloniaProperty.Register<EmptyStateView, string?>(nameof(IconName), "search");
    public static readonly StyledProperty<string?> PromptTitleProperty =
        AvaloniaProperty.Register<EmptyStateView, string?>(nameof(PromptTitle), "Nothing scanned yet");
    public static readonly StyledProperty<string?> PromptTextProperty =
        AvaloniaProperty.Register<EmptyStateView, string?>(nameof(PromptText));
    public static readonly StyledProperty<string?> ActionTextProperty =
        AvaloniaProperty.Register<EmptyStateView, string?>(nameof(ActionText), "Scan");
    public static readonly StyledProperty<ICommand?> CommandProperty =
        AvaloniaProperty.Register<EmptyStateView, ICommand?>(nameof(Command));
    public static readonly StyledProperty<string?> EmptyTitleProperty =
        AvaloniaProperty.Register<EmptyStateView, string?>(nameof(EmptyTitle), "Nothing to clean");
    public static readonly StyledProperty<string?> EmptyTextProperty =
        AvaloniaProperty.Register<EmptyStateView, string?>(nameof(EmptyText), "Enjoy the quiet.");

    public static readonly DirectProperty<EmptyStateView, bool> ShowPromptProperty =
        AvaloniaProperty.RegisterDirect<EmptyStateView, bool>(nameof(ShowPrompt), o => o.ShowPrompt);
    public static readonly DirectProperty<EmptyStateView, bool> ShowEmptyProperty =
        AvaloniaProperty.RegisterDirect<EmptyStateView, bool>(nameof(ShowEmpty), o => o.ShowEmpty);

    private bool _showPrompt = true;
    private bool _showEmpty;

    public bool IsBusy { get => GetValue(IsBusyProperty); set => SetValue(IsBusyProperty, value); }
    public bool HasScanned { get => GetValue(HasScannedProperty); set => SetValue(HasScannedProperty, value); }
    public string? IconName { get => GetValue(IconNameProperty); set => SetValue(IconNameProperty, value); }
    public string? PromptTitle { get => GetValue(PromptTitleProperty); set => SetValue(PromptTitleProperty, value); }
    public string? PromptText { get => GetValue(PromptTextProperty); set => SetValue(PromptTextProperty, value); }
    public string? ActionText { get => GetValue(ActionTextProperty); set => SetValue(ActionTextProperty, value); }
    public ICommand? Command { get => GetValue(CommandProperty); set => SetValue(CommandProperty, value); }
    public string? EmptyTitle { get => GetValue(EmptyTitleProperty); set => SetValue(EmptyTitleProperty, value); }
    public string? EmptyText { get => GetValue(EmptyTextProperty); set => SetValue(EmptyTextProperty, value); }

    /// <summary>Not busy and never scanned: show the prompt.</summary>
    public bool ShowPrompt { get => _showPrompt; private set => SetAndRaise(ShowPromptProperty, ref _showPrompt, value); }

    /// <summary>Not busy, scanned, and the host shows this view only when the list is empty.</summary>
    public bool ShowEmpty { get => _showEmpty; private set => SetAndRaise(ShowEmptyProperty, ref _showEmpty, value); }

    public EmptyStateView()
    {
        InitializeComponent();
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsBusyProperty || change.Property == HasScannedProperty)
        {
            ShowPrompt = !IsBusy && !HasScanned;
            ShowEmpty = !IsBusy && HasScanned;
        }
    }
}

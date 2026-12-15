using Avalonia;
using Avalonia.Controls;
using WinButler.ViewModels;

namespace WinButler.Views.Shared;

/// <summary>The layout shared by the single-list cleaner pages (Temp, Cache, Apps, Steam).
/// Each page view sets its copy and which <see cref="CategoryViewModel"/> it shows; the shared
/// <see cref="CleanPageViewModel"/> comes in through <see cref="Clean"/>, so the host page keeps
/// its own DataContext.</summary>
public partial class ChecklistPage : UserControl
{
    public static readonly StyledProperty<CleanPageViewModel?> CleanProperty =
        AvaloniaProperty.Register<ChecklistPage, CleanPageViewModel?>(nameof(Clean));
    public static readonly StyledProperty<CategoryViewModel?> CategoryProperty =
        AvaloniaProperty.Register<ChecklistPage, CategoryViewModel?>(nameof(Category));
    public static readonly StyledProperty<string?> PageTitleProperty =
        AvaloniaProperty.Register<ChecklistPage, string?>(nameof(PageTitle));
    public static readonly StyledProperty<string?> DescriptionProperty =
        AvaloniaProperty.Register<ChecklistPage, string?>(nameof(Description));
    public static readonly StyledProperty<string?> IconNameProperty =
        AvaloniaProperty.Register<ChecklistPage, string?>(nameof(IconName), "search");
    public static readonly StyledProperty<string?> PromptTitleProperty =
        AvaloniaProperty.Register<ChecklistPage, string?>(nameof(PromptTitle));
    public static readonly StyledProperty<string?> PromptTextProperty =
        AvaloniaProperty.Register<ChecklistPage, string?>(nameof(PromptText));
    public static readonly StyledProperty<string?> EmptyTitleProperty =
        AvaloniaProperty.Register<ChecklistPage, string?>(nameof(EmptyTitle), "Nothing to clean");
    public static readonly StyledProperty<string?> EmptyTextProperty =
        AvaloniaProperty.Register<ChecklistPage, string?>(nameof(EmptyText), "Enjoy the quiet.");

    public CleanPageViewModel? Clean { get => GetValue(CleanProperty); set => SetValue(CleanProperty, value); }
    public CategoryViewModel? Category { get => GetValue(CategoryProperty); set => SetValue(CategoryProperty, value); }
    public string? PageTitle { get => GetValue(PageTitleProperty); set => SetValue(PageTitleProperty, value); }
    public string? Description { get => GetValue(DescriptionProperty); set => SetValue(DescriptionProperty, value); }
    public string? IconName { get => GetValue(IconNameProperty); set => SetValue(IconNameProperty, value); }
    public string? PromptTitle { get => GetValue(PromptTitleProperty); set => SetValue(PromptTitleProperty, value); }
    public string? PromptText { get => GetValue(PromptTextProperty); set => SetValue(PromptTextProperty, value); }
    public string? EmptyTitle { get => GetValue(EmptyTitleProperty); set => SetValue(EmptyTitleProperty, value); }
    public string? EmptyText { get => GetValue(EmptyTextProperty); set => SetValue(EmptyTextProperty, value); }

    public ChecklistPage()
    {
        InitializeComponent();
    }
}

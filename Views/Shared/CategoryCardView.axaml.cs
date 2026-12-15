using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace WinButler.Views.Shared;

/// <summary>A dashboard cleaner card (Octicon, size stat, count, relative bar) on a pressable
/// Purrimer Card. pm:Card raises Click, so the card forwards it to <see cref="ClickCommand"/>.</summary>
public partial class CategoryCardView : UserControl
{
    public static readonly StyledProperty<string?> IconNameProperty =
        AvaloniaProperty.Register<CategoryCardView, string?>(nameof(IconName));
    public static readonly StyledProperty<string?> TitleProperty =
        AvaloniaProperty.Register<CategoryCardView, string?>(nameof(Title));
    public static readonly StyledProperty<string?> SizeTextProperty =
        AvaloniaProperty.Register<CategoryCardView, string?>(nameof(SizeText));
    public static readonly StyledProperty<string?> CountTextProperty =
        AvaloniaProperty.Register<CategoryCardView, string?>(nameof(CountText));
    public static readonly StyledProperty<double> BarPercentProperty =
        AvaloniaProperty.Register<CategoryCardView, double>(nameof(BarPercent));
    public static readonly StyledProperty<ICommand?> ClickCommandProperty =
        AvaloniaProperty.Register<CategoryCardView, ICommand?>(nameof(ClickCommand));

    public string? IconName { get => GetValue(IconNameProperty); set => SetValue(IconNameProperty, value); }
    public string? Title { get => GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public string? SizeText { get => GetValue(SizeTextProperty); set => SetValue(SizeTextProperty, value); }
    public string? CountText { get => GetValue(CountTextProperty); set => SetValue(CountTextProperty, value); }
    public double BarPercent { get => GetValue(BarPercentProperty); set => SetValue(BarPercentProperty, value); }
    public ICommand? ClickCommand { get => GetValue(ClickCommandProperty); set => SetValue(ClickCommandProperty, value); }

    public CategoryCardView()
    {
        InitializeComponent();
    }

    private void OnCardClick(object? sender, RoutedEventArgs e)
    {
        if (ClickCommand is { } command && command.CanExecute(null))
            command.Execute(null);
    }
}

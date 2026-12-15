using Avalonia.Controls;
using Avalonia.Interactivity;
using WinButler.ViewModels;

namespace WinButler.Views;

public partial class DashboardPageView : UserControl
{
    // Below this disk-card width, the two stat tiles reflow *beneath* the usage bar rather than
    // docking to its right (see the `pm|Card.narrow` style in the .axaml). Deliberately distinct
    // from the page-wide Responsive.NarrowUnder in the .axaml: that one gates the card grid on
    // PAGE width, this one gates the disk card on its own width.
    private const double NarrowThreshold = 720;

    public DashboardPageView()
    {
        InitializeComponent();
        // No scan is triggered here: the used/free bar reads DriveInfo live, and the shell runs
        // the full scan once on launch (MainWindow.Opened).
        DiskHero.SizeChanged += OnDiskHeroSizeChanged;
    }

    private void OnDiskHeroSizeChanged(object? sender, SizeChangedEventArgs e)
    {
        bool isNarrow = e.NewSize.Width < NarrowThreshold;
        if (isNarrow == DiskHero.Classes.Contains("narrow"))
            return; // only mutate on a real transition — avoids per-frame class churn
        if (isNarrow)
            DiskHero.Classes.Add("narrow");
        else
            DiskHero.Classes.Remove("narrow");
    }

    /// <summary>pm:Card raises Click rather than taking a Command; route it to the VM.</summary>
    private void OnRedirectCardClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is DashboardPageViewModel vm && vm.GoToRedirectCommand.CanExecute(null))
            vm.GoToRedirectCommand.Execute(null);
    }
}

using Avalonia.Controls;
using Avalonia.Interactivity;
using WinButler.ViewModels;

namespace WinButler.Views.Shared;

/// <summary>Hosts the shell's confirm <see cref="Purrimer.Dialog"/>. The window drives
/// <see cref="IsOpen"/> from <c>PendingConfirm</c>; dismissing the dialog itself (X, Escape,
/// clicking the backdrop) runs the view model's Cancel so the awaiting page gets "no".</summary>
public partial class ConfirmDialogView : UserControl
{
    public ConfirmDialogView()
    {
        InitializeComponent();
    }

    public bool IsOpen
    {
        get => Dialog.IsOpen;
        set => Dialog.IsOpen = value;
    }

    private void OnDialogClosed(object? sender, RoutedEventArgs e)
    {
        if (DataContext is ConfirmDialogViewModel vm && vm.CancelCommand.CanExecute(null))
            vm.CancelCommand.Execute(null);
    }
}

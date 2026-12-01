using System.Windows;
using System.Windows.Input;
using Kiosk.Client.ViewModels;

namespace Kiosk.Client;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void OnAnyInput(object sender, MouseButtonEventArgs e)
    {
        if (DataContext is MainViewModel vm)
        {
            vm.ResetIdleTimer();
        }
    }
}

using System.Windows;
using Kiosk.Client.Services;
using Kiosk.Client.ViewModels;

namespace Kiosk.Client;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        IMenuService menuService = new FakeMenuService();

        var mainViewModel = new MainViewModel(menuService);
        var window = new MainWindow { DataContext = mainViewModel };
        window.Show();
    }
}

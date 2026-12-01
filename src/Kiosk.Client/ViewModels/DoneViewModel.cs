using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Kiosk.Client.ViewModels;

public partial class DoneViewModel : ObservableObject, IDisposable
{
    private readonly MainViewModel _main;
    private readonly DispatcherTimer _timer;

    public OrderSession Session => _main.Session;

    [ObservableProperty]
    private int secondsLeft = 10;

    public DoneViewModel(MainViewModel main)
    {
        _main = main;
        _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _timer.Tick += OnTick;
        _timer.Start();
    }

    private void OnTick(object? sender, EventArgs e)
    {
        SecondsLeft--;
        if (SecondsLeft <= 0)
        {
            _main.GoToStart();
        }
    }

    [RelayCommand]
    private void GoHome() => _main.GoToStart();

    public void Dispose()
    {
        _timer.Stop();
        _timer.Tick -= OnTick;
    }
}

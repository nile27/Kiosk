using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using Kiosk.Client.Services;

namespace Kiosk.Client.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly IMenuService _menuService;
    private readonly DispatcherTimer _idleTimer;
    private readonly DispatcherTimer _toastTimer;
    private int _nextOrderNumber = 101;

    public OrderSession Session { get; } = new();

    [ObservableProperty]
    private object? currentView;

    [ObservableProperty]
    private string toastMessage = "";

    [ObservableProperty]
    private bool isToastVisible;

    public MainViewModel(IMenuService menuService)
    {
        _menuService = menuService;

        _idleTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(60) };
        _idleTimer.Tick += (_, _) =>
        {
            if (CurrentView is MenuViewModel or BellViewModel)
            {
                GoToStart();
            }
        };

        _toastTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2) };
        _toastTimer.Tick += (_, _) =>
        {
            _toastTimer.Stop();
            IsToastVisible = false;
        };

        GoToStart();
    }

    public void GoToStart()
    {
        Session.Reset();
        Navigate(new StartViewModel(this));
    }

    public void StartOrder(bool isTakeout)
    {
        Session.IsTakeout = isTakeout;
        Navigate(new MenuViewModel(this, _menuService));
    }

    public void GoToMenu() => Navigate(new MenuViewModel(this, _menuService));

    public void GoToBell() => Navigate(new BellViewModel(this));

    public void CompleteOrder(string bellNumber)
    {
        Session.BellNumber = bellNumber;
        Session.OrderNumber = _nextOrderNumber++;
        Navigate(new DoneViewModel(this));
    }

    private void Navigate(object viewModel)
    {
        (CurrentView as IDisposable)?.Dispose();
        CurrentView = viewModel;
        ResetIdleTimer();
    }

    public void ShowToast(string message)
    {
        ToastMessage = message;
        IsToastVisible = true;
        _toastTimer.Stop();
        _toastTimer.Start();
    }

    public void ResetIdleTimer()
    {
        _idleTimer.Stop();
        _idleTimer.Start();
    }
}

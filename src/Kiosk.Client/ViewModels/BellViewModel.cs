using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Kiosk.Client.ViewModels;

public partial class BellViewModel : ObservableObject
{
    private const int MaxDigits = 3;
    private readonly MainViewModel _main;

    public OrderSession Session => _main.Session;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DisplayText))]
    [NotifyPropertyChangedFor(nameof(HasNumber))]
    private string bellNumber = "";

    public string DisplayText => BellNumber.Length == 0 ? "–" : BellNumber;
    public bool HasNumber => BellNumber.Length > 0;

    public BellViewModel(MainViewModel main)
    {
        _main = main;
    }

    [RelayCommand]
    private void PressKey(string key)
    {
        switch (key)
        {
            case "지움":
                if (BellNumber.Length > 0) BellNumber = BellNumber[..^1];
                break;
            case "전체 지움":
                BellNumber = "";
                break;
            default:
                if (BellNumber.Length >= MaxDigits) _main.ShowToast("진동벨 번호는 3자리까지예요");
                else BellNumber += key;
                break;
        }
    }

    [RelayCommand]
    private void Back() => _main.GoToMenu();

    [RelayCommand]
    private void Complete()
    {
        if (!HasNumber)
        {
            _main.ShowToast("진동벨 번호를 입력해 주세요");
            return;
        }

        _main.CompleteOrder(BellNumber);
    }
}

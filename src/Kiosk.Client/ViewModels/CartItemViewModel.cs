using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kiosk.Shared.Dtos;

namespace Kiosk.Client.ViewModels;

public partial class CartItemViewModel : ObservableObject
{
    private readonly Action<CartItemViewModel> _remove;

    public MenuDto Menu { get; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(LineTotal))]
    private int quantity = 1;

    public int LineTotal => Menu.Price * Quantity;

    public CartItemViewModel(MenuDto menu, Action<CartItemViewModel> remove)
    {
        Menu = menu;
        _remove = remove;
    }

    [RelayCommand]
    private void Increase() => Quantity++;

    [RelayCommand]
    private void Decrease()
    {
        if (Quantity > 1) Quantity--;
        else _remove(this);
    }

    [RelayCommand]
    private void Remove() => _remove(this);
}

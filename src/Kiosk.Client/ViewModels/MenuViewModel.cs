using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kiosk.Client.Services;
using Kiosk.Shared.Dtos;

namespace Kiosk.Client.ViewModels;

public partial class MenuViewModel : ObservableObject
{
    private readonly MainViewModel _main;
    private readonly IMenuService _menuService;
    private List<MenuDto> _allMenus = new();

    public OrderSession Session => _main.Session;

    public ObservableCollection<CategoryItemViewModel> Categories { get; } = new();

    public ObservableCollection<MenuDto> Menus { get; } = new();

    public MenuViewModel(MainViewModel main, IMenuService menuService)
    {
        _main = main;
        _menuService = menuService;
        _ = LoadAsync();
    }

    private async Task LoadAsync()
    {
        var categories = await _menuService.GetCategoriesAsync();
        _allMenus = (await _menuService.GetMenusAsync()).ToList();

        foreach (var category in categories)
        {
            Categories.Add(new CategoryItemViewModel(category));
        }

        if (Categories.Count > 0)
        {
            SelectCategory(Categories[0]);
        }
    }

    [RelayCommand]
    private void SelectCategory(CategoryItemViewModel category)
    {
        foreach (var c in Categories)
        {
            c.IsSelected = c == category;
        }

        Menus.Clear();
        foreach (var menu in _allMenus.Where(m => m.CategoryId == category.Category.Id))
        {
            Menus.Add(menu);
        }
    }

    [RelayCommand]
    private void AddToCart(MenuDto menu)
    {
        if (menu.IsSoldOut)
        {
            _main.ShowToast("품절된 메뉴예요");
            return;
        }

        Session.Add(menu);
        _main.ShowToast($"{menu.Name} 1개 담았어요");
    }

    [RelayCommand]
    private void ClearCart() => Session.ClearCart();

    [RelayCommand]
    private void SetDineIn() => Session.IsTakeout = false;

    [RelayCommand]
    private void SetTakeout() => Session.IsTakeout = true;

    [RelayCommand]
    private void Order()
    {
        if (!Session.HasItems)
        {
            _main.ShowToast("메뉴를 먼저 담아 주세요");
            return;
        }

        _main.GoToBell();
    }
}

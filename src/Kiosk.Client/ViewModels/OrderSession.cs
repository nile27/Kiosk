using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using Kiosk.Shared.Dtos;

namespace Kiosk.Client.ViewModels;

public partial class OrderSession : ObservableObject
{
    public ObservableCollection<CartItemViewModel> Cart { get; } = new();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(OrderTypeText))]
    private bool isTakeout;

    [ObservableProperty]
    private string bellNumber = "";

    [ObservableProperty]
    private int orderNumber;

    public int TotalCount => Cart.Sum(c => c.Quantity);
    public int TotalPrice => Cart.Sum(c => c.LineTotal);
    public bool HasItems => Cart.Count > 0;
    public string OrderTypeText => IsTakeout ? "포장" : "매장 식사";

    public OrderSession()
    {
        Cart.CollectionChanged += OnCartChanged;
    }

    public void Add(MenuDto menu)
    {
        var existing = Cart.FirstOrDefault(c => c.Menu.Id == menu.Id);
        if (existing != null)
        {
            existing.Quantity++;
        }
        else
        {
            Cart.Add(new CartItemViewModel(menu, item => Cart.Remove(item)));
        }
    }

    public void ClearCart()
    {
        foreach (var item in Cart)
        {
            item.PropertyChanged -= OnItemChanged;
        }
        Cart.Clear();
    }

    public void Reset()
    {
        ClearCart();
        IsTakeout = false;
        BellNumber = "";
    }

    private void OnCartChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.NewItems != null)
        {
            foreach (CartItemViewModel item in e.NewItems)
            {
                item.PropertyChanged += OnItemChanged;
            }
        }
        if (e.OldItems != null)
        {
            foreach (CartItemViewModel item in e.OldItems)
            {
                item.PropertyChanged -= OnItemChanged;
            }
        }
        RaiseTotals();
    }

    private void OnItemChanged(object? sender, PropertyChangedEventArgs e) => RaiseTotals();

    private void RaiseTotals()
    {
        OnPropertyChanged(nameof(TotalCount));
        OnPropertyChanged(nameof(TotalPrice));
        OnPropertyChanged(nameof(HasItems));
    }
}

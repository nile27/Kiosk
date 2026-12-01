using CommunityToolkit.Mvvm.ComponentModel;
using Kiosk.Shared.Dtos;

namespace Kiosk.Client.ViewModels;

public partial class CategoryItemViewModel : ObservableObject
{
    public CategoryDto Category { get; }

    [ObservableProperty]
    private bool isSelected;

    public CategoryItemViewModel(CategoryDto category)
    {
        Category = category;
    }
}

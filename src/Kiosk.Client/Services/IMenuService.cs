using Kiosk.Shared.Dtos;

namespace Kiosk.Client.Services;

public interface IMenuService
{
    Task<IReadOnlyList<CategoryDto>> GetCategoriesAsync();
    Task<IReadOnlyList<MenuDto>> GetMenusAsync();
}

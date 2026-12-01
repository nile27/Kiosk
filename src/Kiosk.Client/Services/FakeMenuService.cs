using Kiosk.Shared.Dtos;

namespace Kiosk.Client.Services;

public class FakeMenuService : IMenuService
{
    private static readonly List<CategoryDto> Categories = new()
    {
        new(1, "커피"),
        new(2, "논커피"),
        new(3, "티"),
        new(4, "디저트"),
    };

    private static readonly List<MenuDto> Menus = new()
    {
        new(1, 1, "아메리카노", 3000, null, false),
        new(2, 1, "카페라떼", 3500, null, false),
        new(3, 1, "바닐라라떼", 4000, null, false),
        new(4, 1, "카푸치노", 3800, null, false),
        new(5, 1, "콜드브루", 4000, null, false),
        new(6, 1, "에스프레소", 2500, null, false),

        new(7, 2, "초코라떼", 4000, null, false),
        new(8, 2, "녹차라떼", 4000, null, false),
        new(9, 2, "딸기라떼", 4500, null, true),

        new(10, 3, "얼그레이", 3500, null, false),
        new(11, 3, "캐모마일", 3500, null, false),
        new(12, 3, "유자차", 4000, null, false),

        new(13, 4, "치즈케이크", 5500, null, false),
        new(14, 4, "크루아상", 3500, null, true),
        new(15, 4, "쿠키", 2500, null, false),
    };

    public Task<IReadOnlyList<CategoryDto>> GetCategoriesAsync()
        => Task.FromResult<IReadOnlyList<CategoryDto>>(Categories);

    public Task<IReadOnlyList<MenuDto>> GetMenusAsync()
        => Task.FromResult<IReadOnlyList<MenuDto>>(Menus);
}

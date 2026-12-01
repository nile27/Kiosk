using System.Collections.ObjectModel;
using System.Windows.Media;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Kiosk.Client.ViewModels;

public partial class AdSlide : ObservableObject
{
    public string Tag { get; }
    public string Title { get; }
    public string Subtitle { get; }
    public string ImageText { get; }
    public Brush Background { get; }

    [ObservableProperty]
    private bool isCurrent;

    public AdSlide(string tag, string title, string subtitle, string imageText, string color)
    {
        Tag = tag;
        Title = title;
        Subtitle = subtitle;
        ImageText = imageText;

        var brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(color));
        brush.Freeze();
        Background = brush;
    }
}

public partial class StartViewModel : ObservableObject, IDisposable
{
    private readonly MainViewModel _main;
    private readonly DispatcherTimer _timer;
    private int _index;

    public ObservableCollection<AdSlide> Slides { get; } = new()
    {
        new AdSlide("NEW", "[신메뉴 이름]", "[신메뉴를 소개하는 한 줄]", "[신메뉴 사진]", "#1F6F54"),
        new AdSlide("EVENT", "[이벤트 제목]", "[이벤트 기간과 내용]", "[이벤트 이미지]", "#B4532A"),
        new AdSlide("NOTICE", "[안내 제목]", "[매장 안내 문구]", "[안내 이미지]", "#2D4E8A"),
    };

    [ObservableProperty]
    private AdSlide currentSlide = null!;

    public StartViewModel(MainViewModel main)
    {
        _main = main;
        ShowSlide(0);

        _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(4) };
        _timer.Tick += OnTick;
        _timer.Start();
    }

    private void OnTick(object? sender, EventArgs e) => ShowSlide((_index + 1) % Slides.Count);

    private void ShowSlide(int index)
    {
        _index = index;
        for (int i = 0; i < Slides.Count; i++)
        {
            Slides[i].IsCurrent = i == index;
        }
        CurrentSlide = Slides[index];
    }

    [RelayCommand]
    private void SelectSlide(AdSlide slide)
    {
        ShowSlide(Slides.IndexOf(slide));
        _timer.Stop();
        _timer.Start();
    }

    [RelayCommand]
    private void StartDineIn() => _main.StartOrder(isTakeout: false);

    [RelayCommand]
    private void StartTakeout() => _main.StartOrder(isTakeout: true);

    public void Dispose()
    {
        _timer.Stop();
        _timer.Tick -= OnTick;
    }
}

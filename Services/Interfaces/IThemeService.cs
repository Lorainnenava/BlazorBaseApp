using MudBlazor;

namespace BlazorBaseApp.Services.Interfaces
{
    public interface IThemeService
    {
        MudTheme CurrentTheme { get; }
        bool IsDarkMode { get; }
        Task LoadThemeAsync();
        Task ToggleThemeAsync();
    }
}

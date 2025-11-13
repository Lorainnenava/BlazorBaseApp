using Blazored.LocalStorage;
using MudBlazor;
using BlazorBaseApp.Services.Interfaces;

namespace BlazorBaseApp.Services
{
    public class ThemeService : IThemeService
    {
        private readonly ILocalStorageService _localStorage;
        public bool IsDarkMode { get; set; }
        public MudTheme CurrentTheme { get; }

        public ThemeService(ILocalStorageService localStorage)
        {
            _localStorage = localStorage;

            CurrentTheme = new MudTheme
            {
                PaletteLight = new PaletteLight
                {
                    Primary = "#2D5D9F",
                    Secondary = "#4DB6AC",
                    Tertiary = "#81C784",
                    AppbarBackground = "#EEEEEE",
                    Background = "#F5F7FA",
                    Surface = "#FFFFFF",
                    DrawerBackground = "#24497A",
                    TextPrimary = "#1A1A1A",
                    TextSecondary = "#607D8B",
                    ActionDefault = "#B0BEC5",
                    AppbarText = "#1B365D",
                    Success = "#388E3C",
                    Info = "#1976D2",
                    Warning = "#FBC02D",
                    Error = "#C62828"
                },
                PaletteDark = new PaletteDark
                {
                    Primary = "#1A2B4C",
                    Secondary = "#26A69A",
                    Tertiary = "#A5D6A7",
                    AppbarBackground = "#1E1E1E",
                    Background = "#121212",
                    Surface = "#1F1F1F",
                    DrawerBackground = "#0D47A1",
                    TextPrimary = "#ECEFF1",
                    TextSecondary = "#90A4AE",
                    ActionDefault = "#78909C",
                    Success = "#66BB6A",
                    Info = "#29B6F6",
                    Warning = "#FFA726",
                    Error = "#EF5350"
                }
            };
        }

        public async Task LoadThemeAsync()
        {
            IsDarkMode = await _localStorage.GetItemAsync<bool>("themeStorage");
        }

        public async Task ToggleThemeAsync()
        {
            IsDarkMode = !IsDarkMode;
            await _localStorage.SetItemAsync<bool>("themeStorage", IsDarkMode);
        }
    }
}

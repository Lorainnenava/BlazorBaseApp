using BlazorBaseApp.Common;
using BlazorBaseApp.Pages.Popups;
using MudBlazor;

namespace BlazorBaseApp.Components.Layout
{
    public partial class MainLayout
    {
        private bool DrawerOpen { get; set; } = true;
        private bool IsLoading { get; set; }

        protected override async Task OnInitializedAsync()
        {
            await Task.Delay(100);
            await ThemeService.LoadThemeAsync();
        }

        private async Task ToggleTheme() => await ThemeService.ToggleThemeAsync();

        private void DrawerToggle() => DrawerOpen = !DrawerOpen;

        private async Task CloseSession()
        {
            try
            {
                IsLoading = true;
                var refreshToken = await localStorage.GetItemAsync<string>(LocalStorageKeys.RefreshToken) ?? string.Empty;

                var confirmar = await DialogConfirmService.ShowAsync("¿Estas seguro que quieres cerrar la sesión?", maxWidth: MaxWidth.ExtraSmall);

                if (!confirmar) return;

                var response = await httpAdapter.GetByConditionAsync<bool>($"logout/{refreshToken}");

                if (response.Error)
                {
                    Toast.Show(response.ErrorMessage ?? "Ha ocurrido un error al cerrar la sesión.", Severity.Error);
                    return;
                }

                await LoginService.LogoutAsync();
                Toast.Show("Sesión cerrada correctamente.", Severity.Success);
                StateHasChanged();
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async Task ChangePassword()
        {
            try
            {
                IsLoading = true;

                var result = await DialogConfirmService.ShowWithContentAsync<ChangePasswordPopup>("");

                if (!result.Canceled)
                {
                    Toast.Show("Contraseña actualizada correctamente.", Severity.Success);
                }
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}

using BlazorBaseApp.Common;
using BlazorBaseApp.Services.Interfaces;
using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;

namespace BlazorBaseApp.Services
{
    public class LoginService : ILoginService
    {
        private readonly NavigationManager _navigation;
        private readonly ILocalStorageService _localStorage;
        private readonly AuthenticationProviderJWT _authProvider;

        public LoginService(ILocalStorageService localStorage, NavigationManager navigation, AuthenticationStateProvider authProvider)
        {
            _localStorage = localStorage;
            _navigation = navigation;
            _authProvider = (AuthenticationProviderJWT)authProvider;
        }

        public async Task LoginAsync(string accessToken, string refreshToken)
        {
            await _localStorage.SetItemAsync<string>(LocalStorageKeys.AccessToken, accessToken);
            await _localStorage.SetItemAsync<string>(LocalStorageKeys.RefreshToken, refreshToken);
            _authProvider.NotifyStateChanged();
        }

        public async Task LogoutAsync()
        {
            await _localStorage.RemoveItemAsync(LocalStorageKeys.AccessToken);
            await _localStorage.RemoveItemAsync(LocalStorageKeys.RefreshToken);
            _authProvider.NotifyStateChanged();
            _navigation.NavigateTo("/", true);
        }
    }
}

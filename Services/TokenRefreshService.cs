using BlazorBaseApp.Common;
using BlazorBaseApp.Dtos.Response;
using BlazorBaseApp.Services.Interfaces;
using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;

namespace BlazorBaseApp.Services
{
    public class TokenRefreshService : ITokenRefresher
    {
        private readonly HttpClient _http;
        private readonly NavigationManager _navigation;
        private readonly ILocalStorageService _localStorage;

        public TokenRefreshService(ILocalStorageService localStorage, HttpClient http, NavigationManager navigation)
        {
            _http = http;
            _navigation = navigation;
            _localStorage = localStorage;
        }

        public async Task<bool> RefreshToken()
        {
            var refreshToken = await _localStorage.GetItemAsync<string>(LocalStorageKeys.RefreshToken);

            if (refreshToken is null)
            {
                await _localStorage.RemoveItemAsync(LocalStorageKeys.AccessToken);
                await _localStorage.RemoveItemAsync(LocalStorageKeys.RefreshToken);
                _navigation.NavigateTo("/", true);
                return false;
            }

            var response = await _http.PostAsJsonAsync("/RefreshToken", refreshToken);

            if (!response.IsSuccessStatusCode)
            {
                await _localStorage.RemoveItemAsync(LocalStorageKeys.AccessToken);
                await _localStorage.RemoveItemAsync(LocalStorageKeys.RefreshToken);
                _navigation.NavigateTo("/", true);
                return false;
            }
            else
            {
                var result = await response.Content.ReadFromJsonAsync<LoginResponse>();

                if (result is null || string.IsNullOrWhiteSpace(result.AccessToken))
                    return false;

                await _localStorage.SetItemAsync<string>(LocalStorageKeys.AccessToken, result.AccessToken);
                await _localStorage.SetItemAsync<string>(LocalStorageKeys.RefreshToken, refreshToken);
                return true;
            }
        }
    }
}

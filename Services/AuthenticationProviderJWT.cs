using BlazorBaseApp.Common;
using BlazorBaseApp.Services.Interfaces;
using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Authorization;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Headers;
using System.Security.Claims;

namespace BlazorBaseApp.Services
{
    public class AuthenticationProviderJWT : AuthenticationStateProvider
    {
        private readonly HttpClient _http;
        private readonly AuthenticationState _anonymous;
        private readonly ITokenRefresher _tokenRefresher;
        private readonly ILocalStorageService _localStorage;

        public AuthenticationProviderJWT(ILocalStorageService localStorage, HttpClient http, ITokenRefresher tokenRefresher)
        {
            _http = http;
            _localStorage = localStorage;
            _tokenRefresher = tokenRefresher;
            _anonymous = new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
        }

        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            var token = await _localStorage.GetItemAsync<string>(LocalStorageKeys.AccessToken);
            var refreshToken = await _localStorage.GetItemAsync<string>(LocalStorageKeys.RefreshToken);

            if (string.IsNullOrWhiteSpace(token))
                return _anonymous;

            if (TokenExpired(token!))
            {
                if (!string.IsNullOrWhiteSpace(refreshToken))
                {
                    var refreshed = await _tokenRefresher.RefreshToken();

                    if (!refreshed)
                    {
                        return _anonymous;
                    }
                }
                else
                {
                    return _anonymous; // representa un horario no autenticado
                }
            }

            // incluye el token en los headers de las solicitudes http
            _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var claims = new JwtSecurityTokenHandler().ReadJwtToken(token).Claims; // obtiene los claims del token

            return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity(claims, "jwt")));
        }

        public void NotifyStateChanged() =>
            NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());

        private static bool TokenExpired(string? token)
        {
            if (string.IsNullOrWhiteSpace(token))
                return true;

            try
            {
                var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);
                return jwt.ValidTo < DateTime.UtcNow.AddSeconds(-30);
            }
            catch
            {
                return true;
            }
        }

    }
}

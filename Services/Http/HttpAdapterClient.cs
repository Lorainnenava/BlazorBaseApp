using BlazorBaseApp.Common;
using BlazorBaseApp.Dtos.Shared;
using BlazorBaseApp.Services.Interfaces;
using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;
using System.Text.Json;

namespace BlazorBaseApp.Services.Http
{
    public class HttpAdapterClient(
        HttpClient httpClient,
        NavigationManager navigation,
        ITokenRefresher tokenRefresher,
        ILogger<HttpAdapterClient> logger,
        ILocalStorageService localStorage,
        ILocalStorageService localStorageService,
        IToastService toastService) : IHttpAdapter
    {
        private readonly IToastService _toast = toastService;
        private readonly HttpClient _httpClient = httpClient;
        private readonly NavigationManager _navigation = navigation;
        private readonly ILocalStorageService _localStorage = localStorage;
        private readonly ITokenRefresher _tokenRefresher = tokenRefresher;
        private readonly ILocalStorageService _localStorageService = localStorageService;
        private readonly ILogger<HttpAdapterClient> _logger = logger;
        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        private async Task<TResponse> DeserializeOrThrowAsync<TResponse>(HttpResponseMessage response)
        {
            var result = await response.Content.ReadFromJsonAsync<TResponse>(_jsonOptions);
            return result ?? throw new Exception("La respuesta de la API es nula o no pudo deserializarse.");
        }

        private async Task<HttpResponseWrapper<T>> HandleErrorResponseAsync<T>(HttpResponseMessage response)
        {
            string content = await response.Content.ReadAsStringAsync();

            try
            {
                var errorResponse = JsonSerializer.Deserialize<ErrorResponse>(content, _jsonOptions);
                var message = errorResponse?.ErrorMessage ?? "Error desconocido.";

                if (message.Contains("Token has expired"))
                {
                    string? refreshToken = await _localStorageService.GetItemAsync<string>(LocalStorageKeys.RefreshToken);

                    if (!string.IsNullOrEmpty(refreshToken))
                    {
                        await _tokenRefresher.RefreshToken();
                    }
                    else
                    {
                        await _localStorage.RemoveItemAsync(LocalStorageKeys.AccessToken);
                        await _localStorage.RemoveItemAsync(LocalStorageKeys.RefreshToken);
                        _navigation.NavigateTo("/", true);
                    }
                }

                _logger.LogWarning("Respuesta HTTP fallida. Código: {StatusCode}. Mensaje: {Message}", response.StatusCode, message);
                return new HttpResponseWrapper<T>(default, true, message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al deserializar la respuesta de error.");
                return new HttpResponseWrapper<T>(default, true, "Error inesperado al procesar la respuesta.");
            }
        }

        public async Task<HttpResponseWrapper<TResponse>> GetByConditionAsync<TResponse>(string url)
        {
            try
            {
                var response = await _httpClient.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var data = await DeserializeOrThrowAsync<TResponse>(response);
                    return new HttpResponseWrapper<TResponse>(data, false);
                }

                return await HandleErrorResponseAsync<TResponse>(response);
            }
            catch (Exception ex)
            {
                return new HttpResponseWrapper<TResponse>(default, true, $"Error de conexión: {ex.Message}");
            }
        }

        public async Task<HttpResponseWrapper<List<TResponse>>> GetAllAsync<TResponse>(string url)
        {
            try
            {
                var response = await _httpClient.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<List<TResponse>>(_jsonOptions);
                    return new HttpResponseWrapper<List<TResponse>>(result ?? [], false);
                }

                return await HandleErrorResponseAsync<List<TResponse>>(response);
            }
            catch (Exception ex)
            {
                return new HttpResponseWrapper<List<TResponse>>(default, true, $"Error de conexión: {ex.Message}");
            }
        }

        public async Task<HttpResponseWrapper<TResponse>> PostAsync<TRequest, TResponse>(string url, TRequest content)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync(url, content);

                if (response.IsSuccessStatusCode)
                {
                    var data = await DeserializeOrThrowAsync<TResponse>(response);
                    return new HttpResponseWrapper<TResponse>(data, false);
                }

                return await HandleErrorResponseAsync<TResponse>(response);
            }
            catch (Exception ex) // Captura errores de red, timeout, etc.
            {
                return new HttpResponseWrapper<TResponse>(default, true, $"Error de conexión: {ex.Message}");
            }
        }

        public async Task<HttpResponseWrapper<TResponse>> PutAsync<TRequest, TResponse>(string url, TRequest content)
        {
            try
            {
                var response = await _httpClient.PutAsJsonAsync(url, content);

                if (response.IsSuccessStatusCode)
                {
                    var data = await DeserializeOrThrowAsync<TResponse>(response);
                    return new HttpResponseWrapper<TResponse>(data, false);
                }

                return await HandleErrorResponseAsync<TResponse>(response);
            }
            catch (Exception ex)
            {
                return new HttpResponseWrapper<TResponse>(default, true, $"Error de conexión: {ex.Message}");
            }
        }

        public async Task<HttpResponseWrapper<bool>> PutAsync<TRequest>(string url, TRequest content)
        {
            try
            {
                var response = await _httpClient.PutAsJsonAsync(url, content);

                if (response.IsSuccessStatusCode)
                    return new HttpResponseWrapper<bool>(true, false);

                return await HandleErrorResponseAsync<bool>(response);
            }
            catch (Exception ex)
            {
                return new HttpResponseWrapper<bool>(default, true, $"Error de conexión: {ex.Message}");
            }
        }

        public async Task<HttpResponseWrapper<bool>> DeleteAsync(string url)
        {
            try
            {
                var response = await _httpClient.DeleteAsync(url);

                if (response.IsSuccessStatusCode)
                    return new HttpResponseWrapper<bool>(true, false);

                return await HandleErrorResponseAsync<bool>(response);
            }
            catch (Exception ex)
            {
                return new HttpResponseWrapper<bool>(default, true, $"Error de conexión: {ex.Message}");
            }
        }
    }
}

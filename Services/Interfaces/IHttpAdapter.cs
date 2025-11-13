using BlazorBaseApp.Services.Http;

namespace BlazorBaseApp.Services.Interfaces
{
    public interface IHttpAdapter
    {
        Task<HttpResponseWrapper<TResponse>> GetByConditionAsync<TResponse>(string url);
        Task<HttpResponseWrapper<List<TResponse>>> GetAllAsync<TResponse>(string url);
        Task<HttpResponseWrapper<TResponse>> PostAsync<TRequest, TResponse>(string url, TRequest content);
        Task<HttpResponseWrapper<TResponse>> PutAsync<TRequest, TResponse>(string url, TRequest content);
        Task<HttpResponseWrapper<bool>> PutAsync<TRequest>(string url, TRequest content);
        Task<HttpResponseWrapper<bool>> DeleteAsync(string url);
    }
}

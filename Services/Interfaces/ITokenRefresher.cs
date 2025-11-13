namespace BlazorBaseApp.Services.Interfaces
{
    public interface ITokenRefresher
    {
        Task<bool> RefreshToken();
    }
}

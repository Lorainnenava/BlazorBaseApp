namespace BlazorBaseApp.Services.Interfaces
{
    public interface ILoginService
    {
        Task LoginAsync(string accessToken, string refreshToken);
        Task LogoutAsync();
    }
}

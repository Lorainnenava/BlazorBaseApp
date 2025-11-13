using BlazorBaseApp.Services.Http;
using BlazorBaseApp.Services.Interfaces;

namespace BlazorBaseApp.Services
{
    public static class ServicesDependencyInjection
    {
        public static IServiceCollection AddServicesDependencies(this IServiceCollection services)
        {
            services.AddScoped<IHttpAdapter, HttpAdapterClient>();
            services.AddScoped<IThemeService, ThemeService>();
            services.AddScoped<IToastService, ToastService>();
            services.AddScoped<ILoginService,LoginService>();
            services.AddScoped<IDialogConfirmService, DialogConfirmService>();
            services.AddScoped<ITokenRefresher, TokenRefreshService>();

            return services;
        }
    }
}

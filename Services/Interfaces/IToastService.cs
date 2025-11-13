using MudBlazor;

namespace BlazorBaseApp.Services.Interfaces
{
    public interface IToastService
    {
        void Show(string message, Severity severity = Severity.Info, int durationMs = 2000);
    }
}

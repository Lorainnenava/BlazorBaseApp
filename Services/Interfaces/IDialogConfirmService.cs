using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace BlazorBaseApp.Services.Interfaces
{
    public interface IDialogConfirmService
    {
        Task<bool> ShowAsync(string message, string confirmText = "Aceptar", string cancelText = "Cancelar", string title = "Confirmación", MaxWidth maxWidth = MaxWidth.Small);
        Task<DialogResult> ShowWithContentAsync<TComponent>(string title = "Confirmación", MaxWidth maxWidth = MaxWidth.Small) where TComponent : ComponentBase;
    }
}

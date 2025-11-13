using Microsoft.AspNetCore.Components;
using MudBlazor;
using BlazorBaseApp.Components;
using BlazorBaseApp.Services.Interfaces;

namespace BlazorBaseApp.Services
{
    public class DialogConfirmService : IDialogConfirmService
    {
        private readonly IDialogService _dialogService;

        public DialogConfirmService(IDialogService dialogService)
        {
            _dialogService = dialogService;
        }

        public async Task<bool> ShowAsync(
            string message,
            string confirmText = "Aceptar",
            string cancelText = "Cancelar",
            string title = "Confirmación",
            MaxWidth maxWidth = MaxWidth.Small)
        {
            var parameters = new DialogParameters
            {
                { nameof(CustomContentDialog.Message), message },
                { nameof(CustomContentDialog.ConfirmText), confirmText },
                { nameof(CustomContentDialog.CancelText), cancelText }
            };

            var options = new DialogOptions
            {
                CloseButton = false,
                MaxWidth = maxWidth,
                FullWidth = true,
                CloseOnEscapeKey = false,
                BackdropClick = false
            };

            var dialog = await _dialogService.ShowAsync<CustomContentDialog>(title, parameters, options);
            var result = await dialog.Result;

            return !result!.Canceled;
        }

        // Modal con contenido dinámico
        public async Task<DialogResult> ShowWithContentAsync<TComponent>(
            string title = "Confirmación",
            MaxWidth maxWidth = MaxWidth.Small) where TComponent : ComponentBase
        {
            var parameters = new DialogParameters();

            var options = new DialogOptions
            {
                CloseButton = false,
                MaxWidth = maxWidth,
                FullWidth = true,
                CloseOnEscapeKey = false,
                BackdropClick = false
            };

            var dialog = await _dialogService.ShowAsync<TComponent>(title, parameters, options);

            return await dialog.Result;
        }
    }
}

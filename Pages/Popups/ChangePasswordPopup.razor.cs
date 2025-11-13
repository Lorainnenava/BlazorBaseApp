using BlazorBaseApp.Dtos.Request;
using BlazorBaseApp.Validators;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using System.Security.Claims;

namespace BlazorBaseApp.Pages.Popups
{
    public partial class ChangePasswordPopup
    {
        public InputType TypeInput1 = InputType.Password;
        public InputType TypeInput2 = InputType.Password;

        private ChangePasswordRequest Model { get; set; } = new();
        private PropertyValidator<ChangePasswordRequest> PropertyValidator { get; set; }
        private MudForm form;
        private bool IsLoading { get; set; }

        [CascadingParameter]
        IMudDialogInstance MudDialog { get; set; }

        protected override void OnInitialized()
        {
            PropertyValidator = new PropertyValidator<ChangePasswordRequest>(new ChangePasswordValidator());
        }

        private void TogglePasswordVisibility(ref InputType inputType)
        {
            inputType = inputType == InputType.Password
                ? InputType.Text
                : InputType.Password;
        }

        private void Cancel()
        {
            try
            {
                IsLoading = true;

                MudDialog.Close(DialogResult.Cancel());
            }
            catch (Exception ex)
            {
                Toast.Show($"Ocurrio un error: {ex.Message}", Severity.Error);
            }
            finally
            {
                IsLoading = false;
            }
        }
        private async Task Submit()
        {
            try
            {
                IsLoading = true;

                await form.Validate();

                if (!form.IsValid)
                {
                    Toast.Show("Por favor, completa todos los campos obligatorios.", Severity.Error);
                    return;
                }

                var authState = await AuthProvider.GetAuthenticationStateAsync();
                var userId = int.Parse(authState.User.FindFirst(ClaimTypes.Sid)?.Value!);

                if (userId is 0)
                {
                    Toast.Show("No se pudo obtener el usuario autenticado.", Severity.Error);
                    return;
                }

                var response = await httpAdapter.PutAsync<ChangePasswordRequest, bool>($"User/changePassword/{userId}", Model);

                if (response.Error)
                {
                    Toast.Show(response.ErrorMessage ?? "Ha ocurrido un error al cambiar la contraseña.", Severity.Error);
                    return;
                }

                MudDialog.Close(DialogResult.Ok(true));
            }
            catch (Exception ex)
            {
                Toast.Show($"Ocurrio un error: {ex.Message}", Severity.Error);
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}

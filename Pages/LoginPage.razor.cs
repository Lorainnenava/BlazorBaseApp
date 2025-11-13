using Microsoft.AspNetCore.Components;
using MudBlazor;
using BlazorBaseApp.Dtos.Request;
using BlazorBaseApp.Dtos.Response;
using BlazorBaseApp.Validators;

namespace BlazorBaseApp.Pages
{
    public partial class LoginPage
    {
        public InputType TypeInput = InputType.Password;
        private LoginRequest Model = new();
        private PropertyValidator<LoginRequest> _validator;
        private MudForm form;
        private bool IsLoading;

        protected override void OnInitialized()
        {
            _validator = new PropertyValidator<LoginRequest>(new LoginValidator());
        }

        private void TogglePasswordVisibility()
        {
            TypeInput = TypeInput == InputType.Password
                ? InputType.Text
                : InputType.Password;
        }

        private async Task Submit()
        {
            try
            {
                IsLoading = true;
                await form.Validate();

                if (!form.IsValid)
                {
                    ShowError("Por favor, completa todos los campos obligatorios.");
                    return;
                }

                var loginResult = await httpAdapter.PostAsync<LoginRequest, LoginResponse>("login", Model);

                if (loginResult.Error)
                {
                    ShowError(loginResult.ErrorMessage ?? "Ha ocurrido un error al iniciar sesión.");
                    return;
                }

                await LoginService.LoginAsync(loginResult.Response!.AccessToken, loginResult.Response.RefreshToken);

                await Task.Delay(100);
                NavigationManager.NavigateTo("/home", forceLoad: true);
            }
            catch (Exception ex)
            {
                ShowError($"Error inesperado: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
                StateHasChanged();
            }
        }

        private void ShowError(string message)
        {
            Toast.Show(message, Severity.Error);
            StateHasChanged();
        }
    }
}

using Microsoft.AspNetCore.Components;
using MudBlazor;
using BlazorBaseApp.Dtos.Request;
using BlazorBaseApp.Dtos.Response;
using BlazorBaseApp.Validators;
using BlazorBaseApp.Common;

namespace BlazorBaseApp.Pages
{
    public partial class RegisterPage
    {
        public InputType TypeInput = InputType.Password;
        private RegisterRequest ModelRegister { get; set; } = new RegisterRequest();
        private UserValidateRequest ModelUserValidate { get; set; } = new UserValidateRequest();
        private PropertyValidator<RegisterRequest>? PropertyValidatorRegister { get; set; }
        private PropertyValidator<UserValidateRequest>? PropertyValidatorUserValidate { get; set; }
        private MudForm formRegister;
        private MudForm formUserValidate;
        private List<IdentificationTypeResponse> IdentificationTypes { get; set; } = [];
        private List<GenderResponse> Genders { get; set; } = [];
        private bool IsLoading { get; set; }
        private bool IsLoadingSelect { get; set; } = true;
        private bool IsValidating { get; set; }
        private string Email { get; set; }

        protected override async Task OnInitializedAsync()
        {
            IsValidating = await localStorage.GetItemAsync<string>(LocalStorageKeys.EmailPendingValidation) is not null;
            if (IsValidating)
            {
                Email = await localStorage.GetItemAsync<string>(LocalStorageKeys.EmailPendingValidation) ?? string.Empty;
            }
            PropertyValidatorRegister = new PropertyValidator<RegisterRequest>(new RegisterValidator());
            PropertyValidatorUserValidate = new PropertyValidator<UserValidateRequest>(new UserValidateValidator());
            await LoadDataSelects();
        }

        private void TogglePasswordVisibility()
        {
            TypeInput = TypeInput == InputType.Password ? InputType.Text : InputType.Password;
        }

        private async Task Submit()
        {
            try
            {
                IsLoading = true;
                await formRegister.Validate();

                ModelRegister.DateOfBirth = ModelRegister.DateOfBirthInput is not null
                    ? DateOnly.FromDateTime(ModelRegister.DateOfBirthInput.Value)
                    : null;

                if (!formRegister.IsValid)
                {
                    Toast.Show("Por favor, completa todos los campos obligatorios antes de continuar.", Severity.Error);
                }
                else
                {
                    var createUser = await httpAdapter.PostAsync<RegisterRequest, RegisterResponse>("User/create", ModelRegister);

                    if (createUser.Error)
                    {
                        await HandleRegisterErrorAsync(createUser.ErrorMessage);
                    }
                    else
                    {
                        await HandleRegisterSuccessAsync();
                    }
                }
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async Task HandleRegisterErrorAsync(string? errorMessage)
        {
            if (string.IsNullOrWhiteSpace(errorMessage))
            {
                Toast.Show("Ha ocurrido un error al registrar el usuario.", Severity.Error);
                return;
            }

            if (errorMessage!.Contains("Este correo ya está registrado pero no ha sido verificado"))
            {
                var confirmar = await DialogConfirmService.ShowAsync(
                    "Ya existe un registro con este correo electrónico, pero aún no ha sido validado. ¿Deseas ingresar un nuevo correo o continuar con la validación del existente?",
                    confirmText: "Validar correo",
                    cancelText: "Cambiar correo"
                );

                if (confirmar)
                {
                    Email = ModelRegister.Email;
                    await localStorage.SetItemAsync(LocalStorageKeys.EmailPendingValidation, ModelRegister.Email);
                    ModelUserValidate = new();
                    await formUserValidate.ResetAsync();
                    IsValidating = true;
                }
            }
            else
            {
                Toast.Show(errorMessage ?? "Ha ocurrido un error al momento de crear un usuario.", Severity.Error);
            }
        }

        private async Task HandleRegisterSuccessAsync()
        {
            Toast.Show("Usuario creado correctamente.", Severity.Success);
            Email = ModelRegister.Email;
            await localStorage.SetItemAsync(LocalStorageKeys.EmailPendingValidation, ModelRegister.Email);
            ModelRegister = new RegisterRequest();
            await formRegister.ResetAsync();
            IsValidating = true;
            StateHasChanged();
        }

        private async Task ValidateUser()
        {
            try
            {
                IsLoading = true;
                await formUserValidate.Validate();

                if (!formUserValidate.IsValid)
                {
                    Toast.Show("Por favor, completa todos los campos obligatorios antes de continuar.", Severity.Error);
                    return;
                }

                var validateUser = await httpAdapter.PutAsync<UserValidateRequest, bool>("User/validate", ModelUserValidate);

                if (validateUser.Error)
                {
                    Toast.Show(validateUser.ErrorMessage ?? "Ha ocurrido un error al momento de validar el usuario.", Severity.Error);
                    return;
                }
                else
                {
                    Toast.Show("Usuario validado correctamente.", Severity.Success);
                    await localStorage.RemoveItemAsync(LocalStorageKeys.EmailPendingValidation);
                    ModelUserValidate = new();
                    await formUserValidate.ResetAsync();
                    NavigationManager.NavigateTo("/");
                    StateHasChanged();
                }
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async Task ResendCode()
        {
            try
            {
                IsLoading = true;
                string email = await localStorage.GetItemAsync<string>("emailPendingValidation") ?? string.Empty;
                var validateUser = await httpAdapter.PutAsync<object, bool>("User/resendCodeValidate", new { Email = email });

                if (validateUser.Error)
                {
                    Toast.Show(validateUser.ErrorMessage ?? "Ha ocurrido un error al momento de reenviar el codigo.", Severity.Error);
                    return;
                }

                Toast.Show("Codigo reenviado exitosamente, revisa tu correo.", Severity.Success);
                StateHasChanged();
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async Task LoadDataSelects()
        {
            try
            {
                IsLoadingSelect = true;

                var getAllIdentityTypes = await httpAdapter.GetAllAsync<IdentificationTypeResponse>("Utilities/identityTypes/getAll");
                IdentificationTypes = getAllIdentityTypes.Response ?? [];

                var getAllGenders = await httpAdapter.GetAllAsync<GenderResponse>("Utilities/genders/getAll");
                Genders = getAllGenders.Response ?? [];
            }
            finally
            {
                IsLoadingSelect = false;
            }
        }
    }
}

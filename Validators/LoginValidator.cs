using FluentValidation;
using BlazorBaseApp.Dtos.Request;

namespace BlazorBaseApp.Validators
{
    public class LoginValidator: AbstractValidator<LoginRequest>
    {
        public LoginValidator()
        {
            RuleFor(x => x.Email)
                .EmailAddress().WithMessage("Correo invalido.")
                .NotEmpty().WithMessage("El correo es requerido.");
            RuleFor(x => x.Password)
                .Length(4,10).WithMessage("Debe tener entre 4 y 10 digitos.")
                .NotEmpty().WithMessage("La contraseña es requerida.");
        }
    }
}

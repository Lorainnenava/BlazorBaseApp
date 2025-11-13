using FluentValidation;
using BlazorBaseApp.Dtos.Request;

namespace BlazorBaseApp.Validators
{
    public class UserValidateValidator:AbstractValidator<UserValidateRequest>
    {
        public UserValidateValidator()
        {
            RuleFor(x => x.CodeValidation)
                .Length(5).WithMessage("El codigo de validacion debe tener 5 digitos.")
                .NotEmpty().WithMessage("Codigo de validacion es requerido.");
        }
    }
}

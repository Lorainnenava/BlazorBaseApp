using FluentValidation;
using BlazorBaseApp.Dtos.Request;

namespace BlazorBaseApp.Validators
{
    public class ChangePasswordValidator : AbstractValidator<ChangePasswordRequest>
    {
        public ChangePasswordValidator()
        {
            RuleFor(x => x.CurrentPassword)
                .NotEmpty().WithMessage("El campo contraseña actual es requerido.")
                .Length(4, 10).WithMessage("CurrentPassword debe tener entre 4 y 10 caracteres.");
            RuleFor(x => x.NewPassword)
                .NotEmpty().WithMessage("El campo contraseña nueva es requerido.")
                .Length(4, 10).WithMessage("NewPassword debe tener entre 4 y 10 caracteres.");
        }
    }
}

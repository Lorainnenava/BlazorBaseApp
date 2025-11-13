using FluentValidation;
using BlazorBaseApp.Dtos.Request;
using BlazorBaseApp.Shared;

namespace BlazorBaseApp.Validators
{
    public class RegisterValidator : AbstractValidator<RegisterRequest>
    {
        public RegisterValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("El primer nombre es requerido.")
                .Matches(RegexPatterns.LettersOnly.Expression).WithMessage(RegexPatterns.LettersOnly.ErrorMessage);

            RuleFor(x => x.MiddleName)
                .Matches(RegexPatterns.LettersOnly.Expression).WithMessage(RegexPatterns.LettersOnly.ErrorMessage)
                .MaximumLength(50).WithMessage("El segundo nombre no puede tener más de 50 caracteres.");

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("El primer apellido es requerido.")
                .Matches(RegexPatterns.LettersOnly.Expression).WithMessage(RegexPatterns.LettersOnly.ErrorMessage);

            RuleFor(x => x.SecondName)
                .Matches(RegexPatterns.LettersOnly.Expression).WithMessage(RegexPatterns.LettersOnly.ErrorMessage)
                .MaximumLength(50).WithMessage("El segundo apellido no puede tener más de 50 caracteres.");

            RuleFor(x => x.Email)
                .EmailAddress().WithMessage("Correo invalido.")
                .NotEmpty().WithMessage("El correo es requerido.");

            RuleFor(x => x.Password)
                .Length(4, 10).WithMessage("Debe tener entre 4 y 10 digitos.")
                .NotEmpty().WithMessage("La contraseña es requerida.");

            RuleFor(x => x.IdentificationTypeId)
                .NotEmpty().WithMessage("Debe seleccionar un tipo de identificación.");

            RuleFor(x => x.IdentificationNumber)
                .NotEmpty().WithMessage("El n° de identificación es requerido.")
                .Matches(RegexPatterns.DigitsWithoutLeadingZero.Expression).WithMessage(RegexPatterns.DigitsWithoutLeadingZero.ErrorMessage);

            RuleFor(x => x.GenderId)
                .NotEmpty().WithMessage("Debe seleccionar un género.");

            RuleFor(x => x.DateOfBirthInput)
                .NotEmpty().WithMessage("La fecha de nacimiento requerida.")
                .LessThanOrEqualTo(DateTime.UtcNow).WithMessage("Debe ser menor o igual a hoy.");

            RuleFor(x => x.DateOfBirth)
                .NotEmpty().WithMessage("La fecha de nacimiento requerida.")
                .LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.Today))
                .WithMessage("La fecha de nacimiento debe ser menor o igual a la fecha actual.");

            RuleFor(x => x.Phone)
                .NotEmpty().WithMessage("El número de teléfono es requerido.")
                .Matches(RegexPatterns.Phone.Expression).WithMessage(RegexPatterns.Phone.ErrorMessage);
        }
    }
}

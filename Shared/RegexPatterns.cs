using MudBlazor;
using BlazorBaseApp.Dtos.Shared;

namespace BlazorBaseApp.Shared
{
    public static class RegexPatterns
    {
        public static readonly RegexPattern OnlyDigits = new()
        {
            Expression = @"^\d+$",
            ErrorMessage = "Solo se permiten números."
        };

        // Números sin 0 inicial
        public static readonly RegexPattern DigitsWithoutLeadingZero = new()
        {
            Expression = @"^[1-9]\d*$",
            ErrorMessage = "No debe comenzar con 0 y debe contener solo números."
        };

        public static readonly RegexPattern LettersOnly = new()
        {
            Expression = @"^[a-zA-ZáéíóúÁÉÍÓÚñÑ]+(?:\s[a-zA-ZáéíóúÁÉÍÓÚñÑ]+)*$",
            ErrorMessage = "Debe contener solo letras y no puede comenzar con espacio."
        };

        public static readonly RegexPattern Alphanumeric = new()
        {
            Expression = @"^[a-zA-Z0-9]+$",
            ErrorMessage = "Solo se permiten letras y números."
        };

        // Teléfono: hasta 10 dígitos, sin comenzar en 0
        public static readonly RegexPattern Phone = new()
        {
            Expression = @"^[1-9]\d{9}$",
            ErrorMessage = "Debe tener 10 dígitos y no comenzar en 0."
        };
    }
}

using MudBlazor;

namespace BlazorBaseApp.Shared
{
    public static class MaskPatterns
    {
        public static RegexMask OnlyDigits(int maxLength) =>
            new($@"^(\d{{0,{maxLength}}})$");

        public static RegexMask LettersOnly(int maxLength) =>
            new($@"^([a-zA-ZáéíóúÁÉÍÓÚñÑ\s]{{0,{maxLength}}})$");

        public static RegexMask Alphanumeric(int maxLength) =>
            new($@"^[a-zA-Z0-9@.,:;!¡¿?\-_ ]{{0,{maxLength}}}$");

        public static RegexMask DigitsWithoutLeadingZero(int maxLength) =>
            new($@"^([1-9]\d{{0,{maxLength - 1}}})?$"); // -1 por el primer dígito fijo

        public static RegexMask Phone() =>
            new(@"^([1-9]\d{0,9})?$");
    }
}

using System.Text.RegularExpressions;

namespace Nadra.Api.Utils
{
    public static class CnicValidator
    {
        private static readonly Regex CnicRegex = new Regex(@"^[0-9]{13}$", RegexOptions.Compiled);
        public static bool IsValid(string? cnic) => !string.IsNullOrWhiteSpace(cnic) && CnicRegex.IsMatch(cnic);
    }
}

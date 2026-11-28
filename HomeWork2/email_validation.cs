using System.Text.RegularExpressions;

namespace Hw2;

public static class EmailValidation
{
    private static readonly Regex Pattern = new(
        @"\A[A-Za-z0-9_-]+@[A-Za-z0-9]+\.[A-Za-z]{1,3}\z",
        RegexOptions.CultureInvariant);

    public static bool Fun(string s) => Pattern.IsMatch(s);

    public static string[] FilterMail(IEnumerable<string> emails) =>
        emails.Where(Fun).Order(StringComparer.Ordinal).ToArray();
}

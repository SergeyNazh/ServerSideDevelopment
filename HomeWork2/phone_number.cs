namespace Hw2;

public static class PhoneNumbers
{
    public static Func<IEnumerable<string>, string[]> Wrapper(Func<IEnumerable<string>, string[]> sort)
    {
        return numbers => sort(numbers.Select(Format));
    }

    private static string Format(string raw)
    {
        string digits = raw[^10..];
        return $"+7 ({digits[..3]}) {digits[3..6]}-{digits[6..8]}-{digits[8..]}";
    }

    public static readonly Func<IEnumerable<string>, string[]> SortPhone =
        Wrapper(numbers => numbers.Order(StringComparer.Ordinal).ToArray());
}

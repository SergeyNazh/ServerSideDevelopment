using System.Diagnostics.CodeAnalysis;

Console.Write("Введите число n: ");

if (!Validate(Console.ReadLine(), "n", out var n, out var errorMessage))
{
    Console.WriteLine(errorMessage);
    return;
}

List<TimeInfo> timeInfos = [];

while (n > 0)
{
    Console.Write("Введите a и b через пробел: ");

    if (!TryParseMinutes(Console.ReadLine(), out var a, out var b, out errorMessage))
    {
        Console.WriteLine(errorMessage);
        return;
    }

    var timeInfo = new TimeInfo(a, b, 1);
    timeInfos.Add(timeInfo);

    n--;
}

Console.Write("Введите число t: ");

if (!Validate(Console.ReadLine(), "t", out var t, out errorMessage))
{
    Console.WriteLine(errorMessage);
    return;
}

var count = 0;

foreach (var timeInfo in timeInfos)
    if (timeInfo.Start <= t && timeInfo.End >= t)
        count += timeInfo.Count;

Console.WriteLine(count);

static bool TryParseMinutes(
    string? input,
    out int a, 
    out int b,
    [NotNullWhen(false)] out string? errorMessage)
{
    a = default;
    b = default;
    errorMessage = default;

    if (string.IsNullOrEmpty(input))
    {
        errorMessage = "Неверный ввод";
        return false;
    }

    var span = input.AsSpan();
    var separatorIndex = span.IndexOf(' ');

    if (separatorIndex < 0 
        || separatorIndex - 1 < 0 
        || separatorIndex + 1 == span.Length)
    {
        errorMessage = "Неверный формат ввода";
        return false;
    }

    if (!int.TryParse(span[..separatorIndex], out a))
    {
        errorMessage = "Невалидный ввод числа a";
        return false;
    }

    if (!int.TryParse(span[(separatorIndex + 1)..], out b))
    {
        errorMessage = "Невалидный ввод числа b";
        return false;
    }

    return true;
}

static bool Validate(
    string? input,
    string alias,
    out int num,
    [NotNullWhen(false)] out string? errorMessage)
{
    num = default;
    errorMessage = default;

    if (string.IsNullOrEmpty(input) 
        || !int.TryParse(input, out num))
    {
        errorMessage = "Неверный ввод числа";
        return false;
    }

    return true;
}

public readonly record struct TimeInfo(int Start, int End, int Count);
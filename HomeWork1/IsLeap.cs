using System.Diagnostics.CodeAnalysis;

Console.Write("Введите год: ");

if (!Validate(Console.ReadLine(), "год", out var year, out var errorMessage))
{
    Console.WriteLine(errorMessage);
    return;
}

Console.WriteLine(IsLeap(year));


static bool IsLeap(int year)
    => year % 400 == 0 
    || year % 100 != 0 && year % 4 == 0;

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

    if (num < 1900 || num > 100_000)
    {
        errorMessage = $"Нарушено ограничение 1900 <= {alias} <= 10^5";
        return false;
    }

    return true;
}
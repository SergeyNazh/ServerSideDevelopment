using System.Diagnostics.CodeAnalysis;

long a, b;

Console.Write("Введите число a: ");

if (!Validate(Console.ReadLine(), "a", out a, out var errorMessage))
{
    Console.WriteLine(errorMessage);
    return;
}

Console.Write("Введите число b: ");

if (!Validate(Console.ReadLine(), "b", out b, out errorMessage))
{
    Console.WriteLine(errorMessage);
    return;
}

Console.WriteLine("Сумма: {0}", a + b);
Console.WriteLine("Разность: {0}", a - b);
Console.WriteLine("Произведение: {0}", a * b);


static bool Validate(
    string? input,
    string alias,
    out long num,
    [NotNullWhen(false)] out string? errorMessage)
{
    num = default;
    errorMessage = default;

    if (string.IsNullOrEmpty(input) 
        || !long.TryParse(input, out num))
    {
        errorMessage = "Неверный ввод числа";
        return false;
    }

    if (num < 1 || num > 10_000_000_000)
    {
        errorMessage = $"Нарушено ограничение 1 <= {alias} <= 10^10";
        return false;
    }

    return true;
}
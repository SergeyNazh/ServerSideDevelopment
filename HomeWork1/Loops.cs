using System.Diagnostics.CodeAnalysis;

short n;

Console.Write("Введите число n: ");

if (!Validate(Console.ReadLine(), "n", out n, out var errorMessage))
{
    Console.WriteLine(errorMessage);
    return;
}

for (short i = 0; i < n; i++)
    Console.WriteLine(i * i);

static bool Validate(
    string? input,
    string alias,
    out short num,
    [NotNullWhen(false)] out string? errorMessage)
{
    num = default;
    errorMessage = default;

    if (string.IsNullOrEmpty(input) 
        || !short.TryParse(input, out num))
    {
        errorMessage = "Неверный ввод числа";
        return false;
    }

    if (num < 1 || num > 20)
    {
        errorMessage = $"Нарушено ограничение 1 <= {alias} <= 20";
        return false;
    }

    return true;
}
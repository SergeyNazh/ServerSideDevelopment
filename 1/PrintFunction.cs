using System.Diagnostics.CodeAnalysis;

short n;

Console.Write("Введите число n: ");

if (!Validate(Console.ReadLine(), "n", out var errorMessage, out n))
{
    Console.WriteLine(errorMessage);
    return;
}

for (short i = 1; i <= n; i++)
    Console.Write(i);

static bool Validate(
    string? input,
    string alias,
    [NotNullWhen(false)] out string? errorMessage,
    out short num)
{
    errorMessage = default;
    num = default;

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
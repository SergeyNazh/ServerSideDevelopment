using System.Diagnostics.CodeAnalysis;

int a, b;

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
else if (b == 0)
{
    Console.WriteLine("Деление на ноль!");
    return;
}

Console.WriteLine("Целочисленное деление: {0}", a / b);
Console.WriteLine("Деление с плавающей точкой: {0}", (double)a / b);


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
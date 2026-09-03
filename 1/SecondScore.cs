using System.Diagnostics.CodeAnalysis;

short n;

Console.Write("Введите число n: ");

if (!Validate(Console.ReadLine(), "n", out var errorMessage, out n))
{
    Console.WriteLine(errorMessage);
    return;
}

Console.Write("Введите массив A из n чисел, разделённых пробелом: ");

if (!TryParseArray(Console.ReadLine(), out var A, out errorMessage))
{
    Console.WriteLine(errorMessage);
    return;
}
else if (A.Length != n)
{
    Console.WriteLine($"Длина переданного масива A с длиной {A.Length} не совпадает с переданным числом n = {n}");
    return;
}

Console.WriteLine(GetSecondMax(A));

static short GetSecondMax(short[] array)
{
    short max1 = short.MinValue, max2 = short.MinValue;
    var span = array.AsSpan();

    for (short i = 0; i < span.Length; i++)
    {
        var num = span[i];

        if (num > max1)
            (max2, max1) = (max1, num);
        else if (num > max2 && num != max1)
            max2 = span[i];
    }

    return max2;
}

static bool TryParseArray(
    string? input, 
    [NotNullWhen(true)] out short[]? array,
    [NotNullWhen(false)] out string? errorMessage)
{
    array = default;
    errorMessage = default;

    if (string.IsNullOrEmpty(input))
    {
        errorMessage = "Неверный формат массива";
        return false;
    }

    var nums = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    var tempArray = new short[nums.Length];

    for (short i = 0; i < nums.Length; i++)
    {
        var num = nums[i];

        if (!short.TryParse(num, out var parsedNum))
        {
            errorMessage = $"Не удалось привести аргумент {num} с позиции {i}";
            return false;
        }

        tempArray[i] = parsedNum;
    }

    array = tempArray;

    return true;
}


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
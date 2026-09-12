using System.Diagnostics.CodeAnalysis;

Console.Write("Введите n и m через пробел: ");

if (!TryParseNAndM(Console.ReadLine(), out var n, out var m, out var errorMessage))
{
    Console.WriteLine(errorMessage);
    return;
}

Console.Write("Введите массив через пробел: ");

if (!TryParseArray(Console.ReadLine(), out var array, out errorMessage))
{
    Console.WriteLine(errorMessage);
    return;
}

Console.Write("Введите множество A через пробел: ");

if (!TryParseArray(Console.ReadLine(), out var A, out errorMessage))
{
    Console.WriteLine(errorMessage);
    return;
}

Console.Write("Введите множество B через пробел: ");

if (!TryParseArray(Console.ReadLine(), out var B, out errorMessage))
{
    Console.WriteLine(errorMessage);
    return;
}

var aHashSet = new HashSet<long>(A);
var bHashSet = new HashSet<long>(B);
var span = array.AsSpan();
var happiness = 0;

for (int i = 0; i < span.Length; i++)
    if (aHashSet.Contains(span[i]))
        happiness++;
    else if (bHashSet.Contains(span[i]))
        happiness--;

Console.WriteLine(happiness);

static bool TryParseNAndM(
    string? input,
    out long n, 
    out long m,
    [NotNullWhen(false)] out string? errorMessage)
{
    n = default;
    m = default;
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

    if (!long.TryParse(span[..separatorIndex], out n))
    {
        errorMessage = "Невалидный ввод числа n";
        return false;
    }

    if (!long.TryParse(span[(separatorIndex + 1)..], out m))
    {
        errorMessage = "Невалидный ввод числа m";
        return false;
    }

    return true;
}

static bool TryParseArray(
    string? input, 
    [NotNullWhen(true)] out long[]? array,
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
    var tempArray = new long[nums.Length];

    for (int i = 0; i < nums.Length; i++)
    {
        var num = nums[i];

        if (!long.TryParse(num, out var parsedNum))
        {
            errorMessage = $"Не удалось привести аргумент {num} с позиции {i}";
            return false;
        }

        tempArray[i] = parsedNum;
    }

    array = tempArray;

    return true;
}
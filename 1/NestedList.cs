using System.Diagnostics.CodeAnalysis;
using System.Globalization;

short n;

Console.Write("Введите число n: ");

if (!Validate(Console.ReadLine(), "n", out n, out var errorMessage))
{
    Console.WriteLine(errorMessage);
    return;
}

var array = new (string, double)[n];

for (short i = 0; i < n; i++)
{
    Console.Write("Введите имя: ");

    if (!ValidateName(Console.ReadLine(), out var name, out errorMessage))
    {
        Console.WriteLine(errorMessage);
        return;
    }

    Console.Write("Введите счёт: ");

    if (!ValidateScore(Console.ReadLine(), out var score, out errorMessage))
    {
        Console.WriteLine(errorMessage);
        return;
    }

    array[i] = (name, score);
}

foreach (var scoredName in GetNamesWithSecondScore(array))
    Console.WriteLine(scoredName);


static IReadOnlyCollection<string> GetNamesWithSecondScore((string, double)[] array)
{
    var span = array.AsSpan();
    span.Sort(static (x, y) => x.Item2.CompareTo(y.Item2));
    
    double min1Value = span[0].Item2;
    var names = new List<string>();

    short i = 1;

    while (i < span.Length && span[i].Item2 == min1Value)
        i++;

    if (i >= span.Length)
        return names;

    double min2Value = span[i].Item2;
    
    while (i < span.Length)
    {
        var tuple = span[i];

        if (tuple.Item2 != min2Value)
            break;

        names.Add(tuple.Item1);
        i++;
    }

    names.Sort();

    return names;
}

static bool ValidateName(
    string? name, 
    [NotNullWhen(true)] out string? validName,
    [NotNullWhen(false)] out string? errorMessage)
{
    validName = default;
    errorMessage = default;

    if (string.IsNullOrEmpty(name))
    {
        errorMessage = "Невалидное имя";
        return false;
    }

    validName = name;
    return true;
}

static bool ValidateScore(
    string? input, 
    out double validScore,
    [NotNullWhen(false)] out string? errorMessage)
{
    validScore = default;
    errorMessage = default;

    if (string.IsNullOrEmpty(input)
        || !double.TryParse(input, CultureInfo.InvariantCulture, out validScore))
    {
        errorMessage = "Невалидный счёт";
        return false;
    }

    return true;
}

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

    if (num < 2 || num > 5)
    {
        errorMessage = $"Нарушено ограничение 2 <= {alias} <= 5";
        return false;
    }

    return true;
}
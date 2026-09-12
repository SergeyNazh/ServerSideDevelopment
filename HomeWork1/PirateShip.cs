using System.Diagnostics.CodeAnalysis;

Console.Write("Введите n и m через пробел: ");

if (!TryParseNAndM(Console.ReadLine(), out var n, out var m, out var errorMessage))
{
    Console.WriteLine(errorMessage);
    return;
}

List<Item> items = [];

while (m > 0)
{
    Console.Write("Введите название груза, вес и стоимость через пробел: ");

    if (!TryParseItem(Console.ReadLine(), out var item, out errorMessage))
    {
        Console.WriteLine(errorMessage);
        return;
    }

    items.Add(item);
    m--;
}

items.Sort(static (x, y) => y.Ratio.CompareTo(x.Ratio));

var capacity = n;
var currentWeight = 0;

foreach (var existingItem in items)
{
    if (currentWeight + existingItem.Weight <= capacity)
    {
        currentWeight += existingItem.Weight;

        Console.WriteLine("{0} {1} {2}", existingItem.Name, existingItem.Weight, existingItem.Cost);
    }
    else
    {
        var remainder = capacity - currentWeight;

        if (remainder == 0)
            break;

        var fraction = (float)remainder / existingItem.Weight;
        var cost = fraction * existingItem.Cost;

        Console.WriteLine("{0} {1} {2:F2}", existingItem.Name, remainder, cost);

        break;
    }
}

static bool TryParseItem(
    string? input,
    out Item item,
    [NotNullWhen(false)] out string? errorMessage)
{
    item = default;
    errorMessage = default;

    if (string.IsNullOrEmpty(input))
    {
        errorMessage = "Неверный ввод";
        return false;
    }

    string? name = default;
    int weight = int.MinValue, cost = int.MinValue;
    var span = input.AsSpan();
    var enumerator = span.Split(' ');

    for (short i = 0; enumerator.MoveNext(); i++)
    {
        var current = enumerator.Current;

        switch (i)
        {
            case 0:
                name = new string(span[current.Start..current.End]);
                break;
            case 1:
                if (!int.TryParse(span[current.Start..current.End], out weight))
                {
                    errorMessage = "Неверный ввод для груза";
                    return false;
                }
                break;
            case 2:
                if (!int.TryParse(span[current.Start..current.End], out cost))
                {
                    errorMessage = "Неверный ввод для стоимости";
                    return false;
                }
                break;
            default:
                break;
        }
    }

    if (string.IsNullOrEmpty(name)
        || weight == int.MinValue
        || cost == int.MinValue)
    {
        errorMessage = "Неверный ввод";
        return false;
    }

    item = new(name, weight, cost);
    return true;
}

static bool TryParseNAndM(
    string? input,
    out int n, 
    out int m,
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

    if (!int.TryParse(span[..separatorIndex], out n))
    {
        errorMessage = "Невалидный ввод числа n";
        return false;
    }

    if (!int.TryParse(span[(separatorIndex + 1)..], out m))
    {
        errorMessage = "Невалидный ввод числа m";
        return false;
    }

    return true;
}


public readonly record struct Item(string Name, int Weight, int Cost)
{
    public readonly float Ratio = (float)Cost / Weight;
}
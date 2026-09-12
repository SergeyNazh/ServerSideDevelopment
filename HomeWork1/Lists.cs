using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;

(string Code, string Pattern)[] commandsMap = [ 
    (Commands.Insert, @"^insert (\d+) (\d+$)"),
    (Commands.Print, @"^print$"),
    (Commands.Remove, @"^remove (\d+)$"),
    (Commands.Append, @"^append (\d+)$"),
    (Commands.Sort, @"^sort$"),
    (Commands.Pop, @"^pop$"),
    (Commands.Reverse, @"^reverse$")
];

short n;

Console.Write("Введите число n: ");

if (!Validate(Console.ReadLine(), "n", out n, out var errorMessage))
{
    Console.WriteLine(errorMessage);
    return;
}

var list = new List<int>();

for (short i = 0; i < n; i++)
{
    Console.Write("Введите комманду: ");

    var input = Console.ReadLine();
    string? Code = null;
    Match? match = null;

    if (string.IsNullOrEmpty(input))
    {
        Console.WriteLine("Неверный ввод команды");
        return;
    }

    foreach (var commandMap in commandsMap)
    {
        if (!input.StartsWith(commandMap.Code, StringComparison.InvariantCultureIgnoreCase))
            continue;

        Code = commandMap.Code;
        match = Regex.Match(input, commandMap.Pattern);

        if (!match.Success)
        {
            Console.WriteLine("Неверный формат команды {0}", Code);
            return;
        }
    }

    if (Code is null || match is null)
    {
        Console.WriteLine("Комманда не найдена");
        return;
    }

    switch (Code)
    {
        case Commands.Insert:
            {
                var index = int.Parse(match.Groups[1].ValueSpan);
                var value = int.Parse(match.Groups[2].ValueSpan);

                Insert(list, index, value, out errorMessage);
            }
            break;
        case Commands.Print:
            Print(list, out errorMessage);
            break;
        case Commands.Remove:
            {
                var value = int.Parse(match.Groups[1].ValueSpan);
                Remove(list, value, out errorMessage);
            }
            break;
        case Commands.Append:
            {
                var value = int.Parse(match.Groups[1].ValueSpan);
                Append(list, value, out errorMessage);
            }
            break;
        case Commands.Sort:
            Sort(list, out errorMessage);
            break;
        case Commands.Pop:
            Pop(list, out errorMessage);
            break;
        case Commands.Reverse:
            Reverse(list, out errorMessage);
            break;
    }

    if (!string.IsNullOrEmpty(errorMessage))
    {
        Console.WriteLine(errorMessage);
        break;
    }
}

static void Insert(
    List<int> list, 
    int index, 
    int value, 
    [NotNullWhen(false)] out string? errorMessage)
{
    errorMessage = default;

    if (index == list.Count
        || index < list.Count && index >= 0)
        list.Insert(index, value);
    else
        errorMessage = $"Индекс {index} выходит за приделы списка";
}

static void Print(
    List<int> list, 
    [NotNullWhen(false)] out string? errorMessage)
{
    errorMessage = default;

    Console.Write('[');

    var lastIndex = list.Count - 1;

    for (int i = 0; i < list.Count; i++)
    {
        Console.Write(list[i]);

        if (i != lastIndex)
            Console.Write(", "); 
    }

    Console.WriteLine(']');
}

static void Remove(
    List<int> list, 
    int value, 
    [NotNullWhen(false)] out string? errorMessage)
{
    errorMessage = default;

    if (!list.Remove(value))
        errorMessage = "Не найдено вхождение";
}

static void Append(
    List<int> list, 
    int value, 
    [NotNullWhen(false)] out string? errorMessage)
{
    errorMessage = default;

    list.Add(value);
}

static void Sort(
    List<int> list, 
    [NotNullWhen(false)] out string? errorMessage)
{
    errorMessage = default;

    list.Sort();
}

static void Pop(
    List<int> list, 
    [NotNullWhen(false)] out string? errorMessage)
{
    errorMessage = default;

    if (list.Count == 0)
    {
        errorMessage = "В списке нет элементов";
        return;
    }
    
    list.RemoveAt(list.Count - 1);
}

static void Reverse(
    List<int> list, 
    [NotNullWhen(false)] out string? errorMessage)
{
    errorMessage = default;

    list.Reverse();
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

    if (num < 1 || num > 20)
    {
        errorMessage = $"Нарушено ограничение 1 <= {alias} <= 20";
        return false;
    }

    return true;
}

static class Commands
{
    public const string Insert = "insert";
    public const string Print = "print";
    public const string Remove = "remove";
    public const string Append = "append";
    public const string Sort = "sort";
    public const string Pop = "pop";
    public const string Reverse = "reverse";
}
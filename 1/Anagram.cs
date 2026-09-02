using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;

Console.Write("Введите строку 1: ");

if (!Validate(Console.ReadLine(), out var str1, out var errorMessage))
{
    Console.WriteLine(errorMessage);
    return;
}

Console.Write("Введите строку 2: ");

if (!Validate(Console.ReadLine(), out var str2, out errorMessage))
{
    Console.WriteLine(errorMessage);
    return;
}

Console.WriteLine(IsAnagram(str1, str2) ? "YES" : "NO");

static bool IsAnagram(string str1, string str2)
{
    if (str1.Length != str2.Length)
        return false;

    var str1Stat = GetLetterStat(str1);
    var str2Stat = GetLetterStat(str2);

    if (str1Stat.Count != str2Stat.Count)
        return false;

    foreach (var stat1 in str1Stat)
    {
        if (!str2Stat.TryGetValue(stat1.Key, out var stat2Value)
            || stat1.Value != stat2Value)
            return false;
    }

    return true;
}

static Dictionary<char, int> GetLetterStat(string str)
{
    Dictionary<char, int> result = [];
    var span = str.AsSpan();

    for (int i = 0; i < str.Length; i++)
    {
        ref var valueRef = ref CollectionsMarshal.GetValueRefOrAddDefault(result, span[i], out var exists);

        if (exists)
            valueRef++;
    }

    return result;
}


static bool Validate(
    string? input,
    [NotNullWhen(true)] out string? validInput,
    [NotNullWhen(false)] out string? errorMessage)
{
    validInput = default;
    errorMessage = default;

    if (string.IsNullOrEmpty(input))
    {
        errorMessage = "Неверный ввод";
        return false;
    }

    validInput = input;
    return true;
}
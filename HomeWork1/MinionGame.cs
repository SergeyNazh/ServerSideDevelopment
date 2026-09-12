using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;

Console.Write("Введите строку: ");

if (!Validate(Console.ReadLine(), out var str, out var errorMessage))
{
    Console.WriteLine(errorMessage);
    return;
}

var stuartScore = GetScore(str, static c => !IsVowel(c));
var kevinScore = GetScore(str, static c => IsVowel(c));

Console.WriteLine(stuartScore > kevinScore
    ? $"Stuart {stuartScore}"
    : $"Kevin {kevinScore}");

static int GetScore(string str, Func<char, bool> predicate)
{
    var span = str.AsSpan();
    var comparer = SpanRangeComparer.GetFor(str);
    Dictionary<SpanRange, int> scoreMap = new(comparer);

    for (int i = 0; i < span.Length; i++)
    {
        if (!predicate(span[i]))
            continue;

        AddOrUpdate(i, 1);

        for (int j = i + 1; j < span.Length; j++)
            AddOrUpdate(i, j - i + 1);
    }

    return scoreMap.Count > 0
        ? scoreMap.Values.Sum()
        : 0;

    void AddOrUpdate(int start, int length)
    {
        var spanRange = new SpanRange(start, length);

        ref var valueRef = ref CollectionsMarshal.GetValueRefOrAddDefault(scoreMap, spanRange, out var exists);

        if (exists)
            valueRef++;
        else
            valueRef = 1;
    }
}

static bool IsVowel(char c)
    => "aeiouAEIOU".Contains(c);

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

public readonly record struct SpanRange(int Start, int Length);

public class SpanRangeComparer : IEqualityComparer<SpanRange>
{
    private static readonly SpanRangeComparer _instance = new();
    private string _buffer = null!;

    public bool Equals(SpanRange x, SpanRange y)
        => _buffer.AsSpan(x.Start, x.Length).SequenceEqual(_buffer.AsSpan(y.Start, y.Length));

    public int GetHashCode(SpanRange r)
        => string.GetHashCode(_buffer.AsSpan(r.Start, r.Length));

    public static SpanRangeComparer GetFor(string buffer)
    {
        _instance._buffer = buffer;
        return _instance;
    }
}
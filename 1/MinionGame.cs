Console.Write("Введите строку: ");

if (!Validate(Console.ReadLine(), out var str, out var errorMessage))
{
    Console.WriteLine(errorMessage);
    return;
}

static int GetScore(string str, Func<char, bool> predicate)
{
    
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
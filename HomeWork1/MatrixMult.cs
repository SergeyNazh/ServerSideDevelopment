using System.Diagnostics.CodeAnalysis;

Console.Write("Введите число n: ");

if (!Validate(Console.ReadLine(), "n", out var n, out var errorMessage))
{
    Console.WriteLine(errorMessage);
    return;
}

var A = new int[n, n];
var B = new int[n, n];

for (int i = 0; i < 2 * n; i++)
{
    Console.Write("Введите строку из n элементов через пробел: ");

    if (!TryParseArray(Console.ReadLine(), out var array, out errorMessage))
    {
        Console.WriteLine(errorMessage);
        return;
    }

    var targetMatrix = i < n
        ? A
        : B;

    var rowIndex = i % n;

    for (int j = 0; j < n; j++)
        targetMatrix[rowIndex, j] = array[j];
}

var mult = MatrixMult(A, B, n);

for (int i = 0; i < n; i++)
{
    for (int j = 0; j < n; j++)
    {
        Console.Write("{0} ", mult[i, j]);
    }
    Console.WriteLine();
}

static int[,] MatrixMult(int[,] A, int[,] B, int n)
{
    var result = new int[n, n];

    for (int i = 0; i < n; i++)
    {
        for (int j = 0; j < n; j++)
        {
            var mult = 0;

            for (int k = 0; k < n; k++)
                mult += A[i, k] * B[k, j];
            
            result[i, j] = mult;
        }
    }

    return result;
}

static bool TryParseArray(
    string? input, 
    [NotNullWhen(true)] out int[]? array,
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
    var tempArray = new int[nums.Length];

    for (int i = 0; i < nums.Length; i++)
    {
        var num = nums[i];

        if (!int.TryParse(num, out var parsedNum))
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

    if (num < 1 || num > 10)
    {
        errorMessage = $"Нарушено ограничение 1 <= {alias} <= 10";
        return false;
    }

    return true;
}
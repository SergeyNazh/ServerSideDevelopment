using System.Text;

Console.Write("Введите строку: ");

var input = Console.ReadLine();

if (string.IsNullOrEmpty(input))
{
    Console.WriteLine("Неверный ввод");
    return;
}

Console.WriteLine(SwapCase(input));

static string SwapCase(string str)
{
    var stringBuilder = new StringBuilder(str);

    for (int i = 0; i < stringBuilder.Length; i++)
    {
        var c = stringBuilder[i];

        if (char.IsLetter(c))
            stringBuilder[i] = char.IsUpper(c) 
                ? char.ToLower(c) 
                : char.ToUpper(c);
    }

    return stringBuilder.ToString();
}
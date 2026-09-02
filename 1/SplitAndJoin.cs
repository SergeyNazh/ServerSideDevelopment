Console.Write("Введите строку: ");

var input = Console.ReadLine();

if (string.IsNullOrEmpty(input))
{
    Console.WriteLine("Неверный ввод");
    return;
}

var result = string.Join('-', input.Split(' ', StringSplitOptions.RemoveEmptyEntries));

Console.WriteLine(result);
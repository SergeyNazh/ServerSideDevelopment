Console.Write("Введите число n: ");

var input = Console.ReadLine();

if (string.IsNullOrEmpty(input) 
    || !short.TryParse(input, out var n))
{
    Console.WriteLine("Неверный ввод числа");
    return;
}

if (n < 1 || n > 100)
{
    Console.WriteLine("Нарушено ограничение 1 <= n <= 100");
    return;
}

if (n % 2 != 0)
    Console.WriteLine("Weird");
else if (n is >= 2 and <= 5)
    Console.WriteLine("Not Weird");
else if (n is >= 6 and <= 20)
    Console.WriteLine("Weird");
else if (n > 20)
    Console.WriteLine("Not Weird");
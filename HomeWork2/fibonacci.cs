namespace Hw2;

public static class FibonacciNumbers
{
    public static List<int> Fibonacci(int n)
    {
        int current = 0, next = 1;
        var numbers = new List<int>(n);
        for (int i = 0; i < n; i++)
        {
            numbers.Add(current);
            (current, next) = (next, current + next);
        }
        return numbers;
    }

    public static long[] Cubes(int n) =>
        Fibonacci(n).Select(x => (long)x * x * x).ToArray();
}

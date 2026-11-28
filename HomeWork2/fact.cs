using System.Numerics;

namespace Hw2;

public static class Factorial
{
    public static BigInteger FactRec(int n)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(n);
        return Product(1, n);
    }

    private static BigInteger Product(int first, int last)
    {
        if (first > last) return BigInteger.One;
        if (first == last) return first;
        int middle = first + (last - first) / 2;
        return Product(first, middle) * Product(middle + 1, last);
    }

    public static BigInteger FactIt(int n)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(n);
        BigInteger result = BigInteger.One;
        for (int i = 2; i <= n; i++)
            result *= i;
        return result;
    }
}

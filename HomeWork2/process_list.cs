using System.Numerics;

namespace Hw2;

public static class ListProcessing
{
    private static BigInteger Transform(int value)
    {
        BigInteger square = (BigInteger)value * value;
        return value % 2 == 0 ? square : square * value;
    }

    public static List<BigInteger> ProcessList(IEnumerable<int> arr) =>
        arr.Select(Transform).ToList();

    public static IEnumerable<BigInteger> ProcessListGen(IEnumerable<int> arr)
    {
        foreach (int value in arr)
            yield return Transform(value);
    }
}

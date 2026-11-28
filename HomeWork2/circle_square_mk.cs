namespace Hw2;

public static class MonteCarlo
{
    public static double CircleSquareMk(double r, int n) => CircleSquareMk(r, n, Random.Shared);

    public static double CircleSquareMk(double r, int n, Random random)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(r);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(n);
        int hits = 0;
        for (int i = 0; i < n; i++)
        {
            double x = random.NextDouble();
            double y = random.NextDouble();
            if (x * x + y * y <= 1) hits++;
        }

        return 4 * r * r * ((double)hits / n);
    }
}

using System.Globalization;

namespace Hw2;

public static class CommandLineSum
{
    public static double SumArguments(IEnumerable<string> args) =>
        Addition.MySum(args.Select(s => double.Parse(s, NumberStyles.Float,
            CultureInfo.InvariantCulture)).ToArray());
}

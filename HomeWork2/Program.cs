using System.Globalization;
using System.Text;

namespace Hw2;

public static class Program
{
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    public static int Main(string[] args)
    {
        Console.InputEncoding = new UTF8Encoding(false);
        Console.OutputEncoding = new UTF8Encoding(false);
        return Run(args, Console.In, Console.Out);
    }

    public static int Run(string[] args, TextReader input, TextWriter output)
    {
        if (args.Length == 0)
        {
            output.WriteLine("dotnet run --project Hw2.csproj -- <номер задачи 1–17> [аргументы]");
            return 1;
        }

        string Line() => input.ReadLine() ?? throw new EndOfStreamException();
        string[] Fields() => Line().Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        double[] Numbers() => Fields().Select(s => double.Parse(s, Invariant)).ToArray();
        int Count() => int.Parse(Line(), Invariant);
        IEnumerable<string> Lines(int n)
        {
            for (int i = 0; i < n; i++) yield return Line();
        }
        void PrintLines<T>(IEnumerable<T> values)
        {
            foreach (T value in values) output.WriteLine(value);
        }

        switch (args[0])
        {
            case "1":
                int n = Count();
                output.WriteLine(Factorial.FactRec(n));
                output.WriteLine(Factorial.FactIt(n));
                break;
            case "2":
                string name = Line();
                string? salary = input.ReadLine();
                output.WriteLine(string.IsNullOrWhiteSpace(salary) ? Employee.ShowEmployee(name)
                    : Employee.ShowEmployee(name, decimal.Parse(salary, Invariant)));
                break;
            case "3":
                var operands = Numbers();
                var (sum, difference) = Arithmetic.SumAndSub(operands[0], operands[1]);
                output.WriteLine(FormattableString.Invariant($"{sum} {difference}"));
                break;
            case "4":
                int[] arr = Array.ConvertAll(Fields(), s => int.Parse(s, Invariant));
                output.WriteLine(string.Join(" ", ListProcessing.ProcessList(arr)));
                break;
            case "5":
                output.WriteLine(Addition.MySum(Numbers()).ToString(Invariant));
                break;
            case "6":
                output.WriteLine(CommandLineSum.SumArguments(args.Skip(1)).ToString(Invariant));
                break;
            case "7":
                PrintLines(FileSorting.FilesSort(args[1]));
                break;
            case "8":
                PrintLines(FileSearch.FirstFiveLines(args[1]));
                break;
            case "9":
                var emails = EmailValidation.FilterMail(Lines(Count()));
                output.WriteLine("[" + string.Join(", ", emails.Select(s => $"'{s}'")) + "]");
                break;
            case "10":
                output.WriteLine("[" + string.Join(", ", FibonacciNumbers.Cubes(Count())) + "]");
                break;
            case "11":
                var sizes = Fields().Select(s => int.Parse(s, Invariant)).ToArray();
                var scores = new double[sizes[1]][];
                for (int i = 0; i < scores.Length; i++)
                {
                    scores[i] = Numbers();
                    if (scores[i].Length != sizes[0]) throw new FormatException("Ожидалось N оценок.");
                }
                PrintLines(AverageScores.ComputeAverageScores(scores).Select(v => v.ToString("F1", Invariant)));
                break;
            case "12":
                Point ReadPoint()
                {
                    double[] p = Numbers();
                    return new Point(p[0], p[1], p[2]);
                }
                output.WriteLine(Geometry.PlaneAngle(ReadPoint(), ReadPoint(), ReadPoint(), ReadPoint()).ToString("F2", Invariant));
                break;
            case "13":
                PrintLines(PhoneNumbers.SortPhone(Lines(Count())));
                break;
            case "14":
                var people = Lines(Count()).Select(line =>
                {
                    var p = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
                    return new Person(p[0], p[1], int.Parse(p[2], Invariant), p[3]);
                });
                PrintLines(PeopleSort.NameFormat(people));
                break;
            case "15":
                var first = Numbers();
                var second = Numbers();
                var c = new ComplexNumber(first[0], first[1]);
                var d = new ComplexNumber(second[0], second[1]);
                PrintLines(new[] { c + d, c - d, c * d, c / d, c.Mod(), d.Mod() });
                break;
            case "16":
                var experiment = Fields();
                output.WriteLine(MonteCarlo.CircleSquareMk(double.Parse(experiment[0], Invariant),
                    int.Parse(experiment[1], Invariant)).ToString(Invariant));
                break;
            case "17":
                var greeting = Logging.FunctionLogger(args.Length > 1 ? args[1] : "test.log")((Func<string, string>)GreetingFormat);
                output.WriteLine(greeting.Invoke(Line()));
                break;
            default:
                output.WriteLine("Введите номер задачи от 1 до 17.");
                return 1;
        }
        return 0;
    }

    private static string GreetingFormat(string name) => $"Hello, {name}!";
}

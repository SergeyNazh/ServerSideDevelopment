using System.Globalization;
using System.Numerics;
using Hw2;
using Xunit;

namespace Hw2Tests;

public class NumberTests
{
    [Theory]
    [InlineData(1, 1)]
    [InlineData(2, 2)]
    [InlineData(5, 120)]
    [InlineData(10, 3628800)]
    public void FactorialsMatchKnownValues(int n, int expected)
    {
        Assert.Equal(new BigInteger(expected), Factorial.FactRec(n));
        Assert.Equal(new BigInteger(expected), Factorial.FactIt(n));
    }

    [Fact]
    public void FactorialExceedsInt64()
    {
        var expected = BigInteger.Parse("51090942171709440000");
        Assert.Equal(expected, Factorial.FactIt(21));
        Assert.Equal(expected, Factorial.FactRec(21));
    }

    [Fact]
    public void FactorialSupportsHighestInput()
    {
        var highest = Factorial.FactRec(100000);
        Assert.Equal(Factorial.FactRec(99999) * 100000, highest);
        Assert.Equal(highest, Factorial.FactIt(100000));
    }

    [Fact]
    public void EmployeeHasDefaultSalary() =>
        Assert.Equal("Иванов Иван Иванович: 100000 ₽", Employee.ShowEmployee("Иванов Иван Иванович"));

    [Theory]
    [InlineData(30000, "30000")]
    [InlineData(0, "0")]
    [InlineData(1200.75, "1200.75")]
    public void EmployeeHasExplicitSalary(double salary, string expected) =>
        Assert.Equal($"Анна: {expected} ₽", Employee.ShowEmployee("Анна", (decimal)salary));

    [Theory]
    [InlineData(2, 3, 5, -1)]
    [InlineData(1, 1, 2, 0)]
    [InlineData(-5, -2, -7, -3)]
    [InlineData(0.5, -0.25, 0.25, 0.75)]
    public void SumAndDifference(double a, double b, double sum, double difference) =>
        Assert.Equal((sum, difference), Arithmetic.SumAndSub(a, b));

    [Theory]
    [InlineData(-3, -27)]
    [InlineData(-4, 16)]
    [InlineData(0, 0)]
    [InlineData(3, 27)]
    [InlineData(4, 16)]
    public void ListAndGeneratorApplyParityRule(int value, int expected)
    {
        Assert.Equal(new BigInteger(expected), Assert.Single(ListProcessing.ProcessList([value])));
        Assert.Equal(new BigInteger(expected), Assert.Single(ListProcessing.ProcessListGen([value])));
    }

    [Fact]
    public void ListKeepsOrderAndDuplicates()
    {
        int[] data = [-3, 2, 2, 0, 5];
        BigInteger[] expected = [-27, 4, 4, 0, 125];
        Assert.Equal(expected, ListProcessing.ProcessList(data));
        Assert.Equal(expected, ListProcessing.ProcessListGen(data));
        Assert.Equal(new[] { -3, 2, 2, 0, 5 }, data);
    }

    [Fact]
    public void GeneratorEvaluatesOnDemand()
    {
        static IEnumerable<int> Source()
        {
            yield return 2;
            throw new InvalidOperationException();
        }
        Assert.Equal(new BigInteger(4), ListProcessing.ProcessListGen(Source()).First());
    }

    [Fact]
    public void LargeOddInputKeepsAllDigits() =>
        Assert.Equal(BigInteger.Pow(int.MaxValue, 3), Assert.Single(ListProcessing.ProcessList([int.MaxValue])));

    [Fact] public void EmptySumIsZero() => Assert.Equal(0d, Addition.MySum());
    [Fact] public void SingleTermIsUnchanged() => Assert.Equal(-7d, Addition.MySum(-7));
    [Fact] public void VariableSumCombinesFractions() => Assert.Equal(1.5, Addition.MySum(3.5, -2.25, 0.25));
    [Fact] public void CommandLineSumMatchesExample() => Assert.Equal(15d, CommandLineSum.SumArguments(["1","2","3","4","5"]));
    [Fact] public void CommandLineSumParsesExponent() => Assert.Equal(-1.25, CommandLineSum.SumArguments(["-1.5", "2.5e-1"]));
    [Fact] public void NoCommandLineNumbersSumToZero() => Assert.Equal(0d, CommandLineSum.SumArguments([]));

    [Fact]
    public void InvalidNumericArgumentIsRejected() =>
        Assert.Throws<FormatException>(() => CommandLineSum.SumArguments(["2", "abc"]));

    [Fact] public void FibonacciStartsWithZero() => Assert.Equal(new[] { 0 }, FibonacciNumbers.Fibonacci(1));
    [Fact] public void FibonacciSecondTermIsOne() => Assert.Equal(new[] { 0, 1 }, FibonacciNumbers.Fibonacci(2));
    [Fact] public void FibonacciCubesMatchExample() => Assert.Equal(new long[] { 0, 1, 1, 8, 27 }, FibonacciNumbers.Cubes(5));

    [Fact]
    public void FibonacciAtUpperLimit()
    {
        var result = FibonacciNumbers.Cubes(15);
        Assert.Equal(15, result.Length);
        Assert.Equal(377L * 377 * 377, result[^1]);
    }

    [Fact]
    public void AverageIsPerStudent() =>
        Assert.Equal(new[] { 90d, 91, 82, 90, 85.5 }, AverageScores.ComputeAverageScores(
            [[89, 90, 78, 93, 80], [90, 91, 85, 88, 86], [91, 92, 83, 89, 90.5]]));

    [Fact]
    public void OneSubjectKeepsEachGrade() =>
        Assert.Equal(new[] { 0d, 100, 45.5 }, AverageScores.ComputeAverageScores([[0, 100, 45.5]]));

    [Fact]
    public void OneStudentAveragesAcrossAllSubjects() =>
        Assert.Equal(100d / 3, Assert.Single(AverageScores.ComputeAverageScores([[0], [100], [0]])), 12);

    [Fact]
    public void InconsistentGradeCountsAreRejected() =>
        Assert.Throws<ArgumentException>(() => AverageScores.ComputeAverageScores([[1, 2], [3]]));
}

public class TextTests
{
    [Theory]
    [InlineData("lara@mospolytech.ru", true)]
    [InlineData("A_-9@B0.X", true)]
    [InlineData("x@1.abc", true)]
    [InlineData("@a.ru", false)]
    [InlineData("a@.ru", false)]
    [InlineData("a@b.", false)]
    [InlineData("a.b@c.ru", false)]
    [InlineData("x@a-b.ru", false)]
    [InlineData("x@a_2.ru", false)]
    [InlineData("x@a.info", false)]
    [InlineData("x@a.r2", false)]
    [InlineData("я@x.ru", false)]
    [InlineData("x@х.ru", false)]
    [InlineData("x@a.ру", false)]
    [InlineData("x@y@z.ru", false)]
    [InlineData("x@a.b.ru", false)]
    [InlineData("x@a.ru\n", false)]
    public void MailMatchesAddressRules(string address, bool valid) =>
        Assert.Equal(valid, EmailValidation.Fun(address));

    [Fact]
    public void EmailFilterSortsAndKeepsValidDuplicates() =>
        Assert.Equal(new[] { "A@b.ru", "a@b.ru", "a@b.ru" },
            EmailValidation.FilterMail(["a@b.ru", "x@", "A@b.ru", "a@b.ru"]));

    [Fact]
    public void AllInvalidEmailsGiveEmptyList() =>
        Assert.Empty(EmailValidation.FilterMail(["x", "x@a.9"]));

    [Theory]
    [InlineData("+71234567890")]
    [InlineData("81234567890")]
    [InlineData("01234567890")]
    [InlineData("1234567890")]
    public void PhoneAcceptsEveryPrefix(string input) =>
        Assert.Equal("+7 (123) 456-78-90", Assert.Single(PhoneNumbers.SortPhone([input])));

    [Fact]
    public void PhonesAreSortedAfterNormalization() =>
        Assert.Equal(new[] { "+7 (789) 546-21-30", "+7 (919) 596-98-78", "+7 (987) 564-12-30" },
            PhoneNumbers.SortPhone(["07895462130", "89875641230", "9195969878"]));

    [Fact]
    public void PhonesKeepLeadingZeroAndDuplicates() =>
        Assert.Equal(new[] { "+7 (012) 345-67-89", "+7 (012) 345-67-89" },
            PhoneNumbers.SortPhone(["0123456789", "80123456789"]));

    [Fact]
    public void NamePrefixesMatchSex() =>
        Assert.Equal(new[] { "Mr. Henry Davids", "Ms. Mary George" }, PeopleSort.NameFormat(
            [new("Henry", "Davids", 20, "M"), new("Mary", "George", 30, "F")]));

    [Fact]
    public void PeopleSortAgeNumerically() =>
        Assert.Equal(new[] { "Ms. B Young", "Mr. A Older" }, PeopleSort.NameFormat(
            [new("A", "Older", 12, "M"), new("B", "Young", 9, "F")]));

    [Fact]
    public void EqualAgesKeepInputOrder() =>
        Assert.Equal(new[] { "Mr. Z Last", "Ms. A First" }, PeopleSort.NameFormat(
            [new("Z", "Last", 30, "M"), new("A", "First", 30, "F")]));

    [Fact]
    public void PersonDecoratorAcceptsAnotherFormatter() =>
        Assert.Equal(new[] { "Two", "One" }, PeopleSort.PersonLister(p => p.LastName)(
            [new("A", "One", 40, "M"), new("B", "Two", 30, "F")]));
}

public class GeometryTests
{
    private static readonly Point A = new(0, 1, 0), B = new(0, 0, 0), C = new(1, 0, 0);

    [Fact] public void VectorsSubtractByCoordinate() => Assert.Equal(new Point(1, -1, 0), C - A);
    [Fact] public void DotProductUsesAllCoordinates() => Assert.Equal(32d, new Point(1, 2, 3).Dot(new(4, 5, 6)));
    [Fact] public void CrossProductUsesRightHandRule() => Assert.Equal(new Point(-3, 6, -3), new Point(1, 2, 3).Cross(new(4, 5, 6)));
    [Fact] public void VectorLengthIsEuclidean() => Assert.Equal(13d, new Point(3, 4, 12).Absolute());

    [Theory]
    [InlineData(1, 0, 0)]
    [InlineData(0, 1, 90)]
    [InlineData(1, 1, 45)]
    [InlineData(-1, 1, 135)]
    [InlineData(-1, 0, 180)]
    public void AngleBetweenOrientedNormals(double y, double z, double expected) =>
        Assert.Equal(expected, Geometry.PlaneAngle(A, B, C, new Point(1, y, z)), 9);

    [Fact]
    public void CollinearPointsDoNotDefineAPlane() =>
        Assert.Throws<ArgumentException>(() => Geometry.PlaneAngle(new(-1, 0, 0), B, C, A));

    private static readonly ComplexNumber X = new(2, 1), Y = new(5, 6);

    [Fact] public void ComplexAddition() => Assert.Equal(new ComplexNumber(7, 7), X + Y);
    [Fact] public void ComplexSubtraction() => Assert.Equal(new ComplexNumber(-3, -5), X - Y);
    [Fact] public void ComplexMultiplication() => Assert.Equal(new ComplexNumber(4, 17), X * Y);
    [Fact] public void ImaginaryUnitSquared() => Assert.Equal(new ComplexNumber(-1, 0), new ComplexNumber(0, 1) * new ComplexNumber(0, 1));

    [Fact]
    public void ComplexDivision()
    {
        var q = X / Y;
        Assert.Equal(16d / 61, q.Real, 12);
        Assert.Equal(-7d / 61, q.Imaginary, 12);
    }

    [Fact] public void ComplexDivisionByZero() => Assert.Throws<DivideByZeroException>(() => X / new ComplexNumber());
    [Fact] public void ModulusIsReal() => Assert.Equal(new ComplexNumber(5, 0), new ComplexNumber(-3, 4).Mod());

    [Theory]
    [InlineData(0, 0, "0.00+0.00i")]
    [InlineData(0, -2, "0.00-2.00i")]
    [InlineData(0, 2, "0.00+2.00i")]
    [InlineData(5, 0, "5.00+0.00i")]
    [InlineData(-3, -5, "-3.00-5.00i")]
    [InlineData(1.234, 2.346, "1.23+2.35i")]
    public void ComplexFormatting(double a, double b, string expected) =>
        Assert.Equal(expected, new ComplexNumber(a, b).ToString());

    [Theory]
    [InlineData(1, 42)]
    [InlineData(2.5, 7)]
    [InlineData(10, 1234)]
    public void MonteCarloApproximatesFormula(double radius, int seed)
    {
        double exact = Math.PI * radius * radius;
        double estimate = MonteCarlo.CircleSquareMk(radius, 100000, new Random(seed));
        Assert.InRange(Math.Abs(estimate - exact) / exact, 0, 0.012);
    }

    [Fact] public void ZeroRadiusHasZeroArea() => Assert.Equal(0d, MonteCarlo.CircleSquareMk(0, 10));

    [Fact]
    public void RadiusScalesAreaQuadratically() =>
        Assert.Equal(9 * MonteCarlo.CircleSquareMk(1, 1000, new Random(12)),
            MonteCarlo.CircleSquareMk(3, 1000, new Random(12)), 12);

    [Fact]
    public void ZeroExperimentsIsRejected() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => MonteCarlo.CircleSquareMk(1, 0));
}

public class FileTests : IDisposable
{
    private readonly string root = Directory.CreateTempSubdirectory("hw2-").FullName;
    public void Dispose() => Directory.Delete(root, recursive: true);

    private void Write(string relative, string data = "")
    {
        string path = Path.Combine(root, relative);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, data);
    }

    [Fact] public void EmptyDirectoryReturnsNoNames() => Assert.Empty(FileSorting.FilesSort(root));

    [Fact]
    public void FilesAreGroupedThenSorted()
    {
        foreach (string name in new[] { "b.txt", "a.txt", "c.py", "a.py", "b.py" }) Write(name);
        Assert.Equal(new[] { "a.py", "b.py", "c.py", "a.txt", "b.txt" }, FileSorting.FilesSort(root));
    }

    [Fact]
    public void SortSkipsSubdirectoriesAndTheirContents()
    {
        Write("inside.cs/nested.txt");
        Write("only.txt");
        Assert.Equal(new[] { "only.txt" }, FileSorting.FilesSort(root));
    }

    [Fact]
    public void SortHandlesNoExtensionAndMultipleDots()
    {
        foreach (string name in new[] { "README", "b.tar.gz", "z.cs", ".env" }) Write(name);
        Assert.Equal(new[] { ".env", "README", "z.cs", "b.tar.gz" }, FileSorting.FilesSort(root));
    }

    [Fact]
    public void SearchReportsMissingFile() =>
        Assert.Equal(new[] { "Файл нет.txt не найден" }, FileSearch.FirstFiveLines("нет.txt", root));

    [Fact]
    public void SearchStopsAfterFiveLines()
    {
        Write("a/b/data.txt", "1\n\n3\n4\n5\n6");
        Assert.Equal(new[] { "1", "", "3", "4", "5" }, FileSearch.FirstFiveLines("data.txt", root));
    }

    [Fact]
    public void SearchReturnsShortFileInFull()
    {
        Write("data.txt", "первая\nпоследняя");
        Assert.Equal(new[] { "первая", "последняя" }, FileSearch.FirstFiveLines("data.txt", root));
    }

    [Fact]
    public void EmptyFileIsFound()
    {
        Write("empty.txt");
        Assert.Empty(FileSearch.FirstFiveLines("empty.txt", root));
    }

    [Fact]
    public void SearchPrefersRootMatch()
    {
        Write("sub/a.txt", "sub");
        Write("a.txt", "root");
        Assert.Equal(new[] { "root" }, FileSearch.FirstFiveLines("a.txt", root));
    }

    [Fact]
    public void DirectoryWithRequestedNameIsNotAFile()
    {
        Directory.CreateDirectory(Path.Combine(root, "test.txt"));
        Assert.Null(FileSearch.FindFile(root, "test.txt"));
    }

    private string LogPath => Path.Combine(root, "calls.log");
    private static string Greeting(string name) => $"Hello, {name}!";
    private static int Add(int a, int b = 10) => a + b;
    private static void DoNothing() { }
    private static string? NoResult() => null;

    [Fact]
    public void LoggingCreatesFileAndReturnsResult()
    {
        var wrapped = Logging.FunctionLogger(LogPath)((Func<string, string>)Greeting);
        Assert.Equal("Hello, John!", wrapped.Invoke("John"));
        string[] lines = File.ReadAllLines(LogPath);
        Assert.Equal(6, lines.Length);
        Assert.Equal("Greeting", lines[0]);
        Assert.Equal("('John',)", lines[2]);
        Assert.Equal("Hello, John!", lines[3]);
        var start = DateTime.ParseExact(lines[1], "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
        var end = DateTime.ParseExact(lines[4], "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
        Assert.True(end >= start);
        Assert.True(double.Parse(lines[5], CultureInfo.InvariantCulture) >= 0);
    }

    [Fact]
    public void LogAppendsToExistingContent()
    {
        Write("calls.log", "начало\n");
        var wrapped = Logging.FunctionLogger(LogPath)((Func<string, string>)Greeting);
        wrapped.Invoke("Оля");
        wrapped.Invoke("Иван");
        var lines = File.ReadAllLines(LogPath);
        Assert.Equal(13, lines.Length);
        Assert.Equal("начало", lines[0]);
        Assert.Equal("Hello, Оля!", lines[4]);
        Assert.Equal("Hello, Иван!", lines[10]);
    }

    [Fact]
    public void LoggerRecordsMixedArguments()
    {
        var wrapped = Logging.FunctionLogger(LogPath)((Func<int, int, int>)Add);
        Assert.Equal(5, wrapped.InvokeWithKeywords([2], new Dictionary<string, object?> { ["b"] = 3 }));
        var lines = File.ReadAllLines(LogPath);
        Assert.Equal("(2,)", lines[2]);
        Assert.Equal("{'b': 3}", lines[3]);
        Assert.Equal("5", lines[4]);
    }

    [Fact]
    public void LoggerBindsKeywordsByName()
    {
        var wrapped = Logging.FunctionLogger(LogPath)((Func<int, int, int>)Add);
        Assert.Equal(5, wrapped.InvokeWithKeywords([], new Dictionary<string, object?> { ["b"] = 1, ["a"] = 4 }));
        Assert.Equal("{'b': 1, 'a': 4}", File.ReadAllLines(LogPath)[2]);
    }

    [Fact]
    public void LoggerHandlesDefaults()
    {
        var wrapped = Logging.FunctionLogger(LogPath)((Func<int, int, int>)Add);
        Assert.Equal(15, wrapped.Invoke(5));
    }

    [Fact]
    public void LoggerWritesMultiArgumentTuple()
    {
        var wrapped = Logging.FunctionLogger(LogPath)((Func<int, int, int>)Add);
        wrapped.Invoke(2, 3);
        Assert.Equal("(2, 3)", File.ReadAllLines(LogPath)[2]);
    }

    [Fact]
    public void VoidFunctionLogsDashAndOmitsArguments()
    {
        var wrapped = Logging.FunctionLogger(LogPath)((Action)DoNothing);
        Assert.Null(wrapped.Invoke());
        var lines = File.ReadAllLines(LogPath);
        Assert.Equal(5, lines.Length);
        Assert.Equal("-", lines[2]);
    }

    [Fact]
    public void NullReturnLogsDash()
    {
        var wrapped = Logging.FunctionLogger(LogPath)((Func<string?>)NoResult);
        Assert.Null(wrapped.Invoke());
        Assert.Equal("-", File.ReadAllLines(LogPath)[2]);
    }

    [Fact]
    public void LoggerDoesNotTreatZeroAsMissing()
    {
        Logging.FunctionLogger(LogPath)((Func<int, int, int>)Add).Invoke(0, 0);
        Assert.Equal("0", File.ReadAllLines(LogPath)[3]);
    }
}

public class ConsoleTests
{
    [Theory]
    [InlineData("9", "3\nlara@mospolytech.ru\nbrian-23@mospolytech.ru\nbritts_54@mospolytech.ru\n", "['brian-23@mospolytech.ru', 'britts_54@mospolytech.ru', 'lara@mospolytech.ru']")]
    [InlineData("10", "5\n", "[0, 1, 1, 8, 27]")]
    [InlineData("11", "5 3\n89 90 78 93 80\n90 91 85 88 86\n91 92 83 89 90.5\n", "90.0\n91.0\n82.0\n90.0\n85.5")]
    [InlineData("12", "0 1 0\n0 0 0\n1 0 0\n1 0 1\n", "90.00")]
    [InlineData("13", "3\n07895462130\n89875641230\n9195969878\n", "+7 (789) 546-21-30\n+7 (919) 596-98-78\n+7 (987) 564-12-30")]
    [InlineData("14", "3\nMike Thomson 20 M\nRobert Bustle 32 M\nAndria Bustle 30 F\n", "Mr. Mike Thomson\nMs. Andria Bustle\nMr. Robert Bustle")]
    [InlineData("15", "2 1\n5 6\n", "7.00+7.00i\n-3.00-5.00i\n4.00+17.00i\n0.26-0.11i\n2.24+0.00i\n7.81+0.00i")]
    public void ConsoleOutputMatchesFormat(string task, string input, string expected)
    {
        using var reader = new StringReader(input);
        using var writer = new StringWriter();
        Assert.Equal(0, Program.Run([task], reader, writer));
        Assert.Equal(expected + "\n", writer.ToString().ReplaceLineEndings("\n"));
    }

    [Fact]
    public void ConsoleSumUsesProgramArguments()
    {
        using var writer = new StringWriter();
        Assert.Equal(0, Program.Run(["6", "1", "2", "3", "4", "5"], TextReader.Null, writer));
        Assert.Equal("15" + Environment.NewLine, writer.ToString());
    }
}


using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Text;

namespace Hw2;

public static class Logging
{
    public static Func<Delegate, LoggedFunction> FunctionLogger(string path) =>
        function => new LoggedFunction(path, function);
}

public sealed class LoggedFunction(string path, Delegate function)
{
    public object? Invoke(params object?[] args) => InvokeWithKeywords(args, new Dictionary<string, object?>());

    public object? InvokeWithKeywords(object?[] args, IReadOnlyDictionary<string, object?> keywords)
    {
        ParameterInfo[] parameters = function.Method.GetParameters();
        if (args.Length > parameters.Length) throw new ArgumentException("Слишком много аргументов.");
        object?[] values = new object?[parameters.Length];
        Array.Copy(args, values, args.Length);
        foreach (string key in keywords.Keys)
            if (!parameters.Skip(args.Length).Any(p => p.Name == key))
                throw new ArgumentException($"Повторяющийся или неизвестный аргумент {key}.");

        for (int i = args.Length; i < parameters.Length; i++)
        {
            var p = parameters[i];
            if (keywords.TryGetValue(p.Name!, out var value)) values[i] = value;
            else if (p.HasDefaultValue) values[i] = p.DefaultValue;
            else throw new ArgumentException($"Отсутствует аргумент {p.Name}.");
        }

        var started = DateTime.Now;
        var timer = Stopwatch.StartNew();
        object? result = null;
        try
        {
            result = function.DynamicInvoke(values);
            return result;
        }
        catch (TargetInvocationException e) when (e.InnerException is not null)
        {
            ExceptionDispatchInfo.Capture(e.InnerException).Throw();
            throw;
        }
        finally
        {
            timer.Stop();
            var finished = DateTime.Now;
            var lines = new List<string> { function.Method.Name, Timestamp(started) };
            if (args.Length > 0)
                lines.Add("(" + string.Join(", ", args.Select(Literal)) + (args.Length == 1 ? "," : "") + ")");
            if (keywords.Count > 0)
                lines.Add("{" + string.Join(", ", keywords.Select(kv => $"{Literal(kv.Key)}: {Literal(kv.Value)}")) + "}");
            lines.Add(result is null ? "-" : Convert.ToString(result, CultureInfo.InvariantCulture) ?? "");
            lines.Add(Timestamp(finished));
            lines.Add(timer.Elapsed.TotalSeconds.ToString("0.0000000", CultureInfo.InvariantCulture));
            File.AppendAllLines(path, lines, new UTF8Encoding(false));
        }
    }

    private static string Timestamp(DateTime time) =>
        time.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);

    private static string Literal(object? value) => value switch
    {
        null => "null",
        string text => "'" + text.Replace("\\", "\\\\").Replace("'", "\\'") + "'",
        _ => Convert.ToString(value, CultureInfo.InvariantCulture) ?? ""
    };
}

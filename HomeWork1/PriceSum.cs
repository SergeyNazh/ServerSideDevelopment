using System.Globalization;

var path = Path.Combine(Environment.CurrentDirectory, "Resources\\products.csv");
var adult = 0d;
var retiree = 0d;
var child = 0d;

using var stream = File.OpenRead(path);
var streamReader = new StreamReader(stream);

await streamReader.ReadLineAsync();

#pragma warning disable

while (!streamReader.EndOfStream)
{
    var line = await streamReader.ReadLineAsync();
    var span = line.AsSpan();
    var iterator = span.Split(',');

    iterator.MoveNext();

    iterator.MoveNext();
    adult += double.Parse(span[iterator.Current.Start..iterator.Current.End], CultureInfo.InvariantCulture);

    iterator.MoveNext();
    retiree += double.Parse(span[iterator.Current.Start..iterator.Current.End], CultureInfo.InvariantCulture);

    iterator.MoveNext();
    child += double.Parse(span[iterator.Current.Start..iterator.Current.End], CultureInfo.InvariantCulture);
}

#pragma warning enable

Console.WriteLine("{0:F2} {1:F2} {2:F2}", adult, retiree, child);
var path = Path.Combine(Environment.CurrentDirectory, "Resources\\example.txt");
var data = await File.ReadAllTextAsync(path);

var maxStrings = GetWordsWithMaxLen(data);

foreach (var str in maxStrings)
    Console.WriteLine(str);


static ICollection<string> GetWordsWithMaxLen(string data)
{
    var starts = new List<int>();
    var span = data.AsSpan();
    var maxLenght = 0;
    var currentLenght = 0;
    var i = 0;

    for (; i < span.Length; i++)
    {
        if (!char.IsLetter(span[i]))
        {
            if (currentLenght == 0)
                continue;

            Compare();
        }

        currentLenght++;
    }

    if (currentLenght != 0)
        Compare();

    return starts
        .Select(ms => data.Substring(ms, maxLenght))
        .ToArray();

    void Compare()
    {
        if (currentLenght > maxLenght)
        {
            starts.Clear();
            starts.Add(i - currentLenght);
            maxLenght = currentLenght;
        }
        else if (currentLenght == maxLenght)
        {
            starts.Add(i - currentLenght);
        }

        currentLenght = 0;
    }
}
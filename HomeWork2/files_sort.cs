namespace Hw2;

public static class FileSorting
{
    public static string[] FilesSort(string directory) =>
        Directory.EnumerateFiles(directory)
            .Select(path => Path.GetFileName(path))
            .OrderBy(Extension, StringComparer.Ordinal)
            .ThenBy(name => name, StringComparer.Ordinal)
            .ToArray();

    private static string Extension(string name)
    {
        int dot = name.LastIndexOf('.');
        return dot <= 0 ? "" : name[(dot + 1)..];
    }
}

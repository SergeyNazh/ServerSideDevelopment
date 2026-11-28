namespace Hw2;

public static class FileSearch
{
    public static string? FindFile(string directory, string name)
    {
        foreach (string file in Directory.EnumerateFiles(directory))
            if (Path.GetFileName(file) == name) return file;

        foreach (string child in Directory.EnumerateDirectories(directory).Order(StringComparer.Ordinal))
        {
            if (File.GetAttributes(child).HasFlag(FileAttributes.ReparsePoint)) continue;
            string? found = FindFile(child, name);
            if (found is not null) return found;
        }
        return null;
    }

    public static string[] FirstFiveLines(string name, string? directory = null)
    {
        string? path = FindFile(directory ?? AppContext.BaseDirectory, name);
        return path is null ? [$"Файл {name} не найден"] : File.ReadLines(path).Take(5).ToArray();
    }
}

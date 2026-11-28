using System.Globalization;

namespace Hw2;

public static class Employee
{
    public static string ShowEmployee(string name, decimal salary = 100000m) =>
        $"{name}: {salary.ToString("G29", CultureInfo.InvariantCulture)} ₽";
}

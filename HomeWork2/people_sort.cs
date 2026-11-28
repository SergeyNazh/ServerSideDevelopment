namespace Hw2;

public sealed record Person(string FirstName, string LastName, int Age, string Sex);

public static class PeopleSort
{
    public static Func<IEnumerable<Person>, string[]> PersonLister(Func<Person, string> format) =>
        people => people.OrderBy(person => person.Age).Select(format).ToArray();

    public static readonly Func<IEnumerable<Person>, string[]> NameFormat = PersonLister(
        p => $"{(p.Sex == "M" ? "Mr." : "Ms.")} {p.FirstName} {p.LastName}");
}

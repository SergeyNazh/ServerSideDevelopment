namespace Hw2;

public static class AverageScores
{
    public static double[] ComputeAverageScores(IReadOnlyList<double[]> scores)
    {
        if (scores.Count == 0) throw new ArgumentException("Нет предметов.", nameof(scores));
        var totals = new double[scores[0].Length];
        foreach (var subject in scores)
        {
            if (subject.Length != totals.Length)
                throw new ArgumentException("Число студентов должно совпадать.", nameof(scores));
            for (int student = 0; student < totals.Length; student++)
                totals[student] += subject[student];
        }
        return totals.Select(total => total / scores.Count).ToArray();
    }
}

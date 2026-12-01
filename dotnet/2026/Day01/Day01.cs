using AdventOfCode;

public class Year2026_Day01(string inputPath) : Solvable($"{inputPath}/input") {
    public override (object, object) Solve() {
        var byFrequency = _inputLines
            .Select(int.Parse)
            .GroupBy(n => n)
            .OrderByDescending(g => g.Count())
            .Select(g => g.Key)
            .ToList();

        var sol1 = byFrequency.Take(3).Aggregate(1, (acc, n) => acc * n);
        var sol2 = byFrequency.TakeLast(3).Aggregate(1, (acc, n) => acc * n);

        return (sol1, sol2);
    }
}

using AdventOfCode;

public class Year2026_Day03(string inputPath) : Solvable($"{inputPath}/input") {
    public override (object, object) Solve() {
        var trees = _inputLines
            .SelectMany((line, y) => line.Select((c, x) => (c, x, y)))
            .Where(t => t.c == '#')
            .Select(t => (t.x, t.y))
            .ToHashSet();

        int sol1 = 0, sol2 = 0;
        foreach (var (x1, y1) in trees) {
            foreach (var (x2, y2) in trees) {
                var (dx, dy) = (x2 - x1, y2 - y1);
                if (dx >= 0 && dy > 0) {
                    var (x3, y3) = (x1 - dy, y1 + dx);
                    if (trees.Contains((x3, y3))) {
                        var (x4, y4) = (x3 + dx, y3 + dy);
                        if (trees.Contains((x4, y4))) {
                            sol2++;
                            if (dx == 0) {
                                sol1++; // 0° rotation
                            }
                        }
                    }
                }
            }
        }

        return (sol1, sol2);   // 413, 2467
    }
}

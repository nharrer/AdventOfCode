using AdventOfCode;

public class Year2026_Day05(string inputPath) : Solvable($"{inputPath}/input") {

    public override (object, object) Solve() {
        var buttons = new List<Func<int, int>>();
        foreach (string part in _inputLines[0].Split(' ', StringSplitOptions.RemoveEmptyEntries)) {
            string token = part[1..^1];
            int d = token[^1] - '0';
            buttons.Add(token switch {
                "oct" => x => Convert.ToInt32(Convert.ToString(x, 8)),
                "bksp" => x => x / 10,
                ['*', ..] => x => x * d,
                ['/', ..] => x => x / d,
                [_, '-', '>', _] => x => int.Parse(x.ToString().Replace(token[0], token[^1])),
                _ => x => x * 10 + d,
            });
        }

        int sol1 = 0;
        var reached = new HashSet<int> { 0 };
        var current = new HashSet<int> { 0 };
        for (int press = 0; current.Count > 0; press++) {
            var next = new HashSet<int>();
            foreach (int value in current) {
                foreach (var button in buttons) {
                    int result = button(value);
                    next.Add(result > 9999 ? value : result);
                }
            }
            next.ExceptWith(reached);
            reached.UnionWith(next);
            current = next;
            if (press == 2) {   // the 4-digit cap doesn't affect part 1, because 3 presses can't exceed 9999
                sol1 = reached.Sum();
            }
        }
        int sol2 = reached.Sum();

        return (sol1, sol2);    // 24359, 37891524
    }
}

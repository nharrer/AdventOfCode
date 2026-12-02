using AdventOfCode;

public class Year2026_Day02(string inputPath) : Solvable($"{inputPath}/input") {
    public override (object, object) Solve() {
        var program = _inputLines[0];
        const string waypoints = "roygbv";

        static int dist(int wp, char c) => (waypoints.IndexOf(c) - wp - 1 + waypoints.Length) % waypoints.Length + 1;

        int wp = 0;
        int dist1 = 0;
        foreach (var instruction in program) {
            int steps = dist(wp, instruction);
            wp = (wp + steps) % waypoints.Length;
            dist1 += steps;
        }

        wp = 0;
        int dist2 = 0;
        var imap = program.CountBy(c => c).ToDictionary();
        while (imap.Count > 0) {
            var next = imap.Keys.MaxBy(k => dist(wp, k));
            int steps = dist(wp, next);
            if (--imap[next] == 0) {
                imap.Remove(next);
            }
            wp = (wp + steps) % waypoints.Length;
            dist2 += steps;
        }

        return (dist1, dist2);   // 3492, 5749
    }
}

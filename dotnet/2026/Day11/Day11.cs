using AdventOfCode;
using System.Text.RegularExpressions;

public partial class Year2026_Day11(string inputPath) : Solvable($"{inputPath}/input") {

    const long TARGET = 2026;

    // acc = acc + V or V - acc, only when acc is in [Lo, Hi]
    private record Instr(bool Sub, long V, long Lo, long Hi) {
        public long Exec(long acc) => acc < Lo || acc > Hi ? acc : (Sub ? V - acc : acc + V);
    }

    private record struct Range(long Lo, long Hi, long Count);

    [GeneratedRegex(@"^acc = (?:acc \+ (-?\d+)|(-?\d+) - acc)(?: if acc ([<>]) (-?\d+))?$")]
    private static partial Regex LineRegex();

    public override (object, object) Solve() {
        List<Instr> code = _inputLines.Select(Parse).ToList();

        long sol1 = code.Aggregate(TARGET, (acc, ins) => ins.Exec(acc));

        long bound = TARGET + code.Sum(ins => Math.Abs(ins.V));

        List<Range> ranges = [new(-bound, bound, 1)];
        foreach (var ins in code) {
            var next = new List<Range>();
            foreach (var p in ranges) {
                if (p.Lo < ins.Lo) {
                    next.Add(p with { Hi = Math.Min(p.Hi, ins.Lo - 1) });
                }
                if (p.Hi > ins.Hi) {
                    next.Add(p with { Lo = Math.Max(p.Lo, ins.Hi + 1) });
                }
                long lo = Math.Max(p.Lo, ins.Lo), hi = Math.Min(p.Hi, ins.Hi);
                if (lo <= hi) {
                    next.Add(ins.Sub ? new(ins.V - hi, ins.V - lo, p.Count) : new(lo + ins.V, hi + ins.V, p.Count));
                }
            }
            ranges = Merge(next);
        }
        long sol2 = ranges.Where(p => p.Lo <= TARGET && TARGET <= p.Hi).Sum(p => p.Count);

        return (sol1, sol2);    // 15206733, 134650287810228
    }

    private List<Range> Merge(List<Range> ranges) {
        var cuts = new SortedDictionary<long, long>();
        foreach (var p in ranges) {
            cuts[p.Lo] = cuts.GetValueOrDefault(p.Lo) + p.Count;
            cuts[p.Hi + 1] = cuts.GetValueOrDefault(p.Hi + 1) - p.Count;
        }
        var result = new List<Range>();
        long count = 0, from = 0;
        foreach (var (pos, delta) in cuts) {
            if (delta == 0) {
                continue;
            }
            if (count != 0) {
                result.Add(new(from, pos - 1, count));
            }
            count += delta;
            from = pos;
        }
        return result;
    }

    private Instr Parse(string line) {
        var m = LineRegex().Match(line.Trim());
        bool sub = m.Groups[2].Success;
        long v = long.Parse(m.Groups[sub ? 2 : 1].Value);
        if (!m.Groups[3].Success) {
            return new(sub, v, long.MinValue, long.MaxValue);
        }
        long cv = long.Parse(m.Groups[4].Value);
        return m.Groups[3].Value == "<" ? new(sub, v, long.MinValue, cv - 1) : new(sub, v, cv + 1, long.MaxValue);
    }
}

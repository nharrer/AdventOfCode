using AdventOfCode;
using System.Text.RegularExpressions;

public partial class Year2026_Day11(string inputPath) : Solvable($"{inputPath}/input") {

    enum Op { AddToAcc, SubAccFrom }
    enum Cond { Always, Less, Greater }

    class CPU {
        public long acc = 2026;
        public int sp = 0;

        public List<Instruction> code = [];

        public CPU(IEnumerable<string> lines) {
            foreach (var line in lines) {
                if (string.IsNullOrWhiteSpace(line)) {
                    continue;
                }
                code.Add(Instruction.Parse(line));
            }
        }

        public bool Halted => sp < 0 || sp >= code.Count;

        public void Reset(long startAcc = 2026) {
            acc = startAcc;
            sp = 0;
        }

        public void Step() {
            acc = code[sp].Execute(acc);
            sp++;
        }

        public long Run() {
            while (!Halted) {
                Step();
            }
            return acc;
        }
    }

    class Instruction {
        public Op op;
        public long value;
        public Cond cond = Cond.Always;
        public long condValue;

        public bool Applies(long acc) => cond switch {
            Cond.Less => acc < condValue,
            Cond.Greater => acc > condValue,
            _ => true,
        };

        public long Execute(long acc) {
            if (!Applies(acc)) {
                return acc;
            }
            return op == Op.AddToAcc ? acc + value : value - acc;
        }

        public static Instruction Parse(string line) {
            var m = LineRegex().Match(line.Trim());
            if (!m.Success) {
                throw new FormatException($"Cannot parse instruction: '{line}'");
            }
            var ins = new Instruction();
            if (m.Groups["add"].Success) {
                ins.op = Op.AddToAcc;
                ins.value = long.Parse(m.Groups["add"].Value);
            } else {
                ins.op = Op.SubAccFrom;
                ins.value = long.Parse(m.Groups["sub"].Value);
            }
            if (m.Groups["cmp"].Success) {
                ins.cond = m.Groups["cmp"].Value == "<" ? Cond.Less : Cond.Greater;
                ins.condValue = long.Parse(m.Groups["cv"].Value);
            }
            return ins;
        }

        public override string ToString() {
            var s = op == Op.AddToAcc ? $"acc = acc + {value}" : $"acc = {value} - acc";
            if (cond != Cond.Always) {
                s += $" if acc {(cond == Cond.Less ? "<" : ">")} {condValue}";
            }
            return s;
        }
    }

    [GeneratedRegex(@"^acc = (?:acc \+ (?<add>-?\d+)|(?<sub>-?\d+) - acc)(?: if acc (?<cmp>[<>]) (?<cv>-?\d+))?$")]
    private static partial Regex LineRegex();

    public override (object, object) Solve() {
        var cpu = new CPU(_inputLines);

        var sol1 = cpu.Run();

        return (sol1, 0);
    }
}

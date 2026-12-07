using AdventOfCode;
using MathNet.Numerics.LinearAlgebra;

public class Year2026_Day07(string inputPath) : Solvable($"{inputPath}/input") {

    private Dictionary<string, Node> nodes = [];

    public override (object, object) Solve() {
        foreach (var line in _inputLines) {
            var p = line.Split(" is ");
            var node = GetNode(p[0]);
            var pos = p[1];
            AbstractInstruction instr;
            if (pos.StartsWith("at ")) {
                var parts = pos[3..].Split(',').Select(int.Parse).ToArray();
                instr = new AbsInstruction() { node = node, x = parts[0], y = parts[1], known = true };
            } else if (pos.Contains(" from ")) {
                var parts = pos.Split(" from ");
                var xy = parts[0].Split(',').Select(int.Parse).ToArray();
                instr = new RelInstruction() { node = node, relx = xy[0], rely = xy[1], relTo = GetNode(parts[1]) };
            } else {
                var parts = pos[8..].Split(" and ");
                instr = new BetweenInstruction() { node = node, betweenA = GetNode(parts[0]), betweenB = GetNode(parts[1]) };
            }
            node.instructions.Add(instr);
        }

        var (x1, y1) = GetCoordinateOf(nodes["SHOVEL"])!.Value;
        var (x2, y2) = SolveLinear(nodes["X"]);

        return ($"{x1},{y1}", $"{x2},{y2}"); // 15512,14274; 12187,14041
    }

    private (double x, double y)? GetCoordinateOf(Node node) {
        var knownInstr = node.instructions.FirstOrDefault(i => i.known);
        if (knownInstr != null) {
            return (knownInstr.x, knownInstr.y);
        }

        (double x, double y)? retval = null;
        foreach (var instr in node.instructions) {
            if (instr is RelInstruction rel) {
                if (GetCoordinateOf(rel.relTo) is { } p) {
                    retval = (p.x + rel.relx, p.y + rel.rely);
                }
            } else if (instr is BetweenInstruction between) {
                if (GetCoordinateOf(between.betweenA) is { } a && GetCoordinateOf(between.betweenB) is { } b) {
                    retval = ((a.x + b.x) / 2, (a.y + b.y) / 2);
                }
            }
            if (retval is { } r) {
                instr.known = true;
                instr.x = r.x;
                instr.y = r.y;
                break;
            }
        }

        return retval;
    }

    // Solves all instructions of the target's group as one linear system
    //   ABS:     n = c
    //   REL:     n - t = d
    //   BETWEEN: 2n - a - b = 0
    private (double x, double y) SolveLinear(Node target) {
        var group = GetGroup(target);
        var index = new Dictionary<Node, int>();
        for (int i = 0; i < group.Count; i++) {
            index[group[i]] = i;
        }
        var instructions = group.SelectMany(node => node.instructions).ToList();

        var A = Matrix<double>.Build.Dense(instructions.Count, group.Count);
        var bx = Vector<double>.Build.Dense(instructions.Count);
        var by = Vector<double>.Build.Dense(instructions.Count);
        for (int r = 0; r < instructions.Count; r++) {
            var instr = instructions[r];
            int n = index[instr.node];
            if (instr is AbsInstruction) {
                A[r, n] = 1;
                bx[r] = instr.x;
                by[r] = instr.y;
            } else if (instr is RelInstruction rel) {
                A[r, n] += 1;
                A[r, index[rel.relTo]] -= 1;
                bx[r] = rel.relx;
                by[r] = rel.rely;
            } else if (instr is BetweenInstruction between) {
                A[r, n] += 2;
                A[r, index[between.betweenA]] -= 1;
                A[r, index[between.betweenB]] -= 1;
            }
        }

        var svd = A.Svd();
        var solX = svd.Solve(bx);
        var solY = svd.Solve(by);
        int t = index[target];
        return (Math.Round(solX[t], 6), Math.Round(solY[t], 6));
    }

    // Collects all nodes connected to start, following instruction links in both directions.
    private List<Node> GetGroup(Node start) {
        var neighbours = new Dictionary<Node, List<Node>>();
        void Link(Node a, Node b) {
            if (!neighbours.TryGetValue(a, out var list)) {
                list = [];
                neighbours[a] = list;
            }
            list.Add(b);
        }
        foreach (var node in nodes.Values) {
            foreach (var instr in node.instructions) {
                if (instr is RelInstruction rel) {
                    Link(node, rel.relTo);
                    Link(rel.relTo, node);
                } else if (instr is BetweenInstruction between) {
                    foreach (var other in new[] { between.betweenA, between.betweenB }) {
                        Link(node, other);
                        Link(other, node);
                    }
                }
            }
        }

        var group = new List<Node>() { start };
        var seen = new HashSet<Node>() { start };
        for (int i = 0; i < group.Count; i++) {
            foreach (var next in neighbours.GetValueOrDefault(group[i], [])) {
                if (seen.Add(next)) {
                    group.Add(next);
                }
            }
        }
        return group;
    }

    private Node GetNode(string name) {
        if (!nodes.TryGetValue(name, out var node)) {
            node = new Node() { name = name };
            nodes[name] = node;
        }
        return node;
    }

    public class Node {
        public required string name;
        public List<AbstractInstruction> instructions = [];
        public override string ToString() => $"{name}:" + string.Concat(instructions.Select(i => $"\n    {i}"));
    }

    public abstract class AbstractInstruction {
        public required Node node;
        public bool known = false;
        public double x, y;
    }

    public class AbsInstruction : AbstractInstruction {
        public override string ToString() => $"{node.name} is at {x},{y} (known: {known})";
    }

    public class RelInstruction : AbstractInstruction {
        public double relx, rely;
        public required Node relTo;
        public override string ToString() => $"{node.name} is {relx},{rely} from {relTo.name} (known: {known})";
    }

    public class BetweenInstruction : AbstractInstruction {
        public required Node betweenA, betweenB;
        public override string ToString() => $"{node.name} is between {betweenA.name} and {betweenB.name} (known: {known})";
    }
}

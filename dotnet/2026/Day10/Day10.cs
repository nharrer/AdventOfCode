using AdventOfCode;
using Pos = (int x, int y);

public class Year2026_Day10(string inputPath) : Solvable($"{inputPath}/input") {

    private static readonly (int dx, int dy)[] DIRS = [(1, 0), (-1, 0), (0, 1), (0, -1)];

    private char[][] maze = [];
    private List<Pos> robots = [];

    public override (object, object) Solve() {
        maze = [.. _inputLines.Select(l => l.ToCharArray())];
        int mazeIndex = 0;
        var robotsByMaze = new Dictionary<int, List<int>>();
        for (int y = 0; y < maze.Length; y++) {
            if (maze[y].Length == 0) {
                mazeIndex++;
            }
            for (int x = 0; x < maze[y].Length; x++) {
                if (maze[y][x] == '@') {
                    robotsByMaze.TryAdd(mazeIndex, []);
                    robotsByMaze[mazeIndex].Add(robots.Count);
                    robots.Add((x, y));
                }
            }
        }

        long sol1 = 1;
        long sol2 = 1;
        foreach (var group in robotsByMaze.Values) {
            sol1 *= group.Sum(r => Bfs(robots[r]).Where(d => maze[d.Key.y][d.Key.x] == 'S').Min(d => d.Value));
            sol2 *= BfsShared(group.Select(r => robots[r]).ToList());
        }

        return (sol1, sol2);   // 41733120000, 928742400
    }

    private Dictionary<Pos, int> Bfs(Pos start) {
        var dist = new Dictionary<Pos, int> { [start] = 0 };
        var queue = new Queue<Pos>();
        queue.Enqueue(start);
        while (queue.Count > 0) {
            var p = queue.Dequeue();
            foreach (var (dx, dy) in DIRS) {
                var n = (x: p.x + dx, y: p.y + dy);
                if (maze[n.y][n.x] == '#' || dist.ContainsKey(n)) {
                    continue;
                }
                dist[n] = dist[p] + 1;
                queue.Enqueue(n);
            }
        }
        return dist;
    }

    private int BfsShared(List<Pos> start) {
        static string Key(List<Pos> pos) => string.Join(";", pos.Select(p => $"{p.x},{p.y}"));
        var seen = new HashSet<string> { Key(start) };
        var queue = new Queue<(List<Pos> pos, int steps)>();
        queue.Enqueue((start, 0));
        while (true) {
            var (pos, steps) = queue.Dequeue();
            if (pos.All(p => maze[p.y][p.x] == 'S')) {
                return steps;
            }
            foreach (var (dx, dy) in DIRS) {
                var next = pos.Select(p => maze[p.y + dy][p.x + dx] == '#' ? p : (p.x + dx, p.y + dy)).ToList();
                if (seen.Add(Key(next))) {
                    queue.Enqueue((next, steps + 1));
                }
            }
        }
    }
}

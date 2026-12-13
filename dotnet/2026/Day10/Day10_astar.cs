using AdventOfCode;
using Pos = (int x, int y);

public class Year2026_Day10_astar(string inputPath) : Solvable($"{inputPath}/input") {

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
            sol2 *= AStarShared(group.Select(r => robots[r]).ToList());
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

    // A* over the combined positions of all robots; a robot that would hit a wall stays where it is.
    // Lower bound: the largest distance of any robot to its S. The positions are kept as a list
    // and identified by a string key.
    private int AStarShared(List<Pos> start) {
        static string Key(List<Pos> pos) => string.Join(";", pos.Select(p => $"{p.x},{p.y}"));

        // distance from every cell to the S in its area (each robot's area has exactly one S)
        var toShelter = new Dictionary<Pos, int>();
        foreach (var robot in start) {
            var shelter = Bfs(robot).Keys.First(c => maze[c.y][c.x] == 'S');
            foreach (var (cell, d) in Bfs(shelter)) {
                toShelter[cell] = d;
            }
        }
        int LowerBound(List<Pos> pos) => pos.Max(p => toShelter[p]);

        var steps = new Dictionary<string, int> { [Key(start)] = 0 };
        var open = new PriorityQueue<List<Pos>, int>();
        open.Enqueue(start, LowerBound(start));
        while (open.TryDequeue(out var pos, out int f)) {
            int g = steps[Key(pos)];
            int h = LowerBound(pos);
            if (h == 0) {
                return g;
            }
            if (g + h < f) {
                continue;   // outdated queue entry
            }
            foreach (var (dx, dy) in DIRS) {
                var next = pos.Select(p => maze[p.y + dy][p.x + dx] == '#' ? p : (p.x + dx, p.y + dy)).ToList();
                var key = Key(next);
                if (!steps.TryGetValue(key, out int old) || g + 1 < old) {
                    steps[key] = g + 1;
                    open.Enqueue(next, g + 1 + LowerBound(next));
                }
            }
        }
        return -1;   // not reached: every maze of the input has a solution
    }
}

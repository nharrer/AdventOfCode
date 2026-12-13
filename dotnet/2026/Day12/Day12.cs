using AdventOfCode;

public class Year2026_Day12(string inputPath) : Solvable($"{inputPath}/input") {

    private record Room(char Name, char[][] RMap, char[][] MMap);

    private const char START = 'T';
    private const int N = 0, E = 1, S = 2, W = 3;
    private const long INF = long.MaxValue;

    public override (object, object) Solve() {
        List<Room> rooms = ParseRooms();

        var tables = new Dictionary<char, long[,]> { ['.'] = new long[4, 4] };
        for (int level = 0; level <= 9; level++) {
            var below = tables;
            tables = rooms.ToDictionary(room => room.Name, room => BlockTable(level == 0 ? room.MMap : room.RMap, below));
        }

        return (tables[START][W, E], "");    // 941195205437408
    }

    private long[,] BlockTable(char[][] grid, Dictionary<char, long[,]> below) {
        int n = grid.Length, mid = n / 2;
        int Node(int y, int x, int side) => (y * n + x) * 4 + side;

        var edges = Enumerable.Range(0, n * n * 4).Select(_ => new List<(int to, long cost)>()).ToArray();
        void Link(int a, int b, long cost) {
            edges[a].Add((b, cost));
            edges[b].Add((a, cost));
        }

        for (int y = 0; y < n; y++) {
            for (int x = 0; x < n; x++) {
                if (below.TryGetValue(grid[y][x], out long[,]? child)) {
                    for (int a = 0; a < 4; a++) {
                        for (int b = a + 1; b < 4; b++) {
                            if (child[a, b] != INF) {
                                Link(Node(y, x, a), Node(y, x, b), child[a, b]);
                            }
                        }
                    }
                }
                if (x + 1 < n) {
                    Link(Node(y, x, E), Node(y, x + 1, W), 1);
                }
                if (y + 1 < n) {
                    Link(Node(y, x, S), Node(y + 1, x, N), 1);
                }
            }
        }

        int[] openings = [Node(0, mid, N), Node(mid, n - 1, E), Node(n - 1, mid, S), Node(mid, 0, W)];
        var table = new long[4, 4];
        for (int a = 0; a < 4; a++) {
            long[] dist = Dijkstra(edges, openings[a]);
            for (int b = 0; b < 4; b++) {
                table[a, b] = dist[openings[b]];
            }
        }
        return table;
    }

    private long[] Dijkstra(List<(int to, long cost)>[] edges, int start) {
        var dist = new long[edges.Length];
        Array.Fill(dist, INF);
        dist[start] = 0;
        var queue = new PriorityQueue<int, long>();
        queue.Enqueue(start, 0);
        while (queue.TryDequeue(out int node, out long d)) {
            if (d > dist[node]) {
                continue;
            }
            foreach (var (to, cost) in edges[node]) {
                long nd = d + cost;
                if (nd < dist[to]) {
                    dist[to] = nd;
                    queue.Enqueue(to, nd);
                }
            }
        }
        return dist;
    }

    private List<Room> ParseRooms() {
        static char[][] Map(string block) => [.. block.Split('\n').Select(line => line.ToCharArray())];
        return [.. _input
            .Split("\n\n", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Chunk(3)
            .Select(b => new Room(b[0]["Room \"".Length], Map(b[1]), Map(b[2])))];
    }
}

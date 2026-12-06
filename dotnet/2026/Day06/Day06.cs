using AdventOfCode;

public class Year2026_Day06(string inputPath) : Solvable($"{inputPath}/input") {

    static readonly (int x, int y) COORD1 = (47, 30);
    static readonly (int x, int y) COORD2 = (29, 59);
    static readonly (int x, int y) COORD3 = (56, 35);
    static readonly int ID = 2026;

    static readonly (int x, int y)[] NEIGHBORS = [(-1, 0), (1, 0), (0, -1), (0, 1)];

    readonly Dictionary<int, HashSet<int>> links = [];      // id -> ids of its connected lights
    readonly Dictionary<(int x, int y), int> grid = [];     // coord -> id
    readonly Dictionary<int, (int x, int y)> placed = [];   // id -> coord

    public override (object, object) Solve() {
        HashSet<int> Links(int id) => links.TryGetValue(id, out var l) ? l : links[id] = [];
        foreach (var ids in _inputLines.Select(l => l.Split('-', ',').Select(int.Parse).ToArray())) {
            foreach (int c in ids[1..]) {
                Links(ids[0]).Add(c);
                Links(c).Add(ids[0]);
            }
        }

        PlaceLights();

        int minX = grid.Keys.Min(p => p.x), maxX = grid.Keys.Max(p => p.x);
        int minY = grid.Keys.Min(p => p.y), maxY = grid.Keys.Max(p => p.y);
        int sol1 = grid[((minX + maxX) / 2, (minY + maxY) / 2)];

        var sol2 = "";
        var pos1 = placed[1];
        var pos2 = placed[2];
        var pos3 = placed[3];
        foreach (var transpose in new[] { false, true }) {
            foreach (var flipx in new[] { false, true }) {
                foreach (var flipy in new[] { false, true }) {
                    var transform = ((int x, int y) p) => {
                        var (x, y) = transpose ? (p.y, p.x) : p;
                        return (flipx ? -x : x, flipy ? -y : y);
                    };
                    var (x1, y1) = transform(pos1);
                    var (dx, dy) = (COORD1.x - x1, COORD1.y - y1);
                    var move = ((int, int) p) => {
                        var (x, y) = transform(p);
                        return (x + dx, y + dy);
                    };
                    if (move(pos2) == COORD2 && move(pos3) == COORD3) {
                        var (sx, sy) = move(placed[ID]);
                        sol2 = $"{sx},{sy}";
                    }
                }
            }
        }

        return (sol1, sol2);    // 1552; 28,53
    }

    public bool PlaceLights() {
        if (placed.Count == links.Count) {
            return true;
        }

        // pick light with the most already placed connections. Is faster, because a wrong earlier choice then fails right away
        var light = links.Keys
            .Where(l => !placed.ContainsKey(l))
            .MaxBy(l => links[l].Count(placed.ContainsKey));
        var placedLinks = links[light].Where(placed.ContainsKey).ToList();
        IEnumerable<(int x, int y)> candidates = [(0, 0)]; // the very first light goes to (0, 0)
        if (placedLinks.Count > 0) {
            var (ax, ay) = placed[placedLinks[0]];
            candidates = NEIGHBORS.Select(p => (ax + p.x, ay + p.y));
        }

        foreach (var pos in candidates) {
            // skip if taken, or not next to all already placed connections
            if (grid.ContainsKey(pos) || !placedLinks.All(o => Math.Abs(placed[o].x - pos.x) + Math.Abs(placed[o].y - pos.y) == 1)) {
                continue;
            }
            grid[pos] = light;
            placed[light] = pos;
            if (PlaceLights()) {
                return true;
            }
            grid.Remove(pos);   // backtrack
            placed.Remove(light);
        }
        return false;
    }
}

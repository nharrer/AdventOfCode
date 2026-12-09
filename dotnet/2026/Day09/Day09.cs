using AdventOfCode;
using System.Diagnostics;
using SkiaSharp;
using System.Numerics;

public class Year2026_Day09(string inputPath) : Solvable($"{inputPath}/input") {

    private enum Dir { Left, Right, Up, Down }

    static readonly Dir[] DIRS = [Dir.Left, Dir.Right, Dir.Up, Dir.Down];

    static readonly int[] DX = [-1, 1, 0, 0];
    static readonly int[] DY = [0, 0, -1, 1];

    const string SYMBOLS = "-|F7LJ";
    static readonly int[] SYMBOL_VALUES = [3, 2, 5, 7, 11, 13];
    static readonly int[] SYMBOL_EXITS = [0b0011, 0b1100, 0b1010, 0b1001, 0b0110, 0b0101]; // bit order Down Up Right Left.

    static readonly int ALL_SYMBOLS = (1 << SYMBOLS.Length) - 1;

    // mask of symbols that have an exit in direction dir
    static readonly int[] WITH_EXIT = [.. DIRS
        .Select(d => Enumerable.Range(0, SYMBOLS.Length)
        .Where(i => (SYMBOL_EXITS[i] & (1 << (int)d)) != 0).Sum(i => 1 << i))
    ];

    private static Dir Opposite(Dir dir) => (Dir)((int)dir ^ 1);

    private bool Inside(int x, int y) => x >= 0 && x < width && y >= 0 && y < height;

    private bool Blocked(int x, int y) => grid[y][x] == '#';

    private class SearchState {
        public required int[,] Candidates;
        public required bool[,] EdgeRight;  // edge (x,y)-(x+1,y) is known to be part of the loop
        public required bool[,] EdgeDown;   // edge (x,y)-(x,y+1) is known to be part of the loop
        public required int[] SegmentEnd;   // for a segment end cell: the cell id of the other end
        public required int[] SegmentSize;  // for a segment end cell: number of cells in the segment

        public SearchState Clone() => new() {
            Candidates = (int[,])Candidates.Clone(),
            EdgeRight = (bool[,])EdgeRight.Clone(),
            EdgeDown = (bool[,])EdgeDown.Clone(),
            SegmentEnd = (int[])SegmentEnd.Clone(),
            SegmentSize = (int[])SegmentSize.Clone(),
        };
    }

    private char[][] grid = [];
    private int height;
    private int width;
    private int pipeCellCount;

    public override (object, object) Solve() {
        grid = _inputLines.Where(l => l.Length > 0).Select(l => l.ToCharArray()).ToArray();
        height = grid.Length;
        width = grid[0].Length;
        var inputGrid = grid.Select(row => (char[])row.Clone()).ToArray();
        DumpGrid();

        bool change;
        do {
            change = false;
            for (int x = 0; x < width; x++) {
                for (int y = 0; y < height; y++) {
                    if (grid[y][x] != '.') {
                        continue;
                    }
                    int connected = 0;      // bit mask of connected
                    int notConnected = 0;   // bit mask of not connected
                    for (int d = 0; d < 4; d++) {
                        switch (GetExitDirs(x + DX[d], y + DY[d], Opposite((Dir)d))) {
                            case true: connected |= 1 << d; break;
                            case false: notConnected |= 1 << d; break;
                        }
                    }
                    if (BitOperations.PopCount((uint)notConnected) == 2) {
                        connected = 0b1111 & ~notConnected; // remaining directions must be connections
                    }
                    if (BitOperations.PopCount((uint)connected) == 2) {
                        grid[y][x] = SYMBOLS[Array.IndexOf(SYMBOL_EXITS, connected)];
                        change = true;
                    }
                }
            }
            DumpGrid();
        } while (change);

        long sol1 = CountSolution();
        var part1Grid = grid.Select(row => (char[])row.Clone()).ToArray();
        SaveGridPng(Path.Combine(inputPath, "part1.png"), inputGrid, part1Grid);

        var state = Propagate(InitState(), AllCells()) ?? throw new Exception("Contradiction during initial propagation");
        var solution = Search(state) ?? throw new Exception("No solution found");
        for (int y = 0; y < height; y++) {
            for (int x = 0; x < width; x++) {
                if (!Blocked(x, y)) {
                    grid[y][x] = SYMBOLS[BitOperations.TrailingZeroCount(solution.Candidates[y, x])];
                }
            }
        }
        DumpGrid();
        SaveGridPng(Path.Combine(inputPath, "part2.png"), inputGrid, part1Grid);

        long sol2 = CountSolution();

        return (sol1, sol2);    // 8055099007, 8729634752
    }

    private SearchState InitState() {
        pipeCellCount = 0;
        var candidates = new int[height, width];
        // Candidates: bit i = SYMBOLS[i], 0 for '#'
        for (int y = 0; y < height; y++) {
            for (int x = 0; x < width; x++) {
                char c = grid[y][x];
                if (c != '#') {
                    pipeCellCount++;
                    candidates[y, x] = c == '.' ? ALL_SYMBOLS : 1 << SYMBOLS.IndexOf(c);
                }
            }
        }
        // initially every cell is a segment of its own
        return new SearchState {
            Candidates = candidates,
            EdgeRight = new bool[height, width],
            EdgeDown = new bool[height, width],
            SegmentEnd = [.. Enumerable.Range(0, height * width)],
            SegmentSize = [.. Enumerable.Repeat(1, height * width)],
        };
    }

    // Removes candidates whose exits don't match the neighbors or would close a loop too early, until nothing changes.
    private SearchState? Propagate(SearchState state, IEnumerable<(int x, int y)> start) {
        var candidates = state.Candidates;
        var work = new Stack<(int x, int y)>();
        var queued = new bool[height, width];
        void Enqueue(int x, int y) {
            if (!queued[y, x]) {
                work.Push((x, y));
                queued[y, x] = true;
            }
        }
        foreach (var (x, y) in start) {
            Enqueue(x, y);
        }
        while (work.Count > 0) {
            var (x, y) = work.Pop();
            queued[y, x] = false;
            if (Blocked(x, y)) {
                continue;
            }
            int mask = candidates[y, x];
            int newMask = mask;
            foreach (var dir in DIRS) {
                var (canHave, canNotHave) = ExitOptions(candidates, x + DX[(int)dir], y + DY[(int)dir], Opposite(dir));
                if (!canHave) {
                    newMask &= ~WITH_EXIT[(int)dir];
                }
                if (!canNotHave) {
                    newMask &= WITH_EXIT[(int)dir];
                }
            }
            if (newMask != mask) {
                candidates[y, x] = newMask;
                for (int d = 0; d < 4; d++) {
                    if (Inside(x + DX[d], y + DY[d])) {
                        Enqueue(x + DX[d], y + DY[d]);
                    }
                }
            }
            foreach (var dir in DIRS) {
                if ((newMask & ~WITH_EXIT[(int)dir]) == 0) {
                    JoinSegments(state, x, y, dir, Enqueue);
                }
            }
        }
        return state;
    }

    // Marks the edge from (x,y) in direction dir as part of the loop and merges the two segments it connects.
    private bool JoinSegments(SearchState state, int x, int y, Dir dir, Action<int, int> enqueue) {
        int nx = x + DX[(int)dir];
        int ny = y + DY[(int)dir];
        if (!Inside(nx, ny) || Blocked(nx, ny)) {
            return false;
        }
        int ex = Math.Min(x, nx);
        int ey = Math.Min(y, ny);
        var edges = nx != x ? state.EdgeRight : state.EdgeDown;
        if (edges[ey, ex]) {
            return true;
        }
        edges[ey, ex] = true;
        enqueue(nx, ny);

        int a = CellId(x, y);
        int b = CellId(nx, ny);
        int endA = state.SegmentEnd[a];
        int endB = state.SegmentEnd[b];
        if (endA == b) {
            // this edge closes the loop: only allowed if it contains every pipe cell
            return state.SegmentSize[a] == pipeCellCount;
        }
        int size = state.SegmentSize[a] + state.SegmentSize[b];
        state.SegmentEnd[endA] = endB;
        state.SegmentEnd[endB] = endA;
        state.SegmentSize[endA] = size;
        state.SegmentSize[endB] = size;

        if (size > 2 && size < pipeCellCount) {
            int ax = endA % width;
            int ay = endA / width;
            int bx = endB % width;
            int by = endB / width;
            if (Math.Abs(ax - bx) + Math.Abs(ay - by) == 1) {
                var dirAB = DIRS.First(d => DX[(int)d] == bx - ax && DY[(int)d] == by - ay);
                if (!ForbidExit(state, ax, ay, dirAB, enqueue) || !ForbidExit(state, bx, by, Opposite(dirAB), enqueue)) {
                    return false;
                }
            }
        }
        return true;
    }

    private SearchState? Search(SearchState state) {
        var candidates = state.Candidates;

        // branch on the open cell with the fewest candidates
        int bestX = -1;
        int bestY = -1;
        int bestCount = int.MaxValue;
        for (int y = 0; y < height; y++) {
            for (int x = 0; x < width; x++) {
                int count = BitOperations.PopCount((uint)candidates[y, x]);
                if (count > 1 && count < bestCount) {
                    bestCount = count;
                    bestX = x;
                    bestY = y;
                }
            }
        }
        if (bestX < 0) {
            return state;
        }

        for (int i = 0; i < SYMBOLS.Length; i++) {
            if ((candidates[bestY, bestX] & (1 << i)) == 0) {
                continue;
            }
            var next = state.Clone();
            next.Candidates[bestY, bestX] = 1 << i;
            if (Propagate(next, [(bestX, bestY)]) != null) {
                var result = Search(next);
                if (result != null) {
                    return result;
                }
            }
        }
        return null;
    }

    private int CellId(int x, int y) => y * width + x;

    private bool ForbidExit(SearchState state, int x, int y, Dir dir, Action<int, int> enqueue) {
        int mask = state.Candidates[y, x];
        int newMask = mask & ~WITH_EXIT[(int)dir];
        if (newMask == 0) {
            return false;
        }
        if (newMask != mask) {
            state.Candidates[y, x] = newMask;
            enqueue(x, y);
        }
        return true;
    }

    // Can the cell at pos have / not have an exit in direction dir?
    private (bool canHave, bool canNotHave) ExitOptions(int[,] candidates, int x, int y, Dir dir) {
        if (!Inside(x, y) || Blocked(x, y)) {
            return (false, true);
        }
        int mask = candidates[y, x];
        return ((mask & WITH_EXIT[(int)dir]) != 0, (mask & ~WITH_EXIT[(int)dir]) != 0);
    }

    private IEnumerable<(int x, int y)> AllCells() {
        for (int y = 0; y < height; y++) {
            for (int x = 0; x < width; x++) {
                yield return (x, y);
            }
        }
    }

    // Does the cell have an exit in direction dir? null if unknown; outside and '#' have none.
    private bool? GetExitDirs(int x, int y, Dir dir) => !Inside(x, y) ? false : grid[y][x] switch {
        '.' => null,
        '#' => false,
        var c => (SYMBOL_EXITS[SYMBOLS.IndexOf(c)] & (1 << (int)dir)) != 0,
    };

    private long CountSolution() => AllCells()
        .Where(p => SYMBOLS.Contains(grid[p.y][p.x]))
        .Sum(p => SYMBOL_VALUES[SYMBOLS.IndexOf(grid[p.y][p.x])] * (1L + p.y + p.x * 1000));

    // Draws the current grid as pipes, colored by origin: from the input (gray), filled in by the
    // part 1 rule (green), filled in by part 2 (blue). '#' cells are dark squares.
    private void SaveGridPng(string path, char[][] inputGrid, char[][] part1Grid, int cell = 8) {
        using var bitmap = new SKBitmap(width * cell, height * cell);
        using var canvas = new SKCanvas(bitmap);
        canvas.Clear(SKColors.Black);
        using var wall = new SKPaint { Color = new SKColor(70, 70, 70) };
        using var inputPipe = new SKPaint { Color = SKColors.LightGray, StrokeWidth = cell / 3f, StrokeCap = SKStrokeCap.Square };
        using var part1Pipe = new SKPaint { Color = SKColors.LimeGreen, StrokeWidth = cell / 3f, StrokeCap = SKStrokeCap.Square };
        using var part2Pipe = new SKPaint { Color = SKColors.DeepSkyBlue, StrokeWidth = cell / 3f, StrokeCap = SKStrokeCap.Square };
        foreach (var (x, y) in AllCells()) {
            char c = grid[y][x];
            if (c == '#') {
                canvas.DrawRect(x * cell, y * cell, cell, cell, wall);
                continue;
            }
            int i = SYMBOLS.IndexOf(c);
            if (i < 0) {
                continue;
            }
            var paint = inputGrid[y][x] != '.' ? inputPipe : part1Grid[y][x] != '.' ? part1Pipe : part2Pipe;
            float cx = x * cell + cell / 2f;
            float cy = y * cell + cell / 2f;
            for (int d = 0; d < 4; d++) {
                if ((SYMBOL_EXITS[i] & (1 << d)) != 0) {
                    canvas.DrawLine(cx, cy, cx + DX[d] * cell / 2f, cy + DY[d] * cell / 2f, paint);
                }
            }
        }
        using var data = bitmap.Encode(SKEncodedImageFormat.Png, 100);
        File.WriteAllBytes(path, data.ToArray());
    }

    private void DumpGrid() {
        Debug.WriteLine(string.Join(Environment.NewLine, grid.Select(row => new string(row))) + Environment.NewLine);
    }
}

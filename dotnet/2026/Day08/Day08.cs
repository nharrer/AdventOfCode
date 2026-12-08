using AdventOfCode;

public class Year2026_Day08(string inputPath) : Solvable($"{inputPath}/input") {

    public override (object, object) Solve() {
        var seed = _inputLines[0].Split(": ")[1];
        var pwlen = int.Parse(_inputLines[2].Split(": ")[1]);
        long start1 = int.Parse(_inputLines[1].Split(": ")[1]);
        long start2 = start1 + 100000000000000;

        var sol1 = ExtractPassword(seed, start1, pwlen);   // hgtdcwscvstdcvhg
        var sol2 = ExtractPassword(seed, start2, pwlen);   // tsvcwshgcdcwshgt
        return (sol1, sol2);
    }

    private static string ExtractPassword(string seed, long start, int pwlen) {
        var chars = new char[pwlen];
        for (int i = 0; i < pwlen; i++) {
            chars[i] = ExtractCharAt(seed, start - 1 + i);
        }
        return new string(chars);
    }

    private static char ExtractCharAt(string seed, long i) {
        long seedlen = seed.Length;
        while (i >= seedlen) {      // jump back in blocks until we are inside the seed
            long m = i - seedlen;   // need smallest n with n(n+1)/2 > m
            // n^2 + n - 2m = 0 (see https://en.wikipedia.org/wiki/Quadratic_formula)
            long n = (long)((Math.Sqrt(8.0 * m + 1) - 1) / 2) + 1;
            long j = i - (seedlen + n * (n - 1) / 2);
            i = 2 * n - 2 - j;
        }
        return seed[(int)i];
    }
}

using AdventOfCode;

public class Year2026_Day04(string inputPath) : Solvable($"{inputPath}/input") {

    private static readonly char[] alphabet = ['r', 'o', 'y', 'g', 'b', 'v'];

    public override (object, object) Solve() {
        int sol1 = _inputLines.Sum(l => MinMatchingWordLen(l));
        int sol2 = MinMatchingWordLen(string.Join("", _inputLines));
        return (sol1, sol2);   // 8148, 1705
    }

    private int MinMatchingWordLen(string s) {
        for (int n = 1; n <= s.Length; n++) {
            if (WordOfLenExists(s, n)) {
                return n;
            }
        }
        return s.Length;
    }

    private bool WordOfLenExists(string s, int n) {
        var word = new string('?', n).ToCharArray();
        for (int i = 0; i < s.Length; i++) {
            var c = s[i];
            if (c == '?') {
                continue;
            }
            var k = i % n;
            if (word[k] == '?') {
                word[k] = c;
            } else if (word[k] != c) {
                return false;
            }
        }
        return true;
    }
}

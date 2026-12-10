// Step 49: n = N + S*h (child stride 64*S) with S = 729*2^116; direct descents and fixed affine smaller
// origins with forward word of length <= 14, source steps s <= 152; three sample certificates and shares.
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

public static class Step49
{
    static BigInteger stride, n0; static long visits, meetings; static int H, Sx; static SortedDictionary<int, string> first = new SortedDictionary<int, string>();
    static void Dfs(BigInteger A, BigInteger Q, int depth, string word)
    {
        visits++;
        if (depth >= 1 && Q <= stride && A.Sign > 0 && A < n0) { meetings++; if (!first.ContainsKey(H)) first[H] = Sx + "," + depth + "," + word + "," + A + "," + Q; }
        if (depth == 14) return;
        Dfs(A << 1, Q << 1, depth + 1, "0" + word);
        if ((Q % 3).IsZero) { BigInteger num = (A << 1) - 1; if ((num % 3).IsZero) Dfs(num / 3, (Q << 1) / 3, depth + 1, "1" + word); }
    }
    public static string Run()
    {
        BigInteger N = BigInteger.Parse("990653732303799580395522704478831463"), S = BigInteger.Parse("65028972998915297080718154483042622151438893056"); stride = 64 * S;
        StringBuilder sb = new StringBuilder("S=729*2^146 " + (S == 729 * (BigInteger.One << 146)) + " child stride " + stride);
        SortedDictionary<int, int> desc = new SortedDictionary<int, int>(); visits = 0; meetings = 0; first.Clear();
        for (H = 0; H < 64; H++)
        {
            n0 = N + S * H; BigInteger x = n0, y = stride;
            for (Sx = 1; Sx <= 152; Sx++)
            {
                if (!y.IsEven) throw new Exception("parity");
                if (x.IsEven) { x >>= 1; y >>= 1; } else { x = (3 * x + 1) >> 1; y = (3 * y) >> 1; }
                if (x < n0 && y <= stride && !desc.ContainsKey(H)) desc[H] = Sx;
                Dfs(x, y, 0, "");
            }
        }
        SortedSet<int> covered = new SortedSet<int>(desc.Keys); foreach (int k in first.Keys) covered.Add(k);
        sb.Append("\nvisits " + visits + " meetings " + meetings + " descents " + desc.Count + " covered " + covered.Count);
        sb.Append("\ndescent h@s:"); foreach (KeyValuePair<int, int> p in desc) sb.Append(" " + p.Key + "@" + p.Value);
        sb.Append("\nmeeting only:"); foreach (KeyValuePair<int, string> p in first) if (!desc.ContainsKey(p.Key)) sb.Append("\n " + p.Key + ": " + p.Value);
        return sb.ToString();
    }
}

// Asynchronous same-count meetings. A class s + 2^j v (s = 3 mod 4) meets a smaller number at different times if a positive m0 < s and i <= j satisfy
// T^i(m0) = T^j(s) with the same number a of odd steps (m0 among its first i steps, s among its first j): then T^i(m0 + 2^i v) = T^j(s + 2^j v) and m0 + 2^i v < s + 2^j v for all v >= 0.
// Census to depth J with inheritance to subclasses; compared with the synchronous census (i = j only).
using System;
using System.Collections.Generic;
using System.Text;

public static class Async22
{
    public static string Run(int J)
    {
        StringBuilder sb = new StringBuilder(); int N = 1 << J;
        // pass 1: synchronous census, collect the wanted keys (endpoint, odd count) of all residues open under it
        long[] e = new long[N]; byte[] od = new byte[N]; for (int m = 0; m < N; m++) e[m] = m;
        long[][] endAt = new long[J + 1][]; byte[][] oddAt = new byte[J + 1][];
        bool[] settled = new bool[2]; var wanted = new Dictionary<long, int[]>();
        var openSync = new int[J + 1];
        for (int j = 1; j <= J; j++)
        {
            int M = 1 << j;
            for (int m = 1; m < N; m++) { long x = e[m]; if ((x & 1) == 1) { e[m] = (3 * x + 1) / 2; od[m]++; } else e[m] = x / 2; }
            endAt[j] = new long[M]; oddAt[j] = new byte[M]; Array.Copy(e, endAt[j], M); Array.Copy(od, oddAt[j], M);
            var least = new Dictionary<long, int>(M); for (int m = 1; m < M; m++) { long key = e[m] * 64 + od[m]; if (!least.ContainsKey(key)) least[key] = m; }
            bool[] cur = new bool[M];
            for (int s = 3; s < M; s += 4)
            {
                if (j >= 3 && settled[s & ((M >> 1) - 1)]) { cur[s] = true; continue; }
                long y = e[s]; int a = od[s];
                if ((y < s && Math.Pow(2, j) >= Math.Pow(3, a)) || least[y * 64 + a] < s) { cur[s] = true; continue; }
                openSync[j]++; long key2 = y * 64 + a; if (!wanted.ContainsKey(key2)) { int[] arr = new int[J + 1]; for (int q = 0; q <= J; q++) arr[q] = int.MaxValue; wanted[key2] = arr; }
            }
            settled = cur;
        }
        // pass 2: for every m < 2^J and every depth i, record the least m per wanted key and depth
        for (int m = 0; m < N; m++) { e[m] = m; od[m] = 0; }
        for (int i = 1; i <= J; i++)
        {
            for (int m = 1; m < N; m++) { long x = e[m]; if ((x & 1) == 1) { e[m] = (3 * x + 1) / 2; od[m]++; } else e[m] = x / 2; int[] arr; if (wanted.TryGetValue(e[m] * 64 + od[m], out arr) && m < arr[i]) arr[i] = m; }
        }
        // pass 3: census with asynchronous meetings (i <= j)
        settled = new bool[2]; int[] asyncNew = new int[J + 1];
        for (int j = 1; j <= J; j++)
        {
            int M = 1 << j; bool[] cur = new bool[M]; long open = 0;
            for (int s = 3; s < M; s += 4)
            {
                if (j >= 3 && settled[s & ((M >> 1) - 1)]) { cur[s] = true; continue; }
                long y = endAt[j][s]; int a = oddAt[j][s];
                if (y < s && Math.Pow(2, j) >= Math.Pow(3, a)) { cur[s] = true; continue; }
                int[] arr; bool meet = false, async = false;
                if (wanted.TryGetValue(y * 64 + a, out arr)) { bool syncP = arr[j] < s; for (int i = 1; i <= j; i++) if (arr[i] < s) { meet = true; if (i < j && !syncP) async = true; } }
                else { meet = true; }   // not wanted means it was settled synchronously in pass 1 (same inherited state): synchronous meeting exists
                if (meet) { cur[s] = true; if (async) asyncNew[j]++; continue; }
                open++;
            }
            settled = cur;
            if (j >= 12) sb.Append("depth " + j + ": open with asynchronous meetings " + open + " (synchronous census " + openSync[j] + "), settled only by a meeting at an earlier time i<j: " + asyncNew[j] + "\n");
        }
        return sb.ToString();
    }
    public static void Main(string[] args) { int J = args.Length > 0 ? int.Parse(args[0]) : 20; Console.WriteLine(Run(J)); }
}

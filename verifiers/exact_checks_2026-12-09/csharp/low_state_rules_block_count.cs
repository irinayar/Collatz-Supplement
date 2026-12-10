// Second count, by blocks (odd run, even run), with exact integers; and a direct check of the predecessor rule.
using System;
using System.Collections.Generic;
using System.Numerics;

class P
{
    static BigInteger[] p3, p2;
    // number of parity words of length n, every prefix coefficient above 1, not excluded by the chosen rules
    static BigInteger Count(int n, bool ruleA, bool ruleB)
    {
        var start = new BigInteger[n + 1, n + 1]; start[0, 0] = 1; BigInteger total = n == 0 ? 1 : 0;
        for (int i = 0; i < n; i++)
            for (int a = 0; a <= i; a++)
            {
                var ways = start[i, a]; if (ways.IsZero) continue;
                bool low = p3[a] < 2 * p2[i];                       // coefficient at the start of the odd run below 2
                for (int q = 1; i + q <= n; q++)
                {
                    if (i + q == n) { total += ways; break; }       // ends inside the odd run
                    int b = a + q, s = i + q;                        // state after the run
                    for (int j = 1; s + j <= n; j++)
                    {
                        if (!(p3[b] > p2[s + j])) break;             // coefficient has dropped to 1 or below
                        if (ruleA && low && j >= 2) break;
                        if (ruleB && j % 2 == 0 && 2 * p3[b] < 3 * p2[s + j]) break;
                        if (s + j == n) total += ways;               // ends inside the even run
                        else start[s + j, b] += ways;                // next block starts with an odd letter
                    }
                }
            }
        return total;
    }

    static void Main()
    {
        p3 = new BigInteger[1101]; p2 = new BigInteger[1101]; p3[0] = p2[0] = 1;
        for (int i = 1; i <= 1100; i++) { p3[i] = 3 * p3[i - 1]; p2[i] = 2 * p2[i - 1]; }
        foreach (int n in new[] { 6, 22, 100 })
        {
            var N = Count(n, false, false); var A = Count(n, true, false); var AB = Count(n, true, true);
            double r1 = (double)(A * 1000000000 / N) / 1e9, r2 = (double)(AB * 1000000000 / N) / 1e9;
            Console.WriteLine($"n={n,4} N={(n <= 22 ? N.ToString() : "-")} A={(n <= 22 ? A.ToString() : "-")} AB={(n <= 22 ? AB.ToString() : "-")}  ratios {r1:F6} {r2:F6}");
        }
        bool ok = true;
        for (int n = 0; n <= 90; n++) if (Count(n + 6, true, true) < Count(n, false, false)) ok = false;
        Console.WriteLine($"M(n+6) >= N(n) for n = 0..150: {ok}");
        // direct check on integers of both rules, modulo 2^20
        long covered = 0, wrong = 0;
        const int K = 20;
        for (long r = 0; r < (1L << K); r++)
        {
            long x = r + (3L << K), y = x; int a = 0, evenRun = 0; bool seenOdd = false;
            for (int i = 1; i <= K; i++)
            {
                if ((y & 1) == 1) { y = (3 * y + 1) / 2; a++; evenRun = 0; seenOdd = true; } else { y /= 2; evenRun++; }
                if (!(p3[a] > p2[i])) break;
                if (seenOdd && evenRun > 0 && evenRun % 2 == 0 && 2 * p3[a] < 3 * p2[i])
                {
                    covered++; long m = (2 * y - 1) / 3;
                    if ((2 * y - 1) % 3 != 0 || (3 * m + 1) / 2 != y || !(m < x) || (m & 1) == 0) wrong++;
                    break;
                }
            }
        }
        Console.WriteLine($"predecessor rule on integers mod 2^{K}: applications {covered}, failures {wrong}");
    }
}

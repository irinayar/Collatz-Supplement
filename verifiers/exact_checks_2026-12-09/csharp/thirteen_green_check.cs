// First audit of the assessment of L. Green's papers (2026-12-07): independent recomputation.
// (1) Odd n in [2^21, 2^22): share not yet below n after k odd steps F(x)=(3x+1)/2^v (k = 1, 2, 7, 26, 50); share with three valuation-1 steps.
// (2) The map n -> 3n-1 (odd), n/2 (even) on 1..10^7: share of starts ending in the cycles of 1, 5 and 17 (any other cycle reported).
using System;
using System.Collections.Generic;

public static class GreenCheck
{
    public static void Main()
    {
        long lo = 1L << 21, hi = 1L << 22; int[] ks = { 1, 2, 7, 26, 50 }; long[] alive = new long[ks.Length]; long total = 0, r111 = 0;
        for (long n = lo + 1; n < hi; n += 2)
        {
            total++; ulong x = (ulong)n; bool below = false; int ki = 0; bool all1 = true;
            for (int k = 1; k <= 50; k++)
            {
                ulong y = 3 * x + 1; int v = 0; while ((y & 1) == 0) { y >>= 1; v++; } if (k <= 3 && v != 1) all1 = false; x = y;
                if (x < (ulong)n) below = true;
                while (ki < ks.Length && ks[ki] == k) { if (!below) alive[ki]++; ki++; }
            }
            if (all1) r111++;
        }
        Console.Write("odd n in [2^21,2^22): " + total + "; not yet below after k odd steps:");
        for (int i = 0; i < ks.Length; i++) Console.Write(" k=" + ks[i] + ": " + ((double)alive[i] / total).ToString("F5"));
        Console.WriteLine("; first three valuations 1: " + r111 + "/" + total);
        // 3n-1
        int N = 10000000; byte[] cls = new byte[N + 1]; long[] cnt = new long[4]; var others = new HashSet<long>();
        for (int s = 1; s <= N; s++)
        {
            long x = s; var path = new List<long>(); byte c = 0; var seen = new HashSet<long>();
            while (true)
            {
                if (x <= N && x < s && cls[x] != 0) { c = cls[x]; break; }
                if (x == 1 || x == 2) { c = 1; break; }
                if (x == 5 || x == 7 || x == 10 || x == 14 || x == 20) { c = 2; break; }
                if (x == 17 || x == 25 || x == 34 || x == 37 || x == 41 || x == 50 || x == 55 || x == 61 || x == 68 || x == 74 || x == 82 || x == 91 || x == 110 || x == 122 || x == 136 || x == 164 || x == 182 || x == 272) { c = 3; break; }
                if (!seen.Add(x)) { others.Add(x); c = 0; break; }
                x = (x & 1) == 1 ? 3 * x - 1 : x / 2;
            }
            cls[s] = c; if (c > 0) cnt[c]++; else cnt[0]++;
        }
        Console.WriteLine("3n-1 on 1..10^7: cycle of 1: " + ((double)cnt[1] / N).ToString("F4") + ", cycle of 5: " + ((double)cnt[2] / N).ToString("F4") + ", cycle of 17: " + ((double)cnt[3] / N).ToString("F4") + ", other: " + cnt[0] + (others.Count > 0 ? " (new cycle element seen)" : ""));
    }
}

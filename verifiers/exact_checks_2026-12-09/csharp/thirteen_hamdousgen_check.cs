// First audit of the assessment of Hamdous "Methodological Generalization" (2026-12-07): map G_k(n) = n/2^k if 2^k | n, else (1+2^k)n + (2^k - n mod 2^k).
// Checks: one step plus its division equals n + floor(n/2^k) + 1; the cycles other than that of 1 (length, minimum) for k = 2..5; share of 1 <= n <= 2*10^4 reaching 1.
using System;
using System.Collections.Generic;
using System.Numerics;

public static class HamdousGen
{
    public static void Main()
    {
        for (int k = 2; k <= 5; k++)
        {
            long M = 1L << k; int bad = 0;
            for (long n = 1; n < 100000; n++) { if (n % M == 0) continue; long y = (1 + M) * n + (M - n % M); if (y % M != 0 || y / M != n + n / M + 1) bad++; }
            int N = 20000, toOne = 0; var cycles = new Dictionary<BigInteger, int>(); long capHit = 0;
            for (int s = 1; s <= N; s++)
            {
                BigInteger x = s; var seen = new HashSet<BigInteger>(); bool one = false; int steps = 0;
                while (seen.Add(x) && steps < 200000) { if (x == 1) { one = true; break; } x = (x % M == 0) ? x / M : (1 + M) * x + (M - x % M); steps++; }
                if (one) { toOne++; continue; }
                if (steps >= 200000) { capHit++; continue; }
                // x is on a cycle: find its minimum and length
                BigInteger mn = x, y2 = x; int len = 0; do { y2 = (y2 % M == 0) ? y2 / M : (1 + M) * y2 + (M - y2 % M); len++; if (y2 < mn) mn = y2; } while (y2 != x);
                if (!cycles.ContainsKey(mn)) cycles[mn] = len;
            }
            var parts = new List<string>(); foreach (var kv in cycles) parts.Add("min " + kv.Key + " length " + kv.Value);
            Console.WriteLine("k=" + k + ": shortcut identity failures " + bad + "; share of n<=2e4 reaching 1: " + ((double)toOne / N).ToString("F4") + "; other cycles: " + (parts.Count == 0 ? "none" : string.Join("; ", parts)) + (capHit > 0 ? "; step cap hit " + capHit : ""));
        }
        // rational cycle 1/5 under 3x+1 (odd numerator -> 3x+1, even numerator -> x/2)
        long num = 1, den = 5; var path = new List<string>(); for (int i = 0; i < 5; i++) { path.Add(num + "/" + den); if (num % 2 != 0) num = 3 * num + den; else num /= 2; }
        Console.WriteLine("rational orbit: " + string.Join(" -> ", path));
    }
}

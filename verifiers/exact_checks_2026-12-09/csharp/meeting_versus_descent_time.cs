// tau(x) = first j with T^j x on the orbit of a smaller number; sigma(x) = first j with T^j x < x.
using System;
using System.Collections.Generic;

class P
{
    static void Main(string[] args)
    {
        int e = int.Parse(args[0]);
        long N = 1L << e;
        const long Dense = 1L << 31;
        var bits = new ulong[Dense >> 6];
        var big = new HashSet<long>();
        int[] J = { 0, 1, 2, 4, 8, 16, 24, 32, 48, 64, 96, 128 };
        // counts by dyadic block of x
        var tau = new long[e + 1, J.Length]; var sig = new long[e + 1, J.Length]; var tot = new long[e + 1];
        for (long x = 1; x < N; x++)
        {
            int block = 63 - System.Numerics.BitOperations.LeadingZeroCount((ulong)x);
            long v = x; int t = 0, s = -1; int steps = 0;
            while (true)
            {
                if (s < 0 && v < x) s = steps;
                bool seen = v < Dense ? (bits[v >> 6] >> (int)(v & 63) & 1) != 0 : big.Contains(v);
                if (seen) { t = steps; break; }
                if (v < Dense) bits[v >> 6] |= 1UL << (int)(v & 63); else big.Add(v);
                if (v == 1) { t = int.MaxValue; break; }
                v = (v & 1) == 0 ? v >> 1 : (3 * v + 1) >> 1; steps++;
            }
            while (s < 0 && x > 2) { v = (v & 1) == 0 ? v >> 1 : (3 * v + 1) >> 1; steps++; if (v < x) s = steps; }
            tot[block]++;
            for (int i = 0; i < J.Length; i++) { if (t > J[i]) tau[block, i]++; if (s < 0 || s > J[i]) sig[block, i]++; }
        }
        Console.WriteLine($"values above 2^31 stored: {big.Count}");
        foreach (int b in new[] { e - 3, e - 1 })
        {
            Console.WriteLine($"x in [2^{b}, 2^{b + 1}):   J | share not descended | share with no smaller meeting | ratio");
            for (int i = 0; i < J.Length; i++)
            {
                double s = (double)sig[b, i] / tot[b], t = (double)tau[b, i] / tot[b];
                Console.WriteLine($"{J[i],5} | {s:E3} | {t:E3} | {(s > 0 ? t / s : 0):F4}");
            }
        }
    }
}

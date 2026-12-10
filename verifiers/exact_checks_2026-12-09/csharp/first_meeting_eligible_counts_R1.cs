// R1: first smaller-origin meetings among pre-descent prefixes; counts for the registered numbers
// 246,728 eligible prefixes, 3,141 first meetings, 0 lower-odd-count meetings (N=100000, depth<=80);
// Codex: 129 first meetings for starts<=4096, depth<=128 (42 higher-count, 87 same-count-only).
using System;
using System.Collections.Generic;

class P
{
    static void Run(int N, int J, int n0)
    {
        Console.WriteLine($"--- N={N}, depth<=J={J}, smallest start n0={n0} (n0=1 admits n=1,j=1) ---");
        ulong[] cur = new ulong[N + 1];
        int[] a = new int[N + 1];
        for (int m = 1; m <= N; m++) cur[m] = (ulong)m;
        bool[] alive = new bool[N + 1];   // states T^0..T^j all >= n
        bool[] met = new bool[N + 1];
        for (int n = n0; n <= N; n++) alive[n] = true;
        double[] logP = new double[N + 1];
        int[] firstAnyMeet = new int[N + 1];

        long eligAll = 0, eligUntilMeet = 0, eligUntilMeetStrict = 0, pOver3 = 0;
        long firstMeet = 0, higher = 0, sameOnly = 0, lowerOnly = 0, withLower = 0, anyLowerAllEligible = 0;
        int maxFirstDepth = 0;
        var list = new List<(int n, int j, ulong y, int aN, string cls)>();
        var dict2 = new Dictionary<ulong, UInt128>(N * 2);
        double log3 = Math.Log(3.0);

        for (int j = 1; j <= J; j++)
        {
            for (int m = 1; m <= N; m++)
            {
                ulong x = cur[m];
                if ((x & 1UL) == 1UL)
                {
                    if (x > (ulong.MaxValue - 1) / 3) throw new Exception("overflow");
                    logP[m] += Math.Log(1.0 + 1.0 / (3.0 * x));
                    x = (3 * x + 1) / 2; a[m]++;
                }
                else x /= 2;
                cur[m] = x;
            }
            for (int n = n0; n <= N; n++) if (alive[n] && (cur[n] < (ulong)n || (n == 1 && j >= 2))) alive[n] = false;
            dict2.Clear();
            for (int n = 1; n <= N; n++)
            {
                ulong y = cur[n];
                bool smaller = false, hi = false, same = false, lo = false;
                UInt128 M;
                if (dict2.TryGetValue(y, out M))
                {
                    smaller = true;
                    int an = a[n];
                    UInt128 below = (an == 0) ? (UInt128)0 : (M & ((UInt128.One << an) - 1));
                    UInt128 above = (an >= 127) ? (UInt128)0 : (M >> (an + 1));
                    lo = below != 0; hi = above != 0; same = ((M >> an) & 1) != 0;
                }
                else M = 0;
                dict2[y] = M | (UInt128.One << a[n]);
                if (n < n0) continue;
                if (smaller && firstAnyMeet[n] == 0) firstAnyMeet[n] = j;
                if (!alive[n]) continue;
                eligAll++;
                if (logP[n] >= log3 - 1e-9) pOver3++;
                if (!met[n]) { eligUntilMeet++; if (!smaller) eligUntilMeetStrict++; }
                if (smaller)
                {
                    if (lo) anyLowerAllEligible++;
                    if (!met[n])
                    {
                        met[n] = true; firstMeet++;
                        if (hi) higher++; else if (same) sameOnly++; else lowerOnly++;
                        if (lo) withLower++;
                        if (j > maxFirstDepth) maxFirstDepth = j;
                        list.Add((n, j, y, a[n], hi ? "higher" : same ? "same-only" : "lower-only"));
                    }
                }
            }
        }
        Console.WriteLine($"eligible (n>=3, j=1..{J}, all states >= n)               : {eligAll}   (+ j=0: {eligAll + (N - 2)})");
        Console.WriteLine($"eligible, counted up to and incl. first meeting           : {eligUntilMeet}");
        Console.WriteLine($"eligible, counted strictly before first meeting           : {eligUntilMeetStrict}");
        Console.WriteLine($"eligible prefixes with P_j >= 3 (should be 0)             : {pOver3}");
        Console.WriteLine($"first pre-descent smaller-origin meetings                 : {firstMeet}");
        Console.WriteLine($"  with a higher-count partner                             : {higher}");
        Console.WriteLine($"  same-count, no higher-count partner                     : {sameOnly}");
        Console.WriteLine($"  only fewer-count partners                               : {lowerOnly}");
        Console.WriteLine($"  first meetings having ANY fewer-count partner           : {withLower}");
        Console.WriteLine($"eligible (n,j) with ANY smaller fewer-count partner       : {anyLowerAllEligible}");
        Console.WriteLine($"max first-meeting depth                                    : {maxFirstDepth}");
        var dist = new SortedDictionary<int, int>();
        foreach (var f in list) { dist.TryGetValue(f.j, out int c); dist[f.j] = c + 1; }
        Console.WriteLine("first-meeting depth histogram: " + string.Join(" ", dist));
        int shown = 0;
        foreach (var f in list) if (shown++ < 8) Console.WriteLine($"   n={f.n} j={f.j} y={f.y} a={f.aN} {f.cls}");
        long any = 0; for (int n = 3; n <= N; n++) if (firstAnyMeet[n] > 0) any++;
        Console.WriteLine($"n with ANY smaller meeting within depth {J} (pre-descent or not): {any}");
    }

    static void Main()
    {
        Run(4096, 128, 3); Run(4096, 128, 1);
        Run(100000, 80, 3); Run(100000, 80, 1);
    }
}

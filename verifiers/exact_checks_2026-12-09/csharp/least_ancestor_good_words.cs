// Lower-bound construction: good words with k=3n odd letters in l=4n, multiplicity of their classes, union measure.
using System;
using System.Collections.Generic;
using System.Numerics;
using BitOperations = System.Numerics.BitOperations;

class P
{
    static void Main()
    {
        for (int n = 1; n <= 6; n++)
        {
            int k = 3 * n, l = 4 * n;
            long M = 1; for (int i = 0; i < k; i++) M *= 3;
            var count = new Dictionary<long, int>();
            long good = 0, all = 0, worstUnum = 0; bool paths = true; var Us = new HashSet<long>();
            for (long w = 0; w < (1L << l); w++)
            {
                if (BitOperations.PopCount((ulong)w) != k) continue;
                all++;
                long U = 0, p3 = 1, p2 = 1; int ones = 0; bool ok = true;
                for (int i = 0; i < l; i++)
                {
                    if ((w >> i & 1) != 0) { U = 3 * U + p2; ones++; p3 *= 3; }
                    p2 *= 2;
                    if (p3 < p2) { ok = false; break; }
                }
                if (!ok) continue;
                good++; Us.Add(U);
                if (U > worstUnum) worstUnum = U;
                // class x = U 2^{-l} mod 3^k, and forward check with one large member
                BigInteger inv = BigInteger.ModPow((BigInteger.One << l) % M, M / 3 * 2 - 1, M);
                long r = (long)(U % M * inv % M);
                count[r] = count.GetValueOrDefault(r) + 1;
                if (n <= 3)
                {
                    BigInteger x = r + (BigInteger)M * 1000000, m = ((BigInteger.One << l) * x - U) / M, y = m;
                    if (((BigInteger.One << l) * x - U) % M != 0) paths = false;
                    for (int i = 0; i < l; i++) { if ((int)(y % 2) != (int)(w >> i & 1)) paths = false; y = y.IsEven ? y / 2 : (3 * y + 1) / 2; }
                    if (y != x || !(m * BigInteger.Pow(27, n) < x * BigInteger.Pow(16, n))) paths = false;
                }
            }
            int mult = 0; foreach (var c in count.Values) mult = Math.Max(mult, c);
            double measure = (double)count.Count / M;
            double bound = Math.Pow(16.0 / 27, 2 * n) / (4.0 * n * n * (4 * n + 1));
            Console.WriteLine($"n={n}: good {good} >= C/l {(double)all / l:F1}; distinct U {Us.Count == good}; max U/3^k {(double)worstUnum / M:F3} <= n; max per class {mult} <= {n}; union {measure:F6} >= bound {bound:F6}; paths {paths}; ok {good * l >= all && mult <= n && measure >= bound && (double)worstUnum / M <= n && paths}");
        }
        foreach (double th in new[] { 1.0, 1.5, 2.0 }) Console.WriteLine($"theta {th}: 2^-theta + (3/2)^theta/3 = {Math.Pow(2, -th) + Math.Pow(1.5, th) / 3:F6}");
    }
}


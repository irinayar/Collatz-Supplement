using System;
using System.Collections.Generic;
using System.Numerics;

class P
{
    static void Main()
    {
        const int K = 12;
        long M = 1; for (int i = 0; i < K; i++) M *= 3;
        foreach (int J in new[] { 1, 2, 4, 5, 8, 10 })
        {
            double total = 0; int N = 0;
            for (int w = 0; w < (1 << J); w++)
            {
                int a0 = 0; long cw = 0; long pw = 1; bool survive = true;
                for (int i = 0; i < J; i++) { if ((w >> i & 1) == 1) { a0++; cw = 3 * cw + (1L << i); pw *= 3; } if (pw <= (1L << (i + 1))) { survive = false; break; } }
                if (!survive) continue;
                int j = J; string label = "w=" + w;
                var hit = new bool[M];
            long words = 0;
            var p3 = new long[40]; p3[0] = 1; for (int i = 1; i < 40; i++) p3[i] = p3[i - 1] * 3;
            // z has 2^j 3^k m = A x + B, A = 2^l 3^a0
            void Walk(long A, long B, int l, int k)
            {
                int p = l - j, q = k - a0;
                long up = (p > 0 ? 1L << p : 1) * (q < 0 ? p3[-q] : 1), dn = (p < 0 ? 1L << -p : 1) * (q > 0 ? p3[q] : 1);
                if (up == dn && B < 0 && B % ((1L << j) * p3[k]) == 0) { Array.Fill(hit, true); return; }
                if (up < dn)
                {
                    if (q <= 0) { Array.Fill(hit, true); return; }
                    long mod = p3[q], pa = p3[a0];
                    if (B % pa != 0) return;
                    long a1 = (A / pa) % mod, b1 = ((B / pa) % mod + mod) % mod;
                    long inv = (long)System.Numerics.BigInteger.ModPow(a1, mod / 3 * 2 - 1, mod);
                    long r = (long)((System.Numerics.BigInteger)(mod - b1) % mod * inv % mod);
                    for (long t = r; t < M; t += mod) hit[t] = true;
                    words++;
                    return;
                }
                int pn = l + 1 - j;
                if (pn <= 0 || (1L << pn) < p3[K])
                {
                    Walk(2 * A, 2 * B, l + 1, k);
                    if (q + 1 <= K)
                    {
                        long B2 = 2 * B - (1L << j) * p3[k];
                        if (B2 % p3[Math.Min(k + 1, a0)] == 0) Walk(2 * A, B2, l + 1, k + 1);
                    }
                }
            }
            Walk(p3[a0], cw, 0, 0);

                long cnt = 0; foreach (var h in hit) if (h) cnt++;
                total += 1 - (double)cnt / M; N++;
            }
            Console.WriteLine($"J={J}: surviving words {N}; average of 1 - lower union (an upper bound for a_J/s_J) = {total / N:F4}");
        }
    }
}
// Smaller meetings at T^j(x): direct integer counts, and exact ternary measures of falling backward words.
using System;
using System.Collections.Generic;

class P
{
    static void Main()
    {
        // 1) direct counts. minOrigin(v) = least m whose orbit contains v.
        const int N = 1 << 24, Cap = 1 << 26;
        var mo = new int[Cap];
        for (int m = 1; m < Cap; m++)
        {
            if (mo[m] != 0) continue;
            long v = m; int guard = 0;
            while (guard++ < 100000)
            {
                if (v < Cap) { if (mo[v] != 0) break; mo[v] = m; }
                v = (v & 1) == 0 ? v >> 1 : (3 * v + 1) >> 1;
            }
        }
        // an orbit starting at m also covers every point after it; points < Cap are all set by the least m reaching them
        for (int e = 16; e <= 24; e += 2)
        {
            int n = 1 << e; long a = 0, b = 0, odd = 0, c = 0, three = 0;
            for (int x = 1; x < n; x++)
            {
                if (mo[x] < x) a++;
                if ((x & 1) == 1)
                {
                    odd++; long y = (3L * x + 1) / 2; if (mo[y] < x) b++;
                    if ((x & 3) == 3) { three++; long z = (9L * x + 5) / 4; if (mo[z] < x) c++; }
                }
            }
            Console.WriteLine($"N=2^{e}: at x {(double)a / (n - 1):F6}; at T(x), odd x {(double)b / odd:F6}; at T^2(x), x=3 mod 4 {(double)c / three:F6}");
        }
        // 2) exact union measures with at most K further odd reversals, residues of x modulo 3^K
        const int K = 15;
        long M = 1; for (int i = 0; i < K; i++) M *= 3;
        foreach (var (j, a0, cw, label) in new[] { (0, 0, 0L, "x"), (1, 1, 1L, "T x, x odd"), (2, 2, 5L, "T^2 x, x=3 mod 4") })
        {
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
                    if (q <= 0) throw new Exception("falling word without 3-adic condition: " + label);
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
            Console.WriteLine($"measure at {label}, K={K}: {cnt}/3^{K} = {(double)cnt / M:F6}  ({words} words)");
        }
    }
}

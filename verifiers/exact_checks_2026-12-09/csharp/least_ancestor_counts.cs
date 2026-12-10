// Law of the least ancestor A(x): direct shares of A(x) < x/t, and exact unions of the classes with 2^l/3^k <= 1/t.
using System;
using System.Numerics;

class P
{
    static void Main()
    {
        const int Cap = 1 << 26;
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
        Console.WriteLine("t : share of x with A(x) < x/t, and share*t^2 (x < 2^20, 2^22, 2^24)");
        foreach (int t in new[] { 1, 2, 4, 8, 16, 32, 64, 128 })
        {
            var s = $"{t,4}";
            foreach (int e in new[] { 20, 22, 24 })
            {
                long n = 1 << e, a = 0;
                for (long x = 1; x < n; x++) if ((long)mo[x] * t < x) a++;
                double f = (double)a / (n - 1);
                s += $" | {f:F6} {f * t * t:F3}";
            }
            Console.WriteLine(s);
        }
        // exact unions with at most K odd reversals
        const int K = 15;
        var p3 = new long[K + 2]; p3[0] = 1; for (int i = 1; i <= K + 1; i++) p3[i] = p3[i - 1] * 3;
        long M = p3[K];
        foreach (int t in new[] { 1, 2, 4, 8, 16 })
        {
            var hit = new bool[M];
            // m = (A x - U)/3^k with A = 2^l; class A x = U mod 3^k
            void Walk(long A, long U, int k)
            {
                if (k >= 1 && (double)A * t <= p3[k])
                {
                    long mod = p3[k];
                    long inv = (long)BigInteger.ModPow(A % mod, mod / 3 * 2 - 1, mod);
                    long r = (long)((BigInteger)(U % mod) * inv % mod);
                    for (long y = r; y < M; y += mod) hit[y] = true;
                    return;
                }
                if ((double)A * 2 * t > p3[K]) return;                 // can never satisfy the bound with k <= K
                Walk(2 * A, 2 * U, k);                                // doubling: 2m
                if (k < K) Walk(2 * A, 2 * U + p3[k], k + 1);         // odd reversal (2m-1)/3
            }
            Walk(1, 0, 0);
            long cnt = 0; foreach (var h in hit) if (h) cnt++;
            double f = (double)cnt / M;
            Console.WriteLine($"c=1/{t}: lower union {cnt}/3^{K} = {f:F6}, times t^2 {f * t * t:F3}");
        }
    }
}

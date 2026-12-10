// Second implementation: memoised depth-first recursion in double; "zero" mode must reproduce the exact lower union.
using System;
using System.Collections.Generic;

class P
{
    static void Main()
    {
        double lg3 = Math.Log2(3);
        foreach (var (K, zero) in new[] { (8, false), (10, false), (12, false) })
            foreach (var (shift, label, mod3) in new[] { (0.0, "delta", -1), (Math.Log2(1.5), "odd x at T x", 2) })
            {
                long[] p3 = new long[K + 1]; p3[0] = 1; for (int i = 1; i <= K; i++) p3[i] = 3 * p3[i - 1];
                double Lam(int k, int l) => shift + l - k * lg3;                   // log2 of the coefficient
                var gm = new Dictionary<(int, int), double>();
                double G(int k, int l)                                             // first-moment bound from the coefficient alone
                {
                    if (k >= 1 && Lam(k, l) < -1e-12) return 1;
                    if (k >= 150 || Lam(k, l) > 14) return zero ? 0 : Math.Min(1, Math.Pow(2, -2 * Lam(k, l)));
                    if (gm.TryGetValue((k, l), out var v)) return v;
                    v = Math.Min(1, G(k, l + 1) + G(k + 1, l + 1) / 3); gm[(k, l)] = v; return v;
                }
                var memo = new Dictionary<(int, long, int), double>();
                double V(int k, long z, int l)
                {
                    if (k >= 1 && Lam(k, l) < -1e-12) return 1;
                    if (k == K) return zero ? 0 : G(k, l);
                    if (Lam(k, l) > 24) return zero ? 0 : Math.Min(1, Math.Pow(3, K - k) * Math.Pow(2, -2 * Lam(k, l)));
                    if (memo.TryGetValue((k, z, l), out var v)) return v;
                    long n = p3[K - k];
                    v = V(k, 2 * z % n, l + 1);
                    if (z % 3 == 2) v += V(k + 1, (2 * z - 1) / 3 % p3[K - k - 1], l + 1);
                    v = Math.Min(1, v); memo[(k, z, l)] = v; return v;
                }
                double sum = 0; long count = 0;
                for (long z = 0; z < p3[K]; z++) { if (mod3 >= 0 && z % 3 != mod3) continue; sum += V(0, z, 0); count++; }
                Console.WriteLine($"K={K} {(zero ? "unknown=0 (lower union)" : "upper bound")} {label}: {sum / count:F6}");
            }
    }
}

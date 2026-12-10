// Second computation: each stopped word gives its class by a closed affine formula; union by an antichain of classes.
using System;
using System.Collections.Generic;

class P
{
    const int D = 18;
    static long[] p3 = new long[40];
    static long MulMod(long a, long b, long m) => (long)((System.Int128)a * b % m);
    static long Inv(long a, long m) { long g = m, x = 0, x1 = 1, aa = ((a % m) + m) % m; while (aa != 0) { long q = g / aa; (g, aa) = (aa, g - q * aa); (x, x1) = (x1, x - q * x1); } return ((x % m) + m) % m; }
    static void Main()
    {
        p3[0] = 1; for (int i = 1; i < 40; i++) p3[i] = 3 * p3[i - 1];
        long top = p3[D];
        var lists = new List<long>[2, D + 1]; for (int t = 0; t < 2; t++) for (int k = 0; k <= D; k++) lists[t, k] = new List<long>();
        var inv2 = new long[80]; inv2[0] = 1; long half = Inv(2, top); for (int i = 1; i < 80; i++) inv2[i] = MulMod(inv2[i - 1], half, top);
        // class of x on which a word with len letters, k odd, offset C applies to G = 4^s x + (4^s - 1)/3
        void Emit(int type, int s, int len, int k, long C)
        {
            long m = p3[k], fourS = 1, g = 0; for (int i = 0; i < s; i++) { g = (4 * g + 1) % m; fourS = 4 * fourS % m; }
            long G = MulMod(C % m, inv2[len] % m, m);
            lists[type, k].Add(MulMod((G - g + m) % m, Inv(fourS, m), m));
        }
        // depth first over words; stop at the first word with 2^(2s + len) < 3^k
        void Walk(int type, int s, int len, int k, long C)
        {
            foreach (int odd in new[] { 0, 1 })
            {
                int l2 = len + 1, k2 = k + odd; if (k2 > D) continue;
                long C2 = odd == 1 ? (2 * C + p3[k]) : 2 * C; C2 %= p3[D + 1];
                // an odd letter is legal on one third of the class only when the value there is 2 mod 3; for these affine forms it always is solvable
                if (Math.Pow(2, 2 * s + l2) < p3[k2]) { Emit(type, s, l2, k2, C2); continue; }
                if (Math.Pow(2, 2 * s + l2) < Math.Pow(3, D)) Walk(type, s, l2, k2, C2);
            }
        }
        for (int s = 1; Math.Pow(4, s) < Math.Pow(3, D); s++) Walk(0, s, 0, 0, 0);
        Walk(1, 0, 0, 0, 0);
        long Cells(params int[] types)
        {
            var kept = new HashSet<long>[D + 1]; long total = 0;
            for (int k = 0; k <= D; k++)
            {
                kept[k] = new HashSet<long>();
                foreach (int t in types)
                    foreach (long r in lists[t, k])
                    {
                        bool cov = false; for (int j = 0; j <= k && !cov; j++) cov = kept[j].Contains(r % p3[j]);
                        if (!cov) { kept[k].Add(r); total += p3[D - k]; }
                    }
            }
            return total;
        }
        long d = Cells(0), a = Cells(1), u = Cells(0, 1);
        for (int t = 0; t < 2; t++) { double mass = 0; for (int k = 0; k <= D; k++) mass += lists[t, k].Count / (double)p3[k]; Console.WriteLine($"first-word mass with at most {D} odd letters, type {t}: {mass:F9}"); }
        Console.WriteLine($"cells of 3^18: detours {d}, ancestors {a}, both {u}");
        Console.WriteLine($"shares: {(double)d / top:F9}, {(double)a / top:F9}, {(double)u / top:F9}");
    }
}

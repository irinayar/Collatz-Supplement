// (1) overlap bound between good-word unions with k and k+t odd letters; (2) run counts at x=81; run-budget cutoffs.
using System;
using System.Collections.Generic;
using System.Numerics;

class P
{
    static long[] p3 = new long[30];
    static List<(long U, int[] pos)> Good(int k, int l, int B)
    {
        var res = new List<(long, int[])>(); var pos = new int[k];
        void Rec(int i, int from, long U)
        {
            if (i == k) { res.Add((U, (int[])pos.Clone())); return; }
            for (int p = from; p <= l - (k - i) && 2 * p <= 3 * (i + 1) + 2 * B; p++) { pos[i] = p; Rec(i + 1, p + 1, 3 * U + (1L << p)); }
        }
        Rec(0, 0, 0); return res;
    }
    static long Inv(long a, long m) { long g = m, x = 0, x1 = 1, a1 = a % m; while (a1 != 0) { long q = g / a1; (g, a1) = (a1, g - q * a1); (x, x1) = (x1, x - q * x1); } return ((x % m) + m) % m; }
    static long MulMod(long a, long b, long m) => (long)((BigInteger)a * b % m);
    static void Main()
    {
        p3[0] = 1; for (int i = 1; i < 30; i++) p3[i] = 3 * p3[i - 1];
        bool all = true;
        foreach (int B in new[] { 1, 2 })
            foreach (int L in new[] { 1, 2 })                       // c = 2^-L
                for (int k = 4; k <= 9; k++)
                    for (int t = 1; t <= 5 && k + t <= 13; t++)
                    {
                        int k2 = k + t, l = (int)Math.Floor(k * Math.Log2(3) - L), l2 = (int)Math.Floor(k2 * Math.Log2(3) - L);
                        if (l < k || l2 < k2) continue;
                        double K = Math.Pow(2, B) * 17.0;
                        var G = Good(k, l, B); var G2 = Good(k2, l2, B);
                        if (G.Count == 0 || G2.Count == 0) continue;
                        // union of classes, as residues modulo 3^k2
                        long M = p3[k2];
                        var U1 = new HashSet<long>(); foreach (var w in G) U1.Add(MulMod(w.U, Inv(1L << l, p3[k]), p3[k]));
                        var U2 = new HashSet<long>(); foreach (var w in G2) U2.Add(MulMod(w.U, Inv(1L << l2, M), M));
                        long both = 0; foreach (var r in U2) if (U1.Contains(r % p3[k])) both++;
                        double exact = (double)both / M;
                        // bound: |G_k| 3^-k * sum_p C(p,t) 3^-t * (number of e) where heads have length p = position of the (t+1)-th odd letter
                        double bound = 0;
                        for (int p = t; 2 * p <= 3 * (t + 1) + 2 * B && p < l2; p++)
                        {
                            double comb = 1; for (int i = 0; i < t; i++) comb = comb * (p - i) / (i + 1);
                            double lam = Math.Pow(2, p) / p3[t];
                            bound += (double)G.Count / p3[k] * comb / p3[t] * (4 * K / lam + 4 * K + 1);
                        }
                        // structural checks on every compatible pair: suffix offset, exponent shift and congruence
                        long pairs = 0;
                        var byClass = new Dictionary<long, List<long>>(); foreach (var w in G) { long r = MulMod(w.U, Inv(1L << l, p3[k]), p3[k]); if (!byClass.ContainsKey(r)) byClass[r] = new List<long>(); byClass[r].Add(w.U); }
                        foreach (var w2 in G2)
                        {
                            int p = w2.pos[t]; long Us = 0; for (int j = t; j < k2; j++) Us = 3 * Us + (1L << (w2.pos[j] - p));
                            if ((BigInteger)Us << p > w2.U) all = false;
                            int ls = l2 - p; long rs = MulMod(Us, Inv(1L << ls, p3[k]), p3[k]);
                            long r2 = MulMod(w2.U, Inv(1L << l2, M), M);
                            if (r2 % p3[k] != rs) all = false;                     // class of the word lies in the class of its suffix
                            if (byClass.TryGetValue(rs, out var list))
                                foreach (var Uw in list) { pairs++; int d = ls - l; BigInteger diff = d >= 0 ? Us - ((BigInteger)Uw << d) : ((BigInteger)Us << -d) - Uw; if (diff % p3[k] != 0) all = false; }
                        }
                        if (exact > bound) all = false;
                        if (B == 2 && L == 2 && k == 8) Console.WriteLine($"k={k} t={t}: |G|={G.Count},{G2.Count} overlap {exact:E3} <= bound {bound:E3}; product of measures {(double)U1.Count / p3[k] * U2.Count / M:E3}; pairs {pairs}");
                    }
        Console.WriteLine($"overlap structure checks all ok: {all}");
        // x = 81
        for (int m = 55; m < 81; m += 2)
        {
            long v = m; int r = 0, odd = 0, runs = 0; bool prev = false;
            while (v >= 81 || r == 0)
            {
                bool o = (v & 1) == 1; if (o) { odd++; if (!prev) runs++; } prev = o;
                v = o ? (3 * v + 1) / 2 : v / 2; r++;
                if (v == 244) { Console.WriteLine($"x=81 origin {m}: reaches 244, proper length {r + 1}, odd inputs {odd}, odd runs {runs}"); break; }
                if (v < 81) break;
            }
        }
        foreach (long x in new long[] { 81, 100001 })
        {
            BigInteger U = x - 1; int A = 0; var s = new List<string>();
            for (int R = 1; R <= 6; R++) { int K = (int)U.GetBitLength() - 1; A += K; s.Add((2 * A - 1).ToString()); U = (BigInteger.Pow(3, K) + 1) / 2; }
            Console.WriteLine($"cutoffs x={x}: {string.Join(", ", s)}");
        }
    }
}

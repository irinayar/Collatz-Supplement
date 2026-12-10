// U092: supporting details of the layered phase-weight theorem (K627), exact integers.
// (1) the W-1 = 47 cuts 1 - {i beta}, 1<=i<48, beta = log2 3, are distinct and give exactly 48 cells; (2) at the upper endpoint theta* of every cell the weights
// F_i = 2^(-theta*) 2^(e_i) / 3^i are exact rationals with 1/2 <= F_i <= 1, where 2^(-theta*) = 3^c/2^(d(c)+1) at the cut c and 1/2 at theta* = 1;
// (3) the remainder of the truncated logarithm series; (4) a valuation word fixes the odd start modulo 2^(s+1) (exhaustive for small words).
using System;
using System.Numerics;
using System.Text;

public static class PhaseCells
{
    static int D(int i) { // floor(i * log2 3), exactly: largest d with 2^d <= 3^i
        BigInteger t = BigInteger.Pow(3, i); int d = 0; while ((BigInteger.One << (d + 1)) <= t) d++; return d; }

    public static string Run()
    {
        StringBuilder sb = new StringBuilder();
        const int W = 48;
        int[] d = new int[W]; for (int i = 0; i < W; i++) d[i] = D(i);
        // cut_i = 1 - {i beta}; x_i = 3^i / 2^d(i) = 2^{ {i beta} } in [1,2); cut_i < cut_j  iff  x_i > x_j
        bool distinct = true; for (int i = 1; i < W; i++) for (int j = i + 1; j < W; j++) { if (BigInteger.Pow(3, i) * (BigInteger.One << d[j]) == BigInteger.Pow(3, j) * (BigInteger.One << d[i])) distinct = false; }
        sb.Append("cuts 1-{i beta}, 1<=i<48: pairwise distinct: " + distinct + "\n");
        // order cuts increasingly: index list sorted by decreasing x_i
        int[] ord = new int[W - 1]; for (int i = 1; i < W; i++) ord[i - 1] = i;
        Array.Sort(ord, (p, q) => { BigInteger l = BigInteger.Pow(3, p) * (BigInteger.One << d[q]); BigInteger r = BigInteger.Pow(3, q) * (BigInteger.One << d[p]); return -l.CompareTo(r); });
        // cells: (previous cut, cut_m] for m = 0..46 and (last cut, 1]; upper endpoint factor 2^{-theta*}
        int cells = 0; bool allIn = true; long checks = 0;
        for (int m = 0; m <= W - 1; m++)
        {
            // upper endpoint: cut ord[m] (m < 47) or 1
            BigInteger fn, fd; // 2^{-theta*} = fn/fd
            if (m < W - 1) { fn = BigInteger.Pow(3, ord[m]); fd = BigInteger.One << (d[ord[m]] + 1); } else { fn = 1; fd = 2; }
            for (int i = 0; i < W; i++)
            {
                // e_i = d(i) + 1 if cut_i < theta* (cut_i is an earlier cut of this cell's boundary), else d(i); for i = 0, e_0 = 0
                int e = d[i]; if (i > 0) { for (int t = 0; t < m; t++) if (ord[t] == i) e = d[i] + 1; }
                // F_i = fn/fd * 2^e / 3^i
                BigInteger num = fn * (BigInteger.One << e), den = fd * BigInteger.Pow(3, i);
                checks++; if (!(num * 2 >= den && num <= den)) allIn = false;   // 1/2 <= F_i <= 1
            }
            cells++;
        }
        sb.Append("cells " + cells + " (expected 48); weights F_i for i<48 in [1/2,1] at every upper endpoint: " + allIn + " (" + checks + " exact checks)\n");
        // (3) series remainder: ln((1+t)/(1-t)) = 2 sum_{i>=0} t^(2i+1)/(2i+1); terms 0..119 kept; remainder < 2 t^241 / (241 (1-t^2))
        foreach (int den in new int[] { 3, 2 })
        {
            // t = 1/den; remainder bound as a rational; show it is below 10^-70
            BigInteger tn = 1, td = den; BigInteger rn = 2 * BigInteger.Pow(tn, 241); BigInteger rd = 241 * BigInteger.Pow(td, 241) * (td * td - 1) / (td * td);
            // compare rn/rd < 10^-70 using integers: rn*10^70 < rd  (rd may be non-integer if (td^2-1)/td^2 not integer; use exact fraction)
            BigInteger rdNum = 241 * BigInteger.Pow(td, 241) * (td * td - 1), rdDen = td * td;      // rd = rdNum / rdDen
            bool small = rn * BigInteger.Pow(10, 70) * rdDen < rdNum;
            sb.Append("series remainder after 120 terms, t=1/" + den + ": < 10^-70: " + small + "\n");
        }
        // (4) exhaustive check: words (a_1..a_n), a_l in 1..3, n <= 5: exactly one odd start modulo 2^(s+1) realises the valuations
        long words = 0, bad = 0;
        for (int n = 1; n <= 5; n++)
        {
            int total = 1; for (int i = 0; i < n; i++) total *= 3;
            for (int w = 0; w < total; w++)
            {
                int[] a = new int[n]; int x = w, s = 0; for (int i = 0; i < n; i++) { a[i] = 1 + x % 3; x /= 3; s += a[i]; }
                long mod = 1L << (s + 1); int hits = 0; long firstHit = -1;
                for (long v0 = 1; v0 < mod; v0 += 2)
                {
                    long v = v0; bool ok = true;
                    for (int i = 0; i < n && ok; i++) { long y = 3 * v + 1; int val = 0; while ((y & 1) == 0) { y >>= 1; val++; } if (val != a[i]) ok = false; v = y; }
                    if (ok) { hits++; firstHit = v0; }
                }
                // predicted class: v0 = 3^{-n} (2^s - c) mod 2^(s+1)
                BigInteger c = 0; int pre = 0; for (int t = 0; t < n; t++) { c += BigInteger.Pow(3, n - 1 - t) * (BigInteger.One << pre); pre += a[t]; }
                BigInteger M = BigInteger.One << (s + 1); BigInteger inv = 1; // inverse of 3^n mod M by Euler: 3^(2^s - 1)
                BigInteger t3 = BigInteger.ModPow(3, (BigInteger.One << s) - 1, M); inv = BigInteger.ModPow(t3, n, M);
                BigInteger pred = (((BigInteger.One << s) - c) % M + M) % M * inv % M;
                words++; if (hits != 1 || pred != firstHit) bad++;
            }
        }
        sb.Append("valuation words checked " + words + ", words with other than one class or a different predicted residue: " + bad + "\n");
        return sb.ToString();
    }
    public static void Main() { Console.WriteLine(Run()); }
}

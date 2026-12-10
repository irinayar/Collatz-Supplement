// Depth-92 search on the 64 slices n = n_h + S*w: direct descent, or a fixed smaller origin A + B*w
// whose forward word of length <= 12 reaches the same affine endpoint (0 < A < n_h, 0 < B <= S).
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

public static class Step39Neg
{
    static BigInteger[] P3 = new BigInteger[40];
    public static string Run()
    {
        P3[0] = 1; for (int i = 1; i < 40; i++) P3[i] = P3[i - 1] * 3;
        BigInteger R = BigInteger.Parse("1306224645636967"), M = BigInteger.Parse("324259173170675712");
        BigInteger step = BigInteger.Parse("173946175488"), S = M * step * 64;
        // all words of length 1..12: odd count b and affine constant c
        List<int> wl = new List<int>(), wb = new List<int>(); List<long> wc = new List<long>(); List<string> ws = new List<string>();
        for (int l = 1; l <= 12; l++)
            for (int mask = 0; mask < (1 << l); mask++)
            {
                long c = 0; int b = 0; StringBuilder s = new StringBuilder();
                for (int i = 0; i < l; i++) { int d = (mask >> i) & 1; s.Append(d); if (d == 1) { c = 3 * c + (1L << i); b++; } }
                wl.Add(l); wb.Add(b); wc.Add(c); ws.Add(s.ToString());
            }
        long combos = 0; int endpoints = 0, bad = 0; StringBuilder found = new StringBuilder(); SortedSet<int> good = new SortedSet<int>();
        for (int h = 0; h < 64; h++)
        {
            BigInteger n = R + M * (100663434 + step * h);
            BigInteger x = n, y = S; int a = 0;
            for (int j = 1; j <= 92; j++)
            {
                if (!y.IsEven) bad++;
                if (x.IsEven) { x >>= 1; y >>= 1; } else { x = (3 * x + 1) >> 1; y = (3 * y) >> 1; a++; }
                endpoints++;
                if (x > 0 && x < n && y <= S) { found.Append("\n h=" + h + " descent at step " + j); good.Add(h); }
                for (int k = 0; k < wl.Count; k++)
                {
                    combos++;
                    int l = wl[k], b = wb[k];
                    BigInteger yl = y << l;
                    if (!(yl % P3[b]).IsZero) continue;
                    BigInteger B = yl / P3[b];
                    if (B > S) continue;
                    BigInteger num = (x << l) - wc[k];
                    if (num.Sign <= 0) continue;
                    BigInteger rem; BigInteger A = BigInteger.DivRem(num, P3[b], out rem);
                    if (!rem.IsZero || A >= n) continue;
                    // replay both w = 0 and w = 1
                    for (int w = 0; w < 2; w++)
                    {
                        BigInteger m = A + B * w;
                        foreach (char ch in ws[k]) { if ((m.IsEven ? '0' : '1') != ch) { bad++; break; } m = m.IsEven ? m >> 1 : (3 * m + 1) >> 1; }
                        if (m != x + y * w) bad++;
                    }
                    found.Append("\n h=" + h + " meeting at step " + j + " word " + ws[k] + " A=" + A + " B=" + B); good.Add(h);
                }
            }
        }
        return "slices 64, endpoints " + endpoints + ", words " + wl.Count + ", combinations " + combos + ", failures " + bad + "; slices with a certificate: " + string.Join(",", good)
            + "; dyadic index j of h=49: " + (81 * 49 % 64) + found.ToString();
    }
}

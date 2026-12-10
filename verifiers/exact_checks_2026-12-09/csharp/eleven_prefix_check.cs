// Prefix-restricted versions of the word-count recursion for W(2^L): prefixes 1, 10, 11, against
// the claimed constants 71/5, 91/10, 113/10 times f(L) = 2^(gL)/sqrt(L+1); and the eight-part tail coefficient.
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

public static class PrefixOcc
{
    static int CeilLog2(BigInteger v) { int bits = 0; BigInteger t = v - 1; while (t > 0) { t >>= 1; bits++; } return bits; }
    static double Log2(BigInteger v) { return BigInteger.Log(v) / Math.Log(2.0); }
    public static string Run(int max)
    {
        double a = Math.Log(2.0) / Math.Log(3.0);
        double g = -a * Math.Log(a, 2.0) - (1 - a) * Math.Log(1 - a, 2.0);
        List<BigInteger[]> rows = new List<BigInteger[]>(); rows.Add(new BigInteger[] { 1 });
        for (int L = 1; L <= max; L++) { BigInteger[] p = rows[L - 1], n = new BigInteger[L + 1]; n[0] = 1; n[L] = 1; for (int r = 1; r < L; r++) n[r] = p[r - 1] + p[r]; rows.Add(n); }
        BigInteger[] B = new BigInteger[max + 1]; B[0] = 1;
        List<int> mr = new List<int>(); BigInteger p3 = 1;
        int[] d = { 1, 2, 2 }, k = { 1, 1, 2 }; double[] c = { 14.2, 9.1, 11.3 }; double[] sup = new double[3];
        for (int L = 1; L <= max; L++)
        {
            while (mr.Count <= L) { mr.Add(CeilLog2(2 * p3)); p3 *= 3; }
            BigInteger sum = L; BigInteger q = 1; BigInteger[] ps = { L, L, L };
            for (int r = 0; r <= L; r++)
            {
                BigInteger v = mr[r] < L ? B[mr[r]] : 2 * q;
                sum += BigInteger.Min(rows[L][r], v);
                for (int s = 0; s < 3; s++)
                    if (L >= d[s] && r - k[s] >= 0 && r - k[s] <= L - d[s]) ps[s] += BigInteger.Min(rows[L - d[s]][r - k[s]], v);
                q *= 3;
            }
            B[L] = BigInteger.Min(BigInteger.One << L, sum);
            for (int s = 0; s < 3; s++)
            {
                BigInteger val = L >= d[s] ? BigInteger.Min(BigInteger.One << (L - d[s]), ps[s]) : B[L];
                if (val.IsZero) continue;
                double ratio = Math.Pow(2.0, Log2(val) - g * L + 0.5 * Math.Log(L + 1.0, 2.0));
                if (ratio > sup[s]) sup[s] = ratio;
            }
        }
        StringBuilder sb = new StringBuilder("L<=" + max + " sup ratios: prefix1 " + sup[0].ToString("F4") + " (14.2), prefix10 " + sup[1].ToString("F4") + " (9.1), prefix11 " + sup[2].ToString("F4") + " (11.3)");
        // high-part constants of the induction
        double t = 0.654, C = 5.25 * 0.85, x = 0.631;
        double s0 = 1 / (1 - t), s1 = t / ((1 - t) * (1 - t)), s2 = t * (1 + t) / Math.Pow(1 - t, 3);
        double h1 = C * (x * s0 + s1 / 100), h10 = C * 25.0 / 99 * s0, h11 = C * (x * x * s0 + 2 * x / 100 * s1 + s2 / 10000);
        sb.Append("\nhigh parts " + h1.ToString("F4") + " " + h10.ToString("F4") + " " + h11.ToString("F4") + "; totals with 5.8: " + (h1 + 5.8).ToString("F4") + " " + (h10 + 5.8).ToString("F4") + " " + (h11 + 5.8).ToString("F4"));
        double sum8 = 0; for (int i = 0; i < 8; i++) sum8 += 8.0 / (8 + i);
        double coef = 71.0 / 15 * Math.Pow(2, -3 * g) * sum8 / (1 - Math.Pow(2, g - 1));
        double coefQ = 71.0 / 15 * 0.14 * sum8 / (1 - 29.0 / 30);
        sb.Append("\ntail coefficient " + coef.ToString("F3") + ", with rationals " + coefQ.ToString("F3") + "; 2^(g-1)<29/30 " + (Math.Pow(2, g - 1) < 29.0 / 30) + ", 2^(-3g)<7/50 " + (Math.Pow(2, -3 * g) < 0.14));
        int first = 0; for (int J = 3; J < 400; J++) if (116 * Math.Pow(2, (g - 1) * J) / Math.Sqrt(J - 2.0) < Math.Log(1.5)) { first = J; break; }
        sb.Append("\nfirst J with bound below ln(3/2): " + first + "; at J=98 " + (116 * Math.Pow(2, (g - 1) * 98) / Math.Sqrt(96.0)).ToString("F4") + "; J=71 new " + (116 * Math.Pow(2, (g - 1) * 71) / Math.Sqrt(69.0)).ToString("F4") + " old " + (247 * Math.Pow(2, (g - 1) * 71) / Math.Sqrt(72.0)).ToString("F4"));
        return sb.ToString();
    }
}

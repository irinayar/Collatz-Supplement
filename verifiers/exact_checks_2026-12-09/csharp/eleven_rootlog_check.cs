// Recursion for W(2^L): B(L) = min(2^L, L + sum_r min(binom(L,r), B(ceil(log2(2*3^r))))).
// Compares B(L) with C * 2^(g L) / sqrt(L+1), g = binary entropy at log_3 2.
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

public static class RootLog
{
    static int CeilLog2(BigInteger v)
    {
        int bits = 0; BigInteger t = v - 1; while (t > 0) { t >>= 1; bits++; } return bits;
    }
    public static string Run(int max)
    {
        double a = Math.Log(2.0) / Math.Log(3.0);
        double g = -a * Math.Log(a, 2.0) - (1 - a) * Math.Log(1 - a, 2.0);
        BigInteger[] B = new BigInteger[max + 1];
        B[0] = 1;
        BigInteger[] row = new BigInteger[] { 1 };
        List<int> mr = new List<int>(); BigInteger p3 = 1;
        double best = 0; int at = 0, lastAbove19 = -1; StringBuilder sb = new StringBuilder();
        double sup100 = 0;
        for (int L = 1; L <= max; L++)
        {
            BigInteger[] next = new BigInteger[L + 1]; next[0] = 1; next[L] = 1; for (int r = 1; r < L; r++) next[r] = row[r - 1] + row[r]; row = next;
            while (mr.Count <= L) { mr.Add(CeilLog2(2 * p3)); p3 *= 3; }
            BigInteger sum = L; BigInteger q = 1;
            for (int r = 0; r <= L; r++)
            {
                BigInteger v;
                if (mr[r] < L) v = B[mr[r]]; else v = 2 * q;
                sum += BigInteger.Min(row[r], v);
                q *= 3;
            }
            B[L] = BigInteger.Min(BigInteger.One << L, sum);
            double lr = BigInteger.Log(B[L]) / Math.Log(2.0) - g * L + 0.5 * Math.Log(L + 1.0, 2.0);
            double ratio = Math.Pow(2.0, lr);
            if (ratio > best) { best = ratio; at = L; }
            if (L < 100 && ratio > sup100) sup100 = ratio;
            if (ratio > 19) lastAbove19 = L;
            if (L % 500 == 0 || L == 30 || L == 50 || L == 99 || L == 100 || L == 200) sb.Append(" L=" + L + ":" + ratio.ToString("F3"));
        }
        return "gamma " + g.ToString("F12") + "; sup ratio " + best.ToString("F4") + " at L=" + at + "; sup below 100 " + sup100.ToString("F4") + "; last L with ratio>19: " + lastAbove19 + "\n" + sb.ToString();
    }
}

// Compositions of r (9 <= r <= 18) into p = 9 positive exponents, affine constant c = sum 3^(p-1-j) 2^(s_j),
// grouped by c mod 3^p: words minus groups per r, the largest spread (c - c_min)/3^p, and the saving constant
// sum_r (words - groups) 2^-9 4^-(r-9).
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

public static class PrefixGroups
{
    static List<long> list; const int P = 9;
    static void Rec(int j, int s, long c, int r)
    {
        // exponent number j (0-based); s = sum of the previous ones
        c = c * 3 + (1L << s);
        if (j == P - 1) { list.Add(c); return; }
        for (int a = 1; s + a + (P - 1 - j) <= r; a++) Rec(j + 1, s + a, c, r);
    }
    public static string Run()
    {
        StringBuilder sb = new StringBuilder(); long total = 0, maxSpread = 0; long q = 19683;
        BigInteger num = 0; BigInteger den = BigInteger.Pow(4, 9) * 512;
        for (int r = P; r <= 18; r++)
        {
            list = new List<long>();
            // the last exponent is r minus the first eight, so enumerate the first eight with sum <= r-1
            Rec(0, 0, 0, r);
            Dictionary<long, long> min = new Dictionary<long, long>(), max = new Dictionary<long, long>();
            foreach (long c in list) { long k = c % q; if (!min.ContainsKey(k)) { min[k] = c; max[k] = c; } else { if (c < min[k]) min[k] = c; if (c > max[k]) max[k] = c; } }
            foreach (long k in min.Keys) maxSpread = Math.Max(maxSpread, (max[k] - min[k]) / q);
            long fewer = list.Count - min.Count; total += list.Count;
            sb.Append(" r=" + r + ":" + list.Count + "-" + fewer);
            num += (BigInteger)fewer * BigInteger.Pow(4, 18 - r);
        }
        BigInteger g = BigInteger.GreatestCommonDivisor(num, den);
        return "words " + total + "; (words - fewer) per r:" + sb + "; largest spread " + maxSpread + "; saving constant " + (num / g) + "/" + (den / g);
    }
}

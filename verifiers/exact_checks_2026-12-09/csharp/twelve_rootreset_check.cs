// Root n = 3 mod 4, thresholds 3..65535: distinct-source charge sums of genuine first returns (two families).
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

public static class RootReset2
{
    class Term { public int u; public long lo, hi; public BigInteger num, den; public int g, resets; }
    public static string Run()
    {
        const int NMAX = 65535; int nth = (NMAX - 3) / 4 + 1;
        StringBuilder sb = new StringBuilder();
        for (int fam = 0; fam < 2; fam++)
        {
            int maxLen = fam == 0 ? 9 : 10, maxRes = fam == 0 ? 3 : 4;
            double[] sum = new double[nth]; int[] cnt = new int[nth];
            List<Term> terms = new List<Term>(); int positive = 0, initial = 0; double maxInit = -1; int maxInitN = 0; BigInteger initNum = 0, initDen = 1;
            int sources = 0;
            for (long u = 3; u <= 87379; u += 4)
            {
                sources++;
                BigInteger bigCap = BigInteger.One << 140; BigInteger x = u, B = 0, E = 0; int g = 0, resets = 0; BigInteger zmin = 0; bool haveZ = false;
                BigInteger pow3 = 1;
                while (true)
                {
                    if (g > 10 && resets > 4) break;
                    BigInteger y = 3 * x + 1; int e = 0; while (y.IsEven) { y >>= 1; e++; }
                    B = 3 * B + (BigInteger.One << (int)E); E += e; g++; pow3 *= 3; if (e >= 2) resets++;
                    BigInteger w = y;
                    if (g >= 2)
                    {
                        bool fam_ok = g <= maxLen || resets <= maxRes;
                        if (fam_ok && haveZ)
                        {
                            BigInteger mx = BigInteger.Max(u, w);
                            if (w <= 87380)
                            {
                                long lo = (long)((3 * mx + 2 + 3) / 4); if (lo < 3) lo = 3; while (lo % 4 != 3) lo++;
                                BigInteger hiB = BigInteger.Min(BigInteger.Min(u, w), (3 * zmin + 1) / 4); if (hiB > NMAX) hiB = NMAX; long hi = (long)hiB; if (hi < 3) hi = 2; else while (hi % 4 != 3) hi--;
                                if (lo <= hi)
                                {
                                    BigInteger num = B + 5 * ((BigInteger.One << (int)E) - pow3), den = pow3 * (u + 5);
                                    if (num.Sign > 0)
                                    {
                                        positive++; double q = (double)num / (double)den;
                                        int a = (int)((lo - 3) / 4), b = (int)((hi - 3) / 4);
                                        for (int t = a; t <= b; t++) { sum[t] += q; cnt[t]++; }
                                        Term tm = new Term(); tm.u = (int)u; tm.lo = lo; tm.hi = hi; tm.num = num; tm.den = den; tm.g = g; tm.resets = resets; terms.Add(tm);
                                        if (u >= lo && u <= hi) { initial++; if (q > maxInit) { maxInit = q; maxInitN = (int)u; initNum = num; initDen = den; } }
                                    }
                                }
                            }
                        }
                        if (w <= u) break;
                    }
                    if (!haveZ || false) { }
                    // proper arrivals for the next return: w becomes proper for later returns
                    if (g >= 1) { if (!haveZ) { zmin = w; haveZ = true; } else if (w < zmin) zmin = w; }
                    x = w;
                    if (x > bigCap) break;
                }
            }
            double best = -1; int bi = 0; int maxc = 0; for (int t = 0; t < nth; t++) { if (sum[t] > best) { best = sum[t]; bi = t; } if (cnt[t] > maxc) maxc = cnt[t]; }
            int nbest = 3 + 4 * bi;
            BigInteger sn = 0, sd = 1; List<string> parts = new List<string>();
            foreach (Term t in terms) if (t.lo <= nbest && nbest <= t.hi) { sn = sn * t.den + t.num * sd; sd *= t.den; BigInteger gg = BigInteger.GreatestCommonDivisor(sn, sd); sn /= gg; sd /= gg; BigInteger g2 = BigInteger.GreatestCommonDivisor(t.num, t.den); parts.Add(t.u + ":" + (t.num / g2) + "/" + (t.den / g2)); }
            BigInteger g3 = BigInteger.GreatestCommonDivisor(initNum, initDen);
            sb.Append("family " + (fam + 1) + " sources " + sources + " positive intervals " + positive + " max simultaneous " + maxc + " max sum " + best.ToString("F10") + " at n=" + nbest + " exact " + sn + "/" + sd + " terms " + string.Join(" ", parts.ToArray()) + "; positive initial " + initial + " max initial " + (initNum / g3) + "/" + (initDen / g3) + " at n=" + maxInitN + "\n");
        }
        return sb.ToString();
    }
}
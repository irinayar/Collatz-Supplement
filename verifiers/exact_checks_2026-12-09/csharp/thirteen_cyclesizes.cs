// K703 recheck: all admissible cycle sizes A <= X (0 < L - A log2 3 < A log2(1 + 1/(3(N0+1))), L = ceil(A log2 3), N0 = 2^71).
// log2 3 to 100 digits from atanh series (exact integers); one-sided best approximations from the continued fraction (semiconvergents);
// all A with g(A) = ceil(A a) - A a < eps = c X enumerated by the three-distance theorem (return gaps d1, d2, d1+d2), then filtered by g(A) < c A.
// The enumeration is first checked against brute force for a larger eps.
using System;
using System.Numerics;
using System.Collections.Generic;

public static class CycleSizes
{
    static BigInteger SC = BigInteger.Pow(10, 100), ALPHA;
    static BigInteger Atanh(int x) { BigInteger s = 0, p = SC / x, x2 = (BigInteger)x * x; int k = 0; while (p > 0) { s += p / (2 * k + 1); p /= x2; k++; } return s; }
    static BigInteger G(BigInteger A) { BigInteger v = A * ALPHA; BigInteger c = (v + SC - 1) / SC; return c * SC - v; } // g(A) scaled by 10^100
    static BigInteger Frac(BigInteger A) { BigInteger v = A * ALPHA; return v % SC; }
    static List<long> Enumerate(BigInteger eps, long X, List<long> semis)
    {
        long d2 = -1, d1 = -1; foreach (long q in semis) { if (d2 < 0 && G(q) < eps) d2 = q; if (d1 < 0 && Frac(q) < eps) d1 = q; }
        var res = new List<long>(); if (d2 < 0 || d1 < 0) return res; long A = d2; long[] gaps = { Math.Min(d1, d2), Math.Max(d1, d2), d1 + d2 };
        while (A <= X) { res.Add(A); long next = -1; foreach (long d in gaps) { BigInteger g = G(A + d); if (g < eps) { next = A + d; break; } } if (next < 0) throw new Exception("no return found at " + A); A = next; }
        return res;
    }
    public static void Main()
    {
        BigInteger ln2 = 2 * Atanh(3), ln3 = ln2 + 2 * Atanh(5); ALPHA = ln3 * SC / ln2;
        Console.WriteLine("log2 3 = 1." + ALPHA.ToString().Substring(1, 40) + "...");
        // continued fraction and semiconvergents with q up to 1e14
        BigInteger num = ALPHA, den = SC; var a = new List<BigInteger>(); for (int i = 0; i < 40; i++) { a.Add(num / den); BigInteger r = num % den; num = den; den = r; if (den == 0) break; }
        var semis = new List<long>(); BigInteger pm2 = 0, pm1 = 1, qm2 = 1, qm1 = 0;
        for (int k = 0; k < a.Count; k++) { for (BigInteger i = 1; i <= a[k]; i++) { BigInteger q = qm2 + i * qm1; if (q > 0 && q < 100000000000000) semis.Add((long)q); } BigInteger p = a[k] * pm1 + pm2, qq = a[k] * qm1 + qm2; pm2 = pm1; pm1 = p; qm2 = qm1; qm1 = qq; if (qq > 100000000000000) break; }
        semis.Sort(); Console.WriteLine("partial quotients: " + string.Join(",", a.GetRange(0, 20)) + "; semiconvergent denominators < 1e14: " + semis.Count);
        // validation against brute force: eps = 1e-4, X = 2e6
        { BigInteger eps = SC / 10000; long X = 2000000; var en = Enumerate(eps, X, semis); var bf = new List<long>(); for (long A = 1; A <= X; A++) if (G(A) < eps) bf.Add(A); bool same = en.Count == bf.Count; for (int i = 0; same && i < en.Count; i++) same = en[i] == bf[i]; Console.WriteLine("validation eps=1e-4, A<=2e6: three-distance " + en.Count + ", brute force " + bf.Count + ", identical " + same); }
        // the cycle sizes
        double N0 = Math.Pow(2, 71); double c = 1.0 / (3 * (N0 + 1)) / Math.Log(2) * (1 - 1.0 / (6 * (N0 + 1))); // log2(1+y) = y/ln2 (1 - y/2 + ...), y = 1/(3(N0+1))
        long Xs = 3000000000000; BigInteger epsX = (BigInteger)(c * Xs * 1e40) * BigInteger.Pow(10, 60) + 1;
        var cand = Enumerate(epsX, Xs, semis); var adm = new List<long>(); var gapset = new SortedSet<long>();
        for (int i = 0; i < cand.Count; i++) { if (i > 0) gapset.Add(cand[i] - cand[i - 1]); BigInteger lim = (BigInteger)(c * cand[i] * 1e40) * BigInteger.Pow(10, 60); BigInteger g = G(cand[i]); if (g < lim) adm.Add(cand[i]); }
        Console.WriteLine("A <= 3e12 with g(A) < c*3e12: " + cand.Count + "; return gaps: " + string.Join(", ", gapset));
        Console.WriteLine("admissible sizes A <= 3e12 (g(A) < c A): " + adm.Count);
        // TwoPrimes chat check: least A*delta, delta = L ln2 - A ln3 > 0, over A <= 1e12 (a minimiser is a one-sided best approximation, i.e. a semiconvergent)
        { double best = double.MaxValue; long bestA = 0; foreach (long q in semis) { if (q > 1000000000000) continue; BigInteger g = G(q); double gd = (double)(g / BigInteger.Pow(10, 70)) / 1e30; double v = q * gd * Math.Log(2); if (v < best) { best = v; bestA = q; } } BigInteger Lb = ((BigInteger)bestA * ALPHA + SC - 1) / SC; Console.WriteLine("min A*delta over A<=1e12: " + best.ToString("F6") + " at A=" + bestA + ", L=" + Lb + "; 1/(3c) = " + (1 / (3 * best)).ToString("F3")); }
        // least admissible size for N0 = 2^68 and 2^40
        foreach (int e in new int[] { 40, 68 }) { double N0e = Math.Pow(2, e); double ce = 1.0 / (3 * (N0e + 1)) / Math.Log(2); long first = 0; foreach (long q in semis) { BigInteger lim = (BigInteger)(ce * q * 1e40) * BigInteger.Pow(10, 60); if (G(q) < lim) { first = q; break; } } Console.WriteLine("N0=2^" + e + ": least admissible A among semiconvergents " + first + ", L=" + (((BigInteger)first * ALPHA + SC - 1) / SC)); }
        // TwoPrimes chat (12:18): Stern-Brocot neighbours p/q < log2 3, r/s above, rq - ps = 1; every admissible (L, A) = a (p,q) + b (r,s) with a, b >= 1
        { BigInteger P = BigInteger.Parse("103768467013"), Qd = BigInteger.Parse("65470613321"), R = BigInteger.Parse("10439860591"), S = BigInteger.Parse("6586818670");
          Console.WriteLine("Stern-Brocot: rq - ps = " + (R * Qd - P * S) + "; p/q below log2 3: " + (P * SC < Qd * ALPHA) + "; r/s above log2 3: " + (R * SC > S * ALPHA));
          int okAB = 0; long minA = long.MaxValue, maxRatio = 0; foreach (long A in adm) { BigInteger L = ((BigInteger)A * ALPHA + SC - 1) / SC; BigInteger aa = R * A - S * L, bb = Qd * L - P * A; if (aa >= 1 && bb >= 1) okAB++; } Console.WriteLine("admissible sizes (N0=2^71, A<=3e12) with a,b >= 1 in this basis: " + okAB + " of " + adm.Count); }
        for (int i = 0; i < Math.Min(12, adm.Count); i++) { BigInteger L = ((BigInteger)adm[i] * ALPHA + SC - 1) / SC; Console.WriteLine("  A=" + adm[i] + " L=" + L); }
    }
}

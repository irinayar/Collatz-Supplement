// Positive control on the 3x-1 map for the cycle tests of K703/K710/K726 (TwoPrimesVI item (d)).
// (1) Circuits of 3x-1: k odd steps n -> (3n-1)/2 then l>=1 halvings back to n: n(3^k - 2^{k+l}) = 3^k - 2^k; exact search k <= 200.
// (2) Least A |L ln2 - A ln3| over fractions L/A below log2 3 (approximations from below), A <= 10^12, via semiconvergents.
// (3) The known cycles of 1, 5, 17 of the map n -> (3n-1)/2^v: (A, L), 2^L - 3^A, and the size inequality m <= A/(3|delta|) (mirror of K710).
using System;
using System.Numerics;
using System.Collections.Generic;

public static class MinusControl
{
    public static void Main()
    {
        var circ = new List<string>();
        for (int k = 1; k <= 200; k++)
        {
            BigInteger p3 = BigInteger.Pow(3, k), p2k = BigInteger.Pow(2, k);
            for (int l = 1; ; l++)
            {
                BigInteger D = p3 - BigInteger.Pow(2, k + l); if (D <= 0) break;
                BigInteger N = p3 - p2k; if (N % D == 0) circ.Add("k=" + k + " l=" + l + " n=" + (N / D));
            }
        }
        Console.WriteLine("3x-1 circuits with k<=200: " + string.Join("; ", circ));
        // log2 3 to 100 digits
        BigInteger SC = BigInteger.Pow(10, 100); Func<int, BigInteger> at = x => { BigInteger s = 0, p = SC / x, x2 = (BigInteger)x * x; int kk = 0; while (p > 0) { s += p / (2 * kk + 1); p /= x2; kk++; } return s; };
        BigInteger ln2 = 2 * at(3), ln3 = ln2 + 2 * at(5), ALPHA = ln3 * SC / ln2;
        BigInteger num = ALPHA, den = SC; var a = new List<BigInteger>(); for (int i = 0; i < 40; i++) { a.Add(num / den); BigInteger r = num % den; num = den; den = r; }
        var semis = new List<long>(); BigInteger qm2 = 1, qm1 = 0; for (int k = 0; k < a.Count; k++) { for (BigInteger i = 1; i <= a[k]; i++) { BigInteger q = qm2 + i * qm1; if (q > 0 && q <= 1000000000000) semis.Add((long)q); } BigInteger qq = a[k] * qm1 + qm2; qm2 = qm1; qm1 = qq; if (qq > 1000000000000) break; }
        double best = double.MaxValue; long bA = 0, bL = 0; double l2 = Math.Log(2);
        foreach (long A in semis) { BigInteger fl = (BigInteger)A * ALPHA / SC; BigInteger frac = (BigInteger)A * ALPHA - fl * SC; if (frac == 0) continue; double v = A * (double)(frac / BigInteger.Pow(10, 70)) / 1e30 * l2; if (v < best) { best = v; bA = A; bL = (long)fl; } }
        Console.WriteLine("least A*|L ln2 - A ln3| from below, A<=1e12: " + best.ToString("F5") + " at L=" + bL + ", A=" + bA);
        foreach (long[] cyc in new long[][] { new long[] { 1 }, new long[] { 5, 7 }, new long[] { 17, 25, 37, 55, 41, 61, 91 } })
        {
            int A = cyc.Length, L = 0; long m = long.MaxValue; foreach (long n in cyc) { long y = 3 * n - 1; int v = 0; while (y % 2 == 0) { y /= 2; v++; } L += v; if (n < m) m = n; }
            double delta = A * Math.Log(3) - L * Math.Log(2); BigInteger diff = BigInteger.Pow(2, L) - BigInteger.Pow(3, A);
            Console.WriteLine("cycle min " + m + ": A=" + A + " L=" + L + " 2^L-3^A=" + diff + " |delta|=" + delta.ToString("F5") + " A/(3|delta|)=" + (A / (3 * delta)).ToString("F2") + " >= m: " + (A / (3 * delta) >= m));
        }
    }
}

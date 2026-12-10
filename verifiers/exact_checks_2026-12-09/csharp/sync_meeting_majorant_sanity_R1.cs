// R1 supplementary checks: (G) majorants hold on every real convergent prefix n<=100000 (endpoint>=3);
// (H) where does F(z)=2^s/(3^o z) first exceed F(993) beyond 89393 (why X=89393)?
using System;
using System.Collections.Generic;
using System.Numerics;

class P
{
    static double[] Cum(Func<int, long> u, int n)
    {
        var c = new double[n + 1];
        for (int i = 1; i <= n; i++) { long x = u(i - 1); c[i] = c[i - 1] + Math.Log((3.0 * x + 1) / (3.0 * x)); }
        return c;
    }
    static void Main()
    {
        // majorant sequences
        var all3 = new List<long>(); for (long v = 3; all3.Count < 5000; v += 2) all3.Add(v);           // Q_b
        var all5 = new List<long>(); for (long v = 5; all5.Count < 5000; v += 2) all5.Add(v);           // V1 (3 excluded)
        var v2 = new List<long>(); for (long v = 5; v2.Count < 5000; v += 2) if (v != 19 && v != 23) v2.Add(v);
        var nm4 = new List<long>(); for (long v = 5; nm4.Count < 5000; v += 2) if (v % 3 != 0 && v != 19 && v != 23) nm4.Add(v);
        double[] cQ = Cum(i => all3[i], 5000), c1 = Cum(i => all5[i], 5000), c2 = Cum(i => v2[i], 5000), c4 = Cum(i => nm4[i], 5000);
        double log3 = Math.Log(3.0);
        long tested = 0, vQ = 0, v1 = 0, v2c = 0, v4 = 0, vSplit = 0;
        // F(z) table for odd z<=89393
        double logF = Math.Log(Math.Pow(2, 61) / 1.0) - 32 * Math.Log(3) - Math.Log(993);
        double logFX = logF; // F_X
        for (long n = 1; n <= 100000; n++)
        {
            long x = n; double lp = 0; int b = 0; int mult3 = 0; bool firstOddMult3 = false; long firstOdd = 0;
            for (int j = 0; j < 500 && x != 1; j++)
            {
                if ((x & 1) == 1)
                {
                    if (firstOdd == 0) { firstOdd = x; firstOddMult3 = x % 3 == 0; }
                    lp += Math.Log((3.0 * x + 1) / (3.0 * x)); b++; x = (3 * x + 1) / 2;
                }
                else x /= 2;
                if (x < 3) continue;
                if (b == 0) continue;
                tested++;
                if (lp > cQ[b] + 1e-9) vQ++;
                if (b >= 3 && lp > c1[b] + 1e-9) v1++;                      // 3 excluded when b>=3
                if (b >= 3 && lp > c2[b] + 1e-9) v2c++;
                // V4+9: b non-multiples (antichain) or one multiple of 3 >= 9 and b-1 non-multiples
                if (b >= 3)
                {
                    double m1 = c4[b];
                    double m2 = Math.Log(28.0 / 27.0) + c4[b - 1];
                    if (lp > Math.Max(m1, m2) + 1e-9) v4++;
                }
                // split bound with X=89393: lp <= logFX + (1/6) ln(1+2b/(X+1))
                if (lp > logFX + Math.Log(1.0 + 2.0 * b / 89394.0) / 6.0 + 1e-9) vSplit++;
            }
        }
        Console.WriteLine($"G: prefixes tested {tested}; violations: Q_b {vQ}, V1(3 excluded, b>=3) {v1}, V2(antichain,b>=3) {v2c}, V4+9 mod-3 majorant (b>=3) {v4}, split bound 8369330-type {vSplit}");

        // H: first odd z>993 with F(z) >= F(993) (double filter, exact confirm)
        BigInteger p = BigInteger.Pow(2, 61), q = BigInteger.Pow(3, 32) * 993;
        var firsts = new List<long>();
        for (long z = 995; z <= 5000000 && firsts.Count < 3; z += 2)
        {
            long x = z; int s = 0, o = 0;
            if (x == 1) { }
            // full tail to 1 (don't stop at x<z): recompute properly
            x = z; s = 0; o = 0;
            while (x != 1) { if ((x & 1) == 1) { x = (3 * x + 1) / 2; o++; } else x /= 2; s++; }
            double lf = s * Math.Log(2) - o * Math.Log(3) - Math.Log((double)z);
            if (lf > logFX - 1e-9)
            {
                BigInteger fn = BigInteger.Pow(2, s), fd = BigInteger.Pow(3, o) * z;
                bool gt = fn * q > p * fd;
                firsts.Add(z);
                Console.WriteLine($"H: z={z} s={s} o={o} F(z)>F(993) exactly? {gt}  (F~{Math.Exp(lf):F6})");
            }
        }
        if (firsts.Count == 0) Console.WriteLine("H: no odd z in (993, 5e6] has F(z)>=F(993)");
        Ext.Run();
    }
}

static class Ext
{
    public static void Run()
    {
        BigInteger p = BigInteger.Pow(2, 61), q = BigInteger.Pow(3, 32) * 993;
        foreach (long X in new long[] { 89393, 4999997 })
        {
            BigInteger p6 = BigInteger.Pow(p, 6), q6 = BigInteger.Pow(3 * q, 6);
            BigInteger b1 = ((X + 1) * (q6 - p6) - 1) / (2 * p6);
            BigInteger S = p * (3 * (X + 2) + 1), D = q * 3 * (X + 2);
            BigInteger S9 = BigInteger.Pow(S, 9), D9 = BigInteger.Pow(3 * D, 9);
            BigInteger Rm = ((X + 1) * (D9 - S9) - 1) / (6 * S9);
            Console.WriteLine($"I: X={X}: no-mod3 threshold b>= {b1 + 1};  mod-3 convergent threshold b>= {2 * Rm + 1}");
        }
    }
}

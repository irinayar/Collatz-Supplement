// Second computation of the union over s >= 1, e >= 0: classes as intervals of reversed ternary digits.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

class P
{
    static void Main()
    {
        const int Tm = 60;
        var p3 = Enumerable.Range(0, 400).Select(i => BigInteger.Pow(3, i)).ToArray();
        var iv = new List<(BigInteger lo, BigInteger hi, int k)>(); var ks = new Dictionary<int, int>();
        for (int t = 2; t <= Tm; t++) { int k = 1; while (!(Math.Log(2) * (t + k) < Math.Log(3) * k)) k++; ks[t] = k; }
        int top = ks[Tm];
        for (int s = 1; 2 * s <= Tm; s++)
            for (int e = 0; 2 * s + e <= Tm; e++)
            {
                int k = ks[2 * s + e];
                // solve 2^(2s+e) x + 2^e (4^s - 1)/3 + 1 = 0 digit by digit in base 3
                BigInteger A = BigInteger.One << (2 * s + e), C = (BigInteger.One << e) * ((BigInteger.One << (2 * s)) - 1) / 3 + 1, x = 0, rev = 0;
                for (int d = 0; d < k; d++)
                    for (int digit = 0; digit < 3; digit++)
                        if ((A * (x + digit * p3[d]) + C) % p3[d + 1] == 0) { x += digit * p3[d]; rev = rev * 3 + digit; break; }
                iv.Add((rev * p3[top - k], (rev + 1) * p3[top - k], k));
            }
        BigInteger total = 0, reach = 0;
        foreach (var c in iv.OrderBy(c => c.lo).ThenByDescending(c => c.hi))
        { if (c.hi <= reach) continue; total += c.hi - BigInteger.Max(c.lo, reach); reach = c.hi; }
        Console.WriteLine($"union: {(double)(total * BigInteger.Pow(10, 20) / p3[top]) / 1e20:F12}");
    }
}

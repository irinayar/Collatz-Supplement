// Direct additive cutoff for the first coefficient crossing: n > a 3^a / (3 (2^j - 3^a)), a = max{a: 3^a < 2^j}, j <= D.
using System;
using System.Numerics;
using System.Text;

public static class Additive168
{
    public static string Run()
    {
        StringBuilder sb = new StringBuilder();
        foreach (int D in new int[] { 1000, 4096 })
        {
            double best = 0; int bj = 0, ba = 0; BigInteger bn = 0, bd = 1;
            for (int j = 2; j <= D; j++)
            {
                BigInteger p2 = BigInteger.One << j; int A = (int)Math.Ceiling(j * Math.Log(2) / Math.Log(3)) - 1;
                while (BigInteger.Pow(3, A + 1) < p2) A++; while (BigInteger.Pow(3, A) >= p2) A--;
                if (A <= 0) continue;
                BigInteger num = A * BigInteger.Pow(3, A), den = 3 * (p2 - BigInteger.Pow(3, A));
                double v = (double)(num * 1000000 / den) / 1e6;
                if (v > best) { best = v; bj = j; ba = A; bn = num; bd = den; }
            }
            BigInteger fl = bn / bd; sb.Append("D=" + D + ": largest cutoff " + best.ToString("F3") + " (floor " + fl + ", so n >= " + (fl + 1) + " suffices) at j=" + bj + " a=" + ba + "\n");
        }
        return sb.ToString();
    }
}
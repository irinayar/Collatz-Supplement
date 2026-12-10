// G1: minimum over J (nonnegative integers) of max_p  prod_q q^(J_q^2) / p^((J_p+1)^2), exact rational, for prime sets S.
// Finite reduction: if f(J)<1 and q has maximal J_q=m, then for any other p in S: q^(m^2) < p^(2J_p+1) <= P^(2m+1), P=max S; so 2^(m^2) < P^(2m+1).
using System;
using System.Numerics;
using System.Text;

public static class ZeroPrefix
{
    public static string Run()
    {
        StringBuilder sb = new StringBuilder();
        int[][] sets = { new[]{2,3}, new[]{2,5}, new[]{3,5}, new[]{2,3,5}, new[]{2,3,7}, new[]{2,5,7}, new[]{3,5,7}, new[]{2,3,5,7}, new[]{2,3,5,7,11}, new[]{2,3,5,7,11,13}, new[]{101,103}, new[]{11,13,17} };
        foreach (int[] S in sets)
        {
            int r = S.Length, P = S[r - 1];
            int mmax = 0; for (int m = 1; m < 60; m++) if (BigInteger.Pow(2, m * m) < BigInteger.Pow(P, 2 * m + 1)) mmax = m;
            BigInteger bn = 1, bd = 0; int[] bj = null; long cnt = 0, below = 0; bool first = true; BigInteger half = 0;
            int[] J = new int[r];
            while (true)
            {
                BigInteger D = 1; for (int i = 0; i < r; i++) D *= BigInteger.Pow(S[i], J[i] * J[i]);
                BigInteger mn = 0, md = 1; bool f0 = true;
                for (int i = 0; i < r; i++)
                {
                    BigInteger den = BigInteger.Pow(S[i], (J[i] + 1) * (J[i] + 1));
                    if (f0 || D * md > mn * den) { mn = D; md = den; f0 = false; }
                }
                cnt++;
                if (first || mn * bd < bn * md) { bn = mn; bd = md; bj = (int[])J.Clone(); first = false; }
                int k = 0; while (k < r) { if (++J[k] <= mmax) break; J[k] = 0; k++; }
                if (k == r) break;
            }
            BigInteger g = BigInteger.GreatestCommonDivisor(bn, bd);
            sb.Append("S={" + string.Join(",", S) + "} Jmax<=" + mmax + " tuples " + cnt + " min = " + (bn / g) + "/" + (bd / g) + " = " + ((double)bn / (double)bd).ToString("F6", System.Globalization.CultureInfo.InvariantCulture) + " at J=(" + string.Join(",", bj) + ")\n");
        }
        // reduction bounds table
        for (int P = 3; P <= 13; P += 2) { int mmax = 0; for (int m = 1; m < 60; m++) if (BigInteger.Pow(2, m * m) < BigInteger.Pow(P, 2 * m + 1)) mmax = m; sb.Append("P=" + P + " mmax=" + mmax + "; "); }
        return sb.ToString();
    }
    public static void Main() { Console.WriteLine(Run()); }
}

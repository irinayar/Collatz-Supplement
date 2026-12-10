// Caps from the printed sums A (K=290, conservative S_upper/L = 721577528/1e9) and the mod-9 inverse lemma.
using System;
using System.Numerics;
using System.Text;

public static class InverseChecks
{
    static string Cap(int K, string A, int digits)
    {
        BigInteger Ln = 9600, W = 48, Q = 64, b0 = BigInteger.Parse("72057431978"), rn = BigInteger.Pow(10, 17) + 1, rd = BigInteger.Pow(10, 17), Ab = BigInteger.Parse(A), Kb = K;
        BigInteger den = BigInteger.Pow(10, 9) * W * Q * Ln * b0;
        BigInteger term1 = 721577528 * W * Q * Ln * b0, term2 = (Ln - W + 1) * Kb * BigInteger.Pow(10, 9) * b0, term3 = (Ab + Ln * W * Q) * BigInteger.Pow(10, 9) * Ln;
        BigInteger num = (term1 - term2 + term3) * rn, dd = den * rd;
        BigInteger lo = num * BigInteger.Pow(10, digits) / dd; return "[" + lo + "," + (lo + 1) + "]/1e" + digits;
    }
    public static string Run()
    {
        StringBuilder sb = new StringBuilder();
        sb.Append("prefix affordability, wide band A=1348513556253: " + Cap(290, "1348513556253", 12) + " (claimed 633730727225)\n");
        sb.Append("prefix affordability, narrow band A=1342733773779: " + Cap(290, "1342733773779", 12) + " (claimed 633704616946)\n");
        sb.Append("exact phase union A=1348505744684: " + Cap(290, "1348505744684", 12) + " (claimed 633730691936)\n");
        sb.Append("inverse union A=1348439764546: " + Cap(290, "1348439764546", 12) + " (claimed 633730393869)\n");
        sb.Append("inverse chain A=1348413832330: " + Cap(290, "1348413832330", 15) + " (claimed 633730276720266)\n");
        // mod 9 lemma: a_min(e,r)
        sb.Append("a_min(e,r): ");
        foreach (int e in new int[] { 1, 2 }) foreach (int r in new int[] { 1, 2, 4, 5, 7, 8 })
        {
            int a = e + 1; while (true) { int t = (int)(BigInteger.ModPow(2, a, 9) * r % 9); if (t == 4 || t == 7) break; a++; if (a > 20) break; }
            sb.Append("(" + e + "," + r + ")->" + a + " ");
        }
        BigInteger sumP = 0; for (int r = 3; r <= 6; r++) { sumP = 0; for (int h = 1; h <= r; h++) sumP += 2 * BigInteger.Pow(3, r + 1 - h); sb.Append("\nr=" + r + ": sum P_h = " + sumP + " = 3^(r+1)-3 = " + (BigInteger.Pow(3, r + 1) - 3)); }
        return sb.ToString();
    }
}
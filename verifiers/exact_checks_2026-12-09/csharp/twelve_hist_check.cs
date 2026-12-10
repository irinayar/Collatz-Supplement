// H2/H3/H4: arithmetic of the recovered development histories. (a) the bounds M_R of balanced pieces for u = 1079; (b) c_B for B = 64000, the caps for R = 2, 10, 100, 1000 and the thresholds for R;
// (c) the efficiency of the triple (p, n, s), minimum 17/8 over odd n >= 5, and the all-height inequality at J = 66; (d) the divisor 1.244099542 / 1.049113847.
using System;
using System.Numerics;
using System.Text;

public static class Hist
{
    public static string Run()
    {
        StringBuilder sb = new StringBuilder();
        // (a)
        BigInteger U = 1079, M = 0; string ms = "";
        for (int R = 1; R <= 4; R++)
        {
            int l = 0; while (!((U + 1) * BigInteger.Pow(3, l + 1) <= (BigInteger.One << (2 * l + 1)))) l++;
            M += 2 * l; U = ((U + 1) * BigInteger.Pow(3, 2 * l)) / BigInteger.Pow(2, 2 * l) - 1; ms += "R=" + R + ": ell=" + l + ", M_R=" + M + "  ";
        }
        sb.Append("(a) K539 recursion from u=1079: " + ms + "(reported 52, 250, 1008, 3902)\n");
        // (b)
        BigInteger cn = 2 * 16 + 8, cd = 3 * (BigInteger.One << 16);                 // (2J+8)/(3*2^J), J=16
        BigInteger pn = 18, pd = 3 * 64000;                                           // partial j=15 cost 18/(3B)
        BigInteger sn = cn * pd + pn * cd, sd = cd * pd; BigInteger g = BigInteger.GreatestCommonDivisor(sn, sd);
        sb.Append("(b) c_B = " + (sn / g) + "/" + (sd / g) + " (reported 913/3072000: " + (sn / g == 913 && sd / g == 3072000) + ")\n");
        double cB = 913.0 / 3072000.0, IB = 0.000564832133936319; string caps = "";
        foreach (int R in new int[] { 2, 10, 100, 1000 }) caps += "R=" + R + ": " + (IB + cB * R).ToString("F12", System.Globalization.CultureInfo.InvariantCulture) + "  ";
        sb.Append("(b) I_B + c_B R: " + caps + "(reported 0.001159233176, 0.003536837343, 0.030284884218, 0.297765352968)\n");
        string th = ""; foreach (double L in new double[] { 0.01, 0.1, 0.5 }) th += "L=" + L + ": R>=" + Math.Ceiling((L - IB) / cB) + "  ";
        sb.Append("(b) thresholds " + th + "(reported 32, 335, 1681)\n");
        // (c)
        double minEff = 1e9; int arg = 0; for (int n = 5; n < 200001; n += 2) { double e1 = 0.5 + 1.0 + 2.0 * n / (3.0 * n + 1); if (e1 < minEff) { minEff = e1; arg = n; } }
        sb.Append("(c) lower bound 3/2 + 2n/(3n+1) over odd n>=5: minimum " + minEff + " at n=" + arg + " (17/8 = 2.125)\n");
        double gamma = -(Math.Log(2.0 / Math.Log(3, 2) * 0 + 1) * 0); // placeholder replaced below
        double al = Math.Log(2) / Math.Log(3); gamma = -(al * Math.Log(al, 2) + (1 - al) * Math.Log(1 - al, 2));
        double val = 512.0 / 17.0 * Math.Pow(2, (0.95 - 1) * 65) / Math.Sqrt(63), val2 = 512.0 / 17.0 * Math.Pow(2, (gamma - 1) * 65) / Math.Sqrt(63);
        sb.Append("(c) gamma = h_2(log_3 2) = " + gamma.ToString("F9", System.Globalization.CultureInfo.InvariantCulture) + " < 19/20; (512/17) 2^((19/20-1) 65)/sqrt(63) = " + val.ToString("F6", System.Globalization.CultureInfo.InvariantCulture) + " < 81/200 = 0.405 < log(3/2) = " + Math.Log(1.5).ToString("F6", System.Globalization.CultureInfo.InvariantCulture) + " (with gamma: " + val2.ToString("F6", System.Globalization.CultureInfo.InvariantCulture) + ")\n");
        // (d)
        sb.Append("(d) 1.244099542 / 1.049113847 = " + (1.244099542 / 1.049113847).ToString("F9", System.Globalization.CultureInfo.InvariantCulture) + " (reported divisor 1.185857516)\n");
        return sb.ToString();
    }
    public static void Main() { Console.WriteLine(Run()); }
}

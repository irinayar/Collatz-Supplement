// Exact checks for the singleton-run bounds (m = occurrences of 010 in a parity word of length j, a = ones).
using System;
using System.Numerics;
using System.Text;

public static class Singleton
{
    static BigInteger P(int b, int e) { return BigInteger.Pow(b, e); }
    public static string Run()
    {
        StringBuilder sb = new StringBuilder();
        // (256/243)^16 > 2; (477/200)^200 < (3/2)^125 2^178; (13/4)^600 < 2^1027
        sb.Append("A " + (P(256, 16) > 2 * P(243, 16)));
        sb.Append("; B " + (P(477, 200) * P(2, 125) < P(3, 125) * P(2, 178) * P(200, 200)));
        sb.Append("; C " + (P(13, 600) < P(2, 1027) * P(4, 600)));
        // rational ratios (24/25)^50 > 1/8, (19/20)^25 > 1/4
        sb.Append("; D " + (8 * P(24, 50) > P(25, 50)) + "; E " + (4 * P(19, 25) > P(20, 25)));
        // four-state weighted sums against brute force for j <= 18
        int bad = 0;
        double[][] tr = new double[][] { new double[] { 1.5, 0.5, 477.0 / 200 }, new double[] { 2, 2, 3.25 } };
        for (int j = 2; j <= 18; j++)
        {
            double f0 = 0, f1 = 0;
            for (int w = 0; w < (1 << j); w++)
            {
                int a = 0, m = 0;
                for (int i = 0; i < j; i++) a += (w >> i) & 1;
                for (int i = 0; i + 2 < j; i++) if (((w >> i) & 7) == 2) m++;
                f0 += Math.Pow(1.5, a) * Math.Pow(0.5, m); f1 += Math.Pow(2, a) * Math.Pow(2, m);
            }
            if (f0 > 2 * Math.Pow(tr[0][2], j) || f1 > 2 * Math.Pow(tr[1][2], j)) bad++;
        }
        sb.Append("; brute force j<=18 failures " + bad);
        double r1 = Math.Pow(2, -3.0 / 50), r2 = Math.Pow(2, -2.0 / 25);
        foreach (int J in new int[] { 256, 512, 1024, 8192 })
        {
            double v = 2.0 / 3 * (Math.Pow(r1, J) / (1 - r1) + Math.Pow(r2, J) / (1 - r2));
            double q = 2.0 / 3 * (25 * Math.Pow(0.96, J) + 20 * Math.Pow(0.95, J));
            sb.Append("\nJ=" + J + " series " + v.ToString("E6") + " rational " + q.ToString("E9"));
        }
        return sb.ToString();
    }
}

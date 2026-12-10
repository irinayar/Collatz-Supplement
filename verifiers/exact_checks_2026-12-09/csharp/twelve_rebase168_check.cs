// K168 rebase: exact survival fractions p(24,a) of continuations from depth 24 to D=4096 without crossing; screen H and bound U.
using System;
using System.Text;

public static class Rebase168
{
    public static string Run()
    {
        int D = 4096; double l2 = Math.Log(2), l3 = Math.Log(3);
        double[] next = new double[D + 3], cur = new double[D + 3];
        for (int a = 0; a <= D; a++) next[a] = (a * l3 >= D * l2 - 1e-9) ? 1.0 : 0.0;      // terminal j = D
        double[][] keep = new double[1][]; 
        for (int j = D - 1; j >= 24; j--)
        {
            for (int a = 0; a <= j; a++)
            {
                if (a * l3 < j * l2 - 1e-9) { cur[a] = 0; continue; }
                cur[a] = (next[a] + next[a + 1]) / 2;
            }
            for (int a = j + 1; a < D + 3; a++) cur[a] = 0;
            double[] t = next; next = cur; cur = t;
        }
        double[] p24 = next;
        int[] aW = { 16, 17, 18, 19, 20, 21, 22, 23, 24 };
        double[] W = { 4900702126, 5217046191, 3312094731, 1476502353, 480893224, 114159716, 18788857, 1983875, 93869 };
        double P = 177147, H = 0; double norm = P * Math.Pow(2, 22);
        StringBuilder sb = new StringBuilder("p(24,a): ");
        for (int i = 0; i < aW.Length; i++) { H += W[i] * p24[aW[i]] / norm; sb.Append(aW[i] + ":" + p24[aW[i]].ToString("E6") + " "); }
        int[] aA = { 16, 17, 18, 23, 24 }; double[] A = { 189764, 204050, 19025, 93869, 93869 }; double U = 0;
        for (int i = 0; i < aA.Length; i++) U += A[i] * p24[aA[i]] / norm;
        sb.Append("\nH = " + H.ToString("E15") + " (claimed 1.158545194145111e-66)\nU = " + U.ToString("E15") + " (claimed 8.979113174505078e-70)");
        sb.Append("\nH-U = " + (H - U).ToString("E15") + " (claimed lower 1.157647282827660e-66 after Dpub 1.5e-108)");
        sb.Append("\nodd-relative [(H-U)/2, H/2] = [" + ((H - U) / 2).ToString("E7") + ", " + (H / 2).ToString("E7") + "]");
        return sb.ToString();
    }
}
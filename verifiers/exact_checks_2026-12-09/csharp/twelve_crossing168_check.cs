// K165-K168: first coefficient crossing census for n = 3 mod 4 below 860947, cutoffs, and the exact residual of the 4096-step rule.
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

public static class Crossing168
{
    public static string Run()
    {
        StringBuilder sb = new StringBuilder();
        double l2 = Math.Log(2), l3 = Math.Log(3);
        foreach (int D in new int[] { 1000, 4096 })
        {
            double best = 0; int bj = 0, ba = 0;
            for (int j = 2; j <= D; j++)
            {
                int A = (int)Math.Ceiling(j * l2 / l3) - 1;                // max a with 3^a < 2^j
                if (A <= 0) continue;
                // exact check of A
                BigInteger p2 = BigInteger.One << j; while (BigInteger.Pow(3, A + 1) < p2) A++; while (BigInteger.Pow(3, A) >= p2) A--;
                double ratio = Math.Exp(A * l3 - j * l2);                     // 3^A / 2^j < 1
                double v = A / (3.0 * (1 - ratio));
                if (v > best) { best = v; bj = j; ba = A; }
            }
            sb.Append("D=" + D + ": largest cutoff A_j/(3(1-3^A/2^j)) = " + best.ToString("F3") + " at j=" + bj + " a=" + ba + "\n");
        }
        // census
        long cnt = 0, by24 = 0, by1000 = 0, bad = 0; int maxStep = 0; long maxN = 0; HashSet<string> words = new HashSet<string>();
        for (long n = 3; n < 860947; n += 4)
        {
            cnt++;
            BigInteger x = n; int a = 0; int j = 0; StringBuilder w = new StringBuilder(); bool done = false;
            while (j < 5000)
            {
                if (x.IsEven) { x >>= 1; w.Append('0'); } else { x = (3 * x + 1) >> 1; a++; w.Append('1'); }
                j++;
                if (BigInteger.Pow(3, a) < (BigInteger.One << j)) { if (x < n) { done = true; } else bad++; break; }
            }
            if (!done) continue;
            if (j <= 24) by24++; else if (j <= 1000) by1000++;
            if (j > maxStep) { maxStep = j; maxN = n; }
            words.Add(w.ToString());
        }
        sb.Append("census n=3 mod 4, 3<=n<860947: starts " + cnt + " strict descent at first crossing, by 24: " + by24 + ", 25..1000: " + by1000 + " non-descending crossings: " + bad + " max step " + maxStep + " at n=" + maxN + " distinct words " + words.Count + "\n");
        // residual fraction
        foreach (int D in new int[] { 24, 64, 100, 256, 512, 1000, 2048, 4096 })
        {
            double[] p = new double[D + 2]; p[2] = 1.0;      // after two letters 11: a=2
            for (int j = 3; j <= D; j++)
            {
                double[] q = new double[D + 2];
                for (int a = 0; a <= j; a++)
                {
                    if (a * l3 < j * l2 - 1e-9) continue;                     // need 3^a >= 2^j
                    double s = (a <= j - 1 ? p[a] : 0) + (a >= 1 ? p[a - 1] : 0);
                    q[a] = s / 2;
                }
                p = q;
            }
            double R = 0; for (int a = 0; a <= D; a++) R += p[a];
            sb.Append("D=" + D + " residual " + R.ToString("E15") + "\n");
        }
        return sb.ToString();
    }
}
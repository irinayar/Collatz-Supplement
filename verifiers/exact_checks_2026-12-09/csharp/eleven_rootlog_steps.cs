// Checks each inequality used in the induction for W(2^L) <= 19 f(L), f(L) = 2^(gL)/sqrt(L+1), 100 <= L <= max.
using System;

public static class RootLogSteps
{
    public static string Run(int max)
    {
        double a = Math.Log(2.0) / Math.Log(3.0), c = Math.Log(3.0) / Math.Log(2.0);
        double g = -a * Math.Log(a, 2.0) - (1 - a) * Math.Log(1 - a, 2.0);
        double[] lf = new double[max + 2];
        for (int i = 1; i <= max + 1; i++) lf[i] = lf[i - 1] + Math.Log(i, 2.0);
        double worstLow = 0, worstHigh = 0, worstRatio = 0, worstCube = 0, worstTop = 0; int fail = 0;
        for (int L = 100; L <= max; L++)
        {
            double logf = g * L - 0.5 * Math.Log(L + 1.0, 2.0);
            int s = (int)Math.Floor(a * L) - 3, m = (int)Math.Ceiling(a * L);
            double low = 0, high = 0;
            for (int r = 0; r <= s; r++)
            {
                int M = (int)Math.Ceiling(1 + r * c);
                if (M > L - 3) fail++;
                low += Math.Pow(2.0, g * M - 0.5 * Math.Log(M + 1.0, 2.0) - logf);
            }
            for (int r = s + 1; r <= L; r++) high += Math.Pow(2.0, lf[L] - lf[r] - lf[L - r] - logf);
            double ratio = (double)(L - s - 1) / (s + 2);
            double cube = Math.Pow((double)m / (L - m + 1), 3);
            double top = Math.Pow(2.0, lf[L] - lf[m] - lf[L - m] - logf);
            if (low > worstLow) worstLow = low;
            if (high > worstHigh) worstHigh = high;
            if (ratio > worstRatio) worstRatio = ratio;
            if (cube > worstCube) worstCube = cube;
            if (top > worstTop) worstTop = top;
        }
        // smallest exponent m with bound < ln(3/2), for the three available constants
        int mNew = 0, mThree = 0, mTen = 0;
        double lim = Math.Log(1.5);
        for (int e = 2; e < 1000; e++)
        {
            if (mNew == 0 && 37.0 / (3 * (1 - g)) * Math.Pow(2.0, -(1 - g) * e) / Math.Sqrt(e + 1.0) < lim) mNew = e;
            if (mThree == 0 && 28.0 / (3 * (1 - g)) * Math.Pow(2.0, -(1 - g) * e) < lim) mThree = e;
            if (mTen == 0 && 5270.0 / 63 * Math.Pow(Math.Pow(2.0, e) - 1, -0.05) < lim) mTen = e;
        }
        double F71 = 71;
        double v3 = 28.0 / (3 * (1 - g)) * Math.Pow(2.0, -(1 - g) * F71);
        double v10 = 5270.0 / 63 * Math.Pow(2.0, -0.05 * F71);
        double vn = 37.0 / (3 * (1 - g)) * Math.Pow(2.0, -(1 - g) * F71) / Math.Sqrt(72.0);
        return "L=100.." + max + " index failures " + fail + "; max low/f " + worstLow.ToString("F3") + " (proof: 5.7); max high/f " + worstHigh.ToString("F3")
            + " (proof: 12.95); max ratio " + worstRatio.ToString("F4") + " (0.654); max cube " + worstCube.ToString("F4") + " (5.25); max binom(L,m)/f " + worstTop.ToString("F4") + " (0.85)"
            + "\n19*2^g = " + (19 * Math.Pow(2.0, g)).ToString("F4") + "; 37/(1-g) = " + (37 / (1 - g)).ToString("F3") + "; /3 = " + (37 / (3 * (1 - g))).ToString("F3")
            + "\nproduct below 3/2 from 2^m: new m=" + mNew + ", III constant m=" + mThree + ", X constant m=" + mTen
            + "\nlog bounds at F=2^71: III " + v3.ToString("F3") + ", X " + v10.ToString("F3") + ", new " + vn.ToString("F3");
    }
}

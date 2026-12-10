// Sliding phase-weighted scarcity and adjacent phase-cell union debit: exact integer dynamic programmes (W=48).
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

public static class SlidingUnion
{
    const int W = 48;
    static int Q, K, T;
    static BigInteger[] p3 = new BigInteger[W + 2]; static int[] dd = new int[W + 2];
    class Cell { public int[] d; public int[,] wt; public int[] pref; public int cut; }
    static Cell MakeCell(int[] d, int cut)
    {
        Cell c = new Cell(); c.d = (int[])d.Clone(); c.cut = cut;
        BigInteger cn, cd;
        if (cut == 0) { cn = 1; cd = 2; } else { cn = p3[cut]; cd = BigInteger.Pow(2, dd[cut] + 1); }
        c.wt = new int[W, T + 2]; c.pref = new int[W + 1];
        for (int k = 0; k < W; k++)
        {
            BigInteger num = cn * BigInteger.Pow(2, d[k]), den = cd * p3[k];
            for (int g = 0; g <= T + 1; g++) c.wt[k, g] = (int)((Q * num * (BigInteger.Pow(2, g) - 1)) / (den * BigInteger.Pow(2, g)));
            c.pref[k + 1] = c.pref[k] + c.wt[k, 1];
        }
        return c;
    }
    // generic DP: cost of position l at deficit g (core) is cost(l,g); outside positions use out[l]
    static void Dp(int[] d, int[] outPref, Func<int, int, int> cost, int forbid, ulong[,] histN)
    {
        for (int i = 0; i < W - 1; i++)
        {
            if (outPref[i] > K) break;
            if (i == forbid) continue;
            ulong[] dp = new ulong[(T + 1) * (K + 1)], nw = new ulong[(T + 1) * (K + 1)];
            dp[outPref[i]] = 1;
            for (int j = i + 1; j < W; j++)
            {
                int e = d[j] - d[j - 1];
                Array.Clear(nw, 0, nw.Length);
                for (int g = 0; g <= T; g++)
                {
                    int hmax = Math.Min(g + e - 1, T);
                    for (int c = 0; c <= K; c++)
                    {
                        ulong n = dp[g * (K + 1) + c]; if (n == 0) continue;
                        for (int h = 0; h <= hmax; h++) { int cc = c + cost(j, h); if (cc <= K) nw[h * (K + 1) + cc] += n; }
                    }
                }
                ulong[] tmp = dp; dp = nw; nw = tmp;
                int tail = outPref[W] - outPref[j + 1];
                if (j != forbid && tail <= K) { int s = d[j] - d[i]; for (int c = 0; c + tail <= K; c++) { ulong n = dp[c]; if (n != 0) histN[s, c + tail] += n; } }
            }
        }
    }
    public static string Run(int Kk, int Qq, int lamN, int lamD, BigInteger Xn, BigInteger Xd)
    {
        K = Kk; Q = Qq; T = K / (Q / 4);
        p3[0] = 1; for (int i = 1; i <= W + 1; i++) p3[i] = p3[i - 1] * 3;
        for (int i = 0; i <= W + 1; i++) { int bl = 0; BigInteger t = p3[i]; while (t > 1) { t >>= 1; bl++; } dd[i] = bl; }
        List<int> order = new List<int>(); for (int i = 1; i < W; i++) order.Add(i);
        order.Sort(delegate(int a, int b) { return (BigInteger.Pow(2, dd[a]) * p3[b]).CompareTo(BigInteger.Pow(2, dd[b]) * p3[a]); });
        order.Add(0);
        int[] d = new int[W]; for (int i = 0; i < W; i++) d[i] = dd[i];
        List<Cell> cells = new List<Cell>();
        foreach (int cut in order) { cells.Add(MakeCell(d, cut)); if (cut != 0) d[cut]++; }
        ulong[,] hN = new ulong[80, K + 1], iN = new ulong[80, K + 1];
        for (int ci = 0; ci < cells.Count; ci++)
        {
            Cell c = cells[ci];
            Dp(c.d, c.pref, delegate(int l, int g) { return c.wt[l, g]; }, -1, hN);
            if (ci + 1 < cells.Count)
            {
                Cell n2 = cells[ci + 1]; int t = c.cut; if (t == 0) throw new Exception("cut");
                int[] jp = new int[W + 1]; for (int l = 0; l < W; l++) jp[l + 1] = jp[l] + Math.Max(c.wt[l, 1], n2.wt[l, 1]);
                Dp(c.d, jp, delegate(int l, int g) { return Math.Max(c.wt[l, g], n2.wt[l, g + (l == t ? 1 : 0)]); }, t, iN);
            }
        }
        BigInteger rhoN = BigInteger.Pow(10, 17) + 1, rhoD = BigInteger.Pow(10, 17);
        // 2*rho*lambda - 1 = (2*lamN*rhoN - lamD*rhoD)/(lamD*rhoD)
        BigInteger widthN = (2 * lamN * rhoN - lamD * rhoD) * Xn, widthD = lamD * rhoD * Xd;
        BigInteger[] Hc = new BigInteger[K + 1], Ic = new BigInteger[K + 1];
        for (int s = 0; s < 80; s++)
        {
            BigInteger mult = 1 + widthN / (widthD * BigInteger.Pow(2, s + 1));
            for (int c = 0; c <= K; c++) { if (hN[s, c] != 0) Hc[c] += hN[s, c] * mult; if (iN[s, c] != 0) Ic[c] += iN[s, c] * mult; }
        }
        BigInteger NK = 0, IK = 0, A = 0, B = 0;
        for (int c = 0; c < K; c++) { NK += Hc[c]; IK += Ic[c]; A += (K - c) * Hc[c]; B += (K - c) * Ic[c]; }
        int L = 9600; double beta = Math.Log(3) / Math.Log(2); double[] f = new double[2 * L + 1];
        for (int k = -L; k <= L; k++) { double x = k * beta; f[k + L] = Math.Pow(2, -(x - Math.Floor(x))); }
        double[] pre = new double[2 * L + 2]; for (int k = 0; k <= 2 * L; k++) pre[k + 1] = pre[k] + f[k];
        double best = 0; for (int h = 0; h < L; h++) { double sum = pre[(L - 1 - h) + L + 1] - pre[(0 - h) + L]; if (sum > best) best = sum; }
        double U = (double)(L - W + 1) * K / (W * Q);
        double capH = (1 + 1e-17) * (best / L - U / L + (((double)A) / (W * Q) + L) / 72057431978.0);
        double capU = (1 + 1e-17) * (best / L - U / L + (((double)(A - B)) / (W * Q) + L) / 72057431978.0);
        return "K=" + K + " Q=" + Q + " sumH " + NK + " sumI " + IK + " A " + A + " B " + B + " cap(sliding) " + capH.ToString("F9") + " cap(union) " + capU.ToString("F9") + " S/lam<=S-U " + (best / ((double)lamN / lamD) <= best - U);
    }
}
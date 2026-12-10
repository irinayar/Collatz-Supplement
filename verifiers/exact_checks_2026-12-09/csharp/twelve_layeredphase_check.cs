// Layered phase-weighted scarcity: histogram of low-cost windows (W=48, Q=256) by exact integer dynamic programming.
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

public static class LayeredPhase
{
    const int W = 48, Q = 256;
    public static string Run(int K, BigInteger Xn, BigInteger Xd)
    {
        int T = K / (Q / 4);
        BigInteger[] p3 = new BigInteger[W + 1]; int[] dd = new int[W + 1];
        p3[0] = 1; for (int i = 1; i <= W; i++) p3[i] = p3[i - 1] * 3;
        for (int i = 0; i <= W; i++) { int bl = 0; BigInteger t = p3[i]; while (t > 1) { t >>= 1; bl++; } dd[i] = bl; }   // floor(i log2 3)
        // cuts: theta = 1-{i beta}; order by f(i)=2^{d}/3^i ascending
        List<int> order = new List<int>(); for (int i = 1; i < W; i++) order.Add(i);
        order.Sort(delegate(int a, int b) { return (BigInteger.Pow(2, dd[a]) * p3[b]).CompareTo(BigInteger.Pow(2, dd[b]) * p3[a]); });
        order.Add(0);
        int[] d = new int[W]; for (int i = 0; i < W; i++) d[i] = dd[i];
        BigInteger[,] hist = new BigInteger[80, K + 1];
        ulong[,] histN = new ulong[80, K + 1];
        long cells = 0;
        foreach (int cut in order)
        {
            cells++;
            BigInteger cn, cd;                       // 2^{-theta*} = cn/cd
            if (cut == 0) { cn = 1; cd = 2; } else { cn = p3[cut]; cd = BigInteger.Pow(2, dd[cut] + 1); }
            int[,] wt = new int[W, T + 1]; int[] pref = new int[W + 1];
            for (int k = 0; k < W; k++)
            {
                BigInteger num = cn * BigInteger.Pow(2, d[k]), den = cd * p3[k];
                for (int g = 0; g <= T; g++)
                {
                    BigInteger v = (Q * num * (BigInteger.Pow(2, g) - 1)) / (den * BigInteger.Pow(2, g));
                    wt[k, g] = (int)v;
                }
                if (wt[k, 1] < Q / 4) throw new Exception("weight floor");
                pref[k + 1] = pref[k] + wt[k, 1];
            }
            for (int i = 0; i < W - 1; i++)
            {
                if (pref[i] > K) break;
                ulong[] dp = new ulong[(T + 1) * (K + 1)], nw = new ulong[(T + 1) * (K + 1)];
                dp[0 * (K + 1) + pref[i]] = 1;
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
                            for (int h = 0; h <= hmax; h++) { int cc = c + wt[j, h]; if (cc <= K) nw[h * (K + 1) + cc] += n; }
                        }
                    }
                    ulong[] tmp = dp; dp = nw; nw = tmp;
                    int tail = pref[W] - pref[j + 1];
                    if (tail <= K) { int s = d[j] - d[i]; for (int c = 0; c + tail <= K; c++) { ulong n = dp[c]; if (n != 0) histN[s, c + tail] += n; } }
                }
            }
            if (cut != 0) d[cut]++;
        }
        // capacity multiplier
        BigInteger rhoN = BigInteger.Pow(10, 17) + 1, rhoD = BigInteger.Pow(10, 17);
        BigInteger widthN = (221 * rhoN - 100 * rhoD) * Xn, widthD = 100 * rhoD * Xd;
        BigInteger[] H = new BigInteger[K + 1];
        for (int s = 0; s < 80; s++)
        {
            BigInteger mult = 1 + widthN / (widthD * BigInteger.Pow(2, s + 1));
            for (int c = 0; c <= K; c++) if (histN[s, c] != 0) H[c] += histN[s, c] * mult;
        }
        BigInteger N = 0, A = 0; for (int c = 0; c < K; c++) { N += H[c]; A += (K - c) * H[c]; }
        // S/L by double
        int L = 9600; double beta = Math.Log(3) / Math.Log(2); double[] f = new double[2 * L + 1];
        for (int k = -L; k <= L; k++) { double x = k * beta; f[k + L] = Math.Pow(2, -(x - Math.Floor(x))); }
        double best;
        best = 0; double[] pre = new double[2 * L + 2]; for (int k = 0; k <= 2 * L; k++) pre[k + 1] = pre[k] + f[k];
        for (int h = 0; h < L; h++) { double sum = pre[(L - 1 - h) + L + 1] - pre[(0 - h) + L]; if (sum > best) best = sum; }
        double cap = (1 + 1e-17) * (best / L - (double)K / (W * Q) + ((double)A / Q + L) / 72057431978.0);
        return "K=" + K + " cells " + cells + " N_K " + N + " sumN " + A + " S/L " + (best / L).ToString("F9") + " cap " + cap.ToString("F9");
    }
}
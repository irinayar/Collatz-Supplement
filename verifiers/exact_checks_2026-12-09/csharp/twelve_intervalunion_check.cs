// Narrow intervals for the first good value (K630) and the forced successor bit (K632): exact integer dynamic programmes, W=48.
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

public static class IntervalUnion
{
    const int W = 48;
    static int Q, K, T;
    static BigInteger[] p3 = new BigInteger[W + 2]; static int[] dd = new int[W + 2];
    static BigInteger RHON = BigInteger.Pow(10, 17) + 1, RHOD = BigInteger.Pow(10, 17);
    class Cell { public int[] d; public int[,] wt; public int[] pref; public int cut; public BigInteger[] loN, loD, hiN, hiD; }
    // rational helpers: (n,d) with d > 0
    static int Cmp(BigInteger an, BigInteger ad, BigInteger bn, BigInteger bd) { return (an * bd).CompareTo(bn * ad); }

    static Cell MakeCell(int[] d, int cut, int prevCut, bool first)
    {
        Cell c = new Cell(); c.d = (int[])d.Clone(); c.cut = cut;
        BigInteger cn, cd;                                       // 2^{-theta*}
        if (cut == 0) { cn = 1; cd = 2; } else { cn = p3[cut]; cd = BigInteger.Pow(2, dd[cut] + 1); }
        BigInteger ln, ld;                                       // 2^{-theta_lo}
        if (first) { ln = 1; ld = 1; } else { ln = p3[prevCut]; ld = BigInteger.Pow(2, dd[prevCut] + 1); }
        c.wt = new int[W, T + 2]; c.pref = new int[W + 1];
        c.loN = new BigInteger[W]; c.loD = new BigInteger[W]; c.hiN = new BigInteger[W]; c.hiD = new BigInteger[W];
        BigInteger lamN = 23, lamD = 20;
        for (int k = 0; k < W; k++)
        {
            BigInteger num = cn * BigInteger.Pow(2, d[k]), den = cd * p3[k];                  // F_k = num/den
            for (int g = 0; g <= T + 1; g++) c.wt[k, g] = (int)((Q * num * (BigInteger.Pow(2, g) - 1)) / (den * BigInteger.Pow(2, g)));
            c.pref[k + 1] = c.pref[k] + c.wt[k, 1];
            BigInteger un = ln * BigInteger.Pow(2, d[k]), ud = ld * p3[k];                    // U_k = un/ud
            // lo = max(1, 1/(rho U)) = max(1, RHOD*ud/(RHON*un))
            BigInteger lN = RHOD * ud, lD = RHON * un; if (Cmp(lN, lD, 1, 1) < 0) { lN = 1; lD = 1; }
            // hi = min(2 rho lambda, rho lambda / F) = min(2*RHON*lamN/(RHOD*lamD), RHON*lamN*den/(RHOD*lamD*num))
            BigInteger h1N = 2 * RHON * lamN, h1D = RHOD * lamD, h2N = RHON * lamN * den, h2D = RHOD * lamD * num;
            if (Cmp(h2N, h2D, h1N, h1D) < 0) { h1N = h2N; h1D = h2D; }
            c.loN[k] = lN; c.loD[k] = lD; c.hiN[k] = h1N; c.hiD[k] = h1D;
        }
        return c;
    }
    static void Dp(int[] d, int[] outPref, Func<int, int, int> cost, int forbid, Action<int, int, int, ulong> sink)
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
                if (j != forbid && tail <= K) for (int c = 0; c + tail <= K; c++) { ulong n = dp[c]; if (n != 0) sink(i, j, c + tail, n); }
            }
        }
    }
    // ceil / floor of R*(1 + X*w/2^m) where w = wn/wd, X = xn/xd
    static BigInteger Mult(BigInteger R, BigInteger xn, BigInteger xd, BigInteger wn, BigInteger wd, int m, bool up)
    {
        BigInteger den = BigInteger.Pow(2, m) * wd * xd; BigInteger num = R * (den + xn * wn);
        BigInteger rem; BigInteger q = BigInteger.DivRem(num, den, out rem);
        if (up && !rem.IsZero) q += 1;
        return q;
    }
    public static string Run(int Kk, int Qq, BigInteger Xn, BigInteger Xd, bool forced)
    {
        K = Kk; Q = Qq; T = K / (Q / 4);
        p3[0] = 1; for (int i = 1; i <= W + 1; i++) p3[i] = p3[i - 1] * 3;
        for (int i = 0; i <= W + 1; i++) { int bl = 0; BigInteger t = p3[i]; while (t > 1) { t >>= 1; bl++; } dd[i] = bl; }
        List<int> order = new List<int>(); for (int i = 1; i < W; i++) order.Add(i);
        order.Sort(delegate(int a, int b) { return (BigInteger.Pow(2, dd[a]) * p3[b]).CompareTo(BigInteger.Pow(2, dd[b]) * p3[a]); });
        order.Add(0);
        int[] d = new int[W]; for (int i = 0; i < W; i++) d[i] = dd[i];
        List<Cell> cells = new List<Cell>(); int prevCut = -1;
        foreach (int cut in order) { cells.Add(MakeCell(d, cut, prevCut, prevCut < 0)); prevCut = cut; if (cut != 0) d[cut]++; }
        BigInteger R = 3 * BigInteger.Pow(2, 20);
        BigInteger[] V = new BigInteger[K + 1], E = new BigInteger[K + 1];
        for (int ci = 0; ci < cells.Count; ci++)
        {
            Cell c = cells[ci];
            Dp(c.d, c.pref, delegate(int l, int g) { return c.wt[l, g]; }, -1, delegate(int i, int j, int cost, ulong n)
            {
                int m = c.d[j] - c.d[i] + 1;
                if (forced && j < W - 1) { if (c.d[j + 1] - c.d[j] != 2) return; m += 1; }
                BigInteger wn = c.hiN[i] * c.loD[i] - c.loN[i] * c.hiD[i], wd = c.hiD[i] * c.loD[i];
                if (wn.Sign < 0) return;
                V[cost] += n * Mult(R, Xn, Xd, wn, wd, m, true);
            });
            if (ci + 1 < cells.Count)
            {
                Cell n2 = cells[ci + 1]; int t = c.cut;
                int[] jp = new int[W + 1]; for (int l = 0; l < W; l++) jp[l + 1] = jp[l] + Math.Max(c.wt[l, 1], n2.wt[l, 1]);
                Dp(c.d, jp, delegate(int l, int g) { return Math.Max(c.wt[l, g], n2.wt[l, g + (l == t ? 1 : 0)]); }, t, delegate(int i, int j, int cost, ulong n)
                {
                    int m = c.d[j] - c.d[i] + 1;
                    if (forced && j < W - 1) { if (c.d[j + 1] - c.d[j] != 2 || n2.d[j + 1] - n2.d[j] != 2) return; m += 1; }
                    // overlap of the two intervals of position i
                    BigInteger loN = c.loN[i], loD = c.loD[i], hiN = c.hiN[i], hiD = c.hiD[i];
                    if (Cmp(n2.loN[i], n2.loD[i], loN, loD) > 0) { loN = n2.loN[i]; loD = n2.loD[i]; }
                    if (Cmp(n2.hiN[i], n2.hiD[i], hiN, hiD) < 0) { hiN = n2.hiN[i]; hiD = n2.hiD[i]; }
                    BigInteger on = hiN * loD - loN * hiD, od = hiD * loD;
                    if (on.Sign <= 0) return;
                    E[cost] += n * Mult(R, Xn, Xd, on, od, m, false);
                });
            }
        }
        BigInteger sv = 0, se = 0, aa = 0;
        for (int c = 0; c < K; c++) { sv += (K - c) * V[c]; se += (K - c) * E[c]; }
        BigInteger g1 = BigInteger.GreatestCommonDivisor(sv, R), g2 = BigInteger.GreatestCommonDivisor(se, R);
        aa = sv - se;
        int L = 9600; double beta = Math.Log(3) / Math.Log(2); double[] f = new double[2 * L + 1];
        for (int k = -L; k <= L; k++) { double x = k * beta; f[k + L] = Math.Pow(2, -(x - Math.Floor(x))); }
        double[] pre = new double[2 * L + 2]; for (int k = 0; k <= 2 * L; k++) pre[k + 1] = pre[k] + f[k];
        double best = 0; for (int h = 0; h < L; h++) { double sum = pre[(L - 1 - h) + L + 1] - pre[(0 - h) + L]; if (sum > best) best = sum; }
        double U = (double)(L - W + 1) * K / (W * Q);
        double Astar = (double)aa / (double)R;
        double cap = (1 + 1e-17) * (best / L - U / L + (Astar / (W * Q) + L) / 72057431978.0);
        return (forced ? "FORCED " : "K630 ") + "K=" + K + " sumV/R " + (sv / g1) + "/" + (R / g1) + " sumE/R " + (se / g2) + "/" + (R / g2) + " cap " + cap.ToString("F9");
    }
}

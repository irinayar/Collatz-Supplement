// Independent check of the 2026-12-04 18:37 source-frequency report.
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

public static class FreqCheck
{
    static BigInteger T(BigInteger n) { return n.IsEven ? n / 2 : (3 * n + 1) / 2; }

    // limiting densities of hit counts among odd sources, horizon H (double precision)
    public static string Law(int H)
    {
        double a = Math.Log(3.0) / Math.Log(2.0), l3 = a, l45 = Math.Log(4.5) / Math.Log(2.0);
        // possible minima: theta = b*a - i in (0, a-1]
        List<double> th = new List<double>(); Dictionary<long, int> idx = new Dictionary<long, int>();
        for (int i = 1; i <= H + 2; i++)
        {
            int b = (int)Math.Floor(i / a) + 1; double t = b * a - i;
            if (t <= a - 1 + 1e-12) { idx[((long)i << 20) + b] = th.Count; th.Add(t); }
        }
        int M = th.Count; const int C = 6; // hits pooled 0..5
        // state after j steps: [b][min][par][hits]
        int j = 1;
        double[][] cur = new double[H + 3][];
        cur[1] = new double[M * 2 * C]; cur[1][(idx[(1L << 20) + 1] * 2 + 0) * C + 0] = 1.0;
        double[] closed = new double[C]; double mu = 0; double[] markAt = new double[H + 1];
        for (j = 1; j <= H; j++)
        {
            double[][] nxt = new double[H + 3][];
            for (int b = 0; b <= j; b++)
            {
                if (cur[b] == null) continue;
                double theta = b * a - j;
                for (int m = 0; m < M; m++)
                    for (int par = 0; par < 2; par++)
                        for (int h = 0; h < C; h++)
                        {
                            double w = cur[b][(m * 2 + par) * C + h]; if (w == 0) continue;
                            double half = w * 0.5;
                            // input j even
                            {
                                int h2 = h;
                                if (par == 1 && theta > l3 && theta < l45 && theta < l3 + th[m]) { h2 = Math.Min(C - 1, h + 1); mu += half; }
                                double t2 = theta - 1;
                                if (t2 < 0) closed[h2] += half;
                                else
                                {
                                    int m2 = m;
                                    if (t2 < th[m]) m2 = idx[((long)(j + 1) << 20) + b];
                                    if (nxt[b] == null) nxt[b] = new double[M * 2 * C];
                                    nxt[b][(m2 * 2 + (1 - par)) * C + h2] += half;
                                }
                            }
                            // input j odd
                            {
                                if (nxt[b + 1] == null) nxt[b + 1] = new double[M * 2 * C];
                                nxt[b + 1][(m * 2 + 0) * C + h] += half;
                            }
                        }
            }
            cur = nxt;
        }
        double[] live = new double[C]; double s = 0;
        for (int b = 0; b < cur.Length; b++) if (cur[b] != null) for (int k = 0; k < cur[b].Length; k++) { live[k % C] += cur[b][k]; s += cur[b][k]; }
        StringBuilder sb = new StringBuilder("H=" + H + " open " + s.ToString("E4") + " mean up to H " + mu.ToString("F13"));
        for (int k = 1; k <= 5; k++)
        {
            double lo = 0, extra = 0; for (int h = 0; h < C; h++) { if (h >= k) lo += closed[h] + live[h]; else extra += live[h]; }
            sb.Append("\n at least " + k + ": " + (100 * lo).ToString("F10") + " .. " + (100 * (lo + extra)).ToString("F10") + " %");
        }
        sb.Append("\n mean/32 %: " + (100 * mu / 32).ToString("F10") + " .. " + (100 * (mu + 4 * s) / 32).ToString("F10"));
        return sb.ToString();
    }

    // all hits of z as "step:floor"
    public static List<string> Floors(BigInteger z, out int exit, out BigInteger lastEnd)
    {
        BigInteger n = z, top = T(z), min = -1; int step = 0; HashSet<BigInteger> seen = new HashSet<BigInteger>(); List<string> hits = new List<string>(); lastEnd = 0;
        while (true)
        {
            n = T(n); step++;
            if (min < 0 || n < min) min = n;
            if (n % 6 == 4) { BigInteger x = (n - 1) / 3; if (x >= 5 && x > z && x <= top && min >= x && !seen.Contains(n)) { hits.Add(step + ":" + x); lastEnd = n; } }
            seen.Add(n);
            if (n < z + 2 || step > 20000) break;
        }
        exit = step; return hits;
    }
    public static string Show(string z) { int e; BigInteger y; List<string> h = Floors(BigInteger.Parse(z), out e, out y); return z + " hits " + string.Join(" ", h) + " exit " + e; }

    static BigInteger Mod(BigInteger a, BigInteger m) { BigInteger r = a % m; return r < 0 ? r + m : r; }
    // every allowable floor class modulo M <= maxM
    public static string FloorClasses(int maxM)
    {
        int total = 0, ok = 0;
        for (int M = 1; M <= maxM; M++)
            for (int x0 = 0; x0 < M; x0++)
            {
                if (M % 2 == 0 && x0 % 2 == 0) continue;
                total++;
                int three = 3 * M, k = 0, rest = three; while (rest % 3 == 0) { rest /= 3; k++; }
                BigInteger p3k = BigInteger.Pow(3, k);
                BigInteger a = Mod(3 * x0 + 1, p3k); if (a == 0) a = p3k;
                BigInteger v = a; int D = 0;
                for (int i = 0; i < k; i++)
                {
                    int d = 3; while (Mod(BigInteger.Pow(2, d + 1) * v, 9) != 4) d++;
                    v = (BigInteger.Pow(2, d + 1) * v - 1) / 3; D += d + 1;
                }
                BigInteger u = v;
                int r = 1; while (!(BigInteger.Pow(3, r) * p3k > 3 * (BigInteger.One << (r + D)))) r++;
                if (!(BigInteger.Pow(3, r) * p3k * 2 < 9 * (BigInteger.One << (r + D)))) continue;
                BigInteger p3r = BigInteger.Pow(3, r);
                // t modulo 3^r: u + 2^D t = -1
                BigInteger two = BigInteger.Pow(2, D); BigInteger inv = BigInteger.ModPow(Mod(two, p3r), 2 * BigInteger.Pow(3, r - 1) - 1, p3r);
                BigInteger t = Mod((-1 - u) * inv, p3r); BigInteger modt = p3r;
                // t modulo the part of 3M prime to 3 (odd and even parts) and y mod 64 or even
                int odd = rest, pow2 = 1; while (odd % 2 == 0) { odd /= 2; pow2 *= 2; }
                BigInteger need2 = (M % 2 == 1) ? 64 : Math.Max(2 * pow2, 2);
                BigInteger y;
                // odd part by search
                for (int s = 0; s < odd; s++) { y = a + p3k * (t + modt * s); if (Mod(y - (3 * x0 + 1), odd) == 0) { t = t + modt * s; break; } }
                modt *= odd;
                bool found = false;
                for (int s = 0; s < (int)need2; s++)
                {
                    y = a + p3k * (t + modt * s);
                    if (M % 2 == 1) { if (y % 64 == 6) { t += modt * s; found = true; break; } }
                    else if (y % 2 == 0 && Mod(y - (3 * x0 + 1), pow2) == 0) { t += modt * s; found = true; break; }
                }
                if (!found) continue;
                modt *= need2;
                t += modt * (BigInteger.One << 40);
                BigInteger n = u + two * t; y = a + p3k * t;
                BigInteger z = (BigInteger.One << r) * (n + 1) / p3r - 1;
                int exit; BigInteger last; List<string> h = Floors(z, out exit, out last);
                if (h.Count == 0) continue;
                BigInteger x = BigInteger.Parse(h[0].Split(':')[1]);
                bool good = x == (y - 1) / 3 && Mod(x - x0, M) == 0;
                if (M % 2 == 1) good = good && h.Count == 1 && y % 64 == 6;
                if (good) ok++;
            }
        return "floor classes " + total + " realised " + ok;
    }

    static bool Balanced(List<int> w)
    {
        // only suffixes ending at the last letter need testing
        int n = w.Count;
        for (int len = 1; len <= n; len++)
        {
            int c = 0; for (int i = n - len; i < n; i++) c += w[i];
            int run = 0; for (int i = 0; i < len; i++) run += w[i];
            int lo = run, hi = run;
            for (int i = len; i < n; i++) { run += w[i] - w[i - len]; if (run < lo) lo = run; if (run > hi) hi = run; }
            if (c - lo > 1 || hi - c > 1) return false;
        }
        return true;
    }
    static int best; static long nodes; static int[] target; static int bestLen;
    static void Dfs(List<int> v, int[] row)
    {
        nodes++;
        int n = target.Length;
        if (row[n] < best) { best = row[n]; bestLen = v.Count; }
        int m = int.MaxValue; for (int i = 0; i <= n; i++) if (row[i] < m) m = row[i];
        if (m >= best || v.Count >= n + 40) return;
        for (int c = 0; c < 2; c++)
        {
            v.Add(c);
            if (Balanced(v))
            {
                int[] nr = new int[n + 1]; nr[0] = row[0] + 1;
                for (int i = 1; i <= n; i++) { int s = row[i - 1] + (target[i - 1] == c ? 0 : 1); int x = row[i] + 1; if (nr[i - 1] + 1 < x) x = nr[i - 1] + 1; nr[i] = Math.Min(s, x); }
                Dfs(v, nr);
            }
            v.RemoveAt(v.Count - 1);
        }
    }
    // least edit distance from the parity word of steps from..to-1 of z to a balanced word
    public static string Edit(string zs, int from, int to, int limit)
    {
        BigInteger n = BigInteger.Parse(zs); List<int> w = new List<int>();
        for (int i = 0; i < to; i++) { if (i >= from) w.Add(n.IsEven ? 0 : 1); n = T(n); }
        target = w.ToArray(); best = limit; nodes = 0; bestLen = -1;
        int[] row = new int[target.Length + 1]; for (int i = 0; i <= target.Length; i++) row[i] = i;
        Dfs(new List<int>(), row);
        return "length " + target.Length + " best distance below " + limit + ": " + (bestLen < 0 ? "none" : best + " at length " + bestLen) + " nodes " + nodes;
    }

    static int Imb(string w)
    {
        List<int> v = new List<int>(); foreach (char c in w) { v.Add(c - '0'); } int best2 = 0; int m = v.Count;
        for (int len = 1; len <= m; len++) { int lo = int.MaxValue, hi = int.MinValue; for (int i = 0; i + len <= m; i++) { int s = 0; for (int k = i; k < i + len; k++) s += v[k]; lo = Math.Min(lo, s); hi = Math.Max(hi, s); } best2 = Math.Max(best2, hi - lo); }
        return best2;
    }
    public static string Pieces(string zs, int from, int to)
    {
        BigInteger n = BigInteger.Parse(zs); StringBuilder w = new StringBuilder();
        for (int i = 0; i < to; i++) { if (i >= from) w.Append(n.IsEven ? '0' : '1'); n = T(n); }
        string s = w.ToString(); List<int> cuts = new List<int>();
        for (int c = 1; c < s.Length; c++) if (Imb(s.Substring(0, c)) <= 1 && Imb(s.Substring(c)) <= 1) cuts.Add(c);
        return "word length " + s.Length + " imbalance " + Imb(s) + " two-piece cuts " + cuts.Count + (cuts.Count > 0 ? " first " + cuts[0] : "");
    }
    public static string Peak(string zs, int from, int to) { BigInteger n = BigInteger.Parse(zs), top = 0; for (int i = 0; i <= to; i++) { if (i >= from && n > top) top = n; n = T(n); } return "peak " + top; }
}

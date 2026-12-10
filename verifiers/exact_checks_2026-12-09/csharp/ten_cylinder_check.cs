// Check of the partial-cylinder occupation bound (2026-12-04 19:07) and compulsory chains.
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

public static class Cylinder
{
    static BigInteger Root(BigInteger n, int k)
    {
        if (n < 2) return n;
        int bits = 0; { BigInteger t = n; while (t > 0) { t >>= 8; bits += 8; } }
        BigInteger y = BigInteger.One << ((bits + k - 1) / k);
        while (true) { BigInteger z = ((k - 1) * y + n / BigInteger.Pow(y, k - 1)) / k; if (z >= y) return y; y = z; }
    }
    static BigInteger Units(BigInteger l, BigInteger h) { return h >= l ? h - l + 1 - (h / 3 - (l - 1) / 3) : BigInteger.Zero; }

    public static string Compute()
    {
        BigInteger B = 64000, x = 81; int limit = 300, parts = 8;
        SortedSet<BigInteger> set = new SortedSet<BigInteger>(); set.Add(1); set.Add(B); set.Add(BigInteger.One << limit);
        for (int e = 0; e < limit; e++) for (int i = 0; i < parts; i++) set.Add(((BigInteger.One << e) * (parts + i) + parts - 1) / parts);
        List<BigInteger> g = new List<BigInteger>(set); int M = g.Count;
        BigInteger[] oldv = new BigInteger[M], newv = new BigInteger[M];
        int KM = limit + 5;
        BigInteger[] p3 = new BigInteger[KM + 1]; p3[0] = 1; for (int i = 1; i <= KM; i++) p3[i] = p3[i - 1] * 3;
        BigInteger c13 = BigInteger.Pow(13, 20);
        Dictionary<int, BigInteger[]> binom = new Dictionary<int, BigInteger[]>(), tail = new Dictionary<int, BigInteger[]>(), cs = new Dictionary<int, BigInteger[]>();
        int strict = 0;
        for (int idx = 0; idx < M; idx++)
        {
            BigInteger H = g[idx];
            if (H < x) { oldv[idx] = 0; newv[idx] = 0; continue; }
            BigInteger baseb = BigInteger.Min(Units(x, H), Root(c13 * BigInteger.Pow(H, 19), 20));
            BigInteger o = baseb, nw = baseb;
            int h = 0; { BigInteger t = H; while (t > 0) { t >>= 1; h++; } }
            SortedSet<int> ks = new SortedSet<int>(new int[] { 8, 16, 32, h / 2, 3 * h / 4, h - 16, h - 8, h - 4, h });
            foreach (int k in ks)
            {
                if (k < 4 || k > h + 2 || k >= limit + 5) continue;
                if (!binom.ContainsKey(k))
                {
                    BigInteger[] bn = new BigInteger[k + 1]; bn[0] = 1; for (int a = 1; a <= k; a++) bn[a] = bn[a - 1] * (k - a + 1) / a;
                    BigInteger[] tl = new BigInteger[k + 1]; for (int j = k - 1; j >= 0; j--) tl[j] = tl[j + 1] + bn[j + 1];
                    BigInteger[] cc = new BigInteger[k + 1]; for (int a = 0; a <= k; a++) cc[a] = (BigInteger.One << (k - a)) * (p3[a] - (BigInteger.One << a));
                    binom[k] = bn; tail[k] = tl; cs[k] = cc;
                }
                BigInteger D = BigInteger.One << k;
                BigInteger r = (H - x + 1 + D - 1) / D, cap = r - r / 3;
                for (int j = Math.Max(0, 63 * k / 100 - 14); j <= Math.Min(k, 63 * k / 100); j++)
                {
                    BigInteger Y = (p3[j] * H + cs[k][j]) / D;
                    if (Y >= H) break;
                    BigInteger oo = k + Bound(g, oldv, Y, idx, x) + cap * tail[k][j];
                    if (oo < o) o = oo;
                    int l = LowerBound(g, Y, idx);
                    BigInteger Z = l < idx ? g[l] : Y;
                    if (Z < x || Bound(g, newv, Z, idx, x) > Bound(g, newv, Y, idx, x)) Z = Y;
                    BigInteger low = k + Bound(g, newv, Z, idx, x);
                    if (low >= nw) continue;
                    BigInteger total = low;
                    for (int a = j + 1; a <= k; a++)
                    {
                        BigInteger num = D * (Z + 1) - 1 - cs[k][a];
                        BigInteger fl = num >= 0 ? num / p3[a] : -((-num + p3[a] - 1) / p3[a]);
                        BigInteger L = BigInteger.Max(x - 1, fl);
                        if (L >= H) continue;
                        BigInteger ra = (H - L + D - 1) / D;
                        total += BigInteger.Min(Units(L + 1, H), binom[k][a] * (ra - ra / 3));
                        if (total >= nw) break;
                    }
                    if (total < nw) nw = total;
                }
            }
            if (nw > o) return "domination failed at " + H;
            oldv[idx] = o; newv[idx] = nw; if (nw < o) strict++;
        }
        int b = g.IndexOf(B);
        BigInteger scale = BigInteger.Pow(10, 30);
        BigInteger so = 260 * scale / 32768 + 1, sn = so; int cells = 0;
        for (int i = b + 1; i < M; i++)
        {
            BigInteger den = g[i - 1] * g[i], w = (g[i] - g[i - 1]) * scale;
            so += (oldv[i] * w + den - 1) / den; sn += (newv[i] * w + den - 1) / den; cells++;
        }
        string a1 = so.ToString(), a2 = sn.ToString();
        double wn = double.Parse(a2.Substring(0, a2.Length - 30) + "." + a2.Substring(a2.Length - 30, 16), System.Globalization.CultureInfo.InvariantCulture);
        return "points " + M + " cells " + cells + " strict " + strict + " N(B) old " + oldv[b] + " new " + newv[b]
            + "\n W old <= " + a1.Substring(0, a1.Length - 30) + "." + a1.Substring(a1.Length - 30, 13)
            + "\n W new <= " + a2.Substring(0, a2.Length - 30) + "." + a2.Substring(a2.Length - 30, 13)
            + "\n exp(W/4) = " + Math.Exp(wn / 4).ToString("F12") + "  times finite 1.059160629244984 = " + (1.059160629244984 * Math.Exp(wn / 4)).ToString("F12");
    }
    static int LowerBound(List<BigInteger> g, BigInteger Y, int hi) { int l = 0, h = hi; while (l < h) { int m = (l + h) / 2; if (g[m] >= Y) h = m; else l = m + 1; } return l; }
    static BigInteger Bound(List<BigInteger> g, BigInteger[] arr, BigInteger Y, int i, BigInteger x)
    {
        if (Y < x) return 0;
        int l = LowerBound(g, Y, i); BigInteger u = Units(x, Y);
        return l < i ? BigInteger.Min(u, arr[l]) : u;
    }

    // compulsory even predecessors on actual paths: after an odd start, odd n != start prime to 3
    public static string Chains(int umax)
    {
        long checkedN = 0, bad = 0; int[] depth = { 0, 1, 0, 0, 1, 2, 0, 3, 0 };
        for (long u = 5; u <= umax; u += 2)
        {
            if (u % 3 == 0) continue;
            List<long> P = new List<long>(); HashSet<long> seen = new HashSet<long>(); P.Add(u); seen.Add(u);
            while (P.Count < 1000) { long v = P[P.Count - 1]; v = (v & 1L) == 0L ? v / 2 : (3 * v + 1) / 2; if (seen.Contains(v)) break; seen.Add(v); P.Add(v); if (v == 1) break; }
            for (int i = 1; i < P.Count; i++)
            {
                long n = P[i]; if ((n & 1L) == 0L || n == u) continue;
                int d = depth[n % 9]; long m = n;
                for (int j = 1; j <= d; j++) { m *= 2; checkedN++; if (i < j || P[i - j] != m) { bad++; break; } }
            }
        }
        return "compulsory predecessor checks " + checkedN + " failures " + bad;
    }
}

// Check of the ternary floor barriers for 3^(k-1) | x, x-1, x-2 and of the exact minimum L_k.
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

public static class AnchorCheck
{
    static long T(long n) { return (n & 1L) == 0L ? n / 2L : (3L * n + 1L) / 2L; }
    static int V3(long m) { int v = 0; while (m != 0 && m % 3 == 0) { m /= 3; v++; } return v; }

    // L_k = least possible largest ratio on a reverse word from 1 with k odd predecessors
    static BigInteger[] Ln, Ld;
    public static string Lk(int kmax, int umax)
    {
        Ln = new BigInteger[kmax + 1]; Ld = new BigInteger[kmax + 1];
        BigInteger[] p3 = new BigInteger[200]; p3[0] = 1; for (int i = 1; i < 200; i++) p3[i] = p3[i - 1] * 3;
        for (int u = 1; u <= umax; u += 2)
        {
            // first passage u -> 1
            List<long> path = new List<long>(); long n = u; while (n != 1) { path.Add(n); n = T(n); } path.Add(1);
            int l = path.Count - 1; int o = 0; for (int t = 0; t < l; t++) if ((path[t] & 1L) == 1L) o++;
            if (o > kmax) continue;
            BigInteger bn = 1, bd = 1; int odd = 0;
            for (int t = l - 1; t >= 0; t--)
            {
                if ((path[t] & 1L) == 1L) odd++;
                BigInteger rn = BigInteger.One << (l - t), rd = p3[odd];
                if (rn * bd > bn * rd) { bn = rn; bd = rd; }
            }
            for (int k = Math.Max(o, 1); k <= kmax; k++)
            {
                int c = k - o;
                BigInteger mn = bn * (BigInteger.One << (2 * c)), md = bd * p3[c];
                if (c >= 1) { BigInteger an = BigInteger.One << (2 * c - 1), ad = p3[c - 1]; if (an * md > mn * ad) { mn = an; md = ad; } }
                if (Ln[k] == 0 || mn * Ld[k] < Ln[k] * md) { Ln[k] = mn; Ld[k] = md; }
            }
        }
        StringBuilder sb = new StringBuilder(); bool certified = true; int attained = 0;
        for (int k = 1; k <= kmax; k++)
        {
            BigInteger g = BigInteger.GreatestCommonDivisor(Ln[k], Ld[k]); Ln[k] /= g; Ld[k] /= g;
            if (Ln[k] > (BigInteger)umax * Ld[k]) certified = false;
            // does L_k equal 2 (4/3)^(k-1) ?
            if (Ln[k] * p3[k - 1] == (BigInteger.One << (2 * k - 1)) * Ld[k]) attained = k;
            if (k <= 5 || k % 16 == 0 || (k >= 20 && k <= 23)) sb.Append("\n k=" + k + " L=" + Ln[k] + "/" + Ld[k] + " = " + ((double)Ln[k] / (double)Ld[k]).ToString("F2"));
        }
        return "certified " + certified + " largest k with L=2(4/3)^(k-1): " + attained + sb;
    }

    // all hits of every odd z <= zmax; test the three bounds from the source and from each earlier hit
    public static string Census(long zmax)
    {
        long hitsN = 0, segments = 0, bad = 0; long[] byV = new long[40];
        List<long> path = new List<long>(512);
        for (long z = 3; z <= zmax; z += 2)
        {
            path.Clear(); path.Add(z); long n = z, top = T(z), min = long.MaxValue;
            List<int> marks = new List<int>();
            while (true)
            {
                n = T(n); path.Add(n); if (n < z + 2) break; if (n < min) min = n;
                if ((n & 1L) == 0L && n % 3 == 1)
                {
                    long x = (n - 1) / 3;
                    if (x >= 5 && x > z && x <= top && min >= x)
                    {
                        bool fresh = true; foreach (int i in marks) if (path[i] == n) fresh = false;
                        if (fresh) marks.Add(path.Count - 1);
                    }
                }
            }
            for (int mi = 0; mi < marks.Count; mi++)
            {
                hitsN++; long y = path[marks[mi]]; byV[V3(y - 1)]++;
                for (int si = -1; si < mi; si++)
                {
                    int from = si < 0 ? 0 : marks[si];
                    int b = 0; long H = 0; for (int t = from; t <= marks[mi]; t++) { if (t < marks[mi] && (path[t] & 1L) == 1L) b++; if (path[t] > H) H = path[t]; }
                    segments++;
                    foreach (long a in new long[] { 1, 4, 7 })
                    {
                        int k = V3(y - a); if (k < 1) continue;
                        if (b <= k) bad++;
                        if (a == 1)
                        {
                            if (k <= 20 && (BigInteger)(H - 2) * Ld[k] < (BigInteger)(y - 1) * Ln[k]) bad++;
                        }
                        else if ((BigInteger)H * a < (BigInteger)y * (3 * k - 1)) bad++;
                    }
                }
            }
        }
        StringBuilder sb = new StringBuilder("hits " + hitsN + " segments " + segments + " violations " + bad + " by v3(y-1):");
        for (int v = 1; v < 12; v++) sb.Append(" " + byV[v]);
        return sb.ToString();
    }

    // the family with one hit, 3^(k-1) | x
    public static string Family(int kmax)
    {
        int good = 0;
        for (int k = 1; k <= kmax; k++)
        {
            int r = 1; while (!(BigInteger.Pow(3, r + k) > 3 * (BigInteger.One << (r + 2 * k)))) r++;
            if (!(BigInteger.Pow(3, r + k) * 2 < 9 * (BigInteger.One << (r + 2 * k)))) continue;
            BigInteger p3r = BigInteger.Pow(3, r), four = BigInteger.Pow(4, k), p3k = BigInteger.Pow(3, k);
            BigInteger inv = BigInteger.ModPow(four % p3r, 2 * BigInteger.Pow(3, r - 1) - 1, p3r);
            BigInteger a0 = ((p3r - 2 % p3r) * inv) % p3r; BigInteger a = -1;
            for (int s = 0; s < 64; s++) { BigInteger c = a0 + p3r * s; if ((1 + p3k * c) % 64 == 6) { a = c; break; } }
            if (a < 0) continue;
            a += p3r * 64 * (BigInteger.One << 40);
            BigInteger z = (BigInteger.One << r) * (2 + four * a) / p3r - 1, y = 1 + p3k * a, x = BigInteger.Pow(3, k - 1) * a;
            int exit; BigInteger last; List<string> h = FreqCheckFloors(z, out exit, out last);
            BigInteger peak = 0, n = z; while (n != y) { n = n.IsEven ? n / 2 : (3 * n + 1) / 2; if (n > peak) peak = n; }
            if (h.Count == 1 && h[0] == x.ToString() && peak * BigInteger.Pow(3, k - 1) == 2 * BigInteger.Pow(3, k - 1) + 2 * BigInteger.Pow(4, k - 1) * (y - 1)) good++;
        }
        return "family k=1.." + kmax + " good " + good;
    }
    static List<string> FreqCheckFloors(BigInteger z, out int exit, out BigInteger lastEnd)
    {
        BigInteger n = z, top = (3 * z + 1) / 2, min = -1; int step = 0; HashSet<BigInteger> seen = new HashSet<BigInteger>(); List<string> hits = new List<string>(); lastEnd = 0;
        while (true)
        {
            n = n.IsEven ? n / 2 : (3 * n + 1) / 2; step++;
            if (min < 0 || n < min) min = n;
            if (n % 6 == 4) { BigInteger x = (n - 1) / 3; if (x >= 5 && x > z && x <= top && min >= x && !seen.Contains(n)) { hits.Add(x.ToString()); lastEnd = n; } }
            seen.Add(n);
            if (n < z + 2 || step > 100000) break;
        }
        exit = step; return hits;
    }
}

// Check of the 2026-12-04 20:18 odd-clock occupation and balanced-interior bounds.
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

public static class OddClock
{
    static long T(long n) { return (n & 1L) == 0L ? n / 2 : (3 * n + 1) / 2; }
    static BigInteger Root(BigInteger n, int k)
    {
        if (n < 2) return n;
        int bits = 0; { BigInteger t = n; while (t > 0) { t >>= 8; bits += 8; } }
        BigInteger y = BigInteger.One << ((bits + k - 1) / k);
        while (true) { BigInteger z = ((k - 1) * y + n / BigInteger.Pow(y, k - 1)) / k; if (z >= y) return y; y = z; }
    }
    static BigInteger F(BigInteger t) { return (t + 5) / 6 + (t + 1) / 6; }
    static BigInteger UnitOdds(BigInteger l, BigInteger h) { return h < l ? BigInteger.Zero : F(h) - F(l - 1); }

    static List<long> Ban(int cap, int probe, out int np, out int nc, out int nf)
    {
        long z = 63, x = 81, u = 1079, q = 244;
        HashSet<long> P = new HashSet<long>(); for (long n = z; n != u; n = T(n)) P.Add(n);
        np = P.Count;
        HashSet<long> ban = new HashSet<long>(); foreach (long n in P) if (n >= x && (n & 1L) == 1L && n % 3 != 0) ban.Add(n);
        HashSet<long> chain = new HashSet<long>();
        for (long n = x | 1; n <= cap; n += 2)
        {
            if (n % 3 == 0 || n == u) continue;
            long y = n;
            for (int i = 0; i < 32; i++)
            {
                if (y % 3 == 2) { long p = (2 * y - 1) / 3; if (p >= x && p % 3 != 0 && !P.Contains(p) && p != q) break; }
                y *= 2;
                if (P.Contains(y) || y == q) { chain.Add(n); break; }
            }
        }
        nc = chain.Count; ban.UnionWith(chain);
        List<long> fb = new List<long>();
        for (long n = x | 1; n <= cap; n += 2)
        {
            if (n % 3 == 0 || ban.Contains(n)) continue;
            HashSet<long> seen = new HashSet<long>(); long v = n;
            for (int t = 0; t <= probe; t++)
            {
                if (v == q) break;
                if (v < x || P.Contains(v) || seen.Contains(v) || (t > 0 && v == u)) { fb.Add(n); break; }
                seen.Add(v); v = T(v);
            }
        }
        nf = fb.Count; ban.UnionWith(fb);
        List<long> res = new List<long>(ban); res.Sort(); return res;
    }

    public static string Occupation(int parts, bool useBans, long oddFloor)
    {
        int limit = 300; BigInteger B = 64000;
        int np, nc, nf; List<long> ban = Ban(4096, 24, out np, out nc, out nf);
        if (!useBans) ban = new List<long>();
        BigInteger x = oddFloor;
        SortedSet<BigInteger> set = new SortedSet<BigInteger>(); set.Add(1); set.Add(B); set.Add(BigInteger.One << limit);
        for (int e = 0; e < limit; e++) for (int i = 0; i < parts; i++) set.Add(((BigInteger.One << e) * (parts + i) + parts - 1) / parts);
        List<BigInteger> g = new List<BigInteger>(set); int M = g.Count;
        int PM = 3 * 302 + 20;
        BigInteger[] p3 = new BigInteger[PM]; p3[0] = 1; for (int i = 1; i < PM; i++) p3[i] = p3[i - 1] * 3;
        Dictionary<int, BigInteger[]> rows = new Dictionary<int, BigInteger[]>();
        BigInteger[] pascal = new BigInteger[] { 1 };
        List<BigInteger[]> tri = new List<BigInteger[]>(); tri.Add(pascal);
        for (int n = 1; n <= PM; n++) { BigInteger[] prev = tri[n - 1]; BigInteger[] cur = new BigInteger[n + 1]; cur[0] = 1; cur[n] = 1; for (int a = 1; a < n; a++) cur[a] = prev[a - 1] + prev[a]; tri.Add(cur); }
        BigInteger[] caps = new BigInteger[M], high = new BigInteger[M]; int strict = 0;
        BigInteger c13 = BigInteger.Pow(13, 20);
        Func<BigInteger, BigInteger, BigInteger> raw = (Y, l) =>
        {
            int c = 0; foreach (long b0 in ban) { if (b0 >= l && b0 <= Y) c++; }
            BigInteger v = UnitOdds(l, Y) - c; return v < 0 ? BigInteger.Zero : v;
        };
        int b = g.IndexOf(B);
        for (int pass = 0; pass < 2; pass++)
        {
            for (int i = pass == 0 ? 0 : b; i < M; i++)
            {
                BigInteger H = g[i]; BigInteger l = pass == 0 ? x : B;
                BigInteger best;
                if (H < l) best = 0;
                else
                {
                    best = BigInteger.Min(raw(H, l), Root(c13 * BigInteger.Pow(H - l + 1, 19), 20));
                    BigInteger baseb = best;
                    int bits = 0; { BigInteger t = H; while (t > 0) { t >>= 1; bits++; } }
                    SortedSet<int> bs = new SortedSet<int>(new int[] { 1, 2, 4, 8, Math.Max(1, bits / 3), Math.Max(1, bits / 2), Math.Max(1, 3 * bits / 5), Math.Max(1, 5 * bits / 8), Math.Max(1, 2 * bits / 3), Math.Max(1, 3 * bits / 4) });
                    SortedSet<BigInteger> Ys = new SortedSet<BigInteger>(new BigInteger[] { H / 2, H / 4, H / 8, 3 * H / 4, 7 * H / 8 });
                    foreach (BigInteger Y in Ys)
                    {
                        if (Y >= H) continue;
                        // small images: bound of odd inputs at most Y from the first recursion
                        BigInteger small;
                        if (Y < x) small = 0;
                        else
                        {
                            int lo = 0, hi = i; while (lo < hi) { int m = (lo + hi) / 2; if (g[m] >= Y) hi = m; else lo = m + 1; }
                            small = raw(Y, x); if (lo < i && caps[lo] < small) small = caps[lo];
                        }
                        foreach (int bb in bs)
                        {
                            if (bb >= PM) continue;
                            if (p3[bb - 1] >= (Y + 1) * (BigInteger.One << (bb - 1))) continue;
                            BigInteger v = bb + small; if (v >= best) continue;
                            for (int s = bb; s < 3 * bits + 10; s++)
                            {
                                BigInteger D = BigInteger.One << s;
                                BigInteger c = p3[bb - 1] + (BigInteger.One << (s - bb + 1)) * (p3[bb - 1] - (BigInteger.One << (bb - 1)));
                                BigInteger num = D * (Y + 1) - 1 - c;
                                BigInteger fl = num >= 0 ? num / p3[bb] : -((-num + p3[bb] - 1) / p3[bb]);
                                BigInteger L = BigInteger.Max(l - 1, fl);
                                if (L >= H) break;
                                BigInteger r = (H - L + 2 * D - 1) / (2 * D);
                                BigInteger term = BigInteger.Min(UnitOdds(L + 1, H), tri[s - 1][bb - 1] * (r - r / 3));
                                if (term == 0) break;
                                v += term;
                                if (v >= best) break;
                                if (s == 3 * bits + 9) return "finite s bound exceeded at " + H;
                            }
                            if (v < best) best = v;
                        }
                    }
                    if (pass == 0 && best < baseb) strict++;
                }
                if (pass == 0) caps[i] = best; else high[i] = BigInteger.Min(caps[i], best);
            }
        }
        BigInteger scale = BigInteger.Pow(10, 30);
        BigInteger sum = 260 * scale / 32768 + 1;
        for (int i = b + 1; i < M; i++) { BigInteger den = g[i - 1] * g[i], w = (g[i] - g[i - 1]) * scale; sum += (high[i] * w + den - 1) / den; }
        BigInteger third = (sum + 2) / 3;
        string t3 = third.ToString().PadLeft(31, '0');
        return "parts " + parts + " bans " + (useBans ? ban.Count + " (prefix " + np + ", chain " + nc + ", probe " + nf + ")" : "none") + " floor " + oddFloor
            + " points " + M + " strict " + strict + " O(B) " + caps[b] + " log high <= " + t3.Substring(0, t3.Length - 30) + "." + t3.Substring(t3.Length - 30, 15);
    }

    // balanced interiors
    static bool BalancedWord(long w, int k)
    {
        int[] p = new int[k + 1]; for (int i = 0; i < k; i++) p[i + 1] = p[i] + (int)((w >> i) & 1L);
        for (int l = 1; l <= k; l++)
        {
            int lo = int.MaxValue, hi = int.MinValue;
            for (int i = 0; i + l <= k; i++) { int c = p[i + l] - p[i]; if (c < lo) lo = c; if (c > hi) hi = c; }
            if (hi - lo > 1) return false;
        }
        return true;
    }
    static List<long> Words(int k)
    {
        List<long> cur = new List<long>(); cur.Add(1L); // start with an odd input
        for (int len = 2; len <= k; len++)
        {
            List<long> nxt = new List<long>();
            foreach (long w in cur) for (long c = 0; c < 2; c++) { long v = w | (c << (len - 1)); if (BalancedWord(v, len)) nxt.Add(v); }
            cur = nxt;
        }
        return cur;
    }
    public static string Interiors()
    {
        long x = 81, u = 1079, q = 244, z = 63;
        HashSet<long> P = new HashSet<long>(); for (long n = z; n != u; n = T(n)) P.Add(n);
        BigInteger S = BigInteger.Pow(10, 18); BigInteger total = 0, forward = 0; StringBuilder sb = new StringBuilder(); bool capOk = true;
        for (int j = 15; j <= 23; j++)
        {
            int k = j + 1; List<long> W = Words(k);
            if (W.Count > ((k + 1) * (1 + k * (k - 1) / 2)) / 2) capOk = false;
            foreach (long w in W)
            {
                // residue of the parity word modulo 2^k
                long n = 0; for (int i = 0; i < k; i++) { long v = n; for (int t = 0; t < i; t++) v = T(v); if (((v & 1L) == 1L) != (((w >> i) & 1L) == 1L)) n += 1L << i; }
                if (n < Math.Max(64000L, 1L << j)) continue;
                HashSet<long> seen = new HashSet<long>(); long y = n; bool ok = true;
                for (int i = 0; i <= k; i++)
                {
                    if (y < x || y % 3 == 0 || P.Contains(y) || seen.Contains(y) || (y == u && i > 0) || (y == q && i < k)) { ok = false; break; }
                    seen.Add(y); if (i < k) y = T(y);
                }
                if (!ok) continue;
                forward += (S + 3 * n - 1) / (3 * n);
                int d = 0; bool good = true;
                if (n != u)
                {
                    long m = n;
                    while (true)
                    {
                        long p = (2 * m - 1) / 3;
                        if (m % 3 == 2 && p >= x && p % 3 != 0 && !P.Contains(p) && p != q) break;
                        m *= 2; d++;
                        if (P.Contains(m) || m == q || seen.Contains(m)) { good = false; break; }
                        if (d >= 32) break;
                    }
                }
                if (!good) continue;
                d = Math.Min(d, 3);
                if (!BalancedWord(w << d, k + d)) continue;
                total += (S + 3 * n - 1) / (3 * n);
            }
        }
        BigInteger tail = BigInteger.Zero; { int j = 24; BigInteger num = 2 * BigInteger.Pow(j, 3) + 12 * j * j + 38 * j + 60; BigInteger den = 12 * (BigInteger.One << j); tail = (num * S + den - 1) / den; }
        // check the closed form of the tail against the series
        double series = 0; for (int j = 24; j < 120; j++) series += (j + 2) * (1.0 + j * (j + 1) / 2.0) / (6.0 * Math.Pow(2, j));
        double closed = (2.0 * 24 * 24 * 24 + 12.0 * 24 * 24 + 38.0 * 24 + 60) / (12.0 * Math.Pow(2, 24));
        sb.Append("word counts within bound " + capOk + "; forward " + ((double)forward / 1e18).ToString("F15") + " with chains " + ((double)total / 1e18).ToString("F15") + " tail " + ((double)tail / 1e18).ToString("F15") + " total " + ((double)(total + tail) / 1e18).ToString("F15") + "; series " + series.ToString("E6") + " <= closed " + closed.ToString("E6"));
        return sb.ToString();
    }

    public static string Step39()
    {
        BigInteger R = BigInteger.Parse("1306224645636967"), Mm = BigInteger.Parse("324259173170675712");
        BigInteger n0 = R + Mm * BigInteger.Parse("2248147082"), S = Mm * (BigInteger.One << 37);
        BigInteger a = n0, b = S;
        for (int j = 0; j < 92; j++) { if (!b.IsEven) return "slope odd early at " + j; if (a.IsEven) { a /= 2; b /= 2; } else { a = (3 * a + 1) / 2; b = 3 * b / 2; } }
        int good = 0; foreach (long x in new long[] { 0, 1, 5, 1000003 }) { BigInteger n = n0 + S * x, m = n; int first = -1; for (int j = 1; j <= 92; j++) { m = m.IsEven ? m / 2 : (3 * m + 1) / 2; if (m < n && first < 0) first = j; } if (m == a + b * x && m < n) good++; }
        bool earlier = false; { BigInteger c = n0, d = S; for (int j = 1; j < 92; j++) { if (c.IsEven) { c /= 2; d /= 2; } else { c = (3 * c + 1) / 2; d = 3 * d / 2; } if (c < n0 && d <= S) earlier = true; } }
        BigInteger P = BigInteger.Parse("473365711"), Q = BigInteger.Parse("603979776");
        BigInteger num = P * 81 * (BigInteger.One << 37) + 80 * Q, den = Q * 81 * (BigInteger.One << 37);
        BigInteger gg = BigInteger.GreatestCommonDivisor(num, den);
        return "n0 " + n0 + " stride " + S + "\n T92 " + a + " + " + b + " x; gap " + (n0 - a) + " + " + (S - b) + " x; concrete " + good + "/4; a whole-class descent before step 92: " + earlier + "\n parent13 " + (num / gg) + "/" + (den / gg);
    }
}


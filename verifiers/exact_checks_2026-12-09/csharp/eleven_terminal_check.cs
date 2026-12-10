// Terminal correction packet: eligible hits of odd sources, exact terminal bounds for anchors 1,4,7,
// square-norm minima, least source for the binary radius 1/32 and 1/128, peak family, balanced two-hit family.
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

public static class Terminal
{
    static BigInteger T(BigInteger n) { return n.IsEven ? n >> 1 : (3 * n + 1) >> 1; }
    static int V3(long v) { int k = 0; while (v % 3 == 0) { v /= 3; k++; } return k; }
    // path[0]=z; hits = indices i with path[i] an eligible first arrival
    static List<int> Hits(long z, List<long> path, int guard, out bool closed)
    {
        path.Clear(); path.Add(z); List<int> hits = new List<int>(); HashSet<long> seen = new HashSet<long>(); long n = z, min = long.MaxValue; closed = false;
        for (int i = 1; i <= guard; i++)
        {
            n = (n & 1) == 0 ? n >> 1 : (3 * n + 1) >> 1; path.Add(n);
            if (n < z + 2) { closed = true; break; }
            if (n < min) min = n;
            if (n % 6 == 4) { long x = (n - 1) / 3; if (x > z && x >= 5 && 2 * x <= 3 * z + 1 && min >= x && !seen.Contains(n)) hits.Add(i); }
            seen.Add(n);
        }
        return hits;
    }
    public static string Census(long maxz)
    {
        long sources = 0, hitCount = 0, unfinished = 0, fail1 = 0, equal1 = 0, fail47 = 0, tested47 = 0, clock = 0;
        List<long> path = new List<long>();
        for (long z = 3; z <= maxz; z += 2)
        {
            bool closed; List<int> hs = Hits(z, path, 100000, out closed); sources++; if (!closed) unfinished++;
            foreach (int h in hs)
            {
                hitCount++; long y = path[h];
                foreach (int a in new int[] { 1, 4, 7 })
                {
                    if (y <= a || (y - a) % 3 != 0) continue;
                    int k = V3(y - a);
                    // walk back to collect k odd inputs
                    int i = h, odd = 0; BigInteger num = 1, den = 1;
                    while (i > 0 && odd < k) { i--; if ((path[i] & 1) == 1) { odd++; num *= 3 * path[i] + 1; den *= 3 * path[i]; } }
                    if (odd < k) { if (a == 1) fail1++; continue; }
                    BigInteger qn = 1, qd = 1;
                    for (int t = 1; t <= k; t++) { if (a == 1) { qn *= 3; qd *= 4; } else { qn *= 6 * t + (a == 4 ? 3 : 21); qd *= 6 * t + (a == 4 ? 4 : 22); } }
                    // G <= y/(y - a + a*qn/qd)
                    BigInteger lhs = num * ((y - a) * qd + a * qn), rhs = den * y * qd;
                    if (a == 1) { if (lhs > rhs) fail1++; if (lhs == rhs) equal1++; long s = path[i]; int m = h - i; BigInteger p = BigInteger.Pow(3, k) * s; if (!((y - 1) * (BigInteger.One << m) < p && p < y * (BigInteger.One << m))) clock++; }
                    else { tested47++; if (lhs > rhs) fail47++; }
                }
            }
        }
        return "sources " + sources + " hits " + hitCount + " unfinished " + unfinished + "; anchor1 failures " + fail1 + " equalities " + equal1 + " clock failures " + clock + "; anchors4,7 tested " + tested47 + " failures " + fail47;
    }
    static string Suffix(long z, long y, int k)
    {
        List<long> p = new List<long>(); p.Add(z); long n = z; while (n != y) { n = (n & 1) == 0 ? n >> 1 : (3 * n + 1) >> 1; p.Add(n); if (p.Count > 100000) return "no"; }
        int h = p.Count - 1, i = h, odd = 0; BigInteger num = 1, den = 1;
        while (odd < k) { i--; if ((p[i] & 1) == 1) { odd++; num *= 3 * p[i] + 1; den *= 3 * p[i]; } }
        BigInteger g = BigInteger.GreatestCommonDivisor(num, den);
        BigInteger bn = y * BigInteger.Pow(4, k), bd = (y - 1) * BigInteger.Pow(4, k) + BigInteger.Pow(3, k), g2 = BigInteger.GreatestCommonDivisor(bn, bd);
        return "z=" + z + " y=" + y + " hit step " + h + " start " + p[i] + " at " + i + " G=" + (num / g) + "/" + (den / g) + " bound " + (bn / g2) + "/" + (bd / g2);
    }
    public static string Examples() { return Suffix(63, 244, 5) + "\n" + Suffix(327, 1000, 3) + "\n" + Suffix(155871, 506170, 5); }
    static double Norm(long d, int p)
    {
        // sup over j of distance of d/p^(j^2) to nearest integer
        double best = 0; BigInteger D = Math.Abs(d);
        for (int j = 1; j <= 12; j++) { BigInteger m = BigInteger.Pow(p, j * j); BigInteger r = D % m; if (r > m - r) r = m - r; double v = Math.Exp(BigInteger.Log(r + (r.IsZero ? 1 : 0)) - BigInteger.Log(m)); if (!r.IsZero && v > best) best = v; }
        return best;
    }
    public static string Norms()
    {
        StringBuilder sb = new StringBuilder();
        foreach (int p in new int[] { 2, 3, 5 })
        {
            double running = 1; int bad = 0; int logN = 0; long pow = p;
            for (long N = 1; N <= 20000; N++)
            {
                if (N == pow) { logN++; pow *= p; }
                double v = Norm(N, p); if (v < running) running = v;
                double expect = Math.Pow(p, -(2 * (int)Math.Floor(Math.Sqrt(logN)) + 1));
                if (Math.Abs(running - expect) > 1e-9 * expect) bad++;
            }
            sb.Append("p=" + p + " minima mismatches " + bad + "; ");
        }
        sb.Append("\ntable:");
        foreach (int r in new int[] { 2, 3, 4, 5, 6 })
        {
            int e = (r + 1) * (r + 1); BigInteger y = 6 + (BigInteger.One << e) * (e % 2 == 0 ? 1 : 2);
            BigInteger z = (2 * y - 5 + 8) / 9; while (z % 4 != 3) z++;
            sb.Append(" 1/" + (1 << (2 * r + 1)) + ": y=" + y + " z>=" + z);
        }
        return sb.ToString();
    }
    public static string Least()
    {
        List<long> path = new List<long>(); long count = 0; int maxSteps = 0; StringBuilder sb = new StringBuilder();
        long found32 = 0, found128 = 0;
        for (long z = 3; z <= 15343; z += 4)
        {
            bool closed; List<int> hs = Hits(z, path, 100000, out closed); if (!closed) return "unfinished " + z;
            if (z < 15343) { count++; if (path.Count - 1 > maxSteps) maxSteps = path.Count - 1; }
            foreach (int h in hs) { double v = Norm(path[h] - 6, 2); if (v < 1.0 / 32 && found32 == 0) found32 = z; if (v < 1.0 / 128 && found128 == 0) found128 = z; }
            if (z == 15343) { sb.Append("path"); for (int i = 0; i < 10; i++) sb.Append(" " + path[i]); sb.Append("; hits at " + string.Join(",", hs.ConvertAll(delegate(int a) { return a.ToString(); }).ToArray()) + " norm " + Norm(path[hs[0]] - 6, 2) + " below z+2 at step " + (path.Count - 1)); }
        }
        return "smaller sources 3 mod 4: " + count + " max closing steps " + maxSteps + "; least z radius 1/32: " + found32 + ", 1/128: " + found128 + "\n" + sb;
    }
    public static string Peaks()
    {
        StringBuilder sb = new StringBuilder();
        foreach (int[] c in new int[][] { new int[] { 1, 6 }, new int[] { 3, 6 }, new int[] { 9, 6 }, new int[] { 21, 7 } })
        {
            int f = c[0], d = c[1]; int a = 1; while (BigInteger.Pow(3, a) <= 3 * (BigInteger.One << (a + f))) a++;
            BigInteger K = BigInteger.One << (f + d), M = BigInteger.One << (f + d), p3 = BigInteger.Pow(3, a), want = (1 + 6 * (BigInteger.One << f)) % M;
            BigInteger q = 0; for (BigInteger t = K; t < 2 * K; t++) { if ((p3 * t) % M == want) { q = t; break; } if (t - K > 3000000) break; }
            if (q == 0) { sb.Append("f=" + f + " skipped\n"); continue; }
            BigInteger z = (BigInteger.One << a) * q - 1, H = p3 * q - 1, y = H >> f, x = (y - 1) / 3;
            BigInteger n = z, max = z, min = -1; int hits = 0; int i = 0; HashSet<BigInteger> seen = new HashSet<BigInteger>();
            while (i < 100000)
            {
                n = T(n); i++; if (n < z + 2) break; if (min < 0 || n < min) min = n; if (n > max) max = n;
                if (n % 6 == 4) { BigInteger xx = (n - 1) / 3; if (xx > z && 2 * xx <= 3 * z + 1 && min >= xx && !seen.Contains(n)) hits++; }
                seen.Add(n);
            }
            sb.Append("f=" + f + " a=" + a + " z=" + z + " y=" + y + " H=" + H + " peak==max " + (max == H) + " hits " + hits + " y mod 64 " + (y % 64) + "\n");
        }
        return sb.ToString();
    }
    public static string Balanced(int count)
    {
        double al = Math.Log(2) / Math.Log(3), th = 1 - al - 1.0 / 32; StringBuilder sb = new StringBuilder(); int done = 0;
        for (int m = 10; m < 4000 && done < count; m++)
        {
            double fr = (m * al + th) % 1.0; if (!(fr > al + 1e-9 && fr < al + 1.0 / 32 - 1e-9)) continue;
            StringBuilder w = new StringBuilder(new string('1', 19) + new string('0', 9));
            for (int j = 1; j <= m; j++) w.Append((int)(Math.Floor(j * al + th) - Math.Floor((j - 1) * al + th)));
            string word = w.ToString() + "0"; int len = word.Length;
            BigInteger z = 0, a = 0, step = 1, p3 = 1;
            for (int k = 0; k < len; k++)
            {
                if ((a.IsEven ? '0' : '1') != word[k]) { z += step; a += p3; }
                if (word[k] == '1') { a = (3 * a + 1) >> 1; p3 *= 3; } else a >>= 1; step <<= 1;
            }
            // step = 2^(m+29); endpoint a = T^(m+29)(z); need endpoint of length m+28 to be 6 mod 64
            BigInteger period = step >> 1; // 2^(m+28)
            BigInteger lo = BigInteger.One << (m + 34), hi = BigInteger.One << (m + 35);
            int L = m + 28; BigInteger found = -1; int tried = 0;
            BigInteger zz = z % step; BigInteger start = lo - (lo % step) + zz; if (start < lo) start += step;
            for (BigInteger c = start; c < hi && tried < 200000; c += step) { tried++; BigInteger n = c; for (int i = 0; i < L; i++) n = T(n); if (n % 64 == 6) { found = c; break; } }
            if (found < 0) { sb.Append("m=" + m + " no source\n"); continue; }
            List<int> hits = new List<int>(); BigInteger v = found, min = -1, max7 = 0; HashSet<BigInteger> seen = new HashSet<BigInteger>(); double logG = 0; bool parity = true;
            for (int i = 1; i <= 100000; i++)
            {
                if (i - 1 >= 28 && i - 1 < L) { if (!v.IsEven) { double xx = Math.Exp(-BigInteger.Log(3 * v)); logG += xx < 1e-8 ? xx : Math.Log(1 + xx); } }
                if (i - 1 < L) parity &= (v.IsEven ? '0' : '1') == word[i - 1];
                v = T(v); if (v < found + 2) break; if (min < 0 || v < min) min = v; if (i > 28 && i <= L && v > max7) max7 = v;
                if (v % 6 == 4) { BigInteger x = (v - 1) / 3; if (x > found && 2 * x <= 3 * found + 1 && min >= x && !seen.Contains(v)) hits.Add(i); }
                seen.Add(v);
            }
            double lz = BigInteger.Log(found), zlg = Math.Exp(lz + Math.Log(logG)) / lz;
            double lower = (al * (lz / Math.Log(2) - 35) - 1);
            sb.Append("m=" + m + " parity " + parity + " hits " + string.Join(",", hits.ConvertAll(delegate(int q) { return q.ToString(); }).ToArray()) + " states<7z " + (max7 < 7 * found) + " (21z+1)logG=" + (logG * Math.Exp(lz) * 21).ToString("F3") + " > " + lower.ToString("F3") + " z logG/log z=" + zlg.ToString("F5") + "\n"); done++;
        }
        double C0 = 1162261467.0 / 268435456.0;
        sb.Append("limit " + (1 / (2 * C0 * Math.Pow(3, th) * Math.Log(3) * Math.Log(2))).ToString("F10") + " (C0/4)^16>3 " + (BigInteger.Pow(1162261467, 16) > 3 * BigInteger.Pow(1073741824, 16)));
        return sb.ToString();
    }
}

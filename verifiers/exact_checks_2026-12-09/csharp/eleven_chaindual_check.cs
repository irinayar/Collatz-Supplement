// Closed chains of odd-run macros for z=63, x=81, u=1079, q=244: zero-price cap below H, and the rebate on
// the right-endpoint grid {ceil(2^e (8+j)/8)} used for the high part. Units S = 2^32.
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

public static class ChainDual
{
    const long X = 81, U = 1079, Q = 244; const long S = 4294967296L;
    static long T(long n) { return (n & 1L) == 0L ? n / 2 : (3 * n + 1) / 2; }
    static HashSet<long> F = new HashSet<long>();
    static bool Ok(long n) { return n >= X && n % 3 != 0 && !F.Contains(n); }
    static List<long> Mac(long v)
    {
        List<long> p = new List<long>(); p.Add(v);
        long a = v;
        while ((a & 1L) == 1L && a != Q) { a = T(a); p.Add(a); }
        while ((a & 1L) == 0L && a != Q) { a = T(a); p.Add(a); }
        return p;
    }
    class Opt { public List<long> a; public long w; public long r; public bool hasU; }
    static long Below(long lo, long n) // largest grid point below n, at least lo
    {
        long best = lo;
        for (int e = 0; e < 60; e++) for (int j = 0; j < 8; j++) { long t = ((1L << e) * (8 + j) + 7) / 8; if (t < n && t > best) best = t; if (t >= n) return best; }
        return best;
    }
    public static string Run()
    {
        F.Clear(); long s = 63; List<long> pre = new List<long>(); pre.Add(s); while (s != U) { s = T(s); pre.Add(s); }
        for (int i = 0; i + 1 < pre.Count; i++) F.Add(pre[i]);
        // low-entry catalogue: from each admissible n in [81,1000) follow to q or to a violation
        int acc = 0, rej = 0, open = 0, max = 0, maxAll = 0, max1 = 0, max3 = 0;
        for (long n = X; n < 1000; n++)
        {
            if (!Ok(n)) continue; long v = n; HashSet<long> seen = new HashSet<long>(); int odd = 0, all = 0, c1 = 0, c3 = 0; bool done = false;
            for (int i = 0; i < 512; i++)
            {
                if (v == Q) { acc++; done = true; if (odd > max) max = odd; if (all > maxAll) maxAll = all; if (c1 > max1) max1 = c1; if (c3 > max3) max3 = c3; break; }
                if (!Ok(v) || v == U || !seen.Add(v)) { rej++; done = true; break; }
                if (v < 1000) { all++; if ((v & 1L) == 1L) { odd++; if (v % 4 == 1) c1++; else c3++; } }
                v = T(v);
            }
            if (!done) open++;
        }
        StringBuilder sb = new StringBuilder("low catalogue accepted " + acc + " rejected " + rej + " open " + open + "; maxima odd " + max + " all " + maxAll + " 10 " + max1 + " 11 " + max3);
        foreach (long H in new long[] { 1024, 4096, 16384, 65536, 64000 })
        {
            Dictionary<long, List<long>> E = new Dictionary<long, List<long>>();
            for (long v = X; v < H; v += 2)
            {
                List<long> a = Mac(v); List<long> t = new List<long>(); if (v != U) t.Add(2 * v); t.AddRange(a);
                bool ok = true; HashSet<long> seen = new HashSet<long>();
                for (int i = 0; i < t.Count && ok; i++) { long n = t[i]; if (!Ok(n) || !seen.Add(n) || (n == Q && i != t.Count - 1) || (n == U && i != 0)) ok = false; }
                if (ok) E[v] = a;
            }
            Dictionary<long, List<Opt>> G = new Dictionary<long, List<Opt>>(); int dead = 0; long required = -1;
            foreach (long v in E.Keys)
            {
                long cur = v; HashSet<long> seen = new HashSet<long>(); List<long> a = new List<long>(); bool failed = false;
                List<long> m;
                while (E.TryGetValue(cur, out m))
                {
                    if (!seen.Add(cur)) { failed = true; break; }
                    for (int i = 0; i + 1 < m.Count; i++) a.Add(m[i]);
                    cur = m[m.Count - 1];
                    if (cur == Q) break;
                }
                if (failed || (cur != Q && cur < H)) { dead++; continue; }
                HashSet<long> d = new HashSet<long>(a); d.Add(cur); if (d.Count != a.Count + 1) continue;
                if (v == U) required = cur;
                Opt o = new Opt(); o.a = a; o.w = cur; o.hasU = seen.Contains(U);
                foreach (long n in a) if ((n & 1L) == 1L && n < H) o.r += (S + 3 * n - 1) / (3 * n);
                if (!G.ContainsKey(cur)) G[cur] = new List<Opt>(); G[cur].Add(o);
            }
            if (required >= 0) G[required].RemoveAll(delegate(Opt o) { return !o.hasU; });
            long options = 0, cap = 0, rebated = 0; int positive = 0;
            foreach (KeyValuePair<long, List<Opt>> g in G)
            {
                options += g.Value.Count; long best = g.Key == required ? long.MinValue : 0, bestR = best;
                foreach (Opt o in g.Value)
                {
                    long r = o.r, red = 0;
                    if (H == 64000)
                    {
                        List<long> all = new List<long>(o.a); all.Add(o.w);
                        foreach (long n in all) { if (n <= H || (n & 1L) == 0L) continue; long lo = Below(H, n); red += (long)(new BigInteger(S) * (n - lo) / (new BigInteger(3) * n * lo)); }
                        if (red > 0) positive++;
                    }
                    if (r > best) best = r;
                    if (r - red > bestR) bestR = r - red;
                }
                cap += best; rebated += bestR;
            }
            sb.Append("\nH=" + H + " candidates " + E.Count + " dead " + dead + " options " + options + " groups " + G.Count + " cap " + cap);
            if (H == 64000)
            {
                double L = 0.764232954048565;
                sb.Append(" rebated " + rebated + " (options with rebate " + positive + ")");
                sb.Append("\nproduct before rebate " + Math.Exp(L + (double)cap / S).ToString("F12") + " after " + Math.Exp(L + (double)rebated / S).ToString("F12") + " ; log after " + (L + (double)rebated / S).ToString("F12"));
            }
        }
        return sb.ToString();
    }
}

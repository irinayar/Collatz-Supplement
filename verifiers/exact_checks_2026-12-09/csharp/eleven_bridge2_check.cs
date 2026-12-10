// Exclusive high-bridge closure of odd-run chains, z=63, x=81, u=1079, q=244: for each H and D the numbers of
// edges, closure-dead starts, options, groups, the low cap, the cap with the high first-cell rebate and with
// exit credits, in units 2^-32; and the stated single unit-price certificates.
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

public static class Bridge2
{
    const long X = 81, U = 1079, Q = 244; const long S = 4294967296L;
    static long T(long n) { return (n & 1L) == 0L ? n / 2 : (3 * n + 1) / 2; }
    static HashSet<long> F = new HashSet<long>();
    static bool Ok(long n) { return n >= X && n % 3 != 0 && !F.Contains(n); }
    static List<long> Mac(long v)
    {
        List<long> p = new List<long>(); p.Add(v); long a = v;
        while ((a & 1L) == 1L && a != Q) { if (a > (1L << 58)) return null; a = T(a); p.Add(a); }
        while ((a & 1L) == 0L && a != Q) { a = T(a); p.Add(a); }
        return p;
    }
    class Opt { public List<long> inputs; public long w; public long r, rebate, credit; public bool hasU; }
    static long Below(long lo, long n)
    {
        long best = lo;
        for (int e = 0; e < 60; e++) for (int j = 0; j < 8; j++) { long t = ((1L << e) * (8 + j) + 7) / 8; if (t < n && t > best) best = t; if (t >= n) return best; }
        return best;
    }
    static void Init()
    {
        F.Clear(); long s = 63; while (s != U) { F.Add(s); s = T(s); }
    }
    static Dictionary<long, List<Opt>> Build(long H, int D, out int edges, out int dead, out long required)
    {
        Dictionary<long, List<long>> E = new Dictionary<long, List<long>>();
        for (long v = X; v < H; v += 2)
        {
            List<long> a = Mac(v); if (a == null) throw new Exception("overflow");
            for (int k = 0; k < D; k++)
            {
                long land = a[a.Count - 1]; if (land == Q || (land & 1L) == 0L || land < H) break;
                List<long> m = Mac(land); if (m == null) throw new Exception("overflow"); m.RemoveAt(0); a.AddRange(m);
            }
            List<long> t = new List<long>(); if (v != U) t.Add(2 * v); t.AddRange(a);
            bool ok = true; HashSet<long> seen = new HashSet<long>();
            for (int i = 0; i < t.Count && ok; i++) { long n = t[i]; if (!Ok(n) || !seen.Add(n) || (n == Q && i != t.Count - 1) || (n == U && i != 0)) ok = false; }
            if (ok) E[v] = a;
        }
        edges = E.Count; dead = 0; required = -1;
        Dictionary<long, List<Opt>> G = new Dictionary<long, List<Opt>>();
        foreach (long v in E.Keys)
        {
            long cur = v; HashSet<long> starts = new HashSet<long>(); List<long> inputs = new List<long>(); bool failed = false; List<long> m;
            while (E.TryGetValue(cur, out m))
            {
                if (!starts.Add(cur)) { failed = true; break; }
                for (int i = 0; i + 1 < m.Count; i++) inputs.Add(m[i]);
                cur = m[m.Count - 1];
                if (cur == Q || cur >= H) break;
            }
            if (failed || (cur != Q && cur < H)) { dead++; continue; }
            HashSet<long> d = new HashSet<long>(inputs); d.Add(cur); if (d.Count != inputs.Count + 1) { dead++; continue; }
            Opt o = new Opt(); o.inputs = inputs; o.w = cur; o.hasU = d.Contains(U);
            if (v == U) required = cur;
            foreach (long n in inputs) if ((n & 1L) == 1L && n < H) o.r += (S + 3 * n - 1) / (3 * n);
            List<long> foot = new List<long>(inputs); if (cur != Q) foot.Add(cur);
            foreach (long n in foot) if (n > H && (n & 1L) == 1L) { long lo = Below(H, n); o.rebate += (long)(new BigInteger(S) * (n - lo) / (new BigInteger(3) * n * lo)); }
            // exit credits: complete high components inside the chain
            List<long> seq = new List<long>(inputs); seq.Add(cur);
            for (int i = 1; i < seq.Count; i++)
            {
                if (seq[i] >= H && seq[i - 1] < H)
                {
                    int k = i; while (k < inputs.Count && inputs[k] >= H) k++;
                    if (k < seq.Count && seq[k] < H) { long e = seq[i], x = seq[k]; o.credit += (long)(new BigInteger(S) * (e - x) / (new BigInteger(e) * (4 * x + 1))); }
                    i = k;
                }
            }
            if (!G.ContainsKey(cur)) G[cur] = new List<Opt>(); G[cur].Add(o);
        }
        if (required >= 0 && G.ContainsKey(required)) G[required].RemoveAll(delegate(Opt o) { return !o.hasU; });
        return G;
    }
    static long Cap(Dictionary<long, List<Opt>> G, long required, Func<Opt, long> score)
    {
        long total = 0;
        foreach (KeyValuePair<long, List<Opt>> g in G) { long best = g.Key == required ? long.MinValue : 0; foreach (Opt o in g.Value) { long v = score(o); if (v > best) best = v; } total += best; }
        return total;
    }
    public static string Table()
    {
        Init(); StringBuilder sb = new StringBuilder();
        foreach (long H in new long[] { 1024, 4096, 64000 })
            foreach (int D in new int[] { 0, 1, 2, 4, 8, 16 })
            {
                int edges, dead; long req; Dictionary<long, List<Opt>> G = Build(H, D, out edges, out dead, out req);
                long options = 0; foreach (List<Opt> l in G.Values) options += l.Count;
                long low = Cap(G, req, delegate(Opt o) { return o.r; }), reb = Cap(G, req, delegate(Opt o) { return o.r - o.rebate; }), qu = Cap(G, req, delegate(Opt o) { return o.r - o.credit; });
                sb.Append(H + "," + D + "," + edges + "," + dead + "," + options + "," + G.Count + "," + low + "," + reb + "," + qu + "\n");
            }
        return sb.ToString();
    }
    public static long Price(long H, int D, int lag, long state, long price)
    {
        Init(); int edges, dead; long req; Dictionary<long, List<Opt>> G = Build(H, D, out edges, out dead, out req);
        long total = Cap(G, req, delegate(Opt o)
        {
            int count = 0; List<long> foot = new List<long>(o.inputs); if (o.w != Q) foot.Add(o.w);
            foreach (long n in foot) { long v = n; bool term = false; for (int i = 0; i < lag; i++) { if (v == Q) { term = true; break; } v = T(v); } if (!term && v == state) count++; }
            return o.r - o.rebate - price * count;
        });
        return total + price;
    }
    // forced entrance ladder and omitted starts for the row t=262144, Y=65536, b=8, r=245760
    public static string Flux()
    {
        Init(); StringBuilder sb = new StringBuilder();
        const long t = 262144, Y = 65536, rcell = 245760; const int b = 8; long H = 64000;
        foreach (int D in new int[] { 0, 4, 8, 16 })
        {
            int edges, dead; long req; Dictionary<long, List<Opt>> G = Build(H, D, out edges, out dead, out req);
            Dictionary<Opt, long[]> c = new Dictionary<Opt, long[]>(); int options = 0, valid = 0, gateOpt = 0, intOpt = 0;
            foreach (List<Opt> l in G.Values)
                foreach (Opt o in l)
                {
                    options++; long v = o.inputs[0];
                    List<long> odds = new List<long>(); foreach (long n in o.inputs) if ((n & 1L) == 1L) odds.Add(n); if (o.w != Q && (o.w & 1L) == 1L) odds.Add(o.w);
                    long internalC = 0; for (int i = 0; i < odds.Count; i++) { long n = odds[i]; if (!(n > Y && (n > t || n < Math.Max(H, Y + 1)))) continue; if (i + b < odds.Count) { if (odds[i + b] <= Y) internalC++; } else if (o.w == Q) internalC++; }
                    long gateC = 0; bool ok = true;
                    if (v != U)
                    {
                        HashSet<long> foot = new HashSet<long>(o.inputs); if (o.w != Q) foot.Add(o.w);
                        long Pmin = -1; BigInteger two = v;
                        for (int k = 1; k < 60; k++)
                        {
                            two *= 2; if (two > long.MaxValue / 8) break; long e = (long)two; if (F.Contains(e) || foot.Contains(e) || e == Q) break;
                            long num = 2 * e - 1; if (num % 3 != 0) continue; long P = num / 3;
                            if (P >= H && P % 3 != 0 && !F.Contains(P) && !foot.Contains(P) && P != Q) { Pmin = P; break; }
                        }
                        if (Pmin < 0) ok = false;
                        else if (Pmin > t) { if (b - 1 < odds.Count) { if (odds[b - 1] <= Y) gateC = 1; } else if (o.w == Q) gateC = 1; }
                    }
                    if (ok) valid++;
                    if (gateC > 0) gateOpt++; if (internalC > 0) intOpt++;
                    c[o] = new long[] { internalC, gateC, ok ? 1 : 0 };
                }
            Func<long, long> credit = delegate(long k) { return (long)(new BigInteger(S) * k * (t - rcell) / (new BigInteger(3) * rcell * t)); };
            long old = Cap(G, req, delegate(Opt o) { return o.r - o.rebate; });
            long a1 = Cap(G, req, delegate(Opt o) { return c[o][2] == 0 ? long.MinValue : o.r - o.rebate - credit(c[o][0]); });
            long a2 = Cap(G, req, delegate(Opt o) { return c[o][2] == 0 ? long.MinValue : o.r - o.rebate - credit(c[o][1]); });
            long a3 = Cap(G, req, delegate(Opt o) { return c[o][2] == 0 ? long.MinValue : o.r - o.rebate - credit(c[o][0] + c[o][1]); });
            sb.Append(D + "," + options + "," + valid + "," + G.Count + "," + intOpt + "," + gateOpt + "," + old + "," + a1 + "," + a2 + "," + a3 + "\n");
        }
        return sb.ToString();
    }
    // D=16: all tuples with at most one chain per group, disjoint footprints, and their maximum score
    public static string Tuples()
    {
        Init(); int edges, dead; long req; Dictionary<long, List<Opt>> G = Build(64000, 16, out edges, out dead, out req);
        List<long> keys = new List<long>(G.Keys); keys.Sort();
        long total = 0, disjoint = 0, best = long.MinValue; StringBuilder sizes = new StringBuilder();
        foreach (long k in keys) sizes.Append(k + ":" + G[k].Count + (k == req ? "(required) " : " "));
        Action<int, HashSet<long>, long, bool> walk = null;
        walk = delegate(int i, HashSet<long> used, long score, bool ok)
        {
            if (i == keys.Count) { total++; if (ok) { disjoint++; if (score > best) best = score; } return; }
            if (keys[i] != req) walk(i + 1, used, score, ok);
            foreach (Opt o in G[keys[i]])
            {
                List<long> foot = new List<long>(o.inputs); if (o.w != Q) foot.Add(o.w);
                bool free = ok; foreach (long n in foot) if (used.Contains(n)) free = false;
                HashSet<long> u2 = new HashSet<long>(used); foreach (long n in foot) u2.Add(n);
                walk(i + 1, u2, score + o.r - o.rebate, free);
            }
        };
        walk(0, new HashSet<long>(), 0, true);
        return "groups " + sizes + "; tuples " + total + " disjoint " + disjoint + " shared " + (total - disjoint) + " best disjoint score " + best;
    }
    // D=16: among disjoint selections, the largest number of low odd inputs and whether one selection
    // attains the largest count up to every threshold
    public static string LowProfile()
    {
        Init(); int edges, dead; long req; Dictionary<long, List<Opt>> G = Build(64000, 16, out edges, out dead, out req);
        List<long> keys = new List<long>(G.Keys); keys.Sort(); List<List<long>> profiles = new List<List<long>>(); List<string> starts = new List<string>();
        Action<int, HashSet<long>, List<long>, string> walk = null;
        walk = delegate(int i, HashSet<long> used, List<long> low, string st)
        {
            if (i == keys.Count) { List<long> p = new List<long>(low); p.Sort(); profiles.Add(p); starts.Add(st); return; }
            if (keys[i] != req) walk(i + 1, used, low, st);
            foreach (Opt o in G[keys[i]])
            {
                List<long> foot = new List<long>(o.inputs); if (o.w != Q) foot.Add(o.w);
                bool free = true; foreach (long n in foot) if (used.Contains(n)) free = false; if (!free) continue;
                HashSet<long> u2 = new HashSet<long>(used); foreach (long n in foot) u2.Add(n);
                List<long> l2 = new List<long>(low); foreach (long n in o.inputs) if ((n & 1L) == 1L && n < 64000) l2.Add(n);
                walk(i + 1, u2, l2, st + " " + o.inputs[0]);
            }
        };
        walk(0, new HashSet<long>(), new List<long>(), "");
        int max = 0; foreach (List<long> p in profiles) if (p.Count > max) max = p.Count;
        // pointwise maximum: k-th smallest
        long[] best = new long[max]; for (int k = 0; k < max; k++) { best[k] = long.MaxValue; foreach (List<long> p in profiles) if (p.Count > k && p[k] < best[k]) best[k] = p[k]; }
        string attain = "none";
        for (int j = 0; j < profiles.Count; j++) { if (profiles[j].Count != max) continue; bool ok = true; for (int k = 0; k < max; k++) if (profiles[j][k] != best[k]) ok = false; if (ok) { attain = starts[j]; break; } }
        return "disjoint " + profiles.Count + " largest low odd count " + max + "; attains every threshold:" + attain;
    }
}
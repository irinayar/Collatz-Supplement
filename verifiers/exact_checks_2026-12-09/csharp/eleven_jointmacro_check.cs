// Joint singleton/bridge resources of complete odd-run macros: z=63, x=81, u=1079, q=244, corridor [128,H),
// interfaces 7..log2(H)-2, reward 2 per singleton and 1 per upward bridge, at most 11 odd inputs below 1000.
using System;
using System.Collections.Generic;
using System.Text;

public static class JointMacro
{
    const long X = 81, Q = 244, U = 1079, A = 1000; const int Bud = 11;
    static long T(long n) { return (n & 1L) == 0L ? n / 2 : (3 * n + 1) / 2; }
    class Edge { public long v, w; public int r, c; }
    static List<long> Macro(long v)
    {
        List<long> m = new List<long>(); if (v != U) m.Add(2 * v);
        long a = v; m.Add(a);
        while ((a & 1L) == 1L) { a = T(a); m.Add(a); }
        while ((a & 1L) == 0L && a != Q) { a = T(a); m.Add(a); }
        return m;
    }
    static bool Allowed(long v, HashSet<long> F, List<long> m)
    {
        HashSet<long> seen = new HashSet<long>();
        for (int i = 0; i < m.Count; i++)
        {
            long y = m[i];
            if (y < X || y % 3 == 0 || F.Contains(y) || !seen.Add(y) || (y == U && !(i == 0 && v == U)) || (y == Q && i != m.Count - 1)) return false;
        }
        for (int i = 0; i < m.Count; i++)
        {
            long y = m[i]; if ((y & 1L) == 0L || y == U) continue;
            long cur = y; int back = i;
            for (int k = 0; k < 6; k++)
            {
                if (cur == U) break;
                bool alt = (2 * cur - 1) % 3 == 0;
                if (alt) { long o = (2 * cur - 1) / 3; alt = (o & 1L) == 1L && o >= X && o % 3 != 0 && !F.Contains(o) && o != Q; }
                if (alt) break;
                long pre = 2 * cur; back--;
                if (F.Contains(pre) || pre == Q) return false;
                if (back >= 0) { if (m[back] != pre) return false; } else if (seen.Contains(pre)) return false;
                cur = pre;
            }
        }
        return true;
    }
    public static string Run()
    {
        HashSet<long> F = new HashSet<long>(); long s = 63; while (s != U && F.Count < 200) { F.Add(s); s = T(s); }
        List<long> path = new List<long>(); s = U; while (s != Q && path.Count < 200) { path.Add(s); s = T(s); } path.Add(Q);
        StringBuilder sb = new StringBuilder();
        for (int e = 10; e <= 14; e++)
        {
            long H = 1L << e; Dictionary<long, Edge> edges = new Dictionary<long, Edge>();
            for (long v = X; v < H / 2; v++)
            {
                if ((v & 1L) == 0L || v % 3 == 0 || F.Contains(v)) continue;
                List<long> m = Macro(v); if (!Allowed(v, F, m)) continue;
                Edge g = Make(v, m, H, e); if (g.r > 0) edges[v] = g;
            }
            // reward of the actual stretch with the same rule
            int actual = 0; long o = U;
            while (o != Q) { List<long> m = Macro(o); Edge g = Make(o, m, H, e); actual += g.r; o = g.w; if (o == Q) break; }
            string acyc;
            int sep = Separate(edges), shared = Forest(edges, false, out acyc), full = Forest(edges, true, out acyc);
            sb.Append("\nH=" + H + " candidates " + edges.Count + ": separate " + sep + ", shared endpoints " + shared + ", with internal odds " + full + ", actual " + actual + " " + acyc);
        }
        return sb.ToString();
    }
    static Edge Make(long v, List<long> m, long H, int e)
    {
        Edge g = new Edge(); g.v = v; g.w = m[m.Count - 1];
        int start = (v != U) ? 1 : 0; int a = 0; long y = v; while ((y & 1L) == 1L) { y = T(y); a++; }
        long peak = y;
        int single = 0; if (v != U && a == 1 && 2 * v >= 128 && 2 * v < H && v >= 128 && v < H && T(v) >= 128 && T(v) < H) single = 1;
        int br = 0; for (int h = 7; h <= e - 2; h++) if (v < (1L << h) && peak >= (1L << (h + 1))) br++;
        g.r = 2 * single + br;
        long z = v; for (int i = 1; i < a; i++) { z = T(z); if ((z & 1L) == 1L && z < A) g.c++; }
        return g;
    }
    // separate capacities: one candidate per landing, at most 11 low origins and 11 low odd landings
    static int Separate(Dictionary<long, Edge> edges)
    {
        Dictionary<long, List<Edge>> fans = new Dictionary<long, List<Edge>>();
        foreach (Edge g in edges.Values) { if (!fans.ContainsKey(g.w)) fans[g.w] = new List<Edge>(); fans[g.w].Add(g); }
        int[,] v = new int[Bud + 1, Bud + 1];
        foreach (List<Edge> f in fans.Values)
        {
            int[,] next = (int[,])v.Clone();
            foreach (Edge g in f)
            {
                int di = g.v < A ? 1 : 0, dj = (g.w < A && (g.w & 1L) == 1L) ? 1 : 0;
                for (int i = 0; i + di <= Bud; i++) for (int j = 0; j + dj <= Bud; j++) if (v[i, j] + g.r > next[i + di, j + dj]) next[i + di, j + dj] = v[i, j] + g.r;
            }
            v = next;
        }
        int best = 0; foreach (int d in v) if (d > best) best = d; return best;
    }
    static int[] Fill() { int[] a = new int[Bud + 1]; for (int i = 0; i <= Bud; i++) a[i] = int.MinValue / 4; return a; }
    static int[] Conv(int[] x, int[] y) { int[] z = Fill(); for (int i = 0; i <= Bud; i++) for (int j = 0; i + j <= Bud; j++) if (x[i] + y[j] > z[i + j]) z[i + j] = x[i] + y[j]; return z; }
    static void Max(int[] into, int[] from) { for (int i = 0; i <= Bud; i++) if (from[i] > into[i]) into[i] = from[i]; }
    // forest oriented towards the sinks; one selected incoming edge per vertex; vertex cost once
    static int Forest(Dictionary<long, Edge> edges, bool internalOdds, out string note)
    {
        Dictionary<long, List<long>> kids = new Dictionary<long, List<long>>(); Dictionary<long, int> pending = new Dictionary<long, int>();
        HashSet<long> verts = new HashSet<long>();
        foreach (Edge g in edges.Values) { verts.Add(g.v); verts.Add(g.w); if (!kids.ContainsKey(g.w)) kids[g.w] = new List<long>(); kids[g.w].Add(g.v); }
        foreach (long n in verts) pending[n] = kids.ContainsKey(n) ? kids[n].Count : 0;
        Queue<long> q = new Queue<long>(); foreach (long n in verts) if (pending[n] == 0) q.Enqueue(n);
        Dictionary<long, int[][]> table = new Dictionary<long, int[][]>(); int done = 0; int[] total = Fill(); total[0] = 0;
        while (q.Count > 0)
        {
            long n = q.Dequeue(); done++;
            int[] none = Fill(), one = Fill(); none[0] = 0;
            if (kids.ContainsKey(n)) foreach (long c in kids[n])
            {
                int[][] t = table[c]; int[] a = Conv(none, t[0]), b = Conv(one, t[0]), d = Conv(none, t[1]); Max(b, d); none = a; one = b;
            }
            bool has = edges.ContainsKey(n); Edge g = has ? edges[n] : null;
            int ell = ((n & 1L) == 1L && n < A) ? 1 : 0;
            int[][] res = new int[][] { Fill(), Fill() };
            for (int i = 0; i < 2; i++)
                for (int tflag = 0; tflag < (has ? 2 : 1); tflag++)
                {
                    int[] src = i == 0 ? none : one;
                    int cost = ((i == 1 || tflag == 1) ? ell : 0) + ((tflag == 1 && internalOdds) ? g.c : 0);
                    int rew = tflag == 1 ? g.r : 0;
                    for (int k = 0; k + cost <= Bud; k++) if (src[k] + rew > res[tflag][k + cost]) res[tflag][k + cost] = src[k] + rew;
                }
            table[n] = res;
            if (has) { pending[g.w]--; if (pending[g.w] == 0) q.Enqueue(g.w); }
            else total = Conv(total, res[0]);
        }
        note = done == verts.Count ? "(acyclic)" : "(HAS CYCLE)";
        int best = 0; for (int k = 0; k <= Bud; k++) if (total[k] > best) best = total[k]; return best;
    }
}

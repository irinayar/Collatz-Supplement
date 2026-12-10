// Signed low chains of a successful stretch with shifted (terminal-aware) images, prefix reservation,
// price bounds and quadrature rebate; independent replay of the sample z=63, x=81, q=244, u=1079.
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

public static class ExitImages
{
    static readonly BigInteger S = BigInteger.One << 40;
    struct R
    {
        public BigInteger N, D;
        public R(BigInteger n, BigInteger d) { if (d < 0) { n = -n; d = -d; } BigInteger g = BigInteger.GreatestCommonDivisor(BigInteger.Abs(n), d); N = n / g; D = d / g; }
        public static R operator +(R a, R b) { return new R(a.N * b.D + b.N * a.D, a.D * b.D); }
        public static R operator -(R a, R b) { return new R(a.N * b.D - b.N * a.D, a.D * b.D); }
    }
    static R Zero { get { return new R(0, 1); } }
    static BigInteger Floor(BigInteger n, BigInteger d) { BigInteger q = BigInteger.Divide(n, d); if (n % d != 0 && n < 0) q -= 1; return q; }
    static BigInteger Ceil(BigInteger n, BigInteger d) { return -Floor(-n, d); }
    static long T(long n) { return (n & 1) == 1 ? (3 * n + 1) / 2 : n / 2; }
    static R Phi(long n, long B) { return new R(1, Math.Max(n, B)); }
    static R Dd(long n, long B) { R v = Phi(n, B) + Phi(n, B) - Phi(T(n), B); if ((n & 1) == 1 && n >= B) v = v - new R(4, 3 * (BigInteger)n); return v; }
    static R Rr(long n) { return new R(1, 3 * (BigInteger)n) - new R(1, 6 * (BigInteger)n * (3 * (BigInteger)n + 1)); }
    static R Cc(long n, long B) { R v = Dd(n, B); if ((n & 1) == 1) { R r = Rr(n); v = v - r - r - r - r; } return v; }

    class Chain { public long E; public List<long> Foot; public BigInteger W; }
    class Row { public string Group; public BigInteger W; public Dictionary<int, List<string>> Vec; public Chain C; }
    class Setup { public R Fixed; public HashSet<long> Reserved, Blocked; public List<Chain> C = new List<Chain>(); }

    static List<long> PathTo(long z, long q, long x)
    {
        List<long> P = new List<long>(); P.Add(z); HashSet<long> seen = new HashSet<long>(); seen.Add(z);
        for (int i = 0; i < 400; i++) { long n = T(P[P.Count - 1]); if (n < x || seen.Contains(n)) return null; P.Add(n); seen.Add(n); if (n == q) return P; }
        return null;
    }
    static Setup Make(long u, long q, long x, long B, List<long> prior)
    {
        List<long> P = new List<long>(), run = new List<long>(); HashSet<long> seen = new HashSet<long>(prior); long n = u;
        while (n < B && n != q) { if (n < x || n % 3 == 0 || seen.Contains(n)) return null; P.Add(n); seen.Add(n); n = T(n); }
        if (n == q || n < x || n % 3 == 0 || seen.Contains(n)) return null;
        long h = n;
        while ((n & 1) == 1) { if (seen.Contains(n)) return null; run.Add(n); seen.Add(n); n = T(n); }
        if (seen.Contains(n)) return null;
        Setup s = new Setup(); s.Reserved = new HashSet<long>(prior); foreach (long v in P) s.Reserved.Add(v); foreach (long v in run) s.Reserved.Add(v);
        s.Blocked = new HashSet<long>(s.Reserved); s.Blocked.Add(h); s.Blocked.Add(n);
        R f = Phi(q, B) + Phi(q, B) - Phi(u, B); foreach (long v in P) f = f + Cc(v, B); foreach (long v in run) { R d = Dd(v, B); f = f + d + d; } s.Fixed = f;
        for (long y = Math.Max(x, (B + 1) / 2); y < B; y++)
        {
            long gate = 2 * y; if (s.Reserved.Contains(gate) || y % 3 == 0) continue;
            long v = y; List<long> foot = new List<long>(); foot.Add(gate); HashSet<long> vis = new HashSet<long>(s.Reserved); vis.Add(gate);
            while (v < B && v != q && v >= x && v % 3 != 0 && !vis.Contains(v)) { foot.Add(v); vis.Add(v); v = T(v); }
            if (v < x || v % 3 == 0 || vis.Contains(v) || (v != q && v < B) || (v != q && s.Blocked.Contains(v))) continue;
            R cost = Dd(gate, B); for (int i = 1; i < foot.Count; i++) cost = cost + Cc(foot[i], B);
            Chain c = new Chain(); c.E = v; c.Foot = foot; c.W = Ceil(-S * cost.N, cost.D); s.C.Add(c);
        }
        return s;
    }
    static List<Row> Images(Setup s, long q, long x, int k, int[] lags, out int rejected)
    {
        List<Row> rows = new List<Row>(); rejected = 0;
        foreach (Chain c in s.C)
        {
            List<long> V = new List<long>(c.Foot); V.Add(c.E); HashSet<long> seen = new HashSet<long>(s.Blocked); foreach (long v in c.Foot) seen.Add(v);
            bool bad = false; if (c.E != q) seen.Add(c.E);
            for (int i = 0; i < k; i++)
            {
                if (V[V.Count - 1] == q) break;
                long n = T(V[V.Count - 1]); if (n < x || n % 3 == 0 || seen.Contains(n)) { bad = true; break; } V.Add(n); seen.Add(n);
            }
            if (bad) { rejected++; continue; }
            Row r = new Row(); r.C = c; r.W = c.W; r.Group = Sig(V, q, c.Foot.Count, k); r.Vec = new Dictionary<int, List<string>>();
            foreach (int j in lags) { List<string> l = new List<string>(); for (int i = 0; i < c.Foot.Count; i++) l.Add(Sig(V, q, i, j)); if (new HashSet<string>(l).Count != l.Count) throw new Exception("tags repeat"); r.Vec[j] = l; }
            if ((c.E == q) != (r.Group == "t0")) throw new Exception("terminal group");
            rows.Add(r);
        }
        return rows;
    }
    static string Sig(List<long> V, long q, int i, int j) { if (i + j >= V.Count - 1 && V[V.Count - 1] == q) return "t" + (V.Count - 1 - i); return "v" + V[i + j]; }
    static bool GroupBound(List<Row> rows, Dictionary<Row, BigInteger> w, out BigInteger total)
    {
        Dictionary<string, BigInteger> best = new Dictionary<string, BigInteger>();
        foreach (Row r in rows) { BigInteger v = w[r]; if (!best.ContainsKey(r.Group) || v > best[r.Group]) best[r.Group] = v; }
        total = 0; if (!best.ContainsKey("t0")) return false;
        foreach (KeyValuePair<string, BigInteger> p in best) total += p.Key == "t0" ? p.Value : BigInteger.Max(0, p.Value);
        return true;
    }
    static BigInteger Prices(List<Row> rows, Dictionary<Row, BigInteger> w, string prices)
    {
        // "lag:v:state:price" on unit slots (capacity one) or "lag:I:L:block:odd:price" on dyadic intervals
        Dictionary<string, BigInteger> p = new Dictionary<string, BigInteger>(); BigInteger sum = 0;
        List<long[]> iv = new List<long[]>(); List<BigInteger> ip = new List<BigInteger>();
        foreach (string item in prices.Split(';'))
        {
            if (item.Length == 0) continue; string[] a = item.Split(':'); BigInteger v = BigInteger.Parse(a[a.Length - 1]); if (v < 0) throw new Exception("negative price");
            if (a[1] == "v" || a[1] == "t") { p[a[0] + ":" + a[1] + a[2]] = v; sum += v; continue; }
            int j = int.Parse(a[0]), L = int.Parse(a[2]), odd = int.Parse(a[4]); long block = long.Parse(a[3]); long lo = block << L, hi = lo + (1L << L);
            int res = 0; foreach (long t in Res) if (t >= lo && t < hi && (odd == 0 || (t & 1) == 1)) res++;
            BigInteger cap = (odd == 1 ? Ao[L] : A[L]) - res; if (cap < 0) throw new Exception("negative capacity");
            iv.Add(new long[] { j, L, block, odd }); ip.Add(v); sum += v * cap;
        }
        Dictionary<Row, BigInteger> adj = new Dictionary<Row, BigInteger>();
        foreach (Row r in rows)
        {
            BigInteger v = w[r]; foreach (KeyValuePair<int, List<string>> kv in r.Vec) foreach (string tag in kv.Value) { BigInteger pr; if (p.TryGetValue(kv.Key + ":" + tag, out pr)) v -= pr; }
            for (int i = 0; i < iv.Count; i++) { int count = 0; foreach (string tag in r.Vec[(int)iv[i][0]]) if (tag[0] == 'v') { long n = long.Parse(tag.Substring(1)); if ((n >> (int)iv[i][1]) == iv[i][2] && (iv[i][3] == 0 || (n & 1) == 1)) count++; } v -= ip[i] * count; }
            adj[r] = v;
        }
        BigInteger g; if (!GroupBound(rows, adj, out g)) throw new Exception("no terminal");
        return sum + g;
    }
    static BigInteger[] A, Ao; static HashSet<long> Res;
    static void Caps(int max)
    {
        A = new BigInteger[max + 1]; A[0] = 1; Ao = new BigInteger[max + 1]; Ao[0] = 1; BigInteger[] row = { 1 }; List<BigInteger> H = new List<BigInteger>(); List<int> M = new List<int>(); H.Add(1); M.Add(0); BigInteger p3 = 1;
        for (int i = 1; i <= max; i++) { p3 *= 3; BigInteger two = BigInteger.One << i; BigInteger h = p3 + (p3 + two - 1) / two; H.Add(h); M.Add(Bits(h - 1)); }
        for (int L = 1; L <= max; L++)
        {
            BigInteger[] prev = row; row = new BigInteger[L + 1]; row[0] = 1; row[L] = 1; for (int r = 1; r < L; r++) row[r] = prev[r - 1] + prev[r];
            BigInteger s = L; for (int r = 0; r <= L; r++) { BigInteger v = M[r] < L ? A[M[r]] : H[r]; s += BigInteger.Min(row[r], v); }
            A[L] = BigInteger.Min(BigInteger.One << L, s);
            BigInteger so = L; for (int r = 1; r <= L; r++) { BigInteger v = M[r] < L ? A[M[r]] : H[r]; so += BigInteger.Min(prev[r - 1], v); }
            Ao[L] = BigInteger.Min(BigInteger.One << (L - 1), so);
        }
    }
    static int Bits(BigInteger v) { int b = 0; while (v > 0) { v >>= 1; b++; } return b; }
    static List<BigInteger> Grid(long B)
    {
        SortedSet<BigInteger> g = new SortedSet<BigInteger>(); BigInteger top = BigInteger.One << 300; g.Add(B); g.Add(top);
        for (int j = 3; j < 300; j++) for (int i = 0; i < 8; i++) { BigInteger t = (BigInteger.One << j) + i * (BigInteger.One << (j - 3)); if (t > B && t < top) g.Add(t); }
        return new List<BigInteger>(g);
    }
    static BigInteger Occupation(long x, List<long> prior, List<BigInteger> gs, bool reserve)
    {
        BigInteger total = Ceil(S * 260, BigInteger.One << 15);
        for (int i = 1; i < gs.Count; i++)
        {
            BigInteger l = gs[i - 1], h = gs[i], length = h - x + 1;
            int p = 0, unitPrior = 0; foreach (long v in prior) if (v >= x && v <= h) { p++; if (v % 3 != 0) unitPrior++; }
            BigInteger units = length - (h / 3 - (x - 1) / 3) - unitPrior;
            int sub = reserve ? p : 0;
            BigInteger one = A[Bits(length - 1)] - sub, bin = -sub; for (int k = 0; k < Bits(length); k++) if (!((length >> k) & 1).IsZero) bin += A[k];
            BigInteger n = BigInteger.Min(units, BigInteger.Min(one, bin));
            total += Ceil(S * n * (h - l), l * h);
        }
        return total;
    }
    static BigInteger Rebate(long n, long B, List<BigInteger> gs)
    {
        if (n <= B || n > gs[gs.Count - 1]) return 0;
        int i = gs.BinarySearch(n); if (i < 0) i = ~i; BigInteger l = gs[i - 1];
        return Floor(S * (n - l), l * (BigInteger)n);
    }
    public static string Sample(long B, string prices32, int lag, string pricesBest)
    {
        if (A == null) Caps(301);
        List<long> P = PathTo(63, 244, 81); long u = 1079; List<long> prior = P.GetRange(0, P.IndexOf(u));
        Setup s = Make(u, 244, 81, B, prior); Res = s.Reserved; List<BigInteger> gs = Grid(B);
        BigInteger u0 = Occupation(81, prior, gs, false), u1 = Occupation(81, prior, gs, true);
        int rej; List<Row> r0 = Images(s, 244, 81, 0, new int[] { 0 }, out rej); BigInteger baseB; Dictionary<Row, BigInteger> w0 = new Dictionary<Row, BigInteger>(); foreach (Row r in r0) w0[r] = r.W; GroupBound(r0, w0, out baseB);
        int rejected; List<Row> rows = Images(s, 244, 81, 32, new int[] { 0, 16, 32 }, out rejected);
        HashSet<string> groups = new HashSet<string>(); Dictionary<Row, BigInteger> w = new Dictionary<Row, BigInteger>(); foreach (Row r in rows) { groups.Add(r.Group); w[r] = r.W; }
        BigInteger g; GroupBound(rows, w, out g); BigInteger k32 = BigInteger.Min(g, Prices(rows, w, prices32));
        Dictionary<Row, BigInteger> adj = new Dictionary<Row, BigInteger>(); foreach (Row r in rows) { BigInteger v = r.W; foreach (string tag in r.Vec[lag]) if (tag[0] == 'v') v -= Rebate(long.Parse(tag.Substring(1)), B, gs); adj[r] = v; }
        BigInteger ga; GroupBound(rows, adj, out ga); BigInteger best = BigInteger.Min(ga, Prices(rows, adj, pricesBest));
        BigInteger fs = Floor(S * s.Fixed.N, s.Fixed.D), fr = 0; foreach (long v in s.Reserved) if (!prior.Contains(v)) fr += Rebate(v, B, gs);
        BigInteger oldv = u0 - fs + baseB, newv = u1 - fs - fr + best;
        // the actual stretch satisfies the inequality
        R W = Zero, Rs = Zero; int at = P.IndexOf(u); for (int i = at; i < P.Count; i++) W = W + Phi(P[i], B); for (int i = at; i < P.Count - 1; i++) if ((P[i] & 1) == 1) Rs = Rs + Rr(P[i]);
        R lhs = W - Rs - Rs - Rs - Rs; R rhs = s.Fixed - new R(k32, S);
        bool actual = lhs.N * rhs.D >= rhs.N * lhs.D && S * W.N <= u1 * W.D;
        double d = 4.0 * Math.Pow(2, 40);
        return B + "|" + u0 + "|" + u1 + "|" + fs + "|" + baseB + "|" + k32 + "|" + fr + "|" + best + "|" + oldv + "|" + newv + "|" + s.C.Count + "|" + rejected + "|" + rows.Count + "|" + groups.Count + "|" + ((double)oldv / d).ToString("F12") + "|" + ((double)newv / d).ToString("F12") + "|" + actual;
    }
}

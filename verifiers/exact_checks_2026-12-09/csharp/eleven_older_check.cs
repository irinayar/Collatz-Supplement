// Older omitted items: (1) affordable inverse search class counts at M=2075*2^60, E=5..8;
// (2) late first contractions among x=47+64r; (3) restricted word counts N, A, M;
// (4) cycle-length candidates for M=2^68 up to 10^12; (5) eleven earlier smaller-origin witnesses;
// (6) dyadic classes closed by uniform direct descent, levels 1..6.
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

public static class Older
{
    static BigInteger FloorDiv(BigInteger a, BigInteger b) { BigInteger q = BigInteger.Divide(a, b); if ((a % b) != 0 && ((a < 0) != (b < 0))) q -= 1; return q; }
    static BigInteger CeilDiv(BigInteger a, BigInteger b) { return -FloorDiv(-a, b); }
    // ---------- (1)
    static BigInteger M0 = BigInteger.Parse("2075") * (BigInteger.One << 60);
    static int Bm, Em; static long nodes;
    static List<BigInteger[]> rec = new List<BigInteger[]>(); // q, r, tl, th  with u = r + q t
    static BigInteger[] pow3, pow2;
    static void Node(BigInteger A, BigInteger C, BigInteger r, BigInteger q, BigInteger lo, BigInteger hi, int b, int e)
    {
        if (lo > hi) return; nodes++;
        BigInteger t0 = FloorDiv(M0 - C, A);
        if (t0 >= lo) { rec.Add(new BigInteger[] { q, r, lo, BigInteger.Min(hi, t0) }); lo = BigInteger.Min(hi, t0) + 1; if (lo > hi) return; }
        int j = Bm - b; if (j == 0) return;
        BigInteger cap = FloorDiv(pow3[j] * (M0 + 1), pow2[j]) - 1; // x <= cap
        BigInteger th = FloorDiv(cap - C, A); if (th < hi) hi = th; if (lo > hi) return;
        if (e < Em) Node(2 * A, 2 * C, r, q, lo, hi, b, e + 1);
        BigInteger a2 = 2 * A, c2 = 2 * C - 1;
        if ((a2 % 3).IsZero) { if ((((c2 % 3) + 3) % 3).IsZero) Node(a2 / 3, c2 / 3, r, q, lo, hi, b + 1, e); }
        else
        {
            int s = -1; for (int k = 0; k < 3; k++) if (((((a2 * k + c2) % 3) + 3) % 3).IsZero) s = k;
            Node(a2, (a2 * s + c2) / 3, r + q * s, q * 3, CeilDiv(lo - s, 3), FloorDiv(hi - s, 3), b + 1, e);
        }
    }
    public static string Affordable(int E)
    {
        pow3 = new BigInteger[60]; pow2 = new BigInteger[60]; pow3[0] = 1; pow2[0] = 1; for (int i = 1; i < 60; i++) { pow3[i] = pow3[i - 1] * 3; pow2[i] = pow2[i - 1] * 2; }
        BigInteger ulo = BigInteger.Parse("6229979484529186133"), uhi = BigInteger.Parse("12459958969058372266"), Y = 911 + 2187 * uhi;
        int B = 1; while (BigInteger.Pow(2, B + E) * Y > BigInteger.Pow(3, B) * M0) B++;
        Bm = B; Em = E; rec.Clear(); nodes = 0;
        Node(2187, 911, 0, 1, ulo, uhi, 0, 0);
        BigInteger Q = BigInteger.Pow(3, Math.Max(0, B - 7)); long Ql = (long)Q;
        Dictionary<long, List<long[]>> cls = new Dictionary<long, List<long[]>>();
        BigInteger vlo0 = 0;
        foreach (BigInteger[] x in rec)
        {
            BigInteger q = x[0], r = x[1], lo = x[2], hi = x[3];
            if (Q % q != 0) throw new Exception("modulus larger than Q");
            long m = (long)(Q / q);
            for (long i = 0; i < m; i++)
            {
                BigInteger res = r + q * i; long c = (long)(((res % Q) + Q) % Q);
                // u = r + q (i + m v) = res + Q v
                BigInteger vl = CeilDiv(lo - i, m), vh = FloorDiv(hi - i, m); if (vl > vh) continue;
                BigInteger shift = FloorDiv(res, Q); long a = (long)(vl + shift), b = (long)(vh + shift);
                List<long[]> l; if (!cls.TryGetValue(c, out l)) { l = new List<long[]>(); cls[c] = l; } l.Add(new long[] { a, b });
            }
        }
        BigInteger total = 0; int full = 0;
        foreach (KeyValuePair<long, List<long[]>> kv in cls)
        {
            kv.Value.Sort(delegate(long[] p, long[] w) { return p[0].CompareTo(w[0]); });
            long cnt = 0, curA = kv.Value[0][0], curB = kv.Value[0][1];
            for (int i = 1; i < kv.Value.Count; i++) { long[] iv = kv.Value[i]; if (iv[0] > curB + 1) { cnt += curB - curA + 1; curA = iv[0]; curB = iv[1]; } else if (iv[1] > curB) curB = iv[1]; }
            cnt += curB - curA + 1; total += cnt;
            BigInteger all = FloorDiv(uhi - kv.Key, Q) - CeilDiv(ulo - kv.Key, Q) + 1; if (cnt == all) full++;
        }
        return "E=" + E + " B=" + B + " Q=" + Q + " rows " + rec.Count + " nonempty " + cls.Count + " full " + full + " total " + total + " nodes " + nodes;
    }
    // ---------- (2)
    public static string Late()
    {
        int kept = 0, no1 = 0, no2 = 0, noAny = 0, noAny2 = 0, maxd = 0;
        for (int r = 0; r <= 3000; r++)
        {
            BigInteger x = 47 + 64 * r, v = x; List<BigInteger> st = new List<BigInteger>(); List<int> w = new List<int>(); int a = 0, b = 0;
            while (true)
            {
                st.Add(v); int p = v.IsEven ? 0 : 1; w.Add(p); a += p; b++;
                v = p == 1 ? (3 * v + 1) >> 1 : v >> 1;
                if (BigInteger.Pow(3, a) < BigInteger.Pow(2, b)) break;
                if (b > 5000) throw new Exception("no crossing");
            }
            if (!(b > 28 && v < x)) continue; kept++; if (b > maxd) maxd = b;
            // extend the word for the second version
            List<int> ext = new List<int>(w); List<BigInteger> es = new List<BigInteger>(st); BigInteger u = v;
            for (int i = 0; i < 200; i++) { es.Add(u); int p = u.IsEven ? 0 : 1; ext.Add(p); u = p == 1 ? (3 * u + 1) >> 1 : u >> 1; }
            bool in1 = false, in2 = false, any1 = false, any2 = false;
            for (int i = 0; i < w.Count; i++)
            {
                if (w[i] != 1) continue; int k = i; while (k < ext.Count && ext[k] == 1) k++;
                bool pat = k + 1 < ext.Count && ext[k] == 0 && ext[k + 1] == 0; if (!pat) continue;
                bool inside = k + 1 < w.Count; bool partner = (st[i] - 1) / 2 < x;
                if (inside) { any1 = true; if (partner) in1 = true; }
                any2 = true; if (partner) in2 = true;
            }
            if (!in1) no1++; if (!in2) no2++; if (!any1) noAny++; if (!any2) noAny2++;
        }
        return "retained " + kept + " max crossing depth " + maxd + "; without partner pattern inside " + no1 + ", allowing past " + no2 + "; without any pattern inside " + noAny + ", past " + noAny2;
    }
    // ---------- (3) N: every prefix has 3^a > 2^i; A, M: the two restrictions of the note
    public static string Words(int max)
    {
        // state: (odd count a, mode); modes 0 start/even run of even length, 1 odd run started high,
        // 2 odd run started low (coefficient before it below 2), 3 first even after low run, 4 even run of odd length
        List<BigInteger> N = Count(max, false, false), A = Count(max, true, false), M = Count(max, true, true);
        int bad = 0; for (int n = 1; n + 5 <= max; n++) if (M[n + 5] < N[n]) bad++;
        return "n=6 " + N[6] + "," + A[6] + "," + M[6] + "; n=20 " + N[20] + "," + A[20] + "," + M[20] + "; n=22 " + N[22] + "," + A[22] + "," + M[22] + "; M(n+5)>=N(n) failures up to n=" + (max - 5) + ": " + bad + "; ratios at " + max + ": " + ((double)(A[max] * 1000000 / N[max]) / 1e6) + " " + ((double)(M[max] * 1000000 / N[max]) / 1e6);
    }
    static List<BigInteger> Count(int max, bool ruleA, bool ruleM)
    {
        List<BigInteger> res = new List<BigInteger>(); res.Add(1);
        Dictionary<long, BigInteger> cur = new Dictionary<long, BigInteger>(); cur[0] = 1; // key a*8+mode
        BigInteger[] p3 = new BigInteger[max + 2]; p3[0] = 1; for (int i = 1; i <= max + 1; i++) p3[i] = p3[i - 1] * 3;
        for (int i = 0; i < max; i++)
        {
            Dictionary<long, BigInteger> next = new Dictionary<long, BigInteger>(); BigInteger two = BigInteger.One << (i + 1);
            foreach (KeyValuePair<long, BigInteger> kv in cur)
            {
                int a = (int)(kv.Key / 8), mode = (int)(kv.Key % 8);
                // odd letter
                if (p3[a + 1] > two)
                {
                    int m2;
                    if (mode == 1 || mode == 2) m2 = mode;
                    else
                    {
                        // a new odd run: "low" if the coefficient before it is below 2
                        bool low = p3[a] < (BigInteger.One << (i + 1));
                        m2 = low ? 2 : 1;
                    }
                    if (m2 >= 0) Add(next, (a + 1) * 8 + m2, kv.Value);
                }
                // even letter
                if (p3[a] > two)
                {
                    int m2;
                    if (mode == 1) m2 = 4; else if (mode == 2) m2 = 3; else if (mode == 3) m2 = ruleA ? -1 : 0; else if (mode == 4) m2 = 0; else m2 = 4;
                    if (ruleM && m2 == 0 && 2 * p3[a] < 3 * two) m2 = -1; // an even number of halvings reaching below 3/2
                    if (m2 >= 0) Add(next, a * 8 + m2, kv.Value);
                }
            }
            cur = next; BigInteger s = 0; foreach (BigInteger v in cur.Values) s += v; res.Add(s);
        }
        return res;
    }
    static void Add(Dictionary<long, BigInteger> d, long k, BigInteger v) { BigInteger o; d.TryGetValue(k, out o); d[k] = o + v; }
    // ---------- (4)
    static BigInteger LnLow(int num, int den, BigInteger S)
    {
        // 2 sum y^(2k+1)/(2k+1), y=(x-1)/(x+1) = num/den
        BigInteger yn = num, yd = den, sum = 0, pn = yn, pd = yd;
        for (int k = 0; k < 200; k++) { sum += 2 * pn * S / (pd * (2 * k + 1)); pn *= yn * yn; pd *= yd * yd; }
        return sum;
    }
    static BigInteger FloorSum(BigInteger n, BigInteger m, BigInteger a, BigInteger b)
    {
        // sum_{i=0}^{n-1} floor((a i + b)/m), a,b >= 0
        BigInteger ans = 0;
        while (true)
        {
            if (n <= 0) return ans;
            if (a >= m) { ans += (n - 1) * n / 2 * (a / m); a %= m; }
            if (b >= m) { ans += n * (b / m); b %= m; }
            BigInteger y = a * n + b; if (y < m) return ans;
            n = y / m; b = y % m; BigInteger t = m; m = a; a = t;
        }
    }
    public static string Cycles()
    {
        BigInteger S = BigInteger.Pow(10, 80);
        BigInteger ln2 = LnLow(1, 3, S), ln3 = LnLow(1, 2, S);
        BigInteger M = BigInteger.One << 68, N = BigInteger.Pow(10, 12);
        // alpha = ln3/ln2, beta = (ln3 + 1/(3M))/ln2 ; fixed point with denominator S
        StringBuilder sb = new StringBuilder();
        foreach (int slack in new int[] { -1000, 1000 })
        {
            BigInteger al = (ln3 + slack) * S / ln2, be = (ln3 + S / (3 * M) + slack) * S / ln2;
            BigInteger count = FloorSum(N + 1, S, be, 0) - FloorSum(N + 1, S, al, 0);
            sb.Append("count " + count + "; ");
        }
        return sb.ToString();
    }
    // ---------- (5)
    static HashSet<string> seen; static BigInteger Lim; static int Bw; static string word; static BigInteger found;
    static bool Dfs(BigInteger z, int e, int b, string w)
    {
        if (z < Lim) { found = z; word = w; return true; }
        string key = z + "," + e + "," + b; if (!seen.Add(key)) return false;
        if (b == 0) return false;
        // prune: (z+1) 2^b <= 3^b (M)
        if ((z + 1) * BigInteger.Pow(2, b) > BigInteger.Pow(3, b) * Lim) return false;
        if (e > 0 && Dfs(2 * z, e - 1, b, "E" + w)) return true;
        BigInteger num = 2 * z - 1; if ((num % 3).IsZero && Dfs(num / 3, e, b - 1, "O" + w)) return true;
        return false;
    }
    static BigInteger Tm(BigInteger n) { return n.IsEven ? n >> 1 : (3 * n + 1) >> 1; }
    public static string Witnesses()
    {
        BigInteger M = M0; Lim = M; // origin must be below M
        int[][] cases = { new int[] { 0, 173, 8 }, new int[] { 1, 330, 323 }, new int[] { 2, 345, 342 }, new int[] { 3, 226, 225 }, new int[] { 4, 286, 285 }, new int[] { 6, 221, 212 }, new int[] { 8, 234, 233 }, new int[] { 10, 188, 185 }, new int[] { 15, 298, 286 }, new int[] { 16, 218, 210 }, new int[] { 19, 304, 300 } };
        BigInteger n0 = BigInteger.Parse("2462450552522594384031"), step = BigInteger.Parse("110680464442257309696");
        StringBuilder sb = new StringBuilder();
        foreach (int[] c in cases)
        {
            BigInteger n = n0 + step * c[0]; int d = 0; BigInteger v = n; while (v >= M) { v = Tm(v); d++; }
            int first = -1; BigInteger y = n; string w = ""; BigInteger m = 0;
            for (int j = 0; j <= d; j++)
            {
                if (j >= 8)
                {
                    int B = 0; while (BigInteger.Pow(2, B + 8) * y > BigInteger.Pow(3, B) * (M - 1)) B++;
                    seen = new HashSet<string>(); Bw = B; if (Dfs(y, 8, B, "")) { first = j; m = found; w = word; break; }
                }
                y = Tm(y);
            }
            BigInteger t = m; string fw = ""; foreach (char ch in w) { fw += t.IsEven ? "E" : "O"; t = Tm(t); }
            sb.Append("\ni=" + c[0] + " d=" + d + " j=" + first + " (stated " + c[1] + "," + c[2] + ") m=" + m + " word " + w + " ok " + (t == y && fw == w && m < M));
        }
        return sb.ToString();
    }
    // ---------- (6)
    public static string ClassMap()
    {
        StringBuilder sb = new StringBuilder();
        for (int level = 1; level <= 6; level++)
        {
            int mod = 1 << (level + 1); List<int> closed = new List<int>();
            for (int r = 1; r < mod; r += 2)
            {
                // uniform direct descent within the first level+1 steps
                long a = r, b = mod; bool ok = false;
                for (int s = 1; s <= level + 1 && !ok; s++)
                {
                    if ((a & 1) == 0) { a >>= 1; b >>= 1; } else { a = (3 * a + 1) >> 1; b = (3 * b) >> 1; }
                    long rr = r, mm = mod; if (b < mm && (a < rr || (r == 1 && a == rr))) ok = true;
                }
                if (ok) closed.Add(r);
            }
            sb.Append("level " + level + " mod " + mod + ": " + string.Join(",", closed.ConvertAll(delegate(int q) { return q.ToString(); }).ToArray()) + "\n");
        }
        return sb.ToString();
    }
}

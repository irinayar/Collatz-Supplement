// Certificates "box r mod 2^k, v = v0 mod 3^h: T^j(n) = T^l(m), 0 < m = A + Q u < n" (CSV rows), checked as
// affine identities; maximal progressions and their pairwise disjointness; share t of each box; and the
// minima of 1-(1-t)s_T over the boxes, s_T = share with no coefficient crossing through total step T.
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

public static class Meet1325
{
    static bool Run1(ref BigInteger a, ref BigInteger b, int steps)
    {
        for (int i = 0; i < steps; i++)
        {
            if (!b.IsEven) return false;
            if (a.IsEven) { a >>= 1; b >>= 1; } else { a = (3 * a + 1) >> 1; b = (3 * b) >> 1; }
        }
        return true;
    }
    static double NoCross(long r, int k, int T)
    {
        long x = r; int odd = 0;
        for (int j = 1; j <= k; j++) { if ((x & 1) == 1) { odd++; x = (3 * x + 1) >> 1; } else x >>= 1; if (j <= T && odd * Math.Log(3) < j * Math.Log(2)) return 0; }
        Dictionary<int, double> cur = new Dictionary<int, double>(); cur[odd] = 1;
        for (int j = k + 1; j <= T; j++)
        {
            Dictionary<int, double> next = new Dictionary<int, double>();
            foreach (KeyValuePair<int, double> kv in cur)
                for (int bit = 0; bit < 2; bit++)
                {
                    int o = kv.Key + bit; if (o * Math.Log(3) < j * Math.Log(2)) continue;
                    double v; next.TryGetValue(o, out v); next[o] = v + kv.Value / 2;
                }
            cur = next;
        }
        double s = 0; foreach (double v in cur.Values) s += v; return s;
    }
    public static string Run(string[] lines)
    {
        int bad = 0, rows = 0;
        List<BigInteger[]> progs = new List<BigInteger[]>();
        Dictionary<string, bool[]> marks = new Dictionary<string, bool[]>();
        for (int i = 1; i < lines.Length; i++)
        {
            if (lines[i].Length == 0) continue;
            string[] f = lines[i].Split(',');
            int mod = int.Parse(f[0]), r = int.Parse(f[1]), j = int.Parse(f[2]), l = int.Parse(f[3]);
            long v0 = long.Parse(f[6]); int h = int.Parse(f[7]);
            BigInteger A = BigInteger.Parse(f[8]), Q = BigInteger.Parse(f[9]);
            int k = 0; while ((1 << k) < mod) k++;
            int p3 = 1; for (int s = 0; s < h; s++) p3 *= 3;
            BigInteger n0 = r + (BigInteger)mod * v0, N = (BigInteger)mod * p3;
            BigInteger a = n0, b = N, c = A, d = Q;
            bool ok = j <= k && v0 >= 0 && v0 < p3 && Run1(ref a, ref b, j) && Run1(ref c, ref d, l) && a == c && b == d && A > 0 && A < n0 && Q > 0 && Q <= N;
            rows++; if (!ok) bad++;
            progs.Add(new BigInteger[] { n0, N });
            string key = mod + ":" + r;
            if (!marks.ContainsKey(key)) marks[key] = new bool[6561];
            for (long v = v0; v < 6561; v += p3) marks[key][v] = true;
        }
        // maximal progressions
        progs.Sort(delegate(BigInteger[] x, BigInteger[] y) { int c = x[1].CompareTo(y[1]); return c != 0 ? c : x[0].CompareTo(y[0]); });
        List<BigInteger[]> max = new List<BigInteger[]>();
        foreach (BigInteger[] p in progs)
        {
            bool inside = false;
            foreach (BigInteger[] q in max) if ((p[1] % q[1]).IsZero && (p[0] % q[1]) == q[0] % q[1]) { inside = true; break; }
            if (!inside) max.Add(p);
        }
        int meet = 0; long pairs = 0;
        for (int x = 0; x < max.Count; x++) for (int y = x + 1; y < max.Count; y++)
        {
            pairs++;
            BigInteger g = BigInteger.GreatestCommonDivisor(max[x][1], max[y][1]);
            if (((max[x][0] - max[y][0]) % g).IsZero) meet++;
        }
        double tmin = 1, tmax = 0, tsum = 0; double[] mins = { 1, 1, 1 }; string[] arg = { "", "", "" }; int[] Ts = { 32, 100, 300 };
        foreach (KeyValuePair<string, bool[]> kv in marks)
        {
            string[] f = kv.Key.Split(':'); int mod = int.Parse(f[0]), r = int.Parse(f[1]); int k = 0; while ((1 << k) < mod) k++;
            int cnt = 0; foreach (bool m in kv.Value) if (m) cnt++;
            double t = cnt / 6561.0; tmin = Math.Min(tmin, t); tmax = Math.Max(tmax, t); tsum += t;
            for (int s = 0; s < 3; s++) { double val = 1 - (1 - t) * NoCross(r, k, Ts[s]); if (val < mins[s]) { mins[s] = val; arg[s] = r + " mod " + mod; } }
        }
        StringBuilder sb = new StringBuilder("rows " + rows + " bad " + bad + "; boxes " + marks.Count + "; maximal " + max.Count + ", pairs " + pairs + " intersecting " + meet);
        sb.Append("\nt min " + (100 * tmin).ToString("F4") + " max " + (100 * tmax).ToString("F4") + " mean " + (100 * tsum / marks.Count).ToString("F4"));
        for (int s = 0; s < 3; s++) sb.Append("\nT=" + Ts[s] + " min " + (100 * mins[s]).ToString("F7") + " at " + arg[s]);
        return sb.ToString();
    }
}

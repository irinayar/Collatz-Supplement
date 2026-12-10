// Certificates "n = rb mod 2^d and n = rt mod 3^h: T^j(n) = T^l(m), m = A + Q u < n" checked as affine
// identities; then the share of every class r mod 2^k (k <= 11) of n = 3 mod 4 covered through binary depth D
// by coefficient crossing or such a certificate (inherited from larger classes), and that share completed by
// crossing or an eligible run 1^q00 up to step T = 32, 100, 300.
using System;
using System.Collections.Generic;
using System.Numerics;

public static class Deeper
{
    static int D, H, P3, words;
    static Dictionary<long, ulong[]> attach;
    static Dictionary<long, double[]> result;
    static Dictionary<int, double> memo = new Dictionary<int, double>();

    static bool Run1(ref BigInteger a, ref BigInteger b, int steps)
    {
        for (int i = 0; i < steps; i++)
        {
            if (!b.IsEven) return false;
            if (a.IsEven) { a >>= 1; b >>= 1; } else { a = (3 * a + 1) >> 1; b = (3 * b) >> 1; }
        }
        return true;
    }
    static bool Eligible(int a, int p) { return a * Math.Log(3) < (p + 1) * Math.Log(2); }
    static void Step(ref int a, ref int st, ref bool run, ref bool cross, int j, int bit)
    {
        if (bit == 1)
        {
            if (st != 1 && st != 2) st = Eligible(a, j) ? 2 : 1;
            a++;
        }
        else
        {
            if (st == 4) run = true;
            if (st == 1) st = 3; else if (st == 2) st = 4; else st = 0;
        }
        if (!(a * Math.Log(3) > (j + 1) * Math.Log(2))) cross = true;
    }
    static double Tail(int a, int st, int from, int T)
    {
        int key = ((a * 8 + st) * 64 + from) * 512 + T; double v;
        if (memo.TryGetValue(key, out v)) return v;
        Dictionary<int, double> cur = new Dictionary<int, double>(); cur[a * 8 + st] = 1;
        for (int j = from; j < T; j++)
        {
            Dictionary<int, double> next = new Dictionary<int, double>();
            foreach (KeyValuePair<int, double> kv in cur)
                for (int bit = 0; bit < 2; bit++)
                {
                    int aa = kv.Key / 8, ss = kv.Key % 8; bool run = false, cross = false;
                    Step(ref aa, ref ss, ref run, ref cross, j, bit);
                    if (run || cross) continue;
                    double w; next.TryGetValue(aa * 8 + ss, out w); next[aa * 8 + ss] = w + kv.Value / 2;
                }
            cur = next;
        }
        double s = 0; foreach (double w in cur.Values) s += w; memo[key] = s; return s;
    }
    // value[0] = rules to D, value[1..3] = with tail
    static double[] Walk(long r, int d, long x, int a, int st, bool run, ulong[] set)
    {
        ulong[] mine = set; ulong[] add;
        if (attach.TryGetValue((1L << d) + r, out add))
        {
            mine = new ulong[words]; for (int i = 0; i < words; i++) mine[i] = set[i] | add[i];
        }
        double[] val = new double[4];
        if (d == D)
        {
            int cnt = 0; for (int i = 0; i < words; i++) { ulong w = mine[i]; while (w != 0) { w &= w - 1; cnt++; } }
            double c = (double)cnt / P3; val[0] = c;
            int[] Ts = { 32, 100, 300 };
            for (int k = 0; k < 3; k++) val[k + 1] = c + (1 - c) * (run ? 1.0 : 1.0 - Tail(a, st, D, Ts[k]));
        }
        else
        {
            long p = 1; for (int i = 0; i < a; i++) p *= 3;
            for (int t = 0; t < 2; t++)
            {
                long y = x + t * p; int bit = (int)(y & 1); long z = bit == 1 ? (3 * y + 1) / 2 : y / 2;
                int aa = a, ss = st; bool rn = false, cross = false;
                Step(ref aa, ref ss, ref rn, ref cross, d, bit);
                long child = r + ((long)t << d);
                double[] v = cross ? new double[] { 1, 1, 1, 1 } : Walk(child, d + 1, z, aa, ss, run || rn, mine);
                if (cross && d + 1 <= 11) result[(1L << (d + 1)) + child] = v;
                for (int k = 0; k < 4; k++) val[k] += v[k] / 2;
            }
        }
        if (d <= 11) result[(1L << d) + r] = val;
        return val;
    }
    public static Dictionary<long, double[]> Shares(string[] lines, int depth, int tern, out string report)
    {
        D = depth; H = tern; P3 = 1; for (int i = 0; i < H; i++) P3 *= 3; words = (P3 + 63) / 64;
        attach = new Dictionary<long, ulong[]>(); result = new Dictionary<long, double[]>();
        int rows = 0, bad = 0;
        for (int i = 1; i < lines.Length; i++)
        {
            if (lines[i].Length == 0) continue;
            string[] f = lines[i].Split(',');
            long rb = long.Parse(f[0]), bm = long.Parse(f[1]), tm = long.Parse(f[2]), rt = long.Parse(f[3]);
            int j = int.Parse(f[4]), l = int.Parse(f[5]); BigInteger A = BigInteger.Parse(f[6]), Q = BigInteger.Parse(f[7]);
            long n0 = rb; while (n0 % tm != rt) n0 += bm;
            BigInteger N = (BigInteger)bm * tm, x = n0, y = N, u = A, w = Q;
            bool ok = bm <= (1L << D) && tm <= P3 && P3 % tm == 0 && Run1(ref x, ref y, j) && Run1(ref u, ref w, l) && x == u && y == w && A > 0 && A < n0 && Q > 0 && Q <= N;
            rows++; if (!ok) { bad++; continue; }
            long key = bm + rb; ulong[] s;
            if (!attach.TryGetValue(key, out s)) { s = new ulong[words]; attach[key] = s; }
            for (long z = rt; z < P3; z += tm) s[z >> 6] |= 1UL << (int)(z & 63);
        }
        // root n = 3 mod 4: letters 1,1
        int a = 0, st = 0; bool run = false, cross = false;
        Step(ref a, ref st, ref run, ref cross, 0, 1); Step(ref a, ref st, ref run, ref cross, 1, 1);
        ulong[] empty = new ulong[words];
        ulong[] top; if (attach.TryGetValue(2 + 1, out top)) { for (int i = 0; i < words; i++) empty[i] |= top[i]; }
        Walk(3, 2, 8, a, st, run, empty);
        report = "certificates " + rows + " bad " + bad;
        return result;
    }
}

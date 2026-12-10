// Unbalanced-junction packet: exact matrix conditions and power comparisons, brute word sums,
// signed correction identity (exact rationals), corridor count by brute force, mechanical episode table.
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

public static class Unbalanced
{
    struct Q
    {
        public BigInteger N, D;
        public Q(BigInteger n, BigInteger d) { BigInteger g = BigInteger.GreatestCommonDivisor(BigInteger.Abs(n), d); N = n / g; D = d / g; }
        public static Q operator +(Q a, Q b) { return new Q(a.N * b.D + b.N * a.D, a.D * b.D); }
        public static Q operator -(Q a, Q b) { return new Q(a.N * b.D - b.N * a.D, a.D * b.D); }
        public static Q operator *(Q a, Q b) { return new Q(a.N * b.N, a.D * b.D); }
        public static Q operator /(Q a, Q b) { return new Q(a.N * b.D, a.D * b.N); }
        public static bool Le(Q a, Q b) { return a.N * b.D <= b.N * a.D; }
        public override string ToString() { return N + "/" + D; }
    }
    static Q F(long n, long d) { return new Q(n, d); }
    public static string Matrices()
    {
        StringBuilder sb = new StringBuilder(); Q one = F(1, 1), two = F(2, 1);
        Q[][] rows = { new Q[] { F(8, 5), F(5, 6), F(2561, 1000) }, new Q[] { F(73, 40), F(49, 40), F(7193, 2500) } };
        foreach (Q[] row in rows)
        {
            Q Z = row[0], t = row[1], lam = row[2], r = (lam - one) / Z, s = one / (lam - Z);
            bool cond = Q.Le(t + Z * s, lam * r);
            Q min = one; foreach (Q v in new Q[] { r, one, s }) if (Q.Le(v, min)) min = v;
            Q init = (one + Z * r + Z + Z * Z * s) / min;
            sb.Append("Z=" + Z + " t=" + t + " lam=" + lam + ": cond " + cond + " init<=2lam^2 " + Q.Le(init, two * lam * lam));
            // brute force F_j <= 2 lam^j for j <= 18
            bool ok = true; double z = (double)Z.N / (double)Z.D, tt = (double)t.N / (double)t.D, l = (double)lam.N / (double)lam.D;
            for (int j = 2; j <= 18; j++)
            {
                double sum = 0;
                for (int w = 0; w < (1 << j); w++)
                {
                    int a = 0, m = 0; for (int i = 0; i < j; i++) { a += (w >> i) & 1; if (i + 2 < j && ((w >> i) & 7) == 2) m++; }
                    sum += Math.Pow(z, a) * Math.Pow(tt, m);
                }
                ok &= sum <= 2 * Math.Pow(l, j);
            }
            sb.Append(" brute j<=18 " + ok + "\n");
        }
        BigInteger two1 = BigInteger.One << 9496;
        bool c1 = BigInteger.Pow(2561, 10000) * BigInteger.Pow(5, 6295) * BigInteger.Pow(6, 750) < two1 * BigInteger.Pow(8, 6295) * BigInteger.Pow(5, 750) * BigInteger.Pow(1000, 10000);
        bool c2 = BigInteger.Pow(7193, 10000) * BigInteger.Pow(40, 6295) * BigInteger.Pow(40, 1000) < (BigInteger.One << 9491) * BigInteger.Pow(73, 6295) * BigInteger.Pow(49, 1000) * BigInteger.Pow(2500, 10000);
        bool c3 = BigInteger.Pow(9659, 10000) > (BigInteger.One << 9496) * BigInteger.Pow(5000, 10000);
        bool c4 = BigInteger.Pow(3, 6309) < (BigInteger.One << 10000);
        sb.Append("powers " + c1 + " " + c2 + " 2^g " + c3 + " 3^6309 " + c4 + "; (6309/10000)(4087/4096)>1259/2000 " + (6309L * 4087L * 2000L > 1259L * 10000L * 4096L));
        return sb.ToString();
    }
    public static string Signed()
    {
        int checks = 0, bad = 0;
        for (long n = 3; n < 10000; n += 2)
        {
            long w = 3 * n + 1; int k = 0;
            while ((w & 1) == 0) { w >>= 1; k++; if (w > 1) { checks++; Q lhs = F(3 * n + 1, 3 * n); Q rhs = F(w, w - 1) * F(n - 1, n) * (F(1, 1) + F(4 - (1L << k), 3 * (n - 1))); if (!(lhs.N == rhs.N && lhs.D == rhs.D)) bad++; } }
        }
        long u = 1079, q = 244, v = u; Q G = F(1, 1), P = F(1, 1); List<long> pos = new List<long>(), neg = new List<long>(); int ones = 0;
        while (v != q)
        {
            long m = 3 * v + 1; int k = 0;
            do { m >>= 1; k++; } while (m != q && (m & 1) == 0);
            G = G * F(3 * v + 1, 3 * v);
            Q f = F(1, 1) + F(4 - (1L << k), 3 * (v - 1));
            if (k == 1) { pos.Add(v); P = P * f; } else if (k > 2) neg.Add(v); else ones++;
            v = m;
        }
        Q B = F(q, q - 1) * F(u - 1, u);
        return "identity checks " + checks + " failures " + bad + "; 1079: G=" + G + " boundary*positive=" + (B * P) + " positive " + string.Join(",", pos.ConvertAll(delegate(long a) { return a.ToString(); }).ToArray()) + " negative " + string.Join(",", neg.ConvertAll(delegate(long a) { return a.ToString(); }).ToArray()) + " ones " + ones;
    }
    public static string Corridor()
    {
        // brute force: count starts in [2^j,2^(j+1)) whose j+1 states stay in [2^(j-w),2^(j+w+1))
        StringBuilder sb = new StringBuilder(); double a = Math.Log(2) / Math.Log(3), g = -a * Math.Log(a, 2) - (1 - a) * Math.Log(1 - a, 2);
        foreach (int w in new int[] { 0, 1, 2 })
            for (int j = 2 * w + 8; j <= 22; j += 7)
            {
                long count = 0;
                for (long n = 1L << j; n < (1L << (j + 1)); n++)
                {
                    long x = n; bool inside = true;
                    for (int i = 0; i < j && inside; i++) { x = (x & 1) == 0 ? x >> 1 : (3 * x + 1) >> 1; inside = x >= (1L << (j - w)) && x < (1L << (j + w + 1)); }
                    if (inside) count++;
                }
                int d = w + 2; double bound = Math.Pow(2, g * j + d - j / (16 * d * d));
                sb.Append("w=" + w + " j=" + j + " count " + count + " <= " + bound.ToString("F0") + " " + (count <= bound) + "; ");
            }
        double p = a * (1 - a); sb.Append("\np(1-p)=" + p.ToString("F5") + " sqrt(pi/(8p))=" + Math.Sqrt(Math.PI / (8 * p)).ToString("F4") + " (<4/3)");
        return sb.ToString();
    }
    static int MaxM(int l, out int m)
    {
        // H = 6*2^l
        BigInteger H = 6 * (BigInteger.One << l); m = 0;
        while ((BigInteger.One << (5 * m + Floor(m) + 3)) < H) m++;
        int bound = 7 * m + Ceil(m) + 4, M = 0;
        for (int k = 0; k <= 2000; k++) if (3 * k + Floor(k) <= bound) M = k;
        return M;
    }
    static int Floor(int m) { int k = 0; while (BigInteger.Pow(3, k + 1 + 3 * m) <= (BigInteger.One << (k + 1 + 5 * m))) k++; return k; }
    static int Ceil(int m) { return m == 0 ? 0 : Floor(m) + 1; }
    public static string Rotation()
    {
        StringBuilder sb = new StringBuilder();
        foreach (int l in new int[] { 8, 16, 32, 64, 128, 256, 512, 1024 }) { int m; int M = MaxM(l, out m); sb.Append("l=" + l + " m=" + m + " M=" + M + "; "); }
        // number of m-block words over all phases
        double L = Math.Log(1.5), aa = Math.Log(32.0 / 27), bb = Math.Log(81.0 / 64); bool ok = true;
        for (int m = 1; m <= 40; m++)
        {
            HashSet<string> words = new HashSet<string>();
            for (int s = 0; s < 20000; s++)
            {
                double t = (s + 0.5) / 20000 * L; StringBuilder w = new StringBuilder();
                for (int i = 0; i < m; i++) { if (t >= aa) { w.Append('A'); t -= aa; } else { w.Append('B'); t += bb; } }
                words.Add(w.ToString());
            }
            ok &= words.Count <= m + 1;
        }
        sb.Append("\nat most m+1 block words for m<=40: " + ok);
        return sb.ToString();
    }
}

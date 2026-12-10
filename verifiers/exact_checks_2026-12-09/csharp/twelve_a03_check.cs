// A03: three classes of original sources z = r + 2^24 t for which the frontier of the low-return theorem holds; exact affine replay and the linear identities.
using System;
using System.Numerics;
using System.Text;

public static class A03
{
    struct Q { public BigInteger n, d; public Q(BigInteger n, BigInteger d) { if (d.Sign < 0) { n = -n; d = -d; } BigInteger g = BigInteger.GreatestCommonDivisor(BigInteger.Abs(n), d); if (g > 1) { n /= g; d /= g; } this.n = n; this.d = d; }
        public static Q operator +(Q a, Q b) { return new Q(a.n * b.d + b.n * a.d, a.d * b.d); } public static Q operator -(Q a, Q b) { return new Q(a.n * b.d - b.n * a.d, a.d * b.d); }
        public static Q operator *(Q a, Q b) { return new Q(a.n * b.n, a.d * b.d); } public bool Eq(Q o) { return n * o.d == o.n * d; } }
    // linear form a z + b
    struct L { public Q a, b; public L(Q a, Q b) { this.a = a; this.b = b; } public static L operator +(L x, L y) { return new L(x.a + y.a, x.b + y.b); } public static L operator -(L x, L y) { return new L(x.a - y.a, x.b - y.b); }
        public L Sc(Q c) { return new L(a * c, b * c); } public bool Eq(L o) { return a.Eq(o.a) && b.Eq(o.b); } }
    static Q I(long v) { return new Q(v, 1); }
    static L Lin(long an, long ad, long bn, long bd) { return new L(new Q(an, ad), new Q(bn, bd)); }

    public static string Run()
    {
        StringBuilder sb = new StringBuilder();
        BigInteger m = BigInteger.One << 24; long[] rs = { 7327, 4201631, 12590239 }; int[] ds = { 24, 23, 23 };
        BigInteger[] ea = { 6268, 2395663, 7178632 }, eb = { 14348907, 9565938, 9565938 }, da = { 1059, 1805968, 5411607 }, db = { 2428309, 7211278, 7211278 };
        int[] vres = { 811, 43, 555 }, wres = { 1, 2, 0 };
        for (int c = 0; c < 3; c++)
        {
            BigInteger r = rs[c]; BigInteger al = r, be = m; bool parity = true; int firstDesc = -1; int steps = 0; BigInteger al14 = 0, be14 = 0;
            for (int k = 1; k <= 40; k++)
            {
                if (!be.IsEven) { parity = false; break; }
                if (al.IsEven) { al >>= 1; be >>= 1; } else { al = (3 * al + 1) >> 1; be = (3 * be) >> 1; }
                steps = k; if (k == 14) { al14 = al; be14 = be; }
                if (firstDesc < 0 && al < r && be <= m) firstDesc = k;
                if (k == ds[c]) break;
            }
            bool tableOk = steps == ds[c] && al == ea[c] && be == eb[c] && (r - al) == da[c] && (m - be) == db[c] && (m - be) > 0 && (r - al) > 0;
            sb.Append("class r=" + r + ": parity fixed for all t over " + steps + " steps: " + parity + "; T^" + ds[c] + "(z) = " + al + " + " + be + " t equals the table: " + tableOk + "; first descent at step " + firstDesc + " (reported " + ds[c] + ")\n");
            // v after 14 steps: v = (59049 z + 65801)/16384 as an affine function of t
            BigInteger lhsA = 59049 * r + 65801; bool vOk = (lhsA % 16384 == 0) && (lhsA / 16384 == al14) && ((59049 * m) / 16384 == be14);
            BigInteger vmod = ((al14 % 1024) + 1024) % 1024; BigInteger wnum = 81 * al14 + 101; bool wint = wnum % 256 == 0; BigInteger wv = wint ? wnum / 256 : -1;
            sb.Append("   v = (59049 z + 65801)/16384: " + vOk + "; v mod 1024 = " + vmod + " (reported " + vres[c] + "); w = (81v+101)/256 integer: " + wint + ", w mod 4 = " + (wint ? (wv % 4).ToString() : "-") + " (reported " + wres[c] + ")\n");
        }
        // the word 11111011110100 on z: check the parity word of the 14 steps for each class at t = 0
        foreach (long r in rs) { long x = r; string wd = ""; for (int k = 0; k < 14; k++) { if ((x & 1) == 1) { wd += "1"; x = (3 * x + 1) / 2; } else { wd += "0"; x = x / 2; } } sb.Append("word of the first 14 steps from z=" + r + ": " + wd + (wd == "11111011110100" ? " (as stated)" : " (DIFFERENT)") + "\n"); }
        // linear identities in z
        L z = Lin(1, 1, 0, 1), F = Lin(27, 8, 19, 8), q = Lin(3, 1, 7, 1), x2 = Lin(1, 1, 2, 1), v = Lin(59049, 16384, 65801, 16384);
        L Lr = v.Sc(new Q(27, 32)) + Lin(0, 1, 23, 32), w = v.Sc(new Q(81, 256)) + Lin(0, 1, 101, 256);
        bool all = true; string res = "";
        L[] lhs = { v - F, Lr - q, F - Lr, w.Sc(I(4)) - F, q - w.Sc(I(2)), x2 - (w.Sc(I(3)) + Lin(0, 1, 1, 1)).Sc(new Q(1, 4)), z - (w.Sc(I(3)) + Lin(0, 1, 1, 1)).Sc(new Q(1, 4)) };
        L[] rhs = { Lin(3753, 16384, 26889, 16384), Lin(21459, 524288, -1516557, 524288), Lin(175149, 524288, -908275, 524288), Lin(1244025, 1048576, 4494297, 1048576), Lin(1508487, 2097152, 7695399, 2097152), Lin(2428309, 16777216, 8406133, 16777216), Lin(2428309, 16777216, -25148299, 16777216) };
        string[] nm = { "v-F", "L-q", "F-L", "4w-F", "q-2w", "x-(3w+1)/4", "z-(3w+1)/4" };
        for (int i = 0; i < lhs.Length; i++) { bool e = lhs[i].Eq(rhs[i]); all &= e; res += nm[i] + ":" + e + " "; }
        sb.Append("linear identities: " + res + "\n");
        // positivity at z >= 71 (smallest integer z with each positive)
        string pos = ""; for (int i = 0; i < rhs.Length; i++) { BigInteger zmin = 0; for (BigInteger zz = 1; zz < 100; zz++) { Q val = rhs[i].a * new Q(zz, 1) + rhs[i].b; if (val.n.Sign > 0) { zmin = zz; break; } } pos += nm[i] + ": z>=" + zmin + "  "; }
        sb.Append("positive from: " + pos + "(all <= 71; the binding one is L-q: z>=71)\n");
        return sb.ToString();
    }
    public static void Main() { Console.WriteLine(Run()); }
}

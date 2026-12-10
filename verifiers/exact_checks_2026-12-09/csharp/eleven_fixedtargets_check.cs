// Fixed-target lower counts: depths and certificates for the affine family y=486t+364, z=128t+95, x=162t+121;
// the (6,6,7) witness norms; records of the first-arrival residue below 2^20; the witness 891793.
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

public static class FixedT
{
    // largest k with p^(k^2) <= a*T*dd/dn   (delta = dn/dd)
    static int Depth(int p, int a, BigInteger T, BigInteger dn, BigInteger dd)
    {
        int k = 0; while (BigInteger.Pow(p, (k + 1) * (k + 1)) * dn <= a * T * dd) k++; return k;
    }
    // exact norm sup_j ||d / p^(j^2)|| as a fraction
    static void Norm(BigInteger d, int p, out BigInteger num, out BigInteger den)
    {
        d = BigInteger.Abs(d); num = 0; den = 1;
        for (int j = 1; j <= 40; j++)
        {
            BigInteger m = BigInteger.Pow(p, j * j), r = d % m; if (r * 2 > m) r = m - r;
            if (r * den > num * m) { num = r; den = m; }
            if (m > d * 4 && d * den < num * m) break;
        }
        BigInteger g = BigInteger.GreatestCommonDivisor(num, den); if (g > 0) { num /= g; den /= g; }
    }
    static string Cert(BigInteger[] dn, BigInteger[] dd, int e)
    {
        int[] p = { 2, 3, 5 }, a = { 486, 128, 162 }; BigInteger T = BigInteger.One << e; BigInteger vn = 1, vd = 1; int[] K = new int[3];
        for (int i = 0; i < 3; i++) { K[i] = Depth(p[i], a[i], T, dn[i], dd[i]); vn *= BigInteger.Pow(dn[i], K[i]); vd *= BigInteger.Pow(dd[i], K[i]); }
        BigInteger L = ((T + 1) * vn + vd - 1) / vd; int bits = 0; BigInteger t = L; while (t > 1) { t >>= 1; bits++; }
        return "T=2^" + e + " depths " + K[0] + "," + K[1] + "," + K[2] + " (T+1)V>1 " + ((T + 1) * vn > vd) + " count about 2^" + bits + (bits < 700 && bits > 600 ? " equals 2^634+1 " + (L == (BigInteger.One << 634) + 1) : "") + " >2^409 " + (L > (BigInteger.One << 409));
    }
    public static string Certificates()
    {
        StringBuilder sb = new StringBuilder();
        BigInteger[] one = { 1, 1, 1 }, d32 = { 32, 32, 32 };
        sb.Append("aligned: " + Cert(one, d32, 145) + "\naligned: " + Cert(one, d32, 1024));
        BigInteger ts = BigInteger.Parse("11318130699180951520627942");
        BigInteger Y = 850 + 486 * ts, Z = 223 + 128 * ts, X = 283 + 162 * ts;
        BigInteger n2, d2, n3, d3, n5, d5; Norm(Y - 6, 2, out n2, out d2); Norm(Z - 6, 3, out n3, out d3); Norm(X - 7, 5, out n5, out d5);
        sb.Append("\nwitness norms " + n2 + "/" + d2 + " " + n3 + "/" + d3 + " " + n5 + "/" + d5 + "; equals family at t*+1 " + (Y == 486 * (ts + 1) + 364 && Z == 128 * (ts + 1) + 95 && X == 162 * (ts + 1) + 121) + "; Z=" + Z);
        BigInteger[] dn = { 5, 2, 12652 }, dd = { 864, 243, 10546875 };
        sb.Append("\nwitness: " + Cert(dn, dd, 362) + "\nwitness: " + Cert(dn, dd, 1024));
        double c = Math.Log(32), r3 = Math.Sqrt(Math.Log(2) / Math.Log(3)), r5 = Math.Sqrt(Math.Log(2) / Math.Log(5));
        double w = Math.Sqrt(Math.Log(2)) * (Math.Log(864.0 / 5) / Math.Sqrt(Math.Log(2)) + Math.Log(243.0 / 2) / Math.Sqrt(Math.Log(3)) + Math.Log(10546875.0 / 12652) / Math.Sqrt(Math.Log(5)));
        sb.Append("\nlower coefficient 1/32: " + (c * (1 + r3 + r5)).ToString("F10") + " witness 1/27: " + w.ToString("F10"));
        return sb.ToString();
    }
    public static string Records()
    {
        // rho(n) = product over odd inputs of (1+1/(3 m)) up to first arrival at 1
        double best = 0, bestU = 0, bestA = 0, bestUA = 0; long a1 = 0, a2 = 0, a3 = 0, a4 = 0;
        for (long n = 2; n < (1L << 20); n++)
        {
            long v = n; double s = 0; bool seven = false;
            while (v != 1) { if (v == 7) seven = true; if ((v & 1) == 1) { s += Math.Log(1 + 1.0 / (3.0 * v)); v = (3 * v + 1) >> 1; } else v >>= 1; }
            bool unit = n % 3 != 0;
            if (s > best + 1e-13) { best = s; a1 = n; }
            if (unit && s > bestU + 1e-13) { bestU = s; a2 = n; }
            if (!seven && s > bestA + 1e-13) { bestA = s; a3 = n; }
            if (unit && !seven && s > bestUA + 1e-13) { bestUA = s; a4 = n; }
        }
        long w = 891793, x = w; int odd = 0, odd7 = -1, odd4 = -1; BigInteger num = 1, den = 1;
        while (x != 1) { if (x == 7 && odd7 < 0) odd7 = odd; if (x == 4 && odd4 < 0) odd4 = odd; if ((x & 1) == 1) { odd++; num *= 3 * x + 1; den *= 3 * x; x = (3 * x + 1) >> 1; } else x >>= 1; }
        double rho = Math.Exp(BigInteger.Log(num) - BigInteger.Log(den));
        return "least maximisers: all " + a1 + ", prime to 3 " + a2 + ", avoiding 7 " + a3 + ", both " + a4 + "\n891793: odd inputs to 7: " + odd7 + ", to 4: " + odd4 + ", rho " + rho.ToString("F12") + ", 4-4/rho " + (4 - 4 / rho).ToString("F15") + ", 7-2048/(243 rho) " + (7 - 2048 / (243 * rho)).ToString("F15");
    }
}

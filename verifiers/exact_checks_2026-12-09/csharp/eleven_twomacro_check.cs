// Second passage after the fourth cell: for survivors y >= x of the first (k,e) passage, the odd run of
// length l from y and the halvings f to Y; exact partition by affine progressions. Also the 156 gaps
// (3M+7) g_p > 6*3^p, 16 <= p <= 171, and one example.
using System;
using System.Numerics;
using System.Text;

public static class TwoMacro2
{
    static BigInteger Inv(BigInteger a, int bits)
    {
        BigInteger mod = BigInteger.One << bits, x = 1;
        for (int i = 0; i < 12; i++) x = ((x * (2 - a * x)) % mod + mod) % mod;
        return x;
    }
    static BigInteger Mod(BigInteger a, BigInteger m) { BigInteger r = a % m; return r < 0 ? r + m : r; }
    static BigInteger CeilDiv(BigInteger a, BigInteger b) { BigInteger q = a / b; return (a % b != 0 && (a > 0) == (b > 0)) ? q + 1 : q; }
    static BigInteger FloorDiv(BigInteger a, BigInteger b) { BigInteger q = a / b; return (a % b != 0 && (a > 0) != (b > 0)) ? q - 1 : q; }
    // restrict u in [lo,hi] to c1*u + c0 >= 0
    static void Clip(BigInteger c1, BigInteger c0, ref BigInteger lo, ref BigInteger hi)
    {
        if (c1 > 0) lo = BigInteger.Max(lo, CeilDiv(-c0, c1));
        else if (c1 < 0) hi = BigInteger.Min(hi, FloorDiv(c0, -c1));
        else if (c0 < 0) hi = lo - 1;
    }
    static BigInteger Size(BigInteger lo, BigInteger hi) { return hi >= lo ? hi - lo + 1 : 0; }
    static BigInteger CountGe(BigInteger c1, BigInteger c0, BigInteger n) { BigInteger lo = 0, hi = n - 1; Clip(c1, c0, ref lo, ref hi); return Size(lo, hi); }

    public static string Run()
    {
        BigInteger M = (BigInteger)2075 << 60, A = 4782969, C = 11178969;
        BigInteger[,] tab = new BigInteger[2, 5]; BigInteger unit = 0, unitClosed = 0; int cells = 0, mkl = 0, ml = 0, mf = 0, mtot = 0;
        for (int k = 2; k <= 60; k++)
            for (int e = 1; e <= 60; e++)
            {
                int bits = k + e + 23; BigInteger mod = BigInteger.One << bits, e1 = BigInteger.One << (e + 1);
                BigInteger inner = (Inv(BigInteger.Pow(3, k), e + 1) * (1 + (BigInteger.One << e))) % e1;
                BigInteger z0 = Mod(Inv(A, bits) * ((inner << (k + 22)) - C), mod);
                BigInteger first = z0; if (first < M) first += CeilDiv(M - first, mod) * mod;
                if (first > 2 * M - 1) continue;
                BigInteger n = (2 * M - 1 - first) / mod + 1;
                BigInteger d = BigInteger.One << (k + e + 22), s3 = BigInteger.Pow(3, k);
                BigInteger y0 = (s3 * (A * first + C) - (BigInteger.One << (k + 22))) / d, dy = s3 * A * mod / d;
                // y - x = (y0 - first - 2) + (dy - mod) u ;  8y - 27z - 19 for the high part
                for (int high = 0; high < 2; high++)
                {
                    BigInteger lo = 0, hi = n - 1;
                    Clip(dy - mod, y0 - first - 2, ref lo, ref hi);
                    BigInteger c1 = 8 * dy - 27 * mod, c0 = 8 * y0 - 27 * first - 19;
                    if (high == 1) Clip(c1, c0, ref lo, ref hi); else Clip(-c1, -c0 - 1, ref lo, ref hi);
                    BigInteger m = Size(lo, hi); if (m == 0) continue;
                    BigInteger zz = first + lo * mod, yy = y0 + lo * dy;
                    // split by l = v2(y+1), then by f
                    for (int l = 1; l <= 130; l++)
                    {
                        // yy + 1 + dy t = 2^l mod 2^(l+1), dy = 2*odd, yy odd
                        BigInteger half = dy / 2, m1 = BigInteger.One << l;
                        BigInteger t0 = Mod(((m1 - (yy + 1)) / 2) * Inv(half, l), m1);
                        if (t0 >= m) continue;
                        BigInteger n1 = (m - 1 - t0) / m1 + 1;
                        BigInteger z1 = zz + t0 * mod, dz1 = mod * m1, v1 = yy + t0 * dy;
                        BigInteger p3 = BigInteger.Pow(3, l), R0 = p3 * ((v1 + 1) / m1) - 1, dR = p3 * dy;
                        for (int f = 1; f <= 130; f++)
                        {
                            BigInteger m2 = BigInteger.One << f;
                            BigInteger u0 = Mod(((m2 - R0) / 2) * Inv(dR / 2, f), m2);
                            if (u0 >= n1) continue;
                            BigInteger n2 = (n1 - 1 - u0) / m2 + 1;
                            BigInteger z2 = z1 + u0 * dz1, dz2 = dz1 * m2, Y0 = (R0 + u0 * dR) / m2, dY = dR;
                            BigInteger geZ = CountGe(dY - dz2, Y0 - z2, n2), geX = CountGe(dY - dz2, Y0 - z2 - 2, n2), geF = CountGe(8 * dY - 27 * dz2, 8 * Y0 - 27 * z2 - 19, n2);
                            tab[high, 0] += n2; tab[high, 1] += n2 - geZ; tab[high, 2] += geZ - geX; tab[high, 3] += geX - geF; tab[high, 4] += geF; if (high == 1 && e == 1 && l == 1) { unit += n2; unitClosed += n2 - geF; }
                            cells++; mkl = Math.Max(mkl, k + l); ml = Math.Max(ml, l); mf = Math.Max(mf, f); mtot = Math.Max(mtot, k + e + l + f);
                        }
                    }
                }
            }
        StringBuilder sb = new StringBuilder();
        string[] names = { "from low", "from high" };
        for (int h = 0; h < 2; h++) sb.Append(names[h] + ": sources " + tab[h, 0] + " Y<z " + tab[h, 1] + " z<=Y<x " + tab[h, 2] + " x<=Y<F " + tab[h, 3] + " Y>=F " + tab[h, 4] + "\n");
        sb.Append("high with e=l=1: " + unit + " of which Y<F " + unitClosed + " Y>=F " + (unit - unitClosed) + "\ncells " + cells + " max k+l " + mkl + " l " + ml + " f " + mf + " k+e+l+f " + mtot);
        int bad = 0; double least = 9; int at = 0;
        for (int p = 16; p <= 171; p++)
        {
            BigInteger t = BigInteger.Pow(3, p), B = 1; while (B * 2 <= t) B *= 2;
            BigInteger g = BigInteger.Min(t - B, 2 * B - t);
            if (!((3 * M + 7) * g > 6 * t)) bad++;
            double rel = Math.Exp(BigInteger.Log(g) - BigInteger.Log(t)); if (rel < least) { least = rel; at = p; }
        }
        sb.Append("\ngaps p=16..171 failing " + bad + ", least relative " + least.ToString("F6") + " at p=" + at);
        sb.Append("\nw+1<2x at ends: " + (((A * M + 6984665) >> 22) + 1 < 2 * (M + 2)) + " " + (((A * (2 * M - 1) + 6984665) >> 22) + 1 < 2 * (2 * M + 1)));
        BigInteger z = BigInteger.Parse("2392312122063947046047"), w = (A * z + 6984665) >> 22;
        BigInteger v = w; int[] run = new int[4];
        for (int i = 0; i < 2; i++) { BigInteger tt = v + 1; int k = 0; while (tt.IsEven) { tt /= 2; k++; } BigInteger peak = BigInteger.Pow(3, k) * tt - 1; int e = 0; while (peak.IsEven) { peak /= 2; e++; } run[2 * i] = k; run[2 * i + 1] = e; v = peak; if (i == 0) sb.Append("\nexample y " + peak); }
        BigInteger a = w; for (int i = 0; i < 3; i++) a = (3 * a + 1) / 2;
        sb.Append(" Y " + v + " runs " + run[0] + "," + run[1] + "," + run[2] + "," + run[3] + " n " + a + " F " + (27 * z + 19) / 8 + " Y<F " + (v < (27 * z + 19) / 8));
        return sb.ToString();
    }
}

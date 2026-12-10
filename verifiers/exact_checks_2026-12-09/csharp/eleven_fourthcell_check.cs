// Fourth cell: M <= z < 2M, z = 8395935 mod 2^24, x = z+2, q = 3z+7; prefix of 22 letters to w = (Az+B)/2^22;
// then the odd run of length k = v2(w+1) from w and the even run of length e to y. Checks the prefix, the
// identity 2^22(w+1) = 3^13 q + 18708, the power gaps for k = 14..72, and the exact (k,e) partition counts.
using System;
using System.Numerics;
using System.Text;

public static class FourthCell
{
    static BigInteger Inv(BigInteger a, int bits)
    {
        BigInteger mod = BigInteger.One << bits, x = 1;
        for (int i = 0; i < 12; i++) x = ((x * (2 - a * x)) % mod + mod) % mod;
        return x;
    }
    // number of u in [0,count) with c1*(z0+step*u)+c0 >= 0
    static BigInteger CountGe(BigInteger c1, BigInteger c0, BigInteger z0, BigInteger step, BigInteger count)
    {
        BigInteger s = c1 * step, t = c1 * z0 + c0;
        if (s.IsZero) return t >= 0 ? count : 0;
        if (s > 0) { BigInteger first = t >= 0 ? 0 : (-t + s - 1) / s; return first >= count ? 0 : count - first; }
        if (t < 0) return 0;
        BigInteger last = t / (-s); return last + 1 >= count ? count : last + 1;
    }
    public static string Run()
    {
        BigInteger M = (BigInteger)2075 << 60, A = 4782969, B = 6984665, C = 11178969, D = BigInteger.One << 22;
        StringBuilder sb = new StringBuilder();
        BigInteger z = M + 8395935, v = z; string word = ""; BigInteger num = 0; int odd = 0;
        for (int i = 0; i < 22; i++) { if (!v.IsEven) { word += "1"; num = 3 * num + (BigInteger.One << i); odd++; v = (3 * v + 1) / 2; } else { word += "0"; v /= 2; } }
        sb.Append("word " + word + " odd " + odd + "; B " + num + " C=B+D " + (num + D == C) + "; w " + (v * D == A * z + B) + "; identity " + (D * (v + 1) == BigInteger.Pow(3, 13) * (3 * z + 7) + 18708));
        // power gaps
        int bad = 0; double worst = 0; int at = 0;
        for (int k = 14; k <= 72; k++)
        {
            BigInteger bk = 18708 * BigInteger.Pow(3, k) - (BigInteger.One << (k + 22)), t = BigInteger.Pow(3, k + 13), p = 1;
            while (p <= t) p <<= 1;
            BigInteger dk = p - t;
            if (!(bk > 0 && bk < 2 * dk)) bad++;
            double ratio = Math.Exp(BigInteger.Log(bk) - BigInteger.Log(dk)); if (ratio > worst) { worst = ratio; at = k; }
        }
        BigInteger kmax = (A * (2 * M - 1) + C) / D; int bound = 0; while ((BigInteger.One << (bound + 1)) <= kmax) bound++;
        sb.Append("\npower gaps k=14..72 failing " + bad + ", largest ratio " + worst.ToString("F6") + " at k=" + at + "; k at most " + bound);
        BigInteger tot = 0, rej = 0, low = 0, high = 0, desc = 0; int cells = 0, mk = 0, me = 0, mke = 0; BigInteger[] byK = new BigInteger[3];
        for (int k = 2; k <= 72; k++)
            for (int e = 1; e <= 90; e++)
            {
                int bits = k + e + 23; BigInteger mod = BigInteger.One << bits, e1 = BigInteger.One << (e + 1);
                BigInteger inner = (Inv(BigInteger.Pow(3, k), e + 1) * (1 + (BigInteger.One << e))) % e1;
                BigInteger z0 = (Inv(A, bits) * ((inner << (k + 22)) - C)) % mod; if (z0 < 0) z0 += mod;
                BigInteger first = z0; if (first < M) first += ((M - first + mod - 1) / mod) * mod;
                if (first > 2 * M - 1) continue;
                BigInteger count = (2 * M - 1 - first) / mod + 1;
                BigInteger d = BigInteger.One << (k + e + 22), s3 = BigInteger.Pow(3, k), c1 = s3 * A - d, c0 = s3 * C - (BigInteger.One << (k + 22));
                BigInteger geX = CountGe(c1, c0 - 2 * d, first, mod, count), geF = CountGe(8 * s3 * A - 27 * d, 8 * c0 - 19 * d, first, mod, count), geZ = CountGe(c1, c0, first, mod, count);
                cells++; mk = Math.Max(mk, k); me = Math.Max(me, e); mke = Math.Max(mke, k + e);
                tot += count; rej += count - geX; low += geX - geF; high += geF; desc += count - geZ;
                byK[k == 2 ? 0 : k == 3 ? 1 : 2] += count;
            }
        sb.Append("\ncells " + cells + " max k " + mk + " e " + me + " k+e " + mke + "\ntotal " + tot + " (k=2 " + byK[0] + ", k=3 " + byK[1] + ", k>=4 " + byK[2] + ")\ny<x " + rej + " x<=y<F " + low + " y>=F " + high + " y<z " + desc);
        foreach (BigInteger zz in new BigInteger[] { M + 8395935 + 10 * (BigInteger.One << 24), M + 8395935 })
        {
            BigInteger w = (A * zz + B) / D, t = w + 1; int k = 0; while (t.IsEven) { t /= 2; k++; }
            BigInteger y = BigInteger.Pow(3, k) * t - 1; int e = 0; while (y.IsEven) { y /= 2; e++; }
            sb.Append("\nz " + zz + ": w " + w + " k " + k + " e " + e + " y " + y + (y >= (27 * zz + 19) / 8 ? " >=F" : "") + (y < M ? " <M" : ""));
        }
        return sb.ToString();
    }
}

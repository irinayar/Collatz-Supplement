// Family F(k,s): j = k+s, r0 >= 2 least with 3^(r0+j) > 2^(r0+2j+1), r = k+r0 <= H, P = 2^(r0+2j+1),
// Q = 3^(r0+j), D = 2^r (3^(s+1) - 2*4^s); y = a mod Q with a = (Q-D) P^-1; least y >= M; kept if y < 2^(H+1).
using System;
using System.Numerics;

public static class Bridge207
{
    static BigInteger Inv(BigInteger a, BigInteger m)
    {
        BigInteger g = m, x = 0, x1 = 1, b = ((a % m) + m) % m;
        while (b != 0) { BigInteger q = g / b, t = g - q * b; g = b; b = t; BigInteger u = x - q * x1; x = x1; x1 = u; }
        return ((x % m) + m) % m;
    }
    public static string Run(int H)
    {
        BigInteger M = (BigInteger)2075 << 60, top = BigInteger.One << (H + 1);
        long pairs = 0, feas = 0; double best = -1e300; string info = ""; int r0 = 2;
        for (int j = 0; ; j++)
        {
            while (!(BigInteger.Pow(3, r0 + j) > (BigInteger.One << (r0 + 2 * j + 1)))) r0++;
            if (r0 > H) break;
            BigInteger P = BigInteger.One << (r0 + 2 * j + 1), Q = BigInteger.Pow(3, r0 + j), Pi = Inv(P, Q);
            for (int k = 0; k <= Math.Min(j, H - r0); k++)
            {
                int s = j - k, r = k + r0; pairs++;
                BigInteger D = (BigInteger.One << r) * (BigInteger.Pow(3, s + 1) - 2 * BigInteger.Pow(4, s));
                BigInteger a = (((Q - D) * Pi) % Q + Q) % Q; if (a.IsZero) a = Q;
                BigInteger y = a; if (y < M) y += ((M - a + Q - 1) / Q) * Q;
                if (y >= top) continue;
                feas++;
                double v = (r0 + 2 * j + 1) * Math.Log(2) - (r0 + j) * Math.Log(3);
                if (v > best) { best = v; info = "max 2^" + (r0 + 2 * j + 1) + "/3^" + (r0 + j) + " j,k,s,r0=" + j + "," + k + "," + s + "," + r0 + " a=" + a + " y=" + y; }
            }
        }
        return "H=" + H + ": pairs " + pairs + " feasible " + feas + "; " + info;
    }
    public static string Slopes()
    {
        BigInteger M = (BigInteger)2075 << 60, d = BigInteger.Parse("70368744177664"), S = BigInteger.Parse("68630377364883"), B = BigInteger.Parse("103120058842515");
        return "(41/40)S+B/M<1: " + (41 * S * M + 40 * B < 40 * d * M);
    }
}

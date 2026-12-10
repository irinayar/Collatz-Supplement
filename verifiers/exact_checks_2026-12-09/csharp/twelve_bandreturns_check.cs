// First returns to the low band [n, floor((4n-2)/3)] with g = 2..10 odd transitions, n = 3 mod 4.
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

public static class BandReturns
{
    static long tried; static int local, initial, lowering, initialLowering, maxE; static BigInteger[] coef = new BigInteger[11];
    static int[] w = new int[11];
    static void Test(int g, int E)
    {
        tried++;
        long M = 1L << (E + 1), p3 = 1; for (int i = 0; i < g; i++) p3 *= 3;
        long B = 0, e = 0; for (int j = 0; j < g; j++) { B = 3 * B + (1L << (int)e); e += w[j]; }
        long inv = 1; for (int i = 0; i < 40; i++) inv = (long)((BigInteger)inv * (2 - (BigInteger)p3 * inv) % M); inv = ((inv % M) + M) % M;
        long r = (long)((((BigInteger)((1L << E) - B) * inv) % M + M) % M);
        bool isLocal = false, isInit = false; long[] x = new long[11];
        for (int t = 0; t < 300; t++)
        {
            long u = r + M * t; x[0] = u; bool ok = true;
            for (int j = 0; j < g; j++)
            {
                long v = 3 * x[j] + 1; int c = 0; while ((v & 1) == 0) { v >>= 1; c++; }
                if (c != w[j]) { ok = false; break; }
                x[j + 1] = v;
            }
            if (!ok) throw new Exception("word");
            long end = x[g], hi = Math.Max(u, end), lo = Math.Min(u, end);
            long nmin = (3 * hi + 2 + 3) / 4, nmax = lo; for (int j = 1; j < g; j++) nmax = Math.Min(nmax, (3 * x[j] + 1) / 4);
            long n = nmin; while (n % 4 != 3) n++;
            if (n >= 3 && n <= nmax) isLocal = true;
            if (u % 4 == 3 && end >= u && 3 * end <= 4 * u - 2) { bool a = true; for (int j = 1; j < g; j++) if (3 * x[j] < 4 * u - 1) a = false; if (a) isInit = true; }
        }
        if (isLocal)
        {
            local++; if (E > maxE) maxE = E;
            bool low = (1L << E) > p3 && (r > 0) && ((BigInteger)p3 * r + B) < ((BigInteger)r << E);   // w < u for every lift
            if (low) lowering++;
            if (isInit) { initial++; if (low) initialLowering++; }
            long num = B + 5 * ((1L << E) - p3); if (num > 0) coef[g] += num;
        }
    }
    static void Rec(int g, int E, int j, int left)
    {
        if (j == g - 1) { w[j] = left; if (left >= 1) Test(g, E); return; }
        for (int a = 1; a <= left - (g - 1 - j); a++) { w[j] = a; Rec(g, E, j + 1, left - a); }
    }
    public static string Run()
    {
        StringBuilder sb = new StringBuilder(); long allTried = 0; int tl = 0, ti = 0, tw = 0;
        for (int g = 2; g <= 10; g++)
        {
            tried = 0; local = 0; initial = 0; lowering = 0; initialLowering = 0; maxE = 0; coef[g] = 0;
            for (int E = g; E <= 40; E++)
            {
                BigInteger two = BigInteger.One << E;
                if (!(4 * two > BigInteger.Pow(3, g + 1))) continue;
                if (!(3 * two * BigInteger.Pow(3, g) <= 4 * BigInteger.Pow(10, g))) continue;
                Rec(g, E, 0, E);
            }
            allTried += tried; tl += local; ti += initial; tw += lowering;
            BigInteger p = BigInteger.Pow(3, g), gcd = BigInteger.GreatestCommonDivisor(coef[g], p);
            sb.Append("g=" + g + " words " + tried + " local " + local + " initial " + initial + " lowering " + lowering + " initialAndLowering " + initialLowering + " maxE " + maxE + " positiveSum " + (coef[g] / gcd) + "/" + (p / gcd) + "\n");
        }
        return sb.ToString() + "total words " + allTried + " local " + tl + " initial " + ti + " lowering " + tw;
    }
}
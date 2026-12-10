// Breadth root K147-K159: two-edge inverse contraction (alpha, beta, moment) and bounded census at thresholds 3,7,...,1023.
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

public static class Breadth147
{
    struct Fr { public BigInteger n, d; public Fr(BigInteger a, BigInteger b) { BigInteger g = BigInteger.GreatestCommonDivisor(a, b); if (b.Sign < 0) { a = -a; b = -b; } n = a / g; d = b / g; } 
        public static Fr operator +(Fr x, Fr y) { return new Fr(x.n * y.d + y.n * x.d, x.d * y.d); }
        public static Fr operator *(Fr x, Fr y) { return new Fr(x.n * y.n, x.d * y.d); } }
    static int Modp(BigInteger a, int m) { return (int)(((a % m) + m) % m); }
    public static string Run()
    {
        StringBuilder sb = new StringBuilder();
        // r(v) for v mod 9 units
        Fr[] r = new Fr[9]; int[] units = { 1, 2, 4, 5, 7, 8 };
        foreach (int v in units)
        {
            Fr s = new Fr(0, 1);
            for (int e = 1; e <= 6; e++) { int t = (int)(((BigInteger.Pow(2, e) * v) % 9)); if (t % 3 == 1 && t != 1) s = s + new Fr(3, BigInteger.Pow(2, e + 1)); }
            s = s * new Fr(64, 63); r[v] = s;
        }
        sb.Append("r(1,2,4,5,7,8) = "); foreach (int v in units) sb.Append(r[v].n + "/" + r[v].d + " "); 
        // R(v) for v mod 27 units
        Fr best = new Fr(0, 1); int bv = -1; Fr[] R = new Fr[27];
        for (int v = 1; v < 27; v++)
        {
            if (v % 3 == 0) continue;
            Fr s = new Fr(0, 1);
            for (int e = 1; e <= 18; e++)
            {
                int t27 = (int)((BigInteger.Pow(2, e) * v) % 27); if (t27 % 3 != 1) continue; int t9 = t27 % 9; if (t9 == 1) continue;
                int x9 = ((t27 - 1) / 3) % 9; if (x9 % 3 == 0) continue;
                s = s + new Fr(3, BigInteger.Pow(2, e + 1)) * r[x9];
            }
            s = s * new Fr(BigInteger.Pow(2, 18), BigInteger.Pow(2, 18) - 1); R[v] = s;
            if (s.n * best.d > best.n * s.d) { best = s; bv = v; }
        }
        Fr alpha = new Fr(20, 21);
        sb.Append("\nbeta = " + best.n + "/" + best.d + " at v=" + bv + "; beta/alpha^2 = " + (new Fr(best.n * 441, best.d * 400)).n + "/" + (new Fr(best.n * 441, best.d * 400)).d);
        Fr mom = new Fr((1 * alpha.d + alpha.n) * best.d, alpha.d * (best.d - best.n));
        sb.Append("\nmoment (1+alpha)/(1-beta) = " + mom.n + "/" + mom.d + " = " + ((double)mom.n / (double)mom.d).ToString("F5"));
        // census: thresholds n = 3,7,...,1023
        long incid = 0, initial = 0; HashSet<string> words = new HashSet<string>(); long[] cyl = new long[7];
        for (int n = 3; n <= 1023; n += 4)
        {
            long H = (4L * n - 2) / 3; HashSet<long> leastForWord = new HashSet<long>();
            for (long u = n; u <= H; u++)
            {
                if ((u & 1) == 0) continue;
                // cylinder counts: first k outputs above H
                long x = u; bool ok = true;
                for (int k = 1; k <= 6 && ok; k++) { long y = 3 * x + 1; while ((y & 1) == 0) y >>= 1; x = y; if (x > H) cyl[k]++; else ok = false; }
                // genuine return within 40 transitions
                x = u; string w = ""; int g = 0;
                while (g < 40)
                {
                    long y = 3 * x + 1; int e = 0; while ((y & 1) == 0) { y >>= 1; e++; } g++; w += (char)('0' + e); x = y;
                    if (x >= n && x <= H) { if (g >= 1) { incid++; words.Add(w); if (u == n) initial++; } break; }
                    if (x < n) break;
                }
            }
        }
        sb.Append("\nreturn incidences (g<=40, any g>=1) " + incid + " distinct words " + words.Count + " u=n returns " + initial);
        sb.Append("\ncylinder incidences k=1..6: " + cyl[1] + " " + cyl[2] + " " + cyl[3] + " " + cyl[4] + " " + cyl[5] + " " + cyl[6]);
        return sb.ToString();
    }
}
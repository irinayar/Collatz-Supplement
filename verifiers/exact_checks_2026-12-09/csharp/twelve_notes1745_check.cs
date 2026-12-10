// Checks of the notes of 2026-12-06 17:32-17:55: (A) two-sided correction identity; (B) the midpoint-set example 119 -> 179 -> 269 -> 101 and the empty cases;
// (C) the residual-capacity chart and the integer threshold; (D) the symbolic refinement of a progression of odd states (exact exponent a).
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

public static class Notes1745
{
    static Random rnd = new Random(1745);
    static int V2(BigInteger y) { int v = 0; while (y.IsEven) { y >>= 1; v++; } return v; }
    public static string Run()
    {
        StringBuilder sb = new StringBuilder();
        // (A) (1+P)(1+R) = 1+E, P = C_h/(3^h w), R = D/(3^(b-h) v_h), E = 2^A q/(3^b w) - 1
        long okA = 0, badA = 0;
        for (int it = 0; it < 100000; it++)
        {
            BigInteger w = 2 * rnd.Next(1, 1000000) + 1; int b = 2 + rnd.Next(25); BigInteger[] v = new BigInteger[b + 1]; int[] A = new int[b + 1]; v[0] = w;
            for (int i = 0; i < b; i++) { BigInteger y = 3 * v[i] + 1; int a = V2(y); v[i + 1] = y >> a; A[i + 1] = A[i] + a; }
            int h = 1 + rnd.Next(b - 1);
            BigInteger Ch = (BigInteger.One << A[h]) * v[h] - BigInteger.Pow(3, h) * w;
            BigInteger Dd = (BigInteger.One << (A[b] - A[h])) * v[b] - BigInteger.Pow(3, b - h) * v[h];
            BigInteger lhsN = (BigInteger.Pow(3, h) * w + Ch) * (BigInteger.Pow(3, b - h) * v[h] + Dd);                 // (1+P)(1+R) times 3^h w 3^(b-h) v_h
            BigInteger rhsN = (BigInteger.One << A[b]) * v[b] * v[h];                                                    // (1+E) times the same
            if (lhsN == rhsN && Ch.Sign >= 0 && Dd.Sign >= 0) okA++; else badA++;
        }
        sb.Append("(A) two-sided identity: " + okA + " random paths exact, " + badA + " failures (also C_h>=0, D>=0)\n");
        // (B) returns of length 3 from [101,120] to [101,120], all states >= 101, odd starts coprime to 6
        sb.Append("(B) returns r=3, L=101, U=120: ");
        int found = 0;
        for (int s = 101; s <= 120; s++)
        {
            if (s % 2 == 0 || s % 3 == 0) continue;
            long x = s; long[] st = new long[4]; int[] ex = new int[3]; st[0] = x; bool ok = true;
            for (int i = 0; i < 3; i++) { long y = 3 * x + 1; int a = 0; while ((y & 1) == 0) { y >>= 1; a++; } ex[i] = a; x = y; st[i + 1] = x; if (x < 101) ok = false; }
            if (ok && st[3] >= 101 && st[3] <= 120) { found++; sb.Append(st[0] + "->" + st[1] + "->" + st[2] + "->" + st[3] + " exps (" + ex[0] + "," + ex[1] + "," + ex[2] + ")  "); }
        }
        sb.Append("[" + found + " return(s)]\n");
        // returns with L=101, U=105 for r = 5 and 22 (and every r up to 22): odd starts 101, 103
        sb.Append("(B) L=101, U=105: returns into [101,105] with all states >= 101, lengths 1..22 from the starts 101 and 103: ");
        int cnt = 0;
        foreach (int s in new int[] { 101, 103 })
        {
            long x = s; bool ok = true;
            for (int r = 1; r <= 22 && ok; r++) { long y = 3 * x + 1; while ((y & 1) == 0) y >>= 1; x = y; if (x < 101) { ok = false; break; } if (x <= 105) { cnt++; sb.Append("start " + s + " at length " + r + " "); } }
        }
        sb.Append("[" + cnt + " return(s)]\n");
        // CRT numbers of the example: prefix c=1, A=1, j=1 (mod 3); suffix exponents (1,3): c=5, B=4, q=2 (mod 2^5)
        int mA = 0; for (int m = 0; m < 3; m++) if ((2 * m) % 3 == 1) mA = m;                       // 2^A m = c mod 3^j
        int mB = 0; for (int m = 0; m < 32; m++) if ((9 * m + 5) % 32 == 16 % 32 && true) { }
        for (int m = 0; m < 32; m++) { BigInteger val = 9 * m + 5; if (val % 32 == 16) mB = m; }  // 3^q m + c = 2^B mod 2^(B+1)
        int crt = -1; for (int m = 0; m < 96; m++) if (m % 3 == mA && m % 32 == mB) crt = m;
        sb.Append("(B) midpoint classes: m = " + mA + " mod 3, m = " + mB + " mod 32, CRT m = " + crt + " mod 96; endpoint prefix interval [" + ((3 * 101 + 1) / 2.0) + ", " + ((3 * 120 + 1) / 2.0) + "]; 179 mod 96 = " + (179 % 96) + "\n");
        // (C) capacity chart for L=101, K=22, and the integer test
        double D = 35 * Math.Log(2) - 22 * Math.Log(3) + Math.Log(101.0 / 105.0);
        sb.Append("(C) D = " + D.ToString("F18", System.Globalization.CultureInfo.InvariantCulture) + " (note: 0.051841135583404856)\n");
        string chart = ""; string pass = ""; bool monotone = true; int firstPass = -1;
        for (int m = 0; m <= 20; m++)
        {
            List<long> bs = new List<long>(); long c = 101; int skipped = 0;
            while (bs.Count < 22) { if (c % 2 == 1 && c % 3 != 0) { if (skipped < m) skipped++; else bs.Add(c); } c++; }
            double cap = 0; BigInteger P1 = 1, P2 = 1; foreach (long bb in bs) { cap += Math.Log(1.0 + 1.0 / (3.0 * bb)); P1 *= 3 * bb; P2 *= 3 * bb + 1; }
            bool excl = (BigInteger.Pow(2, 35) * 101 * P1) > (BigInteger.Pow(3, 22) * 105 * P2);
            if (excl && firstPass < 0) firstPass = m; if (!excl && firstPass >= 0) monotone = false;
            if (m == 0 || m == 3 || m == 4 || m == 20) chart += "m=" + m + ": " + cap.ToString("F15", System.Globalization.CultureInfo.InvariantCulture) + " excluded=" + excl + "; ";
            if (excl != (cap < D)) monotone = false;
        }
        sb.Append("(C) capacities " + chart + "\n(C) integer test 2^35*101*prod(3b) > 3^22*105*prod(3b+1) first true at m = " + firstPass + ", stays true: " + monotone + ", agrees with capacity < D in all 21 rows: " + monotone + "\n");
        // (D) symbolic refinement: x = b + d t odd for all t (b odd, d even); exponent exactly a  iff  3 d t = 2^a - 3 b - 1 (mod 2^(a+1))
        long tests = 0, bad = 0;
        for (int it = 0; it < 20000; it++)
        {
            long bb = 2 * rnd.Next(0, 200) + 1; long d = 2 * rnd.Next(1, 100) * (rnd.Next(4) == 0 ? 4 : 1); int a = 1 + rnd.Next(6);
            long mod = 1L << (a + 1); long g = 1; { long gg = 3 * d; long q = mod; while (q != 0) { long r = gg % q; gg = q; q = r; } g = gg; }
            long rhs = (((1L << a) - 3 * bb - 1) % mod + mod) % mod; long span = 4 * mod; List<long> real = new List<long>();
            for (long t = 0; t < span; t++) { long y = 3 * (bb + d * t) + 1; int vv = 0; while ((y & 1) == 0) { y >>= 1; vv++; } if (vv == a) real.Add(t); }
            tests++;
            if (rhs % g != 0) { if (real.Count != 0) bad++; continue; }
            long M = mod / g; long t0 = -1; for (long t = 0; t < M; t++) if (((3 * d % mod) * t) % mod == rhs) { t0 = t; break; }
            if (t0 < 0) { bad++; continue; }
            // all solutions are t0 mod M, and the next state is linear in s with coefficient 6 d / g
            List<long> pred = new List<long>(); for (long t = t0; t < span; t += M) pred.Add(t);
            if (pred.Count != real.Count) { bad++; continue; }
            for (int i = 0; i < pred.Count; i++) { if (pred[i] != real[i]) { bad++; break; } }
            long s0 = (3 * (bb + d * t0) + 1) >> a; long coef = 6 * d / g; if (pred.Count > 1) { long s1 = (3 * (bb + d * pred[1]) + 1) >> a; if (s1 - s0 != coef) bad++; }
        }
        sb.Append("(D) symbolic refinement: " + tests + " random progressions, deviations " + bad + "\n");
        return sb.ToString();
    }
    public static void Main() { Console.WriteLine(Run()); }
}

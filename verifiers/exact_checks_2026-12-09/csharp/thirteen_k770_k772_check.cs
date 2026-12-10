// Checks for K770-K772 (ChatGPT, 2026-12-07).
using System;
using System.Numerics;

public static class Check
{
    static BigInteger Mod(BigInteger a, BigInteger m) { BigInteger r = BigInteger.Remainder(a, m); return r.Sign < 0 ? r + m : r; }
    static BigInteger Inv(BigInteger a, BigInteger m) { return BigInteger.ModPow(Mod(a, m), (m / 2) - 1, m); } // m = 2^k, k>=3: a^(2^(k-1)-1)
    static int V2(BigInteger z) { if (z.IsZero) return 999; int h = 0; while (z.IsEven) { z /= 2; h++; } return h; }
    // corrections and u_r (as exact fractions rho/2^r) for X_r = M(3/2)^r
    static void Seq(BigInteger M, int R, out BigInteger[] K, out BigInteger[] rho, out int[] e)
    {
        K = new BigInteger[R + 2]; rho = new BigInteger[R + 2]; e = new int[R + 1]; BigInteger p3 = 1, p2 = 1;
        for (int r = 0; r <= R + 1; r++) { BigInteger num = M * p3; K[r] = BigInteger.Divide(num, p2) + 1; rho[r] = K[r] * p2 - num; p3 *= 3; p2 *= 2; }
        for (int r = 0; r <= R; r++) e[r] = (int)(2 * K[r + 1] - 3 * K[r]);
    }
    public static void Main()
    {
        // K770: direct switches between runs of 0 and -1 (lengths L, J >= 1): annulus and binary congruence; -1 run length formula.
        int R = 300; long sw = 0, badAnn = 0, badCong = 0, runsM1 = 0, badM1 = 0; double minLog = 0; string wpos = "";
        for (int M = 1; M <= 2000; M++)
        {
            BigInteger[] K, rho; int[] e; Seq(M, R, out K, out rho, out e); int t = V2(M);
            for (int r = t + 1; r <= R; r++)
            {
                // nearest-integer distance of X_r: min(rho, 2^r - rho)/2^r ; record min of log(dist)/r for r>=40
                if (r >= 40) { BigInteger p2 = BigInteger.Pow(2, r); BigInteger d = BigInteger.Min(rho[r], p2 - rho[r]); double v = (BigInteger.Log(d) - r * Math.Log(2)) / r; if (v < minLog) { minLog = v; wpos = "M=" + M + " r=" + r; } }
                if (r == 0 || e[r] == e[r - 1]) continue;
                int L = 0; while (r + L <= R && e[r + L] == e[r]) L++; int s = r + L; if (s > R - 40) continue;
                int J = 0; while (s + J <= R && e[s + J] == e[s]) J++;
                int ev = e[r], fv = e[s];
                if (ev == -1) { runsM1++; double u = (double)rho[r] / Math.Pow(2, r); int Lf = Math.Min(V2(K[r] - 1), (int)Math.Ceiling(Math.Log(1 / (1 - u)) / Math.Log(1.5)) - 1); if (r < 900 && Lf != L) badM1++; }
                if (!((ev == 0 && fv == -1) || (ev == -1 && fv == 0)) || J < 1) continue; sw++;
                // |u_r + e| as a fraction (rho + e 2^r)/2^r ; check (2/3)^L (1-(2/3)^J) <= |u_r+e| < (2/3)^L exactly
                BigInteger num = BigInteger.Abs(rho[r] + ev * BigInteger.Pow(2, r)), den = BigInteger.Pow(2, r);
                BigInteger p3L = BigInteger.Pow(3, L), p2L = BigInteger.Pow(2, L), p3J = BigInteger.Pow(3, J), p2J = BigInteger.Pow(2, J);
                bool upper = num * p3L < p2L * den; bool lower = num * p3L * p3J >= p2L * den * (p3J - p2J);
                if (!upper || !lower) badAnn++;
                BigInteger lhs = p3L * (K[r] + ev) / p2L; if (Mod(lhs - (ev - fv), p2J) != 0) badCong++;
            }
        }
        Console.WriteLine("K770: switches 0<->-1 " + sw + ", annulus failures " + badAnn + ", congruence failures " + badCong + "; -1 runs " + runsM1 + ", formula failures " + badM1 + "; min log(||X_r||)/r (r>=40) = " + minLog.ToString("F4") + " at " + wpos);

        // K771: M with 3^n M = -1 mod 2^(2n) gives a zero run of length >= n starting at r = n.
        string s771 = ""; bool ok771 = true;
        for (int n = 3; n <= 16; n++)
        {
            BigInteger Q = BigInteger.Pow(2, 2 * n); BigInteger M = Mod(-Inv(BigInteger.Pow(3, n), Q), Q);
            BigInteger[] K, rho; int[] e; Seq(M, 3 * n, out K, out rho, out e); int L = 0; while (n + L <= 3 * n && e[n + L] == 0) L++;
            if (L < n || M.IsEven) ok771 = false; if (n <= 6) s771 += "n=" + n + ": M=" + M + ", run " + L + "; ";
        }
        Console.WriteLine("K771: " + s771 + (ok771 ? "all n<=16 give a run >= n" : "FAILURE"));
        // two-run construction 0 (length L) then -1 (length J): a in [2^r(2/3)^L(1-(2/3)^J), 2^r(2/3)^L), 3^r M + a = 2^(r+L) 3^-L mod 2^(r+L+J)
        int good = 0, tried = 0;
        for (int L = 2; L <= 8; L++) for (int J = 2; J <= 8; J++)
            {
                int r = L + J + 4; BigInteger p2r = BigInteger.Pow(2, r); double lo = Math.Pow(2, r) * Math.Pow(2.0 / 3, L) * (1 - Math.Pow(2.0 / 3, J)), hi = Math.Pow(2, r) * Math.Pow(2.0 / 3, L);
                BigInteger a = (BigInteger)Math.Floor((lo + hi) / 2); BigInteger Q = BigInteger.Pow(2, r + L + J);
                BigInteger target = Mod(BigInteger.Pow(2, r + L) * Inv(BigInteger.Pow(3, L), Q) - a, Q); BigInteger M = Mod(target * Inv(BigInteger.Pow(3, r), Q), Q); if (M.IsZero) M = Q;
                BigInteger[] K, rho; int[] e; Seq(M, r + L + J + 2, out K, out rho, out e); tried++;
                int l0 = 0; while (e[r + l0] == 0) l0++; int l1 = 0; while (e[r + l0 + l1] == -1) l1++;
                if (l0 == L && l1 >= J) good++;
            }
        Console.WriteLine("K771: two-run constructions realised " + good + " of " + tried);

        // K772: legal prefix F(z)=(3z+1)/2 (word (1)), target v=7,u=1,P=61; find z with the target and a zero run of length L at r=L+2.
        string s772 = "";
        for (int L = 3; L <= 9; L += 3)
        {
            int r = L + 2; BigInteger Q = BigInteger.Pow(2, r + L); BigInteger found = -1;
            for (BigInteger z = 1; z < 4000000 && found < 0; z += 4)            // z = 1 mod 4: (3z+1)/2 odd
            {
                BigInteger x = (3 * z + 1) / 2; if (Mod(7 * x + 1, 61) != 0) continue; BigInteger M = (7 * x + 1) / 61;
                BigInteger[] K, rho; int[] e; Seq(M, r + L + 1, out K, out rho, out e); int l = 0; while (r + l <= r + L && e[r + l] == 0) l++;
                if (l >= L) found = z;
            }
            s772 += "L=" + L + ": least z = " + found + "; ";
        }
        Console.WriteLine("K772: " + s772);
    }
}

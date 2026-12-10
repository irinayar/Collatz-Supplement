// Explicit strict witness at centres (6,6,7), radius 1/32, in z = 128t+95, x = 162t+121, y = 486t+364:
// eligible hit, exact full norms P_p(d) = sup_j ||d/p^(j^2)||, and the refined recurrence counts
// L_Q(T) = ceil((floor(T/Q)+1) prod delta_p^max(K_p-J_p,0)).
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

public static class Witness132
{
    public struct Frac
    {
        public BigInteger N, D;
        public Frac(BigInteger n, BigInteger d) { if (d < 0) { n = -n; d = -d; } BigInteger g = BigInteger.GreatestCommonDivisor(BigInteger.Abs(n), d); if (g.IsZero) g = 1; N = n / g; D = d / g; }
        public static Frac Sub(Frac a, Frac b) { return new Frac(a.N * b.D - b.N * a.D, a.D * b.D); }
        public static bool Less(Frac a, Frac b) { return a.N * b.D < b.N * a.D; }
        public override string ToString() { return N + "/" + D; }
    }
    static BigInteger Pw(int p, int e) { return BigInteger.Pow(p, e); }
    public static Frac Norm(BigInteger d, int p, out int level, StringBuilder trace)
    {
        d = BigInteger.Abs(d); Frac best = new Frac(0, 1); level = 0;
        for (int j = 1; ; j++)
        {
            BigInteger m = Pw(p, j * j), r = d % m; if (r > m - r) r = m - r;
            Frac v = new Frac(r, m); if (Frac.Less(best, v)) { best = v; level = j; }
            if (trace != null) trace.Append("(" + j + "," + (((double)((r * 10000000) / m)) / 10000000).ToString("0.#######") + ")");
            if (m > 2 * d) return best; // later terms are d/p^(j^2), decreasing
        }
    }
    public static string Hit(BigInteger t)
    {
        BigInteger z = 128 * t + 95, x = 162 * t + 121, y = 486 * t + 364, v = z; StringBuilder sb = new StringBuilder("z=" + z + " x=" + x + " y=" + y + "\nparities of z..T^6: ");
        bool atLeast = true; int firstHit = 0;
        for (int i = 1; i <= 6; i++) { v = v.IsEven ? v / 2 : (3 * v + 1) / 2; sb.Append(v.IsEven ? "e" : "o"); if (v < x) atLeast = false; if (i == 5) sb.Append("[mod3=" + (v % 3) + "]"); if (v == 3 * x + 1 && firstHit == 0) firstHit = i; }
        sb.Append("; T^6=y " + (v == y) + "; y=3x+1 " + (y == 3 * x + 1) + "; first step equal to 3x+1: " + firstHit + "; z<x<(3z+1)/2 " + (z < x && 2 * x < 3 * z + 1) + "; states>=x " + atLeast + "; t mod 103680 = " + (t % 103680));
        return sb.ToString();
    }
    // K_p, J_p and the ceiling count
    public static BigInteger Count(BigInteger T, BigInteger Q, bool reduce, int[] primes, BigInteger[] a, Frac[] delta, int[] K)
    {
        BigInteger num = T / Q + 1, den = 1;
        for (int i = 0; i < primes.Length; i++)
        {
            int p = primes[i], k = 0;
            while (Pw(p, (k + 1) * (k + 1)) * delta[i].N <= a[i] * T * delta[i].D) k++;
            int J = 0;
            if (reduce) { BigInteger m = a[i] * Q; int vp = 0; while ((m % p).IsZero) { m /= p; vp++; } while ((J + 1) * (J + 1) <= vp) J++; }
            int e = Math.Max(k - J, 0); if (K != null) K[i] = k;
            num *= BigInteger.Pow(delta[i].N, e); den *= BigInteger.Pow(delta[i].D, e);
        }
        return (num + den - 1) / den;
    }
    public static int FirstPower(BigInteger Q, bool reduce, int[] primes, BigInteger[] a, Frac[] delta, int max)
    {
        for (int e = 0; e <= max; e++) if (Count(BigInteger.One << e, Q, reduce, primes, a, delta, null) >= 2) return e;
        return -1;
    }
    static string Lg(BigInteger v) { return BigInteger.Log(v, 2).ToString("F3"); }
    public static string Report(string label, BigInteger Q, int[] primes, BigInteger[] a, Frac[] delta, int[] tops)
    {
        StringBuilder sb = new StringBuilder(label + ": first power refined 2^" + FirstPower(Q, true, primes, a, delta, 700) + ", unreduced 2^" + FirstPower(1, false, primes, a, delta, 700));
        foreach (int e in tops)
        {
            int[] K = new int[3]; BigInteger T = BigInteger.One << e;
            BigInteger r = Count(T, Q, true, primes, a, delta, K), u = Count(T, 1, false, primes, a, delta, null);
            sb.Append("\n  T=2^" + e + " K=(" + K[0] + "," + K[1] + "," + K[2] + ") refined " + (r < 1000000 ? r.ToString() : "2^" + Lg(r)) + ", unreduced " + (u < 1000000 ? u.ToString() : "2^" + Lg(u)));
        }
        return sb.ToString();
    }
}

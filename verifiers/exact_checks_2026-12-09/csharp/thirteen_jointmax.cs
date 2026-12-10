// Check of ChatGPT's joint-admissible-maximum finite tests (2026-12-07 11:40): odd map F(x)=(3x+1)/2^{v2(3x+1)}, from z until the first
// strict descent below z (terminal value included) or a repetition. Exact rationals: maxima of x_k/z, d_k=3^k/2^{A_k}, r_k=(x_k/z)/d_k;
// prints the odd steps, the joint maximum of x_k/z and the ratio (max d)(max r)/(max x/z).
// Also checks the block lemma L(F(x)) = p L(x)/2^A, L = (p-2^A)x + b, on random blocks, and the repetition bound mA <= v2(L(x)) - 1.
using System;
using System.Numerics;
using System.Collections.Generic;

public static class JointMax
{
    struct Q { public BigInteger N, D; public Q(BigInteger n, BigInteger d) { BigInteger g = BigInteger.GreatestCommonDivisor(n, d); N = n / g; D = d / g; } public static bool Gt(Q a, Q b) { return a.N * b.D > b.N * a.D; } public override string ToString() { return N + "/" + D; } public double V() { return Math.Exp(BigInteger.Log(N) - BigInteger.Log(D)); } }
    public static void Main()
    {
        foreach (long z in new long[] { 27, 63, 327, 927 })
        {
            BigInteger x = z; int k = 0, A = 0; var seen = new HashSet<BigInteger>();
            Q mx = new Q(1, 1), md = new Q(1, 1), mr = new Q(1, 1);
            while (x >= z && !seen.Contains(x))
            {
                seen.Add(x); BigInteger y = 3 * x + 1; int a = 0; while (y.IsEven) { y /= 2; a++; } x = y; k++; A += a;
                Q xr = new Q(x, z), d = new Q(BigInteger.Pow(3, k), BigInteger.Pow(2, A)), r = new Q(x * BigInteger.Pow(2, A), z * BigInteger.Pow(3, k));
                if (Q.Gt(xr, mx)) mx = xr; if (Q.Gt(d, md)) md = d; if (Q.Gt(r, mr)) mr = r;
            }
            Console.WriteLine("z=" + z + ": odd steps " + k + ", joint max x/z = " + mx + ", (max d)(max r)/(max x/z) = " + (md.V() * mr.V() / mx.V()).ToString("F9"));
        }
        // block lemma on all odd words with r ones and A halvings: F(x) = (3^r x + b)/2^A along the word, for x in the word's class
        var rnd = new Random(7); int ok = 0, bad = 0, repOk = 0;
        for (int t = 0; t < 20000; t++)
        {
            BigInteger x = 2 * rnd.Next(1, 1000000) + 1; // odd
            // one accelerated block of r odd steps taken from x itself
            int r = rnd.Next(1, 5); BigInteger y = x, b = 0, p = 1; int Asum = 0; bool good = true;
            for (int i = 0; i < r; i++) { if (y.IsEven) { good = false; break; } y = 3 * y + 1; b = 3 * b + BigInteger.Pow(2, Asum); p *= 3; int a = 0; while (y.IsEven) { y /= 2; a++; } Asum += a; }
            if (!good) continue;
            // now y = (p x + b)/2^Asum
            if ((p * x + b) != y * BigInteger.Pow(2, Asum)) { bad++; continue; }
            if (p <= BigInteger.Pow(2, Asum)) continue; // lemma needs p > 2^A
            BigInteger Lx = (p - BigInteger.Pow(2, Asum)) * x + b, Ly = (p - BigInteger.Pow(2, Asum)) * y + b;
            if (Ly * BigInteger.Pow(2, Asum) == p * Lx) ok++; else bad++;
            if (!y.IsEven) { int v = 0; BigInteger L2 = Lx; while (L2.IsEven && L2 != 0) { L2 /= 2; v++; } if (Asum <= v - 1) repOk++; else bad++; }
        }
        Console.WriteLine("block lemma L(F(x)) = p L(x)/2^A: " + ok + " cases hold, " + bad + " failures; one-repetition bound A <= v2(L(x))-1 at odd endpoints: " + repOk + " hold");
    }
}

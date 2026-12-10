// Check of ChatGPT's minimum-cylinder-representative result (2026-12-07): for an odd valuation word W (odd map, valuations a_1..a_n, A = sum),
// mu = least odd source with exactly that word (residue mod Q = 2^{A+1}); endpoint y = (3^n mu + b)/2^A.
// (1) y is the unique odd integer in (b/2^A, b/2^A + 2*3^n) with 2^A y = b mod 3^n; (2) extending by a gives mu' = mu + Q d with
// d = (3p)^{-1} (2^a - 3y - 1)/2 mod 2^a; (3) for a repeated word (p > q), m repeats force mu >= (2^{mA+1} - b)/(p - q).
using System;
using System.Numerics;

public static class MinCyl
{
    static BigInteger Mu(int[] w, out BigInteger y, out BigInteger b, out int A)
    {
        A = 0; foreach (int a in w) A += a; BigInteger Q = BigInteger.Pow(2, A + 1);
        // search the least odd mu < Q with exactly this valuation word (brute force; small A only)
        for (BigInteger m = 1; m < Q; m += 2)
        {
            BigInteger x = m; bool ok = true; for (int i = 0; i < w.Length && ok; i++) { BigInteger t = 3 * x + 1; int v = 0; while (t.IsEven) { t /= 2; v++; } if (v != w[i]) ok = false; x = t; }
            if (ok) { y = x; b = y * BigInteger.Pow(2, A) - BigInteger.Pow(3, w.Length) * m; return m; }
        }
        y = 0; b = 0; return -1;
    }
    public static void Main()
    {
        var rnd = new Random(11); int ok1 = 0, bad1 = 0, ok2 = 0, bad2 = 0;
        for (int t = 0; t < 400; t++)
        {
            int n = rnd.Next(1, 5); int[] w = new int[n]; for (int i = 0; i < n; i++) w[i] = rnd.Next(1, 4);
            BigInteger y, b; int A; BigInteger mu = Mu(w, out y, out b, out A); if (mu < 0) { bad1++; continue; }
            BigInteger p = BigInteger.Pow(3, n), lo = b, two = BigInteger.Pow(2, A);
            // (1): count odd y' in (b/2^A, b/2^A + 2p) with 2^A y' = b mod p
            int cnt = 0; BigInteger found = -1; BigInteger start = BigInteger.Divide(b, two) + 1; for (BigInteger yy = start; yy * two < b + 2 * p * two; yy++) { if (yy.IsEven) continue; if (((two * yy - b) % p + p) % p == 0) { cnt++; found = yy; } }
            if (cnt == 1 && found == y) ok1++; else bad1++;
            // (2): extension by a
            int ae = rnd.Next(1, 4); int[] w2 = new int[n + 1]; Array.Copy(w, w2, n); w2[n] = ae; BigInteger y2, b2; int A2; BigInteger mu2 = Mu(w2, out y2, out b2, out A2);
            BigInteger M = BigInteger.Pow(2, ae); BigInteger inv = 0; BigInteger tp = (3 * p) % M; for (BigInteger z = 1; z < M; z += 2) if ((tp * z) % M == 1) { inv = z; break; }
            BigInteger rhs = ((BigInteger.Pow(2, ae) - 3 * y - 1) / 2 % M + M) % M; BigInteger d = (inv * rhs) % M; if (M == 1) d = 0;
            BigInteger Q = BigInteger.Pow(2, A + 1); if (mu2 == mu + Q * d) ok2++; else bad2++;
        }
        Console.WriteLine("endpoint characterization: " + ok1 + " hold, " + bad1 + " fail; digit formula: " + ok2 + " hold, " + bad2 + " fail");
        // (3) repetition bound for the expanding word (1): p=3, q=2, b=1; m repeats: least odd source mu with valuations 1^m is 2^{m+1}-1
        for (int m = 1; m <= 12; m++) { BigInteger bound = (BigInteger.Pow(2, m + 1) - 1) / 1; int[] w = new int[m]; for (int i = 0; i < m; i++) w[i] = 1; BigInteger y, b; int A; BigInteger mu = Mu(w, out y, out b, out A); if (mu < bound) Console.WriteLine("repetition bound fails at m=" + m); }
        Console.WriteLine("repetition bound for the word (1): checked m = 1..12 (least source 2^{m+1}-1)");
    }
}

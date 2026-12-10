// K778 checks (current article): hockey-stick count of expanding words, compulsory length, the 9^D form, and the example N=2^40.
using System;
using System.Numerics;

public static class Min778
{
    static BigInteger Binom(int n, int k) { if (k < 0 || k > n) return 0; BigInteger r = 1; for (int i = 1; i <= k; i++) r = r * (n - k + i) / i; return r; }
    public static void Main()
    {
        double alpha = Math.Log(3, 2); int bad = 0;
        // number of positive valuation words of length d with sum B <= L_d = ceil(alpha d)-1, by enumeration vs binom(L_d, d)
        for (int d = 1; d <= 12; d++)
        {
            int L = (int)Math.Ceiling(alpha * d) - 1; BigInteger cnt = 0;
            // count compositions of B into d parts for B=d..L: binom(B-1,d-1); also brute force for d<=8
            for (int B = d; B <= L; B++) cnt += Binom(B - 1, d - 1);
            if (cnt != Binom(L, d)) bad++;
            if (d <= 8)
            {
                long brute = 0; int[] a = new int[d]; for (int i = 0; i < d; i++) a[i] = 1;
                while (true) { int s = 0; foreach (int x in a) s += x; if (s <= L) brute++; int k = 0; while (k < d) { a[k]++; if (a[k] <= L) break; a[k] = 1; k++; } if (k == d) break; }
                if (brute != (long)Binom(L, d)) bad++;
            }
        }
        Console.WriteLine("hockey-stick / enumeration failures: " + bad);
        // expanding words: check 3^d > 2^B exactly iff B <= L_d
        int bad2 = 0; for (int d = 1; d <= 60; d++) for (int B = d; B <= 2 * d; B++) { bool exp = BigInteger.Pow(3, d) > BigInteger.Pow(2, B); bool le = B <= (int)Math.Ceiling(alpha * d) - 1; if (exp != le) bad2++; }
        Console.WriteLine("expansion <=> B <= ceil(alpha d)-1 failures (d<=60): " + bad2);
        // example: C=1, N=2^40
        int D = (int)Math.Floor(40 / (4 * alpha)); int T = (int)Math.Floor(2 * alpha * D);
        Console.WriteLine("example N=2^40: D=" + D + " T=" + T + " 2^T=" + (1L << T) + " 9^D=" + BigInteger.Pow(9, D));
    }
}

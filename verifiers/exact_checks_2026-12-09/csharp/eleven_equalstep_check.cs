// Open classes n = r + 2^k v: has ANY member a smaller m with T^j(m) = T^j(n), j <= k (same number of steps)?
// Fix v = v0 mod 3^h, h = j - a (a = odd letters). Then y = T^j(n) is fixed mod 3^j, so the set of inverse
// words of length j is the same for all members. A word with b odd letters spoils the claim if b > a (its
// origin grows more slowly than n), or if b <= a and its origin at v0 is below n0 (the difference never
// shrinks). Also a direct control over the first members of each class.
using System;
using System.Collections.Generic;

public static class EqualStepAll
{
    static long n0; static int a; static long words, bad;
    static void Back(long y, int left, int odds)
    {
        if (left == 0) { words++; if (odds > a || y < n0) bad++; return; }
        Back(2 * y, left - 1, odds);
        if (y % 3 == 2) Back((2 * y - 1) / 3, left - 1, odds + 1);
    }
    static bool Smaller(long y, int left, long n)
    {
        if (left == 0) return y < n;
        if (Smaller(2 * y, left - 1, n)) return true;
        return y % 3 == 2 && Smaller((2 * y - 1) / 3, left - 1, n);
    }
    public static string Run(long[][] boxes, int members)
    {
        long cases = 0, memberTests = 0, memberHits = 0; words = 0; bad = 0;
        foreach (long[] box in boxes)
        {
            long r = box[0], mod = box[1]; int k = 0; while ((1L << k) < mod) k++;
            for (int j = 1; j <= k; j++)
            {
                long x = r; int odd = 0;
                for (int i = 0; i < j; i++) { if ((x & 1) == 1) { x = (3 * x + 1) >> 1; odd++; } else x >>= 1; }
                long p3 = 1; for (int i = 0; i < j - odd; i++) p3 *= 3;
                for (long v = 0; v < p3; v++)
                {
                    long n = r + mod * v, y = n;
                    for (int i = 0; i < j; i++) y = (y & 1) == 1 ? (3 * y + 1) >> 1 : y >> 1;
                    cases++; n0 = n; a = odd; Back(y, j, 0);
                }
            }
            for (long v = 0; v < members; v++)
            {
                long n = r + mod * v, y = n; memberTests++;
                for (int j = 1; j <= k; j++)
                {
                    y = (y & 1) == 1 ? (3 * y + 1) >> 1 : y >> 1;
                    if (Smaller(y, j, n)) { memberHits++; break; }
                }
            }
        }
        return "boxes " + boxes.Length + "; residue cases " + cases + ", inverse words " + words + ", spoiling " + bad + "; members " + memberTests + " with a smaller equal-step partner " + memberHits;
    }
}

// First audit of the assessment of Hamdous "Structural Approach" and Kronholm-Schmidt 2019 (2026-12-07): independent recomputation.
// (1) Odd C0 in (1, 10^7]: those whose orbit (standard map) stays >= C0 until it reaches some (4^p-1)/3 and then 4^p (first descent only in the final halvings).
// (2) Bit length of F(n) = (3n+1)/2^v at most bit length of n plus 1, odd n < 2^22.
// (3) Kronholm-Schmidt labels nu(r,m) = (2^r(3 - 2(-1)^r + 6m) - 1)/3, r >= 1, m >= 0: each odd n < 2^16 gets exactly one label; and r = v2(3n+1).
// (4) Accelerated map AC on odd n < 2^16: AC(1) = AC(5); image = odd numbers prime to 3 (checked below a bound).
using System;
using System.Collections.Generic;

public static class HKCheck
{
    static bool IsSing(long s) { long y = 3 * s + 1; return y > 1 && (y & (y - 1)) == 0 && (Bits(y) % 2 == 1); }
    public static void Main()
    {
        var list = new List<long>();
        for (long c = 3; c <= 10000000; c += 2)
        {
            long x = c; long lastOdd = -1; bool viaSing = false;
            while (true)
            {
                if ((x & 1) == 1) { lastOdd = x; x = 3 * x + 1; if ((x & (x - 1)) == 0) { viaSing = IsSing(lastOdd); break; } }
                else { x >>= 1; if (x < c) break; }
            }
            if (viaSing) list.Add(c);
        }
        Console.WriteLine("odd C0 <= 1e7 whose first descent comes only after reaching some (4^p-1)/3: " + list.Count + ": " + string.Join(", ", list));
        int bad = 0; for (long n = 1; n < (1L << 22); n += 2) { long y = 3 * n + 1; while ((y & 1) == 0) y >>= 1; if (Bits(y) > Bits(n) + 1) bad++; }
        Console.WriteLine("bit-length gain > 1 for odd n < 2^22: " + bad);
        int N = 1 << 16; int[] lab = new int[N]; int rMismatch = 0;
        for (int r = 1; r <= 20; r++) for (long m = 0; ; m++) { long num = (1L << r) * (3 - 2 * (r % 2 == 0 ? 1 : -1) + 6 * m) - 1; if (num % 3 != 0) { Console.WriteLine("non-integer at r=" + r); break; } long v = num / 3; if (v >= N) break; lab[v]++; long y = 3 * v + 1; int k = 0; while ((y & 1) == 0) { y >>= 1; k++; } if (k != r) rMismatch++; }
        int none = 0, multi = 0, even = 0; for (int n = 1; n < N; n++) { if ((n & 1) == 1) { if (lab[n] == 0) none++; if (lab[n] > 1) multi++; } else if (lab[n] > 0) even++; }
        Console.WriteLine("KS labels on odd n < 2^16: unlabelled " + none + ", multiply labelled " + multi + ", even labelled " + even + ", r != v2(3n+1): " + rMismatch);
        var img = new HashSet<long>(); for (long n = 1; n < (1L << 22); n += 2) { long y = 3 * n + 1; while ((y & 1) == 0) y >>= 1; img.Add(y); }
        int miss = 0, div3 = 0; for (long m = 1; m < 1000; m += 2) { if (m % 3 == 0) { if (img.Contains(m)) div3++; } else if (!img.Contains(m)) miss++; }
        long a1 = 1, a5 = 5; long t1 = 3 * a1 + 1; while ((t1 & 1) == 0) t1 >>= 1; long t5 = 3 * a5 + 1; while ((t5 & 1) == 0) t5 >>= 1;
        Console.WriteLine("AC(1)=" + t1 + ", AC(5)=" + t5 + "; odd m < 1000 prime to 3 not in the image (n < 2^22): " + miss + "; multiples of 3 in the image: " + div3);
    }
    static int Bits(long v) { int b = 0; while (v > 0) { b++; v >>= 1; } return b; }
}

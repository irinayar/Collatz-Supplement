// Checks for K759-K764 (ChatGPT, 2026-12-07).
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Linq;

public static class Check
{
    static long T(long x) { return (x & 1) == 1 ? (3 * x + 1) / 2 : x / 2; }
    public static void Main()
    {
        // K760: nearest >= neighbour graph keeps every consecutive depth-a pair; sum of layer intervals = sum h - max h.
        var rnd = new Random(12345); int bad1 = 0, bad2 = 0, bad3 = 0, trials = 20000;
        for (int tr = 0; tr < trials; tr++)
        {
            int k = 1 + rnd.Next(14); int[] h = new int[k]; for (int i = 0; i < k; i++) h[i] = rnd.Next(5);
            var E = new HashSet<long>(); int t = 0;
            for (int i = 0; i < k; i++)
            {
                if (h[i] == 0) continue; t++;
                for (int j = i - 1; j >= 0; j--) if (h[j] >= h[i]) { E.Add(Math.Min(i, j) * 100L + Math.Max(i, j)); break; }
                for (int j = i + 1; j < k; j++) if (h[j] >= h[i]) { E.Add(Math.Min(i, j) * 100L + Math.Max(i, j)); break; }
            }
            if (E.Count > 2 * t) bad1++;
            int maxA = h.Length > 0 ? h.Max() : 0;
            for (int a = 1; a <= maxA; a++)
            {
                var hits = Enumerable.Range(0, k).Where(i => h[i] >= a).ToList();
                for (int q = 0; q + 1 < hits.Count; q++) if (!E.Contains(hits[q] * 100L + hits[q + 1])) bad2++;
            }
            long sumLen = 0; foreach (long e in E) { int i = (int)(e / 100), j = (int)(e % 100); int mid = 0; for (int q = i + 1; q < j; q++) mid = Math.Max(mid, h[q]); sumLen += Math.Max(0, Math.Min(h[i], h[j]) - mid); }
            if (t > 0 && sumLen != h.Sum() - maxA) bad3++;
        }
        Console.WriteLine("K760: trials " + trials + ", too many edges " + bad1 + ", lost consecutive pairs " + bad2 + ", layer-sum failures " + bad3);
        int[] hx = { 3, 1, 4, 2, 5 }; var Ex = new SortedSet<string>();
        for (int i = 0; i < 5; i++) { for (int j = i - 1; j >= 0; j--) if (hx[j] >= hx[i]) { Ex.Add("(" + (i + 1) + "," + (j + 1) + ")"); break; } for (int j = i + 1; j < 5; j++) if (hx[j] >= hx[i]) { Ex.Add("(" + (i + 1) + "," + (j + 1) + ")"); break; } }
        Console.WriteLine("K760 example [3,1,4,2,5]: directed choices " + string.Join(" ", Ex));

        // K761/K762 example.
        long x = 1063; long f1 = (3 * x + 1) / 2, m1 = (3 * f1 + 1) / 2, y = (3 * m1 + 1) / 4;
        Console.WriteLine("K761: 7x+1 mod 61 = " + ((7 * x + 1) % 61) + "; x mod 32 = " + (x % 32) + "; path " + x + " -> " + f1 + " -> " + m1 + " -> " + y + " (3*" + m1 + "+1=" + (3 * m1 + 1) + "); G(1595)=" + ((9 * 1595 + 5) / 8) + " rem " + ((9 * 1595 + 5) % 8) + "; 7y+1=" + (7 * y + 1) + " = 61*" + ((7 * y + 1) / 61) + " rem " + ((7 * y + 1) % 61));
        Console.WriteLine("K761: midpoint 1595 mod 3 = " + (1595 % 3) + ", mod 16 = " + (1595 % 16) + ", mod 61 = " + (1595 % 61) + "; least odd x = 26 mod 61, 7 mod 32: " + Enumerable.Range(0, 61 * 32).First(z => z % 61 == 26 && z % 32 == 7));
        // backward intervals: G = (9/8)(x+s)-s, F = (3/2)(x+s)-s, s in [1,5]
        Func<double, double, double, double> inv = (yy, lam, s) => (yy + s) / lam - s;
        Console.WriteLine("K762: G-inverse of 1795: [" + inv(1795, 9.0 / 8, 5) + ", " + inv(1795, 9.0 / 8, 1) + "], F-inverse of 1595: [" + inv(1595, 1.5, 5) + ", " + inv(1595, 1.5, 1) + "]; widths (1-1/lambda)*4 = " + (1 - 8.0 / 9) * 4 + ", " + (1 - 2.0 / 3) * 4);

        // K763: |dr log3 - dA log2| >= 1/max(3^|dr|, 2^|dA|) for (dr,dA) != (0,0), |dr|<=30, |dA|<=48.
        int fails = 0; double worst = double.MaxValue; string wpos = "";
        for (int dr = -30; dr <= 30; dr++) for (int dA = -48; dA <= 48; dA++)
            {
                if (dr == 0 && dA == 0) continue;
                BigInteger M = BigInteger.Pow(3, Math.Abs(dr)), N = BigInteger.Pow(2, Math.Abs(dA));
                double lhs = Math.Abs(dr * Math.Log(3) - dA * Math.Log(2));
                double rhs = 1.0 / Math.Max(Math.Pow(3, Math.Abs(dr)), Math.Pow(2, Math.Abs(dA)));
                bool sameSign = (long)dr * dA > 0;
                if (!sameSign && lhs < Math.Log(2) - 1e-12) fails++;
                if (lhs < rhs * (1 - 1e-9)) fails++;
                double ratio = lhs / rhs; if (ratio < worst) { worst = ratio; wpos = dr + "," + dA; }
            }
        Console.WriteLine("K763: separation failures " + fails + "; smallest lhs*max = " + worst.ToString("F4") + " at (dr,dA)=(" + wpos + ")");

        // K764 Lemma A: for n, m=n-d with equal odd count a after j steps: T^j(m)=T^j(n) iff 3^a d = b_m - b_n
        // where T^j(z) = (3^a z + b_z)/2^j and b_z/3^a = Sigma_z/2, Sigma_z = sum over odd steps i of 2^i/3^{a_i}.
        int J = 18, Nn = 1 << 16; long checkedEq = 0, meets = 0, badL = 0;
        long[] yv = new long[Nn]; int[] av = new int[Nn]; BigInteger[] bv = new BigInteger[Nn];
        for (int n = 1; n < Nn; n++)
        {
            long z = n; int a = 0; BigInteger sig2num = 0; // Sigma * 3^a computed later; track b directly: b <- 3b + 2^(i-1) at odd step i
            BigInteger b = 0;
            for (int i = 1; i <= J; i++) { if ((z & 1) == 1) { b = 3 * b + BigInteger.Pow(2, i - 1); a++; z = (3 * z + 1) / 2; } else z /= 2; }
            yv[n] = z; av[n] = a; bv[n] = b;
            // check the closed form T^J(n) = (3^a n + b)/2^J
            if ((BigInteger.Pow(3, a) * n + b) != (BigInteger)z * BigInteger.Pow(2, J)) badL++;
        }
        for (int n = 2; n < Nn; n++) for (int d = 1; d <= 8 && d < n; d++)
            {
                int m = n - d; if (av[m] != av[n]) continue; checkedEq++;
                bool meet = yv[m] == yv[n]; bool ident = BigInteger.Pow(3, av[n]) * d == bv[m] - bv[n];
                if (meet) meets++; if (meet != ident) badL++;
            }
        Console.WriteLine("K764: equal-count pairs (d<=8, n<2^16, j=18) " + checkedEq + ", meetings " + meets + ", identity failures " + badL);
    }
}

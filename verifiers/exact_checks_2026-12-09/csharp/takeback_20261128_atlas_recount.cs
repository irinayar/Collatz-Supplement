// Intermediate atlas counts and the restricted-family row claims.
using System;
using System.Collections.Generic;
using System.Linq;

class P
{
    static void Main()
    {
        var rows = new (string c, long a, long p)[] { ("C71", 411, 512), ("C72", 155, 2048), ("C73", 1787, 2048), ("C79", 65639, 131072), ("C81", 615, 1024), ("C82", 539, 1024), ("C121", 303, 5184), ("C130", 2247, 2592) };
        long period = 81L << 17;
        bool Old(long n)
        {
            long m = n + 2; int k = 0; while ((m & 1) == 0) { m >>= 1; k++; }
            bool c08 = k <= 15 && (m & 3) == ((k & 1) == 0 ? 1 : 3);
            return c08 || n % 3 == 1 || n % 9 == 3 || n % 81 == 9 || n % 128 == 6 || n % 128 == 58 || n % 256 == 38 || n % 16384 == 838;
        }
        long cells = 0, old = 0; var first = new long[rows.Length];
        for (long n = 0; n < period; n++)
        {
            long r = n % 32; if (r != 6 && r != 14 && r != 26 && r != 30) continue;
            cells++;
            if (Old(n)) { old++; continue; }
            for (int i = 0; i < rows.Length; i++) if ((n + 1) % rows[i].p == rows[i].a % rows[i].p) { first[i]++; break; }
        }
        Console.WriteLine($"cells {cells}; old finite count {old}; first hits by row {string.Join(",", first)}; remainder {cells - old - first.Sum()}; with tail 44: old {old + 44}, enlarged {old + first.Sum() + 44}");
        // restricted family x = 27 + 10368 h
        foreach (var (c, a, p) in rows)
        {
            var hs = Enumerable.Range(0, 8192).Where(h => (27 + 10368L * h) % p == a % p).ToList();
            if (hs.Count > 0) Console.WriteLine($"{c}: density {hs.Count}/8192, smallest h {hs[0]}, period {(hs.Count > 1 ? hs[1] - hs[0] : 8192)}");
        }
    }
}

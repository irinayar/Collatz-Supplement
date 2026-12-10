// Independent checks of the neighbour filter/census, affine non-closure, repair families and the repair obstruction.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

class P
{
    static long T(long v) => (v & 1) == 0 ? v >> 1 : (3 * v + 1) >> 1;
    static void Main()
    {
        // 1. meetings T^j(n+2) = T^l(n), j,l <= 22, n = 13 mod 32: which have no descent of n+2 within 22 steps?
        var exceptions = new List<long>(); long meet = 0, tested = 0;
        var a = new long[23]; var b = new long[23];
        for (long n = 13; n < (1L << 24); n += 32)
        {
            tested++; a[0] = n + 2; b[0] = n; bool desc = false;
            for (int i = 1; i <= 22; i++) { a[i] = T(a[i - 1]); b[i] = T(b[i - 1]); if (a[i] < n + 2) desc = true; }
            var set = new HashSet<long>(); for (int l = 1; l <= 22; l++) set.Add(b[l]);
            bool m = false; for (int j = 1; j <= 22; j++) if (set.Contains(a[j])) { m = true; break; }
            if (m) { meet++; if (!desc) exceptions.Add(n); }
        }
        Console.WriteLine($"census: n tested {tested}, with a meeting {meet}, meeting without descent of n+2 within 22 steps: {exceptions.Count} {string.Join(",", exceptions.Take(8))}");
        // 2. the profile with source 111101 and targets of 12 letters, nine odd
        var Ds = new List<long>(); int words = 0;
        for (int w = 0; w < 4096; w++)
        {
            if (BitOperationsCount(w) != 9) continue; words++;
            long C = 0, p2 = 1; for (int i = 0; i < 12; i++) { if ((w >> i & 1) == 1) C = 3 * C + p2; p2 *= 2; }
            long diff = C - 64 * 227; if (diff % 243 == 0) Ds.Add(diff / 243);
        }
        bool none = !Ds.Any(D => ((64 * 4527 - D) % 81 + 81) % 81 == 0);
        Console.WriteLine($"profile words {words}, compatible offsets {Ds.Count}, positive and at most {Ds.Max()}: {Ds.All(d => d > 0)}; source class 4527 mod 5184 admits none: {none && 5184 * 64 % 81 == 0}");
        long A0 = 1711, A1 = 1351, B0 = 303, B1 = 239;
        Console.WriteLine($"3A-2B = ({3 * A0 - 2 * B0},{3 * A1 - 2 * B1}); gap {3 * A0 - 2 * B0 - (3 * A1 - 2 * B1)}");
        // 3. repairs: first d <= 14 with T^d(Y(h)) = T^d(Z(h)) on the whole class of h mod 2^d
        long Y(long h) => 17192 + 19683 * h; long Z(long h) => 1910 + 2187 * h;
        int covered = 0; var steps = new SortedDictionary<int, int>(); int notDesc = 0;
        for (long r = 0; r < 16384; r++)
        {
            int found = -1;
            for (int d = 0; d <= 14 && found < 0; d++)
            {
                bool all = true;
                for (int s = 0; s < 3 && all; s++) { long h = (r % (1L << d)) + (s << d); long y = Y(h), z = Z(h); for (int i = 0; i < d; i++) { y = T(y); z = T(z); } all = y == z; }
                if (all) found = d;
            }
            if (found < 0) continue; covered++;
            int by = -1;
            for (int s = 1; s <= 16 && by < 0; s++) { bool all = true; for (int q = 0; q < 3 && all; q++) { long h = r + 65536L * q; long n = 4527 + 5184 * h, v = n; for (int i = 0; i < s; i++) v = T(v); all = v < n; } if (all) by = s; }
            if (by < 0) notDesc++; else steps[by] = steps.GetValueOrDefault(by) + 1;
        }
        Console.WriteLine($"repaired residues mod 16384: {covered}; without descent of n by step 16: {notDesc}; first descent steps {string.Join(" ", steps.Select(kv => $"{kv.Key}:{kv.Value}"))}");
        // 4. obstruction at h = 2
        long y2 = Y(2), z2 = Z(2); var seen = new HashSet<(long, long)>(); bool equal = false; int t = 0;
        while (seen.Add((y2, z2))) { if (y2 == z2) equal = true; y2 = T(y2); z2 = T(z2); t++; }
        long n2 = 4527 + 5184 * 2, m2 = 3575 + 4096 * 2, v6 = n2, v12 = m2; for (int i = 0; i < 6; i++) v6 = T(v6); for (int i = 0; i < 12; i++) v12 = T(v12);
        Console.WriteLine($"h=2: n={n2} m={m2}, T^6 n = {v6} = Y {v6 == Y(2)}, T^12 m = {v12} = Z {v12 == Z(2)}; synchronous pair repeats after {t} steps, ever equal: {equal}");
        // 5. the three deep cylinders
        foreach (var (x, e) in new[] { (8943L, 31), (4207L, 35), (47L, 54) })
        {
            BigInteger v = x; int odd = 0, first = -1;
            for (int i = 1; i <= e; i++) { if (!v.IsEven) { odd++; v = (3 * v + 1) / 2; } else v /= 2; if (first < 0 && BigInteger.Pow(3, odd) < (BigInteger.One << i)) first = i; }
            Console.WriteLine($"x={x} + 2^{e}h: first contraction {first}, odd {odd}, T^{e}(x)={v}, descends {v < x && BigInteger.Pow(3, odd) < (BigInteger.One << e)}");
        }
    }
    static int BitOperationsCount(int v) { int c = 0; while (v != 0) { c += v & 1; v >>= 1; } return c; }
}

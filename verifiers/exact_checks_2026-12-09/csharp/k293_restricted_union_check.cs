// Independent check of K293: x = 27 + 10368 h.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

class P
{
    static BigInteger T(BigInteger v) => v.IsEven ? v / 2 : (3 * v + 1) / 2;
    static void Main()
    {
        var list = new (int mod, int len, int[] res)[]
        {
            (243, 18, new[] { 68 }),
            (2187, 21, new[] { 91, 357, 719, 743, 1166, 1202, 1879 }),
            (6561, 23, new[] { 296, 314, 421, 490, 820, 1086, 1229, 1895, 1931, 2338, 2365, 2471, 2525, 2737, 2764, 3003, 3030, 3039, 3305, 3571, 3635, 3643, 3661, 3776, 3794, 3812, 3839, 3875, 4042, 4060, 4308, 4326, 4513, 4646, 4912, 5135, 5178, 5552, 5579, 5846, 6519 }),
        };
        int found = 0, total = 0, replayBad = 0; var covered = new HashSet<int>(); int overlaps = 0; bool nine = false;
        var lengths = new Dictionary<int, int>();
        foreach (var (mod, len, res) in list)
            foreach (int r in res)
            {
                total++;
                for (int c = r; c < 6561; c += mod) if (!covered.Add(c)) overlaps++;
                if (r % 9 == 0) nine = true;
                BigInteger xc = 27 + 10368 * (BigInteger)r, xk = 10368 * (BigInteger)mod;     // source: xc + xk g
                BigInteger a = xc, b = xk; for (int i = 0; i < 4; i++) { if (!b.IsEven) throw new Exception("parity not fixed"); bool odd = !a.IsEven; a = T(a); b = odd ? 3 * b / 2 : b / 2; }
                // backward words from T^4 x, up to len steps; look for a smaller affine origin
                int bestLen = -1; BigInteger ma = 0, mb = 0;
                bool Walk(BigInteger u, BigInteger v, int d)
                {
                    if (d >= 1 && u > 0 && u < xc && v < xk) { bestLen = d; ma = u; mb = v; return true; }
                    if (d == len) return false;
                    if (Walk(2 * u, 2 * v, d + 1)) return true;
                    BigInteger n = 2 * u - 1, w = 2 * v;
                    if (n % 3 == 0 && w % 3 == 0) { BigInteger u2 = n / 3, v2 = w / 3; if (u2 > 0 && !u2.IsEven && v2.IsEven && Walk(u2, v2, d + 1)) return true; }
                    return false;
                }
                if (!Walk(a, b, 0)) continue;
                found++; lengths[bestLen] = lengths.GetValueOrDefault(bestLen) + 1;
                foreach (int g in new[] { 0, 1, 12345 })
                {
                    BigInteger x = xc + xk * g, y = x; for (int i = 0; i < 4; i++) y = T(y);
                    BigInteger m = ma + mb * g, z = m; for (int i = 0; i < bestLen; i++) z = T(z);
                    if (z != y || !(m > 0 && m < x)) replayBad++;
                }
            }
        Console.WriteLine($"cylinders {total}, with a smaller origin {found}, replay failures {replayBad}, union residues mod 6561: {covered.Count}, overlaps {overlaps}, any residue divisible by 9: {nine}");
        Console.WriteLine($"path lengths used: {string.Join(", ", lengths.OrderBy(kv => kv.Key).Select(kv => $"{kv.Key}:{kv.Value}"))}");
        // dyadic part
        const int N = 1 << 20;
        bool InP(long h) { long v = 2 + 729 * h; int s = 0; while ((v & 1) == 0) { v >>= 1; s++; } return (v & 3) == ((s & 1) == 0 ? 1 : 3); }
        long cnt = 0; for (long h = 0; h < N; h++) if (InP(h) || h % 16 == 1 || h % 64 == 16 || h % 64 == 25 || h % 64 == 29) cnt++;
        Console.WriteLine($"density of P, D, G on h < 2^20: {(double)cnt / N:F6} (39/64 = {39.0 / 64:F6}); P and D overlap: {Enumerable.Range(0, 4096).Any(h => InP(h) && h % 16 == 1)}");
        // descent through step 14, by residue mod 128
        var desc = new List<int>();
        for (int r = 0; r < 128; r++)
        {
            bool all = true;
            for (int g = 1; g <= 6 && all; g++) { BigInteger x = 27 + 10368 * (BigInteger)(r + 128 * g), v = x; bool d = false; for (int j = 1; j <= 14; j++) { v = T(v); if (v < x) { d = true; break; } } all = d; }
            if (all) desc.Add(r);
        }
        var outside = desc.Where(r => !(r % 16 == 1) && !Enumerable.Range(0, 64).All(t => InP(r + 128 * t))).ToList();
        Console.WriteLine($"residues mod 128 that descend by step 14: {desc.Count}; of these outside D and not wholly in P: {string.Join(",", outside)}");
        Console.WriteLine($"1 - (25/64)(1 - 89/6561) = 32263/52488: {(BigInteger)64 * 6561 * 32263 == ((BigInteger)64 * 6561 - 25 * (6561 - 89)) * 52488}");
        Console.WriteLine($"h = 0 mod 288 avoided: {Enumerable.Range(0, 5000).Select(i => 288L * i).All(h => !InP(h) && h % 16 != 1 && h % 64 != 16 && h % 64 != 25 && h % 64 != 29 && !covered.Contains((int)(h % 6561)))}");
    }
}

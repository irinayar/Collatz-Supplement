// K682 follow-up: extra-count refinements. For a root residue r (n = r + 65536 v) without a same-count partner, look at the subprogressions v = v0 + 3^d u (d = 1, 2, 3):
// n0 = r + 65536 v0, y0 = T^16(n0); a partner has m0 < n0, T^16(m0) = y0 and a number of odd steps a + d in its first 16 steps (then T^16(m0 + 65536 u) = T^16(n0 + 65536*3^d u) and m < n for all u >= 0).
using System;
using System.Collections.Generic;
using System.Text;

public static class Meet16x
{
    static void Orbit(long n, out long end, out int odd) { long x = n; odd = 0; for (int i = 0; i < 16; i++) { if ((x & 1) == 1) { x = (3 * x + 1) / 2; odd++; } else x /= 2; } end = x; }
    public static string Run()
    {
        StringBuilder sb = new StringBuilder();
        int dmax = 3; long LIM = 65536L * 27;   // n0 < 65536 * 3^dmax
        Dictionary<long, long> minM = new Dictionary<long, long>();   // key (endpoint, odd) -> least m
        for (long m = 1; m < LIM; m++) { long e; int od; Orbit(m, out e, out od); long key = e * 64 + od; if (!minM.ContainsKey(key)) minM[key] = m; }
        // same-count partners within [1, 65536)
        Dictionary<long, long> minSame = new Dictionary<long, long>();
        for (long m = 1; m < 65536; m++) { long e; int od; Orbit(m, out e, out od); long key = e * 64 + od; if (!minSame.ContainsKey(key)) minSame[key] = m; }
        int none = 0; int d12 = 0; int[] byD = new int[dmax + 1]; int totalExtra = 0; List<int> examples = new List<int>();
        for (int r = 3; r < 65536; r += 4)
        {
            long e; int a; Orbit(r, out e, out a); long k0 = e * 64 + a; if (minSame.ContainsKey(k0) && minSame[k0] < r) continue;
            none++; int found = 0;
            for (int d = 1; d <= dmax && found == 0; d++)
            {
                long p3 = 1; for (int i = 0; i < d; i++) p3 *= 3;
                for (long v0 = 0; v0 < p3 && found == 0; v0++)
                {
                    long n0 = r + 65536L * v0; long ee; int aa; Orbit(n0, out ee, out aa); long key = ee * 64 + (a + d);
                    long mm; if (minM.TryGetValue(key, out mm) && mm < n0) found = d;
                }
            }
            if (found > 0) { long xx = r; int aa2 = 0; int fd = -1; for (int j = 1; j <= 16; j++) { if ((xx & 1) == 0) xx >>= 1; else { xx = (3 * xx + 1) >> 1; aa2++; } if (xx < r && Math.Pow(2, j) >= Math.Pow(3, aa2)) { fd = j; break; } } if (fd > 0 && fd <= 12) d12++; byD[found]++; totalExtra++; if (examples.Count < 3) examples.Add(r); }
        }
        // variant counts for d = 1: refined subclasses (r, v0) with a partner, and residues whose three subclasses all have one
        int pairs = 0, full = 0;
        for (int r = 3; r < 65536; r += 4)
        {
            long e1; int a1; Orbit(r, out e1, out a1); long k1 = e1 * 64 + a1; if (minSame.ContainsKey(k1) && minSame[k1] < r) continue;
            int got = 0; for (long v0 = 0; v0 < 3; v0++) { long n0 = r + 65536L * v0; long ee; int aa; Orbit(n0, out ee, out aa); long mm; if (minM.TryGetValue(ee * 64 + (a1 + 1), out mm) && mm < n0) got++; }
            pairs += got; if (got == 3) full++;
        }
        sb.Append("d=1: refined subclasses (r, v0 mod 3) with a partner: " + pairs + "; residues with all three subclasses met: " + full + "\n");        sb.Append("of the extra-count refinements, with a direct descent at depth <= 12: " + d12 + "\n"); sb.Append("root residues without a same-count partner: " + none + "; with an extra-count refinement (v = v0 mod 3^d, d <= " + dmax + "): " + totalExtra + " (reported 167); by the least d: d=1 " + byD[1] + ", d=2 " + byD[2] + ", d=3 " + byD[3] + "; first examples r = " + string.Join(", ", examples) + "\n");
        return sb.ToString();
    }
    public static void Main() { Console.WriteLine(Run()); }
}

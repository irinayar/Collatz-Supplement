// n = 3 mod 4 cylinders n = r + 2^j v, j = 2..18, with k = j - a <= 6 even letters; v = d + 3t. Same number of
// even letters, one more odd letter: least origin m0 of y0 = T^j(n0) with j+1 steps. Counts, the domains with
// m0 < n0 outside n0 = 2 mod 3 (rule C61), their maximal (pairwise disjoint) form, and checks of listed certificates.
using System;
using System.Collections.Generic;
using System.Text;

public static class Breadth5b
{
    static long best;
    static void Back(long y, int evens, int odds)
    {
        if (evens == 0 && odds == 0) { if (best < 0 || y < best) best = y; return; }
        if (evens > 0) Back(2 * y, evens - 1, odds);
        if (odds > 0 && y % 3 == 2) Back((2 * y - 1) / 3, evens, odds - 1);
    }
    static bool Fwd(ref long a, ref long b, int steps, out int odd)
    {
        odd = 0;
        for (int i = 0; i < steps; i++)
        {
            if ((b & 1) != 0) return false;
            if ((a & 1) == 0) { a >>= 1; b >>= 1; } else { a = (3 * a + 1) >> 1; b = (3 * b) >> 1; odd++; }
        }
        return true;
    }
    public static string Census()
    {
        long tests = 0, empty = 0, feas = 0, c61 = 0, other = 0, smaller = 0, smallerOther = 0;
        List<long[]> dom = new List<long[]>();
        for (int j = 2; j <= 18; j++)
            for (long r = 3; r < (1L << j); r += 4)
            {
                long x = r; int a = 0;
                for (int i = 0; i < j; i++) { if ((x & 1) == 1) { a++; x = (3 * x + 1) >> 1; } else x >>= 1; }
                int k = j - a; if (k > 6) continue;
                long p = 1; for (int i = 0; i < a; i++) p *= 3;
                for (int d = 0; d < 3; d++)
                {
                    tests++;
                    long n0 = r + (1L << j) * d, y0 = x + p * d;
                    bool isC61 = n0 % 3 == 2;
                    best = -1; Back(y0, k, a + 1);
                    if (best < 0) empty++; else { feas++; if (isC61) c61++; else other++; if (best < n0) { smaller++; if (!isC61) { smallerOther++; dom.Add(new long[] { n0, 3L << j, j, best }); } } }
                }
            }
        dom.Sort(delegate(long[] u, long[] w) { int c = u[1].CompareTo(w[1]); return c != 0 ? c : u[0].CompareTo(w[0]); });
        HashSet<string> seen = new HashSet<string>(); List<long[]> max = new List<long[]>();
        foreach (long[] q in dom)
        {
            bool inside = false;
            for (long m = 12; m <= q[1]; m *= 2) if (seen.Contains((q[0] % m) + "/" + m)) { inside = true; break; }
            if (!inside) { max.Add(q); seen.Add((q[0] % q[1]) + "/" + q[1]); }
        }
        int low = 0; foreach (long[] q in max) if (q[2] <= 12) low++;
        return "tests " + tests + " empty " + empty + " feasible " + feas + " (n=2 mod 3: " + c61 + ", other " + other + "); smaller " + smaller + ", smaller outside " + smallerOther + "; maximal " + max.Count + " (j<=12: " + low + ")";
    }
    // r, M, A, B, s, l
    public static string Check(long[][] rows)
    {
        int bad = 0, meet = 0, pairs = 0;
        foreach (long[] c in rows)
        {
            long a = c[0], b = c[1], u = c[2], w = c[3]; int o1, o2;
            bool ok = Fwd(ref a, ref b, (int)c[4], out o1) && Fwd(ref u, ref w, (int)c[5], out o2) && a == u && b == w && c[2] > 0 && c[2] < c[0] && c[3] < c[1] && c[4] - o1 == 6 && c[5] - o2 == 6 && o2 == o1 + 1;
            if (!ok) bad++;
        }
        for (int i = 0; i < rows.Length; i++) for (int k = i + 1; k < rows.Length; k++)
        {
            pairs++; long g = rows[i][1], h = rows[k][1]; while (h != 0) { long t = g % h; g = h; h = t; }
            if ((rows[i][0] - rows[k][0]) % g == 0) meet++;
        }
        return "certificates " + rows.Length + " bad " + bad + "; pairs " + pairs + " intersecting " + meet;
    }
}

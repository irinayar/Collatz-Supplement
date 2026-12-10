// n = 3 mod 4. Classes mod 2^j without coefficient crossing, split by n mod 3: is there a smaller number with
// the same number j of steps (a or a+1 odd steps) ending at T^j(n)? Shares through depth D: descended
// (crossing), not descended but with such a partner, neither. Also the K124 examples.
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

public static class EqualCensus
{
    static int D; static double desc, partner, neither; public static Dictionary<long, double[]> Boxes = new Dictionary<long, double[]>();
    static bool Back(long x, int left, int evens, int odds, int a, long n)
    {
        if (left == 0) return odds >= a && x < n;
        // even predecessors used so far may not exceed j - a; odd ones may not exceed a + 1
        if (evens > 0 && Back(2 * x, left - 1, evens - 1, odds, a, n)) return true;
        if (odds < a + 1 && x % 3 == 2 && Back((2 * x - 1) / 3, left - 1, evens, odds + 1, a, n)) return true;
        return false;
    }
    static void WalkInner(long r, int j, long x, int a, int mask)
    {
        // class r mod 2^j, x = T^j(r), a odd letters, mask = residues of n mod 3 already having a partner
        for (int res = 0; res < 3; res++)
        {
            if ((mask & (1 << res)) != 0) continue;
            long m = 1L << j, n = r; while (n % 3 != res) n += m;
            n += 3 * m * 1000;
            long y = n; for (int i = 0; i < j; i++) y = (y & 1) == 1 ? (3 * y + 1) >> 1 : y >> 1;
            if (Back(y, j, j - a, 0, a, n)) mask |= 1 << res;
        }
        double w = Math.Pow(2, -(j - 2));
        if (j == D)
        {
            int c = (mask & 1) + ((mask >> 1) & 1) + ((mask >> 2) & 1);
            partner += w * c / 3.0; neither += w * (3 - c) / 3.0; return;
        }
        long p = 1; for (int i = 0; i < a; i++) p *= 3;
        for (int t = 0; t < 2; t++)
        {
            long z = x + t * p; int bit = (int)(z & 1); long nz = bit == 1 ? (3 * z + 1) / 2 : z / 2;
            int aa = a + bit; long child = r + ((long)t << j);
            if (!(aa * Math.Log(3) > (j + 1) * Math.Log(2))) { desc += w / 2; if (j + 1 <= 11) Boxes[(1L << (j + 1)) + child] = new double[] { 1, 0, 0 }; continue; }
            Walk(child, j + 1, nz, aa, mask);
        }
    }
    static void Walk(long r, int j, long x, int a, int mask)
    {
        double d0 = desc, p0 = partner, n0 = neither;
        WalkInner(r, j, x, a, mask);
        if (j <= 11) { double w = Math.Pow(2, -(j - 2)); Boxes[(1L << j) + r] = new double[] { (desc - d0) / w, (partner - p0) / w, (neither - n0) / w }; }
    }
    public static string Run(int depth)
    {
        D = depth; desc = partner = neither = 0; Boxes.Clear();
        Walk(3, 2, 8, 2, 0);
        return "D=" + depth + ": descended " + (100 * desc).ToString("F7") + " partner only " + (100 * partner).ToString("F7") + " neither " + (100 * neither).ToString("F7");
    }
    public static string K124()
    {
        StringBuilder sb = new StringBuilder(); int bad = 0, tests = 0;
        for (int N = 1; N <= 6; N++)
        {
            BigInteger mod = BigInteger.One << (3 * N + 4);
            BigInteger x0 = 1; while (((9 * x0 + 25) % mod) != 0) x0 += 2;
            for (int k = 0; k < 4; k++)
            {
                BigInteger x = x0 + k * mod, v = x; tests++;
                int[] word = new int[3 + 2 * N]; word[0] = 1; word[1] = 1; word[2] = 1;
                for (int i = 0; i < N; i++) { word[3 + 2 * i] = 2; word[4 + 2 * i] = 1; }
                bool ok = true;
                foreach (int h in word)
                {
                    BigInteger z = 3 * v + 1; z /= 2; int c = 1; if (z < x) ok = false;
                    while (z.IsEven) { z /= 2; c++; if (z < x) ok = false; }
                    if (c != h) ok = false; v = z;
                }
                if (!ok) bad++;
            }
            if (N == 1) sb.Append("x0 mod 128 = " + (x0 % 128)); if (N == 3) sb.Append("; N=3 mod 2048 = " + (x0 % 2048));
        }
        return "K124 tests " + tests + " failures " + bad + "; " + sb;
    }
}

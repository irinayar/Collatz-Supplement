// Parent 13: n = R + M t, t = 138 + 2^19 k + 2^25 u + 2^31 x. Independent recomputation of
// class reductions on the 54 depth-80 children left after step 37. Exact integers.
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

public static class Depth86
{
    static readonly BigInteger R = BigInteger.Parse("1306224645636967");
    static readonly BigInteger M = BigInteger.Parse("324259173170675712");
    static readonly BigInteger S = BigInteger.Parse("324259173170675712") << 31;
    public static readonly int[] Done = { 8, 9, 17, 21, 25, 40, 41, 53, 55, 57 };

    static BigInteger Start(int k, int u) { return R + M * (138 + ((BigInteger)k << 19) + ((BigInteger)u << 25)); }

    static void Orbit(int k, int u, BigInteger[] a, BigInteger[] b)
    {
        a[0] = Start(k, u); b[0] = S;
        for (int j = 1; j <= 86; j++)
        {
            if (!b[j - 1].IsEven) throw new Exception("slope odd too early");
            if (a[j - 1].IsEven) { a[j] = a[j - 1] / 2; b[j] = b[j - 1] / 2; }
            else { a[j] = (3 * a[j - 1] + 1) / 2; b[j] = 3 * b[j - 1] / 2; }
        }
    }

    // smaller origin m with T^i(m) = (a + b x) for all x, i <= depth; returns i or -1
    static int Inverse(BigInteger a, BigInteger b, BigInteger n0, int depth, int used)
    {
        if (a > 0 && a < n0 && b <= S && used > 0) return used;
        if (depth == 0) return -1;
        // even predecessor 2w
        double ratio = Math.Exp(BigInteger.Log(b) - BigInteger.Log(S));
        if (ratio * Math.Pow(2.0 / 3.0, depth) > 1.0000001) return -1;
        int best = -1;
        if (b % 3 == 0)
        {
            BigInteger c = 2 * a - 1;
            if (c > 0 && c % 3 == 0)
            {
                BigInteger na = c / 3, nb = 2 * b / 3;
                if (!(na.IsEven) && nb.IsEven) best = Inverse(na, nb, n0, depth - 1, used + 1);
            }
        }
        int other = Inverse(2 * a, 2 * b, n0, depth - 1, used + 1);
        if (best < 0 || (other >= 0 && other < best)) best = other;
        return best;
    }

    // direct descent (step) or meeting with a smaller origin through step maxj
    public static string Finite(int k, int u, int maxj, int depth)
    {
        BigInteger[] a = new BigInteger[87], b = new BigInteger[87]; Orbit(k, u, a, b);
        BigInteger n0 = a[0];
        for (int j = 1; j <= maxj; j++)
        {
            if (a[j] < n0 && b[j] <= S) return "D " + j;
            if (depth > 0) { int i = Inverse(a[j], b[j], n0, depth, 0); if (i >= 0) return "M " + j + " " + i; }
        }
        return null;
    }

    public static int Terminal(int k, int u)
    {
        BigInteger[] a = new BigInteger[87], b = new BigInteger[87]; Orbit(k, u, a, b);
        for (int j = 0; j <= 80; j++)
            if (b[j] % 64 == 0 && a[j] % 64 == 6 && (9 * a[j] + 10) / 64 < a[0] && 9 * b[j] / 64 <= S) return j;
        return -1;
    }

    // share of x (among 2^bits consecutive x) passing the shifted meeting at some j <= 80
    public static double Shifted(int k, int u, int bits)
    {
        BigInteger[] a = new BigInteger[87], b = new BigInteger[87]; Orbit(k, u, a, b);
        List<int> rows = new List<int>();
        for (int j = 0; j <= 80; j++)
            if (!a[j].IsEven && b[j].IsEven && (a[j] - 1) / 2 < a[0] && b[j] / 2 <= S) rows.Add(j);
        int total = 1 << bits; int good = 0;
        bool[] hit = new bool[total];
        foreach (int j in rows)
        {
            // low 64 bits of w+1 decide q and v mod 4 unless q is huge
            BigInteger mask = (BigInteger.One << 62) - 1;
            ulong c = (ulong)((a[j] + 1) & mask), s = (ulong)(b[j] & mask);
            ulong cur = c;
            for (int x = 0; x < total; x++, cur += s)
            {
                if (hit[x]) continue;
                ulong w1 = cur & ((1UL << 62) - 1);
                if (w1 == 0) continue;
                int q = 0; while ((w1 & 1UL) == 0UL) { w1 >>= 1; q++; }
                if (q < 2 || q > 58) continue;
                ulong v4 = w1 & 3UL; ulong p = (q % 2 == 0) ? 1UL : 3UL;
                if (((p * v4) & 3UL) == 1UL) { hit[x] = true; good++; }
            }
        }
        return (double)good / total;
    }

    public static string Bridge()
    {
        // T^10(927+1024u) = T(1321+1458u) coefficientwise
        BigInteger a = 927, b = 1024; int j;
        for (j = 0; j < 10; j++) { if (!b.IsEven) return "odd slope"; if (a.IsEven) { a /= 2; b /= 2; } else { a = (3 * a + 1) / 2; b = 3 * b / 2; } }
        BigInteger c = 1321, d = 1458; if (!d.IsEven) return "x";
        if (c.IsEven) { c /= 2; d /= 2; } else { c = (3 * c + 1) / 2; d = 3 * d / 2; }
        BigInteger e = 123, f = 256; for (j = 0; j < 8; j++) { if (e.IsEven) { e /= 2; f /= 2; } else { e = (3 * e + 1) / 2; f = 3 * f / 2; } }
        return "bridge " + a + "+" + b + "u vs " + c + "+" + d + "u; 123 class -> " + e + "+" + f + "t";
    }
}

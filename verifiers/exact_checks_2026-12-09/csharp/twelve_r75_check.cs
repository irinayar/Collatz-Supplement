// Partial check of the R75 B table: least origins H_k(x,r), k = 27, 28, by inverse trees.
using System;

public static class R75Top
{
    static ulong[][] H;
    static long nodes;
    static void Visit(ulong n, int e, int r)
    {
        nodes++;
        if (e >= 27 && n < H[e - 27][r]) H[e - 27][r] = n;
        if (e < 28) Visit(2 * n, e + 1, r);
        if (n % 3 == 2) Visit((2 * n - 1) / 3, e, r + 1);
    }
    public static string Run(int lo, int hi)
    {
        long[] keys = new long[2], adj = new long[2], crit = new long[2], ca = new long[2], fail = new long[2], gap = new long[2];
        nodes = 0;
        for (int x = lo; x <= hi; x++)
        {
            H = new ulong[][] { new ulong[130], new ulong[130] };
            for (int i = 0; i < 2; i++) for (int r = 0; r < 130; r++) H[i][r] = ulong.MaxValue;
            Visit((ulong)x, 0, 0);
            for (int i = 0; i < 2; i++)
            {
                int k = i + 27; ulong bound = 1UL << (k + 1); bool missing = false;
                for (int r = 0; r < 128; r++)
                {
                    ulong m = H[i][r];
                    if (m == ulong.MaxValue) { missing = true; continue; }
                    if (missing) gap[i]++;
                    keys[i]++; if (m <= bound) crit[i]++;
                    ulong v = H[i][r + 1];
                    if (v != ulong.MaxValue) { adj[i]++; if (m <= bound && v <= bound) ca[i]++; if (v >= m) fail[i]++; }
                }
            }
        }
        return "x=" + lo + ".." + hi + " nodes " + nodes + "\n k=27 keys " + keys[0] + " adjacent " + adj[0] + " critical " + crit[0] + " critical adjacent " + ca[0] + " failures " + fail[0] + " gaps " + gap[0]
            + "\n k=28 keys " + keys[1] + " adjacent " + adj[1] + " critical " + crit[1] + " critical adjacent " + ca[1] + " failures " + fail[1] + " gaps " + gap[1];
    }
}

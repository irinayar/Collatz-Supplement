// Data for the Collatz XI figures: least origins H_k(x,r) (x=4,5,7; k=27,28), two exact paths, meeting classes.
using System;
using System.Collections.Generic;
using System.Text;

public static class FigData
{
    static ulong[][] H; static long nodes;
    static void Visit(ulong n, int e, int r)
    {
        nodes++;
        if (e >= 27 && n < H[e - 27][r]) H[e - 27][r] = n;
        if (e < 28) Visit(2 * n, e + 1, r);
        if (n % 3 == 2) Visit((2 * n - 1) / 3, e, r + 1);
    }
    // lines "x,k,r,H"; fails is the number of adjacent non-decreases or gaps
    public static List<string> Origins(out long visits, out int fails)
    {
        List<string> lines = new List<string>(); visits = 0; fails = 0;
        foreach (int x in new int[] { 4, 5, 7 })
        {
            H = new ulong[][] { new ulong[100], new ulong[100] };
            for (int i = 0; i < 2; i++) for (int r = 0; r < 100; r++) H[i][r] = ulong.MaxValue;
            nodes = 0; Visit((ulong)x, 0, 0); visits += nodes;
            for (int i = 0; i < 2; i++)
            {
                bool gap = false; ulong prev = ulong.MaxValue;
                for (int r = 0; r < 100; r++)
                {
                    if (H[i][r] == ulong.MaxValue) { gap = true; continue; }
                    if (gap || H[i][r] >= prev) fails++;
                    prev = H[i][r];
                    lines.Add(x + "," + (27 + i) + "," + r + "," + H[i][r]);
                }
            }
        }
        return lines;
    }
    public static string Path(ulong n, int k)
    {
        StringBuilder sb = new StringBuilder(n.ToString());
        for (int i = 0; i < k; i++) { n = (n & 1) == 0 ? n / 2 : (3 * n + 1) / 2; sb.Append(" " + n); }
        return sb.ToString();
    }
}

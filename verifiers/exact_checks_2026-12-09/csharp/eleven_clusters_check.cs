// Checks of the compact-cycle lemmas on actual simple paths of unit states >= 5, cuts Y = 2^h, h >= 2.
using System;
using System.Collections.Generic;
using System.Numerics;

public static class Clusters
{
    public static string Run(int maxStart)
    {
        long paths = 0, cuts = 0, cycles = 0, escape = 0, shortC = 0, deep = 0, bad1 = 0, bad2 = 0, bad3 = 0, bad4 = 0, bad5 = 0, segs = 0;
        for (long n = 7; n <= maxStart; n += 2)
        {
            long v = n; if (v % 3 == 0) v = (3 * v + 1) / 2;
            List<long> p = new List<long>();
            while (v >= 5 && p.Count < 2000) { p.Add(v); v = (v & 1) == 0 ? v / 2 : (3 * v + 1) / 2; }
            if (p.Count < 4) continue;
            paths++;
            long max = 0; foreach (long s in p) if (s > max) max = s;
            for (int h = 2; (1L << h) <= max; h++)
            {
                long Y = 1L << h; cuts++;
                List<int> ups = new List<int>();
                for (int i = 0; i + 1 < p.Count; i++) if (p[i] < Y && p[i + 1] >= Y) ups.Add(i);
                int R = ups.Count - 1; if (R < 1) continue;
                bool[] compact = new bool[R]; int S = 0, t = 0, B = 0, C = 0; bool prevShort = false;
                for (int k = 0; k < R; k++)
                {
                    int a = ups[k], b = ups[k + 1]; cycles++;
                    bool comp = true, above = false;
                    for (int i = a; i <= b; i++) { if (2 * p[i] < Y) { comp = false; } if (p[i] >= 2 * Y) { comp = false; above = true; } }
                    compact[k] = comp;
                    if (!comp)
                    {
                        escape++; C++;
                        // an excursion must give consecutive opposite crossings of the adjacent cut inside the cycle
                        long Z = above ? 2 * Y : Y / 2; int first = -1, second = -1;
                        for (int i = a; i < b; i++)
                        {
                            bool x = above ? (p[i] < Z && p[i + 1] >= Z) : (p[i] >= Z && p[i + 1] < Z);
                            bool y = above ? (p[i] >= Z && p[i + 1] < Z) : (p[i] < Z && p[i + 1] >= Z);
                            if (first < 0 && x) first = i; else if (first >= 0 && second < 0 && y) second = i;
                        }
                        if (second < 0) bad1++;
                    }
                    int len = b - a, e = len - 2;
                    if (e <= 1) { shortC++; if (!comp) bad2++; S++; if (e == 1) t++; if (!prevShort) B++; prevShort = true; } else prevShort = false;
                }
                // signed duration: 7S/10 <= t + B + c
                double c = Y < 64 ? 1.0 : 0.5;
                if (S > 0 && 0.7 * S > t + B + c + 1e-9) bad3++;
                // compact cycles: count of deep starts against A_h, shallow against the cluster bound
                long A = 4; for (int q = 0; q < h / 5; q++) A *= 25; A <<= h % 5;
                int deepHere = 0, shallow = 0;
                for (int k = 0; k < R; )
                {
                    if (!compact[k]) { k++; continue; }
                    int m = k; while (m < R && compact[m]) m++;
                    int end = ups[m];
                    for (int q = k; q < m; q++) if (end - ups[q] >= h) deepHere++; else shallow++;
                    // imbalance of the whole cluster word is at most 2
                    segs++;
                    int L = end - ups[k]; int[] pre = new int[L + 1];
                    for (int i = 0; i < L; i++) pre[i + 1] = pre[i] + (int)(p[ups[k] + i] & 1);
                    for (int w = 1; w <= L && w <= 60; w++)
                    {
                        int lo = 1000, hi = -1;
                        for (int i = 0; i + w <= L; i++) { int d = pre[i + w] - pre[i]; if (d < lo) lo = d; if (d > hi) hi = d; }
                        if (hi - lo > 2) { bad4++; break; }
                    }
                    k = m;
                }
                deep += deepHere;
                if (deepHere > A || R > A + C + ((h - 1) / 2) * (C + 1)) bad5++;
            }
        }
        return "paths " + paths + ", cuts " + cuts + ", cycles " + cycles + ", escape " + escape + ", short " + shortC + ", deep " + deep + ", compact clusters " + segs
            + "; failures: adjacent pair " + bad1 + ", short not compact " + bad2 + ", signed duration " + bad3 + ", imbalance " + bad4 + ", counts " + bad5;
    }
}

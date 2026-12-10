// Compact returns at a cut Y = 2^h: words 10, 110, 101, unique predecessor, shallow-start count; ratios of the sum cap.
using System;
using System.Collections.Generic;
using System.Text;

public static class Inverse
{
    static long T(long n) { return (n & 1L) == 0L ? n / 2 : (3 * n + 1) / 2; }
    static string Word(long n, int len) { StringBuilder s = new StringBuilder(); for (int i = 0; i < len; i++) { s.Append((n & 1L) == 1L ? '1' : '0'); n = T(n); } return s.ToString(); }
    // every n < Y with Y <= T(n): does a compact return exist, with which word; is the end reached from one n only
    public static string Local(int maxH)
    {
        long bad = 0, returns = 0;
        for (int h = 2; h <= maxH; h++)
        {
            long Y = 1L << h; Dictionary<long, long> end = new Dictionary<long, long>();
            for (long n = (2 * Y - 1) / 3; n < Y; n++)
            {
                if (n < 1 || (n & 1L) == 0L || T(n) < Y) continue;
                long v = T(n); int len = 1; bool below = false, done = false;
                while (len <= 8)
                {
                    if (2 * v < Y || v >= 2 * Y) break;
                    if (v < Y) below = true;
                    if (below && v < Y && T(v) >= Y) { done = true; break; }
                    v = T(v); len++;
                }
                if (!done) continue;
                returns++;
                string w = Word(n, len);
                if (w != "10" && w != "110" && w != "101") bad++;
                long old; if (end.TryGetValue(v, out old)) bad++; else end[v] = n;
            }
        }
        return "heights 2.." + maxH + ": compact returns " + returns + ", failures " + bad;
    }
    public static string Paths(int maxStart)
    {
        long paths = 0, cuts = 0, shallowAll = 0, bad = 0;
        for (long n0 = 7; n0 <= maxStart; n0 += 2)
        {
            long v = n0; if (v % 3 == 0) v = T(v);
            List<long> p = new List<long>();
            while (v >= 5 && p.Count < 2000) { p.Add(v); v = T(v); }
            if (p.Count < 3) continue;
            paths++;
            long max = 0; foreach (long s in p) if (s > max) max = s;
            for (int h = 2; (1L << h) <= max; h++)
            {
                long Y = 1L << h; List<int> ups = new List<int>();
                for (int i = 0; i + 1 < p.Count; i++) if (p[i] < Y && p[i + 1] >= Y) ups.Add(i);
                if (ups.Count < 2) continue;
                cuts++;
                int R = ups.Count - 1, C = 0; bool[] comp = new bool[R];
                for (int k = 0; k < R; k++) { bool c = true; for (int i = ups[k]; i <= ups[k + 1]; i++) if (2 * p[i] < Y || p[i] >= 2 * Y) { c = false; break; } comp[k] = c; if (!c) C++; }
                int shallow = 0;
                for (int k = 0; k < R; )
                {
                    if (!comp[k]) { k++; continue; }
                    int m = k; while (m < R && comp[m]) m++;
                    for (int q = k; q < m; q++) if (ups[m] - ups[q] < h) shallow++;
                    k = m;
                }
                shallowAll += shallow;
                int f = (h - 1) / 2; double cap = 0, pw5 = 1, pw3 = 1;
                for (int k = 1; k <= f; k++) { pw5 *= 5.0 / 9.0; pw3 *= 3; cap += Math.Min(C + 1, Math.Floor(Y * pw5) + pw3); }
                if (shallow > cap) bad++;
            }
        }
        return "paths " + paths + ", cuts " + cuts + ", shallow starts " + shallowAll + ", count failures " + bad;
    }
    public static string Ratios()
    {
        StringBuilder sb = new StringBuilder("ratios of the sum cap to f(c+1), c = floor(13*2^(19h/20)):");
        foreach (int h in new int[] { 64, 256, 1024, 8192 })
        {
            int f = (h - 1) / 2; double lc = Math.Log(13.0, 2) + 0.95 * h; double sum = 0;
            for (int k = 1; k <= f; k++)
            {
                double a = h + k * Math.Log(5.0 / 9.0, 2), b = k * Math.Log(3.0, 2);
                double hi = Math.Max(a, b), ln = hi + Math.Log(Math.Pow(2, a - hi) + Math.Pow(2, b - hi), 2);
                sum += ln >= lc ? 1.0 : Math.Pow(2, ln - lc);
            }
            sb.Append(" h=" + h + ":" + (sum / f).ToString("F6"));
        }
        return sb.ToString();
    }
}

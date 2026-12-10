// Adjacent-cut bridges between A=[5,Y), B=[Y,2Y), C=[2Y,inf) on simple paths of unit states >= 5.
using System;
using System.Collections.Generic;

public static class Bridges
{
    static long T(long n) { return (n & 1L) == 0L ? n / 2 : (3 * n + 1) / 2; }
    // (1) all odd unit n < Y which begin an upward bridge, against the description by s = n + 1
    public static string Candidates(int maxH)
    {
        long bad = 0, worst = 0, total = 0; string tight = "";
        for (int h = 3; h <= maxH; h++)
        {
            long Y = 1L << h, count = 0;
            for (long n = 5; n < Y; n++)
            {
                if (n % 3 == 0) continue;
                long a = T(n), b = T(a), c = T(b);
                bool one = a >= Y && a < 2 * Y && b >= 2 * Y;
                bool two = a >= Y && a < 2 * Y && b >= Y && b < 2 * Y && c >= 2 * Y;
                long s = n + 1;
                bool d1 = s % 4 == 0 && 9 * s >= 4 * (2 * Y + 1) && s <= Y && s % 3 != 1;
                bool d2 = s % 8 == 0 && 3 * s >= 2 * (Y + 1) && 9 * s < 4 * (2 * Y + 1) && s % 3 != 1;
                if (one != d1 || two != d2) bad++;
                if (one || two) count++;
            }
            total += count;
            if (27 * (count - 3) > Y) worst++;
            if (h == maxH) tight = "at Y=2^" + maxH + ": " + count + " candidates, Y/27+3 = " + (Y / 27 + 3);
        }
        return "candidate mismatches " + bad + ", heights over the bound " + worst + ", candidates in all " + total + "; " + tight;
    }
    public static string Paths(int maxStart)
    {
        long paths = 0, faces = 0, bridges = 0, legs = 0, bad1 = 0, bad2 = 0, bad3 = 0, bad4 = 0;
        int[] js = new int[] { 5, 12, 31 };
        for (long n0 = 7; n0 <= maxStart; n0 += 2)
        {
            long v = n0; if (v % 3 == 0) v = T(v);
            List<long> p = new List<long>();
            while (v >= 5 && p.Count < 2000) { p.Add(v); v = T(v); }
            if (p.Count < 3) continue;
            paths++;
            long max = 0; foreach (long s in p) if (s > max) max = s;
            for (long Y = 8; 2 * Y <= max; Y *= 2)
            {
                faces++;
                // exterior letters and bridges
                List<int> A = new List<int>(), B = new List<int>(); List<bool> up = new List<bool>();
                int lastExt = -1;
                for (int i = 0; i < p.Count; i++)
                {
                    int side = p[i] < Y ? 0 : (p[i] >= 2 * Y ? 2 : 1);
                    if (side == 1) continue;
                    if (lastExt >= 0 && side != lastExt)
                    {
                        int a = -1, b = i - 1;
                        for (int k = i - 1; k >= 0; k--) { int sk = p[k] < Y ? 0 : (p[k] >= 2 * Y ? 2 : 1); if (sk == lastExt) { a = k; break; } }
                        A.Add(a); B.Add(b); up.Add(side == 2);
                    }
                    lastExt = side;
                }
                int U = 0, D = 0;
                for (int k = 0; k < A.Count; k++)
                {
                    bridges++;
                    if (up[k]) U++; else D++;
                    int d = B[k] - A[k];
                    string w = ""; for (int i = A[k]; i <= B[k]; i++) w += (p[i] & 1L) == 1L ? "1" : "0";
                    if (up[k] ? !(w == "11" || w == "111") : !(w == "00" || w == "010")) bad1++;
                    if (d < 1 || d > 2) bad1++;
                }
                // escape legs counted directly from consecutive crossings
                int upper = 0, lower = 0; List<int> span = new List<int>();
                for (int face = 0; face < 2; face++)
                {
                    long Z = face == 0 ? Y : 2 * Y; int prev = -1; bool prevUp = false, seen = false;
                    for (int i = 0; i + 1 < p.Count; i++)
                    {
                        bool x = (p[i] < Z) != (p[i + 1] < Z);
                        if (prev >= 0)
                        {
                            if (face == 0 ? p[i] >= 2 * Y : p[i] < Y) seen = true;
                        }
                        if (!x) continue;
                        bool isUp = p[i] < Z;
                        if (prev >= 0 && seen && (face == 0 ? prevUp : !prevUp)) { if (face == 0) upper++; else lower++; span.Add(i - prev); }
                        prev = i; prevUp = isUp; seen = false;
                    }
                }
                legs += upper + lower;
                if (upper + lower != Math.Max(0, U + D - 1) || upper > Math.Min(U, D) || lower > Math.Min(U, D)) bad2++;
                if (27 * (U - 3L) > Y) bad4++;
                int t = 0; for (int k = 0; k < A.Count; k++) t += B[k] - A[k] - 1;
                foreach (int j in js)
                {
                    long wsum = 0; foreach (int d in span) wsum += Math.Max(0, j - d);
                    long cap = A.Count < 2 ? 0 : (long)(j - 3) * (A.Count - 1) - Math.Max(0, 2 * t - 2);
                    if (wsum > cap) bad3++;
                }
            }
        }
        return "paths " + paths + ", interfaces " + faces + ", bridges " + bridges + ", escape legs " + legs + "; failures: words " + bad1 + ", leg count " + bad2 + ", weighted cap " + bad3 + ", count bound " + bad4;
    }
    // z = 63, x = 81, q = 244, u = 1079: interior-start candidates at the cuts 128..4096, and actual escape weights (j = 12)
    public static string Sample()
    {
        List<long> P = new List<long>(); long v = 63; while (v != 1079 && P.Count < 200) { P.Add(v); v = T(v); }
        string res = "prefix states " + P.Count;
        List<long> path = new List<long>(); v = 1079; while (v != 244 && path.Count < 200) { path.Add(v); v = T(v); } path.Add(244);
        for (int h = 7; h <= 12; h++)
        {
            long Y = 1L << h; string list = "";
            for (long n = Math.Max(81, (2 * Y - 1 + 2) / 3); n < Y; n++)
            {
                if ((n & 1L) == 0L || n % 3 == 0 || T(n) < Y) continue;
                List<long> s = new List<long>(); s.Add(n); for (int i = 0; i < h; i++) s.Add(T(s[i]));
                bool ok = true; HashSet<long> seen = new HashSet<long>();
                for (int i = 0; i <= h && ok; i++)
                {
                    long a = s[i];
                    if (2 * a < Y || a >= 2 * Y || a < 81 || a % 3 == 0 || a == 244 || P.Contains(a) || !seen.Add(a) || (a == 1079 && i > 0)) ok = false;
                }
                int[] pre = new int[h + 1]; for (int i = 0; i < h; i++) pre[i + 1] = pre[i] + (int)(s[i] & 1L);
                for (int w = 1; w <= h && ok; w++) { int lo = 99, hi = -1; for (int i = 0; i + w <= h; i++) { int c = pre[i + w] - pre[i]; if (c < lo) lo = c; if (c > hi) hi = c; } if (hi - lo > 2) ok = false; }
                for (int i = 0; i <= h && ok; i++)
                {
                    long a = s[i]; if ((a & 1L) == 0L || a == 1079) continue;
                    int m = (int)(a % 9); int d = (m == 1 || m == 4) ? 1 : (m == 5 ? 2 : (m == 7 ? 3 : 0));
                    for (int k = 1; k <= d && ok; k++)
                    {
                        long p2 = a << k;
                        if (P.Contains(p2) || p2 == 244) ok = false;
                        else if (i >= k) { if (s[i - k] != p2) ok = false; }
                        else { for (int t = 0; t <= h; t++) if (s[t] == p2) { ok = false; break; } }
                    }
                }
                if (ok) list += " " + n;
            }
            // actual escape legs at the interface (Y, 2Y)
            long weight = 0;
            for (int face = 0; face < 2; face++)
            {
                long Z = face == 0 ? Y : 2 * Y; int prev = -1; bool prevUp = false, far = false;
                for (int i = 0; i + 1 < path.Count; i++)
                {
                    if (prev >= 0 && (face == 0 ? path[i] >= 2 * Y : path[i] < Y)) far = true;
                    if ((path[i] < Z) == (path[i + 1] < Z)) continue;
                    if (prev >= 0 && far && (face == 0 ? prevUp : !prevUp)) weight += Math.Max(0, 12 - (i - prev));
                    prev = i; prevUp = path[i] < Z; far = false;
                }
            }
            res += "\n Y=" + Y + " candidates:" + (list == "" ? " none" : list) + " ; actual escape weight " + weight;
        }
        return res;
    }
}

// Complete odd-run macros and landing fans on the sample z=63, x=81, u=1079, q=244, interfaces h=7..13.
using System;
using System.Collections.Generic;

public static class RunFans
{
    const long X = 81, Q = 244, U = 1079;
    static long T(long n) { return (n & 1L) == 0L ? n / 2 : (3 * n + 1) / 2; }
    class Cand { public long v, w; public List<int> I = new List<int>(); }
    public static string Run()
    {
        HashSet<long> F = new HashSet<long>(); long s = 63; while (s != U && F.Count < 200) { F.Add(s); s = T(s); }
        Dictionary<long, List<Cand>> fans = new Dictionary<long, List<Cand>>(); int count = 0;
        for (long v = X; v < 8192; v++)
        {
            if ((v & 1L) == 0L || v % 3 == 0 || F.Contains(v)) continue;
            // compulsory macro: odd run, then halvings to the next odd state or to q
            List<long> m = new List<long>(); if (v != U) m.Add(2 * v);
            long a = v; m.Add(a);
            while ((a & 1L) == 1L) { a = T(a); m.Add(a); }
            long peak = a;
            while ((a & 1L) == 0L && a != Q) { a = T(a); m.Add(a); }
            long w = a;
            bool ok = true; HashSet<long> seen = new HashSet<long>();
            for (int i = 0; i < m.Count && ok; i++)
            {
                long y = m[i];
                if (y < X || y % 3 == 0 || F.Contains(y) || !seen.Add(y) || (y == U && !(i == 0 && v == U)) || (y == Q && i != m.Count - 1)) ok = false;
            }
            // forced even predecessors (at most six) of every odd state other than u
            for (int i = 0; i < m.Count && ok; i++)
            {
                long y = m[i]; if ((y & 1L) == 0L || y == U) continue;
                long cur = y; int back = i;
                for (int k = 0; k < 6 && ok; k++)
                {
                    if (cur == U) break;
                    bool oddAlt = (2 * cur - 1) % 3 == 0;
                    if (oddAlt) { long o = (2 * cur - 1) / 3; oddAlt = (o & 1L) == 1L && o >= X && o % 3 != 0 && !F.Contains(o) && o != Q; }
                    if (oddAlt) break;
                    long pre = 2 * cur; back--;
                    if (F.Contains(pre) || pre == Q) ok = false;
                    else if (back >= 0) { if (m[back] != pre) ok = false; }
                    else if (seen.Contains(pre)) ok = false;
                    cur = pre;
                }
            }
            if (!ok) continue;
            Cand c = new Cand(); c.v = v; c.w = w;
            for (int h = 7; h <= 13; h++) if (v < (1L << h) && peak >= (1L << (h + 1))) c.I.Add(h);
            if (c.I.Count == 0) continue;
            count++;
            if (!fans.ContainsKey(w)) fans[w] = new List<Cand>();
            fans[w].Add(c);
        }
        int[] old = { 3, 7, 18, 36, 76, 152, 304 };
        string res = "candidates " + count + ", landing fans " + fans.Count;
        int[] plain = new int[7], cap = new int[7];
        for (int h = 7; h <= 13; h++)
        {
            int n = 0; foreach (List<Cand> f in fans.Values) { foreach (Cand c in f) if (c.I.Contains(h)) { n++; break; } }
            plain[h - 7] = Math.Min(n, old[h - 7]);
            double[] lam = new double[14]; lam[h] = 1;
            cap[h - 7] = (int)Math.Min(Dp(fans, lam, 11), old[h - 7]);
        }
        res += "\nfan caps " + string.Join(",", plain) + "\nwith both capacities b=11: " + string.Join(",", cap);
        double[] one = new double[14], dy = new double[14]; for (int h = 7; h <= 13; h++) { one[h] = 1; dy[h] = 1 << (13 - h); }
        res += "\njoint, unweighted: without capacities " + Dp(fans, one, 1000) + ", with " + Dp(fans, one, 11) + "; dyadic: without " + Dp(fans, dy, 1000) + ", with " + Dp(fans, dy, 11);
        return res;
    }
    // at most one candidate per fan; at most b chosen origins below 1000 and at most b chosen odd landings below 1000
    static double Dp(Dictionary<long, List<Cand>> fans, double[] lam, int b)
    {
        if (b >= 1000)
        {
            double sum = 0;
            foreach (List<Cand> f in fans.Values) { double best = 0; foreach (Cand c in f) { double L = 0; foreach (int h in c.I) L += lam[h]; if (L > best) best = L; } sum += best; }
            return sum;
        }
        double[,] v = new double[b + 1, b + 1];
        foreach (List<Cand> f in fans.Values)
        {
            double[,] next = (double[,])v.Clone();
            foreach (Cand c in f)
            {
                double L = 0; foreach (int h in c.I) L += lam[h]; if (L == 0) continue;
                int di = c.v < 1000 ? 1 : 0, dj = (c.w < 1000 && (c.w & 1L) == 1L) ? 1 : 0;
                for (int i = 0; i + di <= b; i++) for (int j = 0; j + dj <= b; j++) if (v[i, j] + L > next[i + di, j + dj]) next[i + di, j + dj] = v[i, j] + L;
            }
            v = next;
        }
        double m = 0; foreach (double d in v) if (d > m) m = d; return m;
    }
}

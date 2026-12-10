// (1) Step 41: children n = N + S*h (stride 64*S), direct descents and fixed affine smaller origins (partner <= 14), s <= 104.
// (2) Literal greedy boundaries: disjoint supports [p, i+2] with reciprocal weight above kappa/n on actual normalized hits.
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

public static class Step41Junct
{
    static BigInteger stride, n0; static long visits; static List<string> hits = new List<string>(); static int H, Sx;
    static void Dfs(BigInteger A, BigInteger Q, int depth, string word)
    {
        visits++;
        if (depth >= 1 && Q <= stride && A.Sign > 0 && A < n0) hits.Add(H + ":" + Sx + ":" + depth + ":" + word);
        if (depth == 14) return;
        Dfs(A << 1, Q << 1, depth + 1, "0" + word);
        if ((Q % 3).IsZero) { BigInteger num = (A << 1) - 1; if ((num % 3).IsZero) Dfs(num / 3, (Q << 1) / 3, depth + 1, "1" + word); }
    }
    public static string Step41()
    {
        BigInteger N = BigInteger.Parse("1306224645636967") + BigInteger.Parse("324259173170675712") * 100663434;
        BigInteger S = BigInteger.Parse("231029321891594808422774159179776"); stride = 64 * S; hits.Clear(); visits = 0;
        SortedDictionary<int, int> desc = new SortedDictionary<int, int>();
        for (H = 0; H < 64; H++)
        {
            n0 = N + S * H; BigInteger x = n0, y = stride;
            for (Sx = 1; Sx <= 104; Sx++)
            {
                if (!y.IsEven) throw new Exception("parity");
                if (x.IsEven) { x >>= 1; y >>= 1; } else { x = (3 * x + 1) >> 1; y = (3 * y) >> 1; }
                if (x < n0 && y <= stride && !desc.ContainsKey(H)) desc[H] = Sx;
                Dfs(x, y, 0, "");
            }
        }
        SortedSet<int> covered = new SortedSet<int>(desc.Keys), meet = new SortedSet<int>();
        foreach (string h in hits) { int k = int.Parse(h.Split(':')[0]); covered.Add(k); meet.Add(k); }
        string d = ""; foreach (KeyValuePair<int, int> p in desc) d += " " + p.Key + "@" + p.Value;
        List<int> only = new List<int>(); foreach (int k in meet) if (!desc.ContainsKey(k)) only.Add(k);
        string first = ""; foreach (int k in only) foreach (string h in hits) if (h.StartsWith(k + ":")) { first += " " + h; break; }
        return "N=" + N + " visits " + visits + " meetings " + hits.Count + "; descents:" + d + "; covered " + covered.Count + " [" + string.Join(",", new List<int>(covered).ConvertAll(delegate(int v) { return v.ToString(); }).ToArray()) + "]; meeting-only:" + first;
    }
    static long T(long n) { return (n & 1L) == 0L ? n / 2 : (3 * n + 1) / 2; }
    static bool Balanced(List<int> w, int s, int e)
    {
        int n = e - s; int[] pre = new int[n + 1]; for (int i = 0; i < n; i++) pre[i + 1] = pre[i] + w[s + i];
        for (int len = 1; len <= n; len++) { int lo = 999, hi = -1; for (int i = 0; i + len <= n; i++) { int c = pre[i + len] - pre[i]; if (c < lo) lo = c; if (c > hi) hi = c; } if (hi - lo > 1) return false; }
        return true;
    }
    public static string Junctions(int maxStart)
    {
        long paths = 0, supports = 0, overlap = 0, weight = 0, shape = 0;
        for (long n = 7; n <= maxStart; n += 2)
        {
            long v = n; if (v % 3 == 0) v = T(v);
            List<long> p = new List<long>(); long q = -1;
            // a simple stretch of units >= 5, ending at an even state congruent to 1 mod 3
            while (v >= 5 && p.Count < 400) { p.Add(v); if (p.Count > 8 && v % 3 == 1 && (v & 1L) == 0L && v < 3 * p[0]) { q = v; break; } v = T(v); }
            if (q < 0 && p.Count < 12) continue;
            if (q < 0) { while (p.Count > 1 && ((p[p.Count - 1] & 1L) == 1L || p[p.Count - 1] % 3 != 1)) p.RemoveAt(p.Count - 1); }
            if (p.Count < 8) continue;
            paths++;
            List<int> w = new List<int>(); for (int i = 0; i + 1 < p.Count; i++) w.Add((int)(p[i] & 1L));
            int start = 0; int lastEnd = -1;
            while (start < w.Count)
            {
                int end = start + 1; while (end < w.Count && Balanced(w, start, end + 1)) end++;
                if (end >= w.Count) break;
                int i0 = end;
                if (w[i0] == 1)
                {
                    int d = 0; while (i0 - 1 - d >= 0 && w[i0 - 1 - d] == 0) d++;
                    int pos = i0 - d - 1; int L = end - start;
                    if (pos < start || L < 2 * d + 3 || i0 + 2 >= p.Count) shape++;
                    else
                    {
                        supports++;
                        if (pos <= lastEnd) overlap++;
                        lastEnd = i0 + 2;
                        double sum = 0; for (int k = pos; k <= i0 + 2; k++) sum += (double)p[i0] / p[k];
                        double x = 5; double kappa = 2 + 2 * x / (3 * x + 1) + 4 * x / (9 * x + 5);
                        if (!(sum > kappa)) weight++;
                    }
                }
                start = end;
            }
        }
        return "paths " + paths + ", literal odd boundaries " + supports + ", shape failures " + shape + ", overlaps " + overlap + ", weights not above 121/40: " + weight;
    }
}

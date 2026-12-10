// Open classes r mod 2^k. (2) ternary residues n mod 3^8 excluded by the verified certificates: common to all
// classes and extra per class. (3) later-state meeting: a run 1^q 00 starting at p with 3^(a_p) < 2^(p+1).
// Shares of letter words through step T with no coefficient crossing (mode 0), also no such run at p = 0
// (mode 1), or at any p (mode 2); times (1 - t). Checked against direct enumeration of 16-letter words.
// (4) classes whose next letter must be 1. Also the threshold from which m < n.
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

public static class Necessary
{
    static bool Eligible(int a, int p) { return a * Math.Log(3) < (p + 1) * Math.Log(2); }
    // state: odd count a, run state st: 0 none, 1 run (not eligible), 2 run (eligible), 3 zero after run, 4 zero after eligible run
    static bool Step(ref int a, ref int st, int j, int bit, int mode)
    {
        if (bit == 1)
        {
            if (st != 1 && st != 2) st = (mode == 2 && Eligible(a, j)) || (mode == 1 && j == 0) ? 2 : 1;
            a++;
        }
        else
        {
            if (st == 4) return false;
            if (st == 1) st = 3; else if (st == 2) st = 4; else st = 0;
        }
        return a * Math.Log(3) > (j + 1) * Math.Log(2);
    }
    static int[] Word(long r, int k)
    {
        int[] w = new int[k]; long x = r;
        for (int j = 0; j < k; j++) { w[j] = (int)(x & 1); x = w[j] == 1 ? (3 * x + 1) >> 1 : x >> 1; }
        return w;
    }
    static double Share(int[] head, int T, int mode)
    {
        int a = 0, st = 0;
        for (int j = 0; j < head.Length && j < T; j++) if (!Step(ref a, ref st, j, head[j], mode)) return 0;
        Dictionary<int, double> cur = new Dictionary<int, double>(); cur[a * 8 + st] = 1;
        for (int j = head.Length; j < T; j++)
        {
            Dictionary<int, double> next = new Dictionary<int, double>();
            foreach (KeyValuePair<int, double> kv in cur)
                for (int bit = 0; bit < 2; bit++)
                {
                    int aa = kv.Key / 8, ss = kv.Key % 8;
                    if (!Step(ref aa, ref ss, j, bit, mode)) continue;
                    double v; next.TryGetValue(aa * 8 + ss, out v); next[aa * 8 + ss] = v + kv.Value / 2;
                }
            cur = next;
        }
        double s = 0; foreach (double v in cur.Values) s += v; return s;
    }
    // direct definition: some p with letters p.. = 1^q 0 0 (all within T) and 3^(a_p) < 2^(p+1)
    static bool Allowed(int[] w)
    {
        int a = 0;
        for (int j = 0; j < w.Length; j++) { a += w[j]; if (!(a * Math.Log(3) > (j + 1) * Math.Log(2))) return false; }
        int ap = 0;
        for (int p = 0; p < w.Length; p++)
        {
            if (w[p] == 1 && Eligible(ap, p))
            {
                int q = p; while (q < w.Length && w[q] == 1) q++;
                if (q + 1 < w.Length && w[q] == 0 && w[q + 1] == 0) return false;
            }
            ap += w[p];
        }
        return true;
    }
    public static string Run(long[][] boxes, string[] certs, string commonList)
    {
        Dictionary<string, bool[]> marks = new Dictionary<string, bool[]>();
        for (int i = 1; i < certs.Length; i++)
        {
            if (certs[i].Length == 0) continue;
            string[] f = certs[i].Split(',');
            long mod = long.Parse(f[0]), r = long.Parse(f[1]), v0 = long.Parse(f[6]); int h = int.Parse(f[7]);
            long p3 = 1; for (int s = 0; s < h; s++) p3 *= 3;
            string key = mod + ":" + r; if (!marks.ContainsKey(key)) marks[key] = new bool[6561];
            for (long v = v0; v < 6561; v += p3) marks[key][(r + mod * v) % 6561] = true;
        }
        bool[] common = new bool[6561]; for (int i = 0; i < 6561; i++) common[i] = true;
        foreach (long[] box in boxes) { bool[] m = marks[box[1] + ":" + box[0]]; for (int i = 0; i < 6561; i++) common[i] &= m[i]; }
        int nc = 0; foreach (bool b in common) if (b) nc++;
        bool[] listed = new bool[6561];
        foreach (string item in commonList.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries))
        { string[] f = item.Split('/'); int a = int.Parse(f[0]), q = int.Parse(f[1]); for (int x = a; x < 6561; x += q) listed[x] = true; }
        int diff = 0; for (int i = 0; i < 6561; i++) if (listed[i] != common[i]) diff++;
        int mod9bad = 0; for (int i = 0; i < 6561; i++) { int m9 = i % 9; if ((m9 == 2 || m9 == 4 || m9 == 5 || m9 == 8) && !common[i]) mod9bad++; }
        int extraBoxes = 0; double maxExtra = 0;
        double[][] worst = { new double[3], new double[3], new double[3] }; int[] Ts = { 32, 100, 300 };
        double[] lo = { 9, 9, 9 }, hi = { 0, 0, 0 }; int improved32 = 0, k005changes = 0, forced = 0, enumBad = 0;
        foreach (long[] box in boxes)
        {
            long r = box[0], mod = box[1]; int k = 0; while ((1L << k) < mod) k++;
            bool[] m = marks[mod + ":" + r]; int cnt = 0; foreach (bool b in m) if (b) cnt++;
            double t = cnt / 6561.0, extra = (cnt - nc) / 6561.0; if (cnt > nc) extraBoxes++; maxExtra = Math.Max(maxExtra, extra);
            int[] head = Word(r, k);
            bool changed005 = false, all = true;
            for (int s = 0; s < 3; s++)
            {
                double s0 = Share(head, Ts[s], 0), s1 = Share(head, Ts[s], 1), s2 = Share(head, Ts[s], 2);
                double[] val = { (1 - t) * s0, (1 - t) * s1, (1 - t) * s2 };
                for (int q = 0; q < 3; q++) worst[s][q] = Math.Max(worst[s][q], val[q]);
                if (s1 < s0 - 1e-15) changed005 = true;
                if (!(s2 < s0)) all = false;
                if (s0 > 0) { double ratio = s2 / s0; lo[s] = Math.Min(lo[s], ratio); hi[s] = Math.Max(hi[s], ratio); }
            }
            if (changed005) k005changes++; if (all) improved32++;
            int aa = 0, st = 0; for (int j = 0; j < k; j++) Step(ref aa, ref st, j, head[j], 2);
            int a0 = aa, s0b = st; if (!Step(ref a0, ref s0b, k, 0, 2)) forced++;
            // enumeration at 16 letters
            long good = 0, total = 1L << (16 - k);
            for (long e = 0; e < total; e++)
            {
                int[] w = new int[16]; Array.Copy(head, w, k);
                for (int j = k; j < 16; j++) w[j] = (int)((e >> (j - k)) & 1);
                if (Allowed(w)) good++;
            }
            if (Math.Abs((double)good / total - Share(head, 16, 2)) > 1e-12) enumBad++;
        }
        StringBuilder sb = new StringBuilder();
        sb.Append("common excluded " + (100.0 * nc / 6561).ToString("F4") + "% ; listed classes differ in " + diff + " residues; 2,4,5,8 mod 9 not excluded " + mod9bad + "; boxes with extra " + extraBoxes + ", largest extra " + (100 * maxExtra).ToString("F4") + "%");
        for (int s = 0; s < 3; s++) sb.Append("\nT=" + Ts[s] + " worst candidate % none/K005/K232 " + (100 * worst[s][0]).ToString("G6") + " / " + (100 * worst[s][1]).ToString("G6") + " / " + (100 * worst[s][2]).ToString("G6") + "; covered " + (100 - 100 * worst[s][2]).ToString("F7") + "; ratio " + lo[s].ToString("F3") + "-" + hi[s].ToString("F3"));
        sb.Append("\nboxes improved at all T " + improved32 + "; changed by K005 " + k005changes + "; next letter forced 1: " + forced + "; enumeration mismatches " + enumBad);
        // threshold: n above (a 3^(a-1) - 2^p) / (2^(p+1) - 3^a) for eligible non-crossing prefixes, 1 <= p < 300
        BigInteger best = 0; int at = 0;
        for (int p = 1; p < 300; p++)
        {
            BigInteger two = BigInteger.One << p, three = 1; int a = 0;
            while (three <= two) { three *= 3; a++; }
            if (three >= two * 2) continue;
            BigInteger bound = (a * (three / 3) - two) / (two * 2 - three) + 1;
            if (bound > best) { best = bound; at = p; }
        }
        sb.Append("\nm < n for n above " + best + " (largest at p = " + at + ")");
        return sb.ToString();
    }
    // sampled members with an eligible run within 'depth' letters and n > from: check T^(p+q+2)(n) = T^(q+1)(m), 0 < m < n
    public static string Sample(long[][] boxes, int depth, long from, int per)
    {
        int tests = 0, bad = 0;
        foreach (long[] box in boxes)
        {
            int got = 0;
            for (long v = 0; v < 20000 && got < per; v++)
            {
                long n = box[0] + box[1] * v; if (n <= from) continue;
                long x = n; int a = 0;
                for (int p = 0; p < depth; p++)
                {
                    if ((x & 1) == 1 && Eligible(a, p))
                    {
                        long y = x; int q = 0; while ((y & 1) == 1) { y = (3 * y + 1) >> 1; q++; }
                        long y1 = y >> 1;
                        if ((y & 1) == 0 && (y1 & 1) == 0)
                        {
                            long z2 = y1 >> 1, m = (x - 1) / 2, u = m;
                            for (int i = 0; i < q + 1; i++) u = (u & 1) == 1 ? (3 * u + 1) >> 1 : u >> 1;
                            tests++; got++; if (!(m > 0 && m < n && u == z2)) bad++;
                            break;
                        }
                    }
                    if ((x & 1) == 1) { a++; x = (3 * x + 1) >> 1; } else x >>= 1;
                }
            }
        }
        return "sampled meetings " + tests + " failures " + bad;
    }
}

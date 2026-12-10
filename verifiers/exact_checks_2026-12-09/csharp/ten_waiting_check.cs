// Independent check of the 2026-12-04 18:16 waiting-time report. Exact integers.
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

public static class WaitCheck
{
    static BigInteger T(BigInteger n) { return n.IsEven ? n / 2 : (3 * n + 1) / 2; }

    // all eligible hits of z: step, end value, number of even inputs so far; also first step with state < z+2
    public static string Hits(string zs)
    {
        BigInteger z = BigInteger.Parse(zs); BigInteger n = z, top = T(z), min = -1; int step = 0, ev = 0;
        HashSet<BigInteger> seen = new HashSet<BigInteger>();
        List<string> hits = new List<string>(); StringBuilder word = new StringBuilder(); List<int> times = new List<int>(); List<int> evens = new List<int>();
        while (true)
        {
            word.Append(n.IsEven ? '0' : '1'); if (n.IsEven) ev++;
            n = T(n); step++;
            if (min < 0 || n < min) min = n;
            if (n % 6 == 4)
            {
                BigInteger x = (n - 1) / 3;
                if (x >= 5 && x > z && x <= top && min >= x && !seen.Contains(n)) { times.Add(step); evens.Add(ev); hits.Add(step + ":" + n); }
            }
            seen.Add(n);
            if (n < z + 2) break;
            if (step > 100000) break;
        }
        StringBuilder sb = new StringBuilder("times");
        for (int i = 0; i < times.Count; i++) sb.Append(" " + times[i] + "(E" + evens[i] + ")");
        sb.Append(" exit " + step);
        for (int i = 1; i < times.Count; i++)
        {
            string w = word.ToString().Substring(times[i - 1], times[i] - times[i - 1]);
            sb.Append(" gap " + (times[i] - times[i - 1]) + " E" + (evens[i] - evens[i - 1]) + " D" + Imbalance(w));
        }
        return sb.ToString();
    }

    public static int Imbalance(string w)
    {
        int m = w.Length; int[] p = new int[m + 1]; for (int i = 0; i < m; i++) p[i + 1] = p[i] + (w[i] == '1' ? 1 : 0);
        int best = 0;
        for (int l = 1; l <= m; l++)
        {
            int lo = int.MaxValue, hi = int.MinValue;
            for (int i = 0; i + l <= m; i++) { int c = p[i + l] - p[i]; if (c < lo) lo = c; if (c > hi) hi = c; }
            if (hi - lo > best) best = hi - lo;
        }
        return best;
    }

    // |h a - j b| <= (j+h-gcd) D on every pair of factors of every word of length <= len
    public static string Drift(int len)
    {
        long cases = 0, bad = 0;
        for (int m = 1; m <= len; m++)
            for (int mask = 0; mask < (1 << m); mask++)
            {
                int[] p = new int[m + 1]; char[] cw = new char[m];
                for (int i = 0; i < m; i++) { int b = (mask >> i) & 1; p[i + 1] = p[i] + b; cw[i] = b == 1 ? '1' : '0'; }
                int D = Imbalance(new string(cw));
                for (int j = 1; j <= m; j++)
                {
                    int g = j, t = m; while (t != 0) { int r = g % t; g = t; t = r; }
                    cases++;
                    if (Math.Abs((long)m * p[j] - (long)j * p[m]) > (long)(m - g) * D) bad++;
                }
            }
        return "prefix drift cases " + cases + " bad " + bad;
    }

    public static string HStar(long F, long U, int D)
    {
        BigInteger K = BigInteger.Pow(BigInteger.Pow(3, D) * U, 6);
        BigInteger lo = 1, hi = 2;
        while ((F - 1) * BigInteger.Pow(hi, 6) <= K * (hi + 1)) hi *= 2;
        while (hi - lo > 1) { BigInteger mid = (lo + hi) / 2; if ((F - 1) * BigInteger.Pow(mid, 6) <= K * (mid + 1)) lo = mid; else hi = mid; }
        BigInteger span = lo - F + 1; int l = 0; while ((BigInteger.One << l) < span) l++;
        return "H*=" + lo + " balanced horizon " + (2 * l);
    }

    // observation-time test: which even counts E in [0,d] satisfy 7L 2^d < 8 y 3^(d-E) and y 3^(d-E) <= U 2^d
    public static string Phase(string zs, string ys, string vs, int d)
    {
        BigInteger z = BigInteger.Parse(zs), y = BigInteger.Parse(ys);
        BigInteger L = vs == "" ? 3 * z + 7 : BigInteger.Parse(vs), U = vs == "" ? (9 * z + 5) / 2 : BigInteger.Parse(vs);
        List<int> ok = new List<int>();
        for (int E = 0; E <= d; E++)
        {
            BigInteger val = y * BigInteger.Pow(3, d - E), two = BigInteger.One << d;
            if (7 * L * two < 8 * val && val <= U * two) ok.Add(E);
        }
        return "d=" + d + (vs == "" ? " any" : " named") + " permits [" + string.Join(",", ok) + "]";
    }

    // cutoffs for a possible exception with budget E <= maxE
    public static string Cutoffs(int maxE)
    {
        BigInteger bestA = 0, bestG = 0, bestD = 0; int atA = 0, atG = 0, atD = 0;
        BigInteger pow3j = 1; int f = 0; BigInteger pow3f = 1; // f = floor(j*beta): largest f with 3^f < 2^f 3^j
        for (int j = 1; j <= maxE + 1; j++)
        {
            pow3j *= 3;
            while (pow3f * 3 < (pow3j << (f + 1))) { pow3f *= 3; f++; }
            BigInteger D = pow3j << f, B0 = pow3f, diff = D - B0;
            // absolute: j = E+1, odd count at most f-E
            int E = j - 1;
            if (E >= 1 && E <= maxE) { int b = f - E; BigInteger F = (b * D - 1) / (3 * diff); if (F > bestA) { bestA = F; atA = E; } }
            // gaps: j = E
            E = j;
            if (E >= 2 && E <= maxE)
            {
                int b = f - 1 - E; BigInteger F = (b * D - 1) / (3 * diff) - 2; if (F > bestG) { bestG = F; atG = E; }
                int b2 = f - E; BigInteger F2 = (b2 * D - 1) / (3 * diff) - 2; if (F2 > bestD) { bestD = F2; atD = E; }
            }
        }
        return "absolute " + bestA + " at E=" + atA + "; short gap " + bestG + " at E=" + atG + "; rising low gap " + bestD + " at E=" + atD;
    }

    // exhaustive scan of odd sources up to limit
    public static string Scan(long limit)
    {
        double beta = Math.Log(3.0) / Math.Log(1.5);
        int[] lo = new int[1000], hi = new int[1000], abs = new int[1000];
        double closest = 1.0;
        for (int e = 1; e < 1000; e++)
        {
            double v = e * beta; lo[e] = (int)Math.Floor(v); hi[e] = lo[e] + 1; abs[e] = (int)Math.Floor((e + 1) * beta) + 1;
            double fr = v - Math.Floor(v); closest = Math.Min(closest, Math.Min(fr, 1 - fr));
        }
        long sources = 0, hitsN = 0, pairs = 0, withHits = 0, badA = 0, badG = 0, badDir = 0, maxVisit = 0; int maxExit = 0, maxE = 0;
        long[] seenEnds = new long[512];
        for (long z = 3; z <= limit; z += 4)
        {
            sources++;
            long n = z, top = (3 * z + 1) / 2, min = long.MaxValue; int step = 0, ev = 0, prevStep = 0, prevEv = 0, count = 0; long prevEnd = 0;
            while (true)
            {
                if ((n & 1L) == 0L) { ev++; n >>= 1; } else { if (n > 3000000000000000000L) throw new Exception("overflow"); n = (3 * n + 1) >> 1; }
                step++;
                if (n < z + 2) break;
                if (n < min) min = n;
                if (n > maxVisit) maxVisit = n;
                if ((n & 1L) == 0L && n % 3 == 1)
                {
                    long x = (n - 1) / 3;
                    if (x >= 5 && x > z && x <= top && min >= x)
                    {
                        bool fresh = true; for (int i = 0; i < count; i++) if (seenEnds[i] == n) { fresh = false; break; }
                        if (fresh)
                        {
                            seenEnds[count++] = n; hitsN++; if (ev > maxE) maxE = ev;
                            if (ev < 1 || step != abs[ev]) badA++;
                            if (count > 1)
                            {
                                pairs++; int E = ev - prevEv, d = step - prevStep;
                                if (E < 1 || (d != lo[E] && d != hi[E])) badG++;
                                else if ((d == lo[E] && n >= prevEnd) || (d == hi[E] && n <= prevEnd)) badDir++;
                            }
                            prevStep = step; prevEv = ev; prevEnd = n;
                        }
                    }
                }
                if (step > 5000) throw new Exception("long");
            }
            if (count > 0) withHits++;
            if (step > maxExit) maxExit = step;
        }
        return "sources(3 mod 4) " + sources + " hits " + hitsN + " pairs " + pairs + " sourcesWithHits " + withHits + " badTime " + badA + " badGap " + badG + " badDirection " + badDir + " maxExit " + maxExit + " maxEvenAtHit " + maxE + " maxVisited " + maxVisit + " closestFraction " + closest;
    }

    static BigInteger Residue(string w)
    {
        BigInteger r = 0;
        for (int i = 0; i < w.Length; i++)
        {
            BigInteger n = r; for (int j = 0; j < i; j++) n = T(n);
            if (n.IsEven == (w[i] == '1')) r += BigInteger.One << i;
        }
        return r;
    }
    static string Rep(char c, int k) { return new string(c, k); }

    // random schedules of even budgets (report's table of words) and of waits (joint construction)
    public static string Schedules(int trials)
    {
        Random rng = new Random(7); double beta = Math.Log(3.0) / Math.Log(1.5);
        int good = 0, bad = 0;
        for (int t = 0; t < trials; t++)
        {
            int k = rng.Next(1, 5); StringBuilder w = new StringBuilder(); int S = 0, prev = 0; List<int> marks = new List<int>();
            for (int i = 0; i < k; i++)
            {
                int E = i == 0 ? rng.Next(1, 9) : rng.Next(2, 9); S += E;
                int m = (int)Math.Ceiling((S + 1) * beta); int a = m - prev - E;
                if (i == 0) w.Append(E % 2 == 1 ? Rep('1', a) + Rep('0', E) : Rep('1', a - 1) + "01" + Rep('0', E - 1));
                else w.Append(E % 2 == 0 ? "0" + Rep('1', a) + Rep('0', E - 1) : "0" + Rep('1', a - 1) + "01" + Rep('0', E - 2));
                if (w.Length != m) return "length mismatch";
                prev = m; marks.Add(m);
            }
            if (Check(w.ToString(), marks)) good++; else bad++;
        }
        int jg = 0, jb = 0, tried = 0; double eta = 1.0 / beta;
        while (jg + jb < trials && tried < 200000)
        {
            tried++;
            int s = rng.Next(1, 4); int[] d = new int[s]; for (int i = 0; i < s; i++) d[i] = rng.Next(5, 40);
            double[] pt = new double[s + 1]; int D = 0; for (int i = 1; i <= s; i++) { D += d[i - 1]; pt[i] = eta * D - Math.Floor(eta * D); }
            // lifts in one arc of length eta
            double[] S = null;
            for (int c = 0; c <= s && S == null; c++)
            {
                double[] q = new double[s + 1]; double max = 0; for (int i = 0; i <= s; i++) { q[i] = pt[i] - pt[c]; if (q[i] < 0) q[i] += 1; if (q[i] > max) max = q[i]; }
                if (max < eta) { S = new double[s + 1]; for (int i = 0; i <= s; i++) S[i] = q[i] - q[0]; }
            }
            if (S == null) continue;
            // first block: odd number e of halvings with R*3^S_i in (3,9/2) for every mark
            double lo = double.MinValue, hi = double.MaxValue;
            for (int i = 0; i <= s; i++) { lo = Math.Max(lo, 1 - S[i]); hi = Math.Min(hi, 1 + eta - S[i]); }
            int found = 0;
            for (int e = 1; e < 400 && found == 0; e += 2)
            {
                int m = (int)Math.Ceiling((e + 1) * beta); double lr = 1 + (m - (e + 1) * beta) * eta;
                if (lr > lo + 0.002 && lr < hi - 0.002 && m - e >= 1) found = e;
            }
            if (found == 0) continue;
            int m0 = (int)Math.Ceiling((found + 1) * beta);
            StringBuilder w = new StringBuilder(Rep('1', m0 - found) + Rep('0', found)); List<int> marks = new List<int>(); marks.Add(m0);
            for (int i = 1; i <= s; i++)
            {
                int e = (int)Math.Round(d[i - 1] * eta - (S[i] - S[i - 1])); int b = d[i - 1] - e;
                w.Append(e % 2 == 0 ? "0" + Rep('1', b) + Rep('0', e - 1) : "0110" + Rep('1', b - 2) + Rep('0', e - 2));
                marks.Add(marks[marks.Count - 1] + d[i - 1]);
                if (w.Length != marks[marks.Count - 1]) return "joint length mismatch d=" + d[i - 1] + " e=" + e;
            }
            if (w.Length > 700) continue;
            if (Check(w.ToString(), marks)) jg++; else jb++;
        }
        return "budget schedules good " + good + " bad " + bad + "; joint schedules good " + jg + " bad " + jb;
    }
    static bool Check(string word, List<int> marks)
    {
        string full = word + "0"; BigInteger r = Residue(full); BigInteger mod = BigInteger.One << full.Length;
        for (int j = 0; j < 400; j++)
        {
            BigInteger z = r + mod * ((BigInteger.One << 60) + j);
            BigInteger y = z; for (int i = 0; i < word.Length; i++) y = T(y);
            if (y % 64 != 6) continue;
            string h = Hits(z.ToString());
            string want = "times"; int ev = 0, at = 0;
            foreach (int m in marks) { for (; at < m; at++) if (word[at] == '0') ev++; want += " " + m + "(E" + ev + ")"; }
            return h.StartsWith(want + " exit");
        }
        return false;
    }
}

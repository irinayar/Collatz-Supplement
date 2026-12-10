// Independent check of the 2026-12-04 17:52 gap-gate, landing-pool, two-run decision
// and all-height occupation claims. Exact integers only (BigInteger where needed).
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

public static class GatesCheck
{
    static long T(long n) { return (n & 1L) == 0L ? n / 2L : (3L * n + 1L) / 2L; }
    static BigInteger Gcd(BigInteger a, BigInteger b) { return BigInteger.GreatestCommonDivisor(a, b); }
    static string Frac(BigInteger n, BigInteger d) { BigInteger g = Gcd(n, d); return (n / g) + "/" + (d / g); }
    static BigInteger P(int b, int e) { return BigInteger.Pow(b, e); }

    // R = sum 2^{d_i}/3^{i+1} for odd positions d_i, as numerator over 3^count
    static void AddR(ref BigInteger num, ref int count, int pos) { num = num * 3 + P(2, pos); count++; }

    public static string Gates()
    {
        StringBuilder sb = new StringBuilder();
        List<long> prefix = new List<long>(); long s = 63; while (s != 1079) { prefix.Add(s); s = T(s); }
        HashSet<long> pre = new HashSet<long>(prefix);
        sb.AppendLine("prefix length " + prefix.Count + " last odd " + prefix[prefix.Count - 1] + " has137 " + pre.Contains(137) + " has479 " + pre.Contains(479));
        List<long> gates = new List<long>();
        for (long n = 81; n < 1000; n += 2) if (n % 3 != 0 && !pre.Contains(n)) gates.Add(n);
        sb.AppendLine("gates " + gates.Count);
        int succ = 0, maxSteps = 0, maxOdd = 0; long maxState = 0, atSteps = 0, atState = 0, atOdd = 0;
        BigInteger bn = 1, bd = 1; long bat = 0; int maxLow = 0;
        // first-return graph with probe length d
        foreach (int d in new int[] { 24, 82, 83 })
        {
            Dictionary<long, int> status = new Dictionary<long, int>(); // 0 target,1 reject,2 open,3 arrow
            Dictionary<long, long> next = new Dictionary<long, long>();
            HashSet<long> gs = new HashSet<long>(gates);
            foreach (long g in gates)
            {
                long x = g; HashSet<long> seen = new HashSet<long>(); seen.Add(g); int st = 2;
                for (int k = 1; k <= d; k++)
                {
                    x = T(x);
                    if (x == 244) { st = 0; break; }
                    if (x < 81 || pre.Contains(x) || x == 1079 || seen.Contains(x)) { st = 1; break; }
                    seen.Add(x);
                    if (gs.Contains(x)) { st = 3; next[g] = x; break; }
                }
                status[g] = st;
            }
            int rej = 0, tgt = 0, open = 0; List<long> openStarts = new List<long>();
            foreach (long g in gates)
            {
                long x = g; HashSet<long> path = new HashSet<long>(); int res = -1; long exit = 0;
                while (true)
                {
                    if (path.Contains(x)) { res = 1; break; }
                    path.Add(x);
                    if (status[x] == 3) { x = next[x]; continue; }
                    res = status[x]; exit = x; break;
                }
                if (res == 0) tgt++; else if (res == 1) rej++; else { open++; openStarts.Add(g); }
            }
            sb.AppendLine("d=" + d + " rejected " + rej + " target " + tgt + " open " + open + " [" + string.Join(",", openStarts) + "]");
        }
        // direct traversal
        List<long> good = new List<long>();
        foreach (long g in gates)
        {
            long x = g; HashSet<long> seen = new HashSet<long>(); seen.Add(g); bool ok = false;
            int steps = 0; long top = g; int odd = 0, low = 0; BigInteger n1 = 1, d1 = 1;
            while (true)
            {
                if ((x & 1L) == 1L) { odd++; if (x < 1000) low++; n1 *= (3 * x + 1); d1 *= (3 * x); }
                x = T(x); steps++;
                if (x > top) top = x;
                if (x == 244) { ok = true; break; }
                if (x < 81 || pre.Contains(x) || x == 1079 || seen.Contains(x)) break;
                seen.Add(x);
                if (steps > 100000) break;
            }
            if (!ok) continue;
            good.Add(g); succ++;
            if (steps > maxSteps) { maxSteps = steps; atSteps = g; }
            if (top > maxState) { maxState = top; atState = g; }
            if (odd > maxOdd) { maxOdd = odd; atOdd = g; }
            if (low > maxLow) maxLow = low;
            if (n1 * bd > bn * d1) { bn = n1; bd = d1; bat = g; }
        }
        sb.AppendLine("direct successes " + succ + " [" + string.Join(",", good) + "]");
        sb.AppendLine("max steps " + maxSteps + " at " + atSteps + " max state " + maxState + " at " + atState + " max odd " + maxOdd + " at " + atOdd + " max low odd " + maxLow);
        sb.AppendLine("max product from gate " + Frac(bn, bd) + " at " + bat);
        // before the gate: 1079,1619,2429
        BigInteger fn = 1, fd = 1; foreach (long n in new long[] { 1079, 1619, 2429 }) { fn *= (3 * n + 1); fd *= (3 * n); }
        sb.AppendLine("prefactor " + Frac(fn, fd));
        BigInteger tn = fn * bn, td = fd * bd; sb.AppendLine("complete " + Frac(tn, td));
        sb.AppendLine("correction ceiling at 1079 " + Frac(1079 * (tn - td), td));
        // actual correction from 1079
        BigInteger an = 1, ad = 1; long y = 1079; int cnt = 0; while (y != 244) { if ((y & 1L) == 1L) { an *= (3 * y + 1); ad *= (3 * y); } y = T(y); cnt++; if (cnt > 1000) break; }
        sb.AppendLine("actual steps from 1079 " + cnt + " correction " + Frac(1079 * (an - ad), ad));

        // Named gap F=800 from 1079: actual
        y = 1079; BigInteger rn = 0; int rc = 0; int pos = 0; List<long> hi = new List<long>();
        while (true) { if ((y & 1L) == 1L) { if (y < 800) break; hi.Add(y); AddR(ref rn, ref rc, pos); } y = T(y); pos++; if (y == 244) break; }
        sb.AppendLine("actual gap " + string.Join(",", hi) + " D=" + Frac(rn, P(3, rc)) + " next low " + y);
        // candidates
        int total = 0, retained = 0, localFail = 0, laterFail = 0, cong = 0; BigInteger mn = 0, md = 1; List<long> argmax = new List<long>(); StringBuilder fails = new StringBuilder();
        for (long v = 803; v < 1000; v += 6)
        {
            if (v < 800 || (v & 1L) == 0L || v % 3 != 2) continue;
            total++;
            if (v % 128 == 15) { cong++; retained++; continue; }
            // local excursion
            long x = v; int step = 0; BigInteger num = 0; int c = 0; HashSet<long> seen = new HashSet<long>(); seen.Add(v);
            string why = null; int whyStep = 0; long whyState = 0; bool closed = false;
            while (true)
            {
                if ((x & 1L) == 1L) { if (x < 800) { closed = true; break; } AddR(ref num, ref c, step); }
                x = T(x); step++;
                if (x == 244) { closed = true; break; }
                if (x < 81 || pre.Contains(x) || x == 1079 || seen.Contains(x)) { why = "local"; whyStep = step; whyState = x; break; }
                seen.Add(x);
                if (step > 10000) break;
            }
            if (why != null) { localFail++; fails.AppendLine("  local " + v + " step " + whyStep + " state " + whyState); continue; }
            BigInteger den = P(3, c);
            if (!closed) throw new Exception("not closed");
            // threshold: D_v < 211/243 retained
            if (num * 243 < 211 * den)
            {
                retained++;
                BigInteger cmp = num * md - mn * den;
                if (cmp > 0) { mn = num; md = den; argmax.Clear(); argmax.Add(v); } else if (cmp == 0) argmax.Add(v);
                continue;
            }
            // continue until contradiction or target
            while (true)
            {
                x = T(x); step++;
                if (x == 244) { why = "SUCCESS"; break; }
                if (x < 81 || pre.Contains(x) || x == 1079 || seen.Contains(x)) { why = "later"; whyStep = step; whyState = x; break; }
                seen.Add(x);
                if (step > 100000) break;
            }
            fails.AppendLine("  " + why + " " + v + " step " + whyStep + " state " + whyState + " D=" + Frac(num, den));
            if (why == "later") laterFail++;
        }
        sb.AppendLine("candidates " + total + " retained " + retained + " (congruence " + cong + ") local " + localFail + " later " + laterFail);
        sb.AppendLine("max retained D " + Frac(mn, md) + " at " + string.Join(",", argmax));
        sb.Append(fails.ToString());
        return sb.ToString();
    }

    // --- two-run decision ---------------------------------------------------------
    // brute force: accumulate R along the gap until it closes or R >= L (or > bound)
    static bool Brute(long u, long F, long q, out bool closedGap)
    {
        int a = 0; long t = u + 1; while ((t & 1L) == 0L) { a++; t >>= 1; }
        BigInteger Ln = P(3, a) + P(2, a), Ld = P(3, a);
        BigInteger num = 0; int c = 0; int pos = 0; long x = u; closedGap = false;
        while (true)
        {
            if ((x & 1L) == 1L)
            {
                if (x < F) { closedGap = true; break; }
                AddR(ref num, ref c, pos);
                if (num * Ld >= Ln * P(3, c)) return false;
            }
            x = T(x); pos++;
            if (x == q) { closedGap = true; break; }
            if (pos > 5000) throw new Exception("long");
        }
        return num * Ld < Ln * P(3, c);
    }
    // odd run from odd n: returns true if gap closed after the run (before next high odd); else h halvings and next high odd w
    static bool Run(long n, long F, long q, out int len, out int h, out long w, ref int steps)
    {
        len = 0; long x = n;
        while ((x & 1L) == 1L) { x = T(x); len++; steps++; if (x == q) { h = 0; w = 0; return true; } }
        h = 0;
        while ((x & 1L) == 0L)
        {
            if (x == q) { w = 0; return true; }
            x >>= 1; h++; steps++;
        }
        w = x; if (x == q) return true; return x < F;
    }
    static bool OneOdd(long v, long F, long q, ref int steps)
    {
        // is v the last high odd of the gap?
        long x = T(v); steps++;
        while (true)
        {
            if (x == q) return true;
            if ((x & 1L) == 1L) return x < F;
            x >>= 1; steps++;
        }
    }
    static bool Decide(long u, long F, long q, out int steps, out int branch)
    {
        steps = 0; int a, h; long w;
        if (Run(u, F, q, out a, out h, out w, ref steps)) { branch = 0; return true; }
        if (h >= 3) { branch = 1; return false; }
        if (h == 2) { bool r = OneOdd(w, F, q, ref steps); branch = r ? 2 : 3; return r; }
        int b, k; long v;
        if (Run(w, F, q, out b, out k, out v, ref steps)) { branch = 4; return true; }
        if (k >= 2) { branch = 5; return false; }
        bool r2 = OneOdd(v, F, q, ref steps); branch = r2 ? 6 : 7; return r2;
    }
    public static string Decision()
    {
        int total = 0, bad = 0, maxSteps = 0, over = 0; HashSet<int> branches = new HashSet<int>(); int accepted = 0;
        for (long u = 1; u < 6000; u += 2)
        {
            long[] Fs = { u, (u * 3) / 4 + 1, u / 2 + 1, u / 4 + 1, 25, 3 };
            foreach (long F in Fs)
            {
                if (F > u || F < 3) continue;
                long[] qs = { 0, 244, 1000, 3 * (u | 1L) + 1, 9 * u + 4, 4 };
                foreach (long q0 in qs)
                {
                    long q = q0 == 0 ? -1 : q0;
                    if (q == u) continue;
                    bool cg; bool b1 = Brute(u, F, q, out cg); int st, br; bool b2 = Decide(u, F, q, out st, out br);
                    total++; branches.Add(br); if (b2) accepted++;
                    if (b1 != b2) bad++;
                    int bits = 0; while ((1L << bits) < u + 1) bits++;
                    if (st > 4 + 6 * bits) over++;
                    if (st > maxSteps) maxSteps = st;
                }
            }
        }
        // large random entrances: step bound only
        Random rng = new Random(1);
        for (int i = 0; i < 200000; i++)
        {
            long u = ((long)rng.Next(1, 1 << 24)) * 2 + 1; if ((i & 1) == 0) { int e = rng.Next(2, 20); u = (u >> e << e) - 1; if (u < 25) continue; u |= 1; }
            int st, br; bool b2 = Decide(u, u, -1, out st, out br); bool cg; bool b1 = Brute(u, u, -1, out cg);
            total++; branches.Add(br); if (b1 != b2) bad++;
            int bits = 0; while ((1L << bits) < u + 1) bits++;
            if (st > 4 + 6 * bits) over++;
        }
        return "decision triples " + total + " disagreements " + bad + " step-bound violations " + over + " branches " + branches.Count + " max steps small " + maxSteps + " accepted " + accepted;
    }

    public static string Family()
    {
        StringBuilder sb = new StringBuilder();
        int n = 0, bad = 0;
        for (long u = 3; u < 100000; u += 8)
        {
            if (u < 25) continue;
            long E = (9 * u + 5) / 4; if (E % 4 != 2) continue; long w = E / 2; if (w % 8 != 3) continue;
            n++;
            long x = u; int pos = 0; BigInteger num = 0; int c = 0;
            while (true)
            {
                if ((x & 1L) == 1L) { if (x < u) break; AddR(ref num, ref c, pos); if (c > 5) break; }
                x = T(x); pos++;
            }
            long m = w % 32; BigInteger den = P(3, c);
            if (m == 3 || m == 19) { if (!(c == 4 && num * 81 == 85 * den)) bad++; }
            else if (m == 11) { if (!(c == 5 && num * 243 == 319 * den)) bad++; }
            else { if (c < 6) bad++; }
        }
        sb.AppendLine("family entrances " + n + " bad " + bad);
        long[][] rows = { new long[] { 3943, 4053, 113723, 127939 }, new long[] { 327, 333, 1403, 1579 }, new long[] { 2687, 3229, 20411, 22963 }, new long[] { 63, 81, 251, 283 } };
        foreach (long[] r in rows)
        {
            long z = r[0], fl = r[1], u = r[2], w = r[3], q = 3 * fl + 1;
            long x = z; int pos = 0; bool ok = true, sawU = false, hit = false; long prevOdd = 0, before = 0; BigInteger num = 0; int c = 0; int upos = -1; bool inGap = false, gapDone = false;
            while (pos < 100000)
            {
                if (!sawU && x == u) { sawU = true; before = prevOdd; inGap = true; upos = pos; }
                if ((x & 1L) == 1L)
                {
                    prevOdd = x;
                    if (inGap && !gapDone) { if (x < u) gapDone = true; else AddR(ref num, ref c, pos - upos); }
                }
                x = T(x); pos++;
                if (x == q) { hit = true; break; }
                if (x < fl) { ok = false; break; }
            }
            long E = (9 * u + 5) / 4;
            sb.AppendLine("z=" + z + " x=" + fl + " q=" + q + " normalized " + (z < fl && fl <= T(z)) + " hit " + hit + " floorkept " + ok + " u reached " + sawU + " previous odd " + before + " w " + (E / 2) + " gap odd " + c + " D " + Frac(num, P(3, c)) + " wmod32 " + (w % 32));
        }
        return sb.ToString();
    }

    // --- all-height occupation ------------------------------------------------------
    public static string Occupation(int sub, int window)
    {
        BigInteger B = 64000, top = P(2, 300);
        SortedSet<BigInteger> set = new SortedSet<BigInteger>();
        for (int e = 0; e < 300; e++) for (int i = 0; i < sub; i++) set.Add((P(2, e) * (sub + i)) / sub);
        set.Add(B); set.Add(top);
        List<BigInteger> g = new List<BigInteger>(set); int M = g.Count;
        BigInteger[] N = new BigInteger[M];
        int KM = 330;
        BigInteger[][] bin = new BigInteger[KM + 1][];
        BigInteger[][] tail = new BigInteger[KM + 1][];
        for (int k = 0; k <= KM; k++)
        {
            bin[k] = new BigInteger[k + 1]; bin[k][0] = 1; bin[k][k] = 1;
            for (int a = 1; a < k; a++) bin[k][a] = bin[k - 1][a - 1] + bin[k - 1][a];
            tail[k] = new BigInteger[k + 2]; tail[k][k + 1] = 0;
            for (int a = k; a >= 0; a--) tail[k][a] = tail[k][a + 1] + bin[k][a];
        }
        BigInteger[] p3 = new BigInteger[KM + 1], p2 = new BigInteger[2 * KM + 2];
        for (int i = 0; i <= KM; i++) p3[i] = P(3, i);
        for (int i = 0; i < p2.Length; i++) p2[i] = BigInteger.One << i;
        for (int idx = 0; idx < M; idx++)
        {
            BigInteger H = g[idx];
            BigInteger best = H - H / 3 + 1;
            int bits = 0; { BigInteger t = H; while (t > 0) { t >>= 1; bits++; } }
            if (bits > 2)
            {
                for (int k = Math.Max(1, bits - window); k <= Math.Min(KM, bits + 3 * window); k++)
                {
                    BigInteger r = (H + p2[k] - 1) >> k; BigInteger rc = r - r / 3;
                    int lo = (int)(0.35 * k), hi = (int)(0.90 * k);
                    for (int j = lo; j <= hi; j++)
                    {
                        BigInteger rest = k + 1 + rc * tail[k][j + 1];
                        if (rest >= best) continue;
                        BigInteger Y = (p3[j] * H * p2[j] + (p3[j] - p2[j]) * p2[k]) >> (k + j);
                        BigInteger im = Y - Y / 3;
                        // smallest grid point >= Y, if already bounded
                        int l = 0, h = idx; while (l < h) { int mid = (l + h) / 2; if (g[mid] >= Y) h = mid; else l = mid + 1; }
                        if (l < idx && g[l] >= Y && N[l] < im) im = N[l];
                        BigInteger val = rest + im;
                        if (val < best) best = val;
                    }
                }
            }
            N[idx] = best;
        }
        // monotonicity repair is not needed: each bound holds at its own point
        BigInteger scale = P(10, 40); BigInteger sum = 0; int cells = 0;
        for (int i = 0; i + 1 < M; i++)
        {
            BigInteger l = g[i], h = g[i + 1]; if (l < B) continue;
            BigInteger num = N[i + 1] * (h - l) * scale, den = l * h;
            sum += (num + den - 1) / den; cells++;
        }
        BigInteger tailv = (260 * scale + 32767) / 32768; sum += tailv;
        string s = sum.ToString(); s = s.PadLeft(41, '0');
        return "sub " + sub + " window " + window + " cells " + cells + " W_B<=" + s.Substring(0, s.Length - 40) + "." + s.Substring(s.Length - 40, 16);
    }
}




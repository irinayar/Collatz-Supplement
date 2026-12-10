// Arbitrary free prefixes (affordability, square-weight capacity), the larger two-block head,
// equal-time neighbour classes, base-linked counts, and the later-state family in 13 mod 32.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

class P
{
    static int bad = 0;
    static void Check(string name, bool ok, string info = "") { if (!ok) bad++; Console.WriteLine($"{(ok ? "ok  " : "FAIL")} {name} {info}"); }
    static BigInteger T(BigInteger x) => x.IsEven ? x / 2 : (3 * x + 1) / 2;
    static (BigInteger end, string word) Run(BigInteger x, int len) { var w = new char[len]; for (int i = 0; i < len; i++) { w[i] = x.IsEven ? '0' : '1'; x = T(x); } return (x, new string(w)); }
    static BigInteger P3(int e) => BigInteger.Pow(3, e);
    static BigInteger Two(int e) => BigInteger.One << e;
    static readonly BigInteger X0 = 35559780199, X = 278628139008, Y0 = 8758918402310;
    static BigInteger Mod(BigInteger a, BigInteger m) => (a % m + m) % m;
    static BigInteger Inv(BigInteger a, BigInteger m) { BigInteger g0 = m, g1 = Mod(a, m), s0 = 0, s1 = 1; while (g1 != 0) { var q = g0 / g1; (g0, g1) = (g1, g0 - q * g1); (s0, s1) = (s1, s0 - q * s1); } return Mod(s0, m); }
    static int K(int L) { int k = 1; while (!(Two(L + k) < X * P3(k))) k++; return k; }
    static string Dec(BigInteger n, BigInteger d) { var q = n * BigInteger.Pow(10, 12) / d; return "0." + q.ToString().PadLeft(12, '0'); }
    static BigInteger B(string s) => BigInteger.Parse(s);

    static (BigInteger n, BigInteger d) Union(IEnumerable<(BigInteger r, int k)> list)
    {
        var kept = new SortedDictionary<int, HashSet<BigInteger>>(); int Kmax = list.Max(c => c.k); BigInteger total = 0;
        foreach (var c in list.OrderBy(c => c.k))
        {
            if (kept.Any(l => l.Value.Contains(c.r % P3(l.Key)))) continue;
            if (!kept.ContainsKey(c.k)) kept[c.k] = new HashSet<BigInteger>();
            kept[c.k].Add(c.r); total += P3(Kmax - c.k);
        }
        return (total, P3(Kmax));
    }

    static void Main()
    {
        var found = new List<(BigInteger r, BigInteger P)>();
        var stack = new Stack<(BigInteger r, BigInteger P, BigInteger v, BigInteger S, int len, int ev)>();
        stack.Push((0, 1, Y0, P3(29), 0, 0));
        while (stack.Count > 0)
        {
            var n = stack.Pop();
            BigInteger bx = X0 + X * n.r, sx = X * n.P;
            if (n.len > 0 && n.S < sx && n.v > 0 && n.v < bx - 1) { found.Add((n.r, n.P)); continue; }
            if ((n.v % 3 == 0 && n.S % 3 == 0) || n.len >= 56) continue;
            if (n.ev < 16) stack.Push((n.r, n.P, 2 * n.v, 2 * n.S, n.len + 1, n.ev + 1));
            if (n.S % 3 == 0) { if (n.v % 3 == 2) stack.Push((n.r, n.P, (2 * n.v - 1) / 3, 2 * n.S / 3, n.len + 1, n.ev)); }
            else for (int j = 0; j < 3; j++)
                if ((n.v + n.S * j) % 3 == 2) { stack.Push((n.r + n.P * j, 3 * n.P, (2 * (n.v + n.S * j) - 1) / 3, 2 * n.S, n.len + 1, n.ev)); break; }
        }
        var old = new List<(BigInteger r, int k)>(); var oldP = new List<(BigInteger r, BigInteger P)>();
        foreach (var f in found.OrderBy(f => f.P)) if (!oldP.Any(g => f.r % g.P == g.r % g.P)) { oldP.Add((f.r % f.P, f.P)); old.Add((f.r % f.P, Enumerable.Range(0, 60).First(i => P3(i) == f.P))); }

        var cores = new List<(BigInteger v, int len, string word)>(); var classes = new Dictionary<(int Lmin, int d), long>();
        void Rec(BigInteger v, int odds, int evens, string word)
        {
            if (odds == 29) { cores.Add((v, word.Length, word)); return; }
            if (v % 3 == 0) return;
            int a = v % 3 == 2 ? 1 : 2;
            for (; evens + a - 1 <= 18; a += 2) Rec((Two(a) * v - 1) / 3, odds + 1, evens + a - 1, "1" + new string('0', a - 1) + word);
            int d = 29 - odds, Lmin = odds + evens + a + d - 1;
            classes[(Lmin, d)] = classes.GetValueOrDefault((Lmin, d)) + 1;
        }
        Rec(Y0, 0, 0, "");
        Check("42 rows, 79 cores", old.Count == 42 && cores.Count == 79);

        // ---- phase of an arbitrary prefix on a core
        (BigInteger r, int K, BigInteger m0) Phase((BigInteger v, int len, string word) c, string pre)
        {
            BigInteger Bp = 0; int Kp = 0;
            for (int i = 0; i < pre.Length; i++) if (pre[i] == '1') { Bp = 3 * Bp + Two(i); Kp++; }
            BigInteger m3 = P3(Kp), S = Two(c.len), r = Mod((Bp - Two(pre.Length) * c.v) * Inv(Two(pre.Length) * S, m3), m3);
            return (r, Kp, (Two(pre.Length) * (c.v + S * r) - Bp) / m3);
        }
        bool Good((BigInteger v, int len, string word) c, string pre)
        {
            var ph = Phase(c, pre);
            for (int h = 0; h < 2; h++)
            {
                BigInteger t = ph.r + P3(ph.K) * h, m = ph.m0 + Two(pre.Length + c.len) * h, x = X0 + X * t;
                var run = Run(m, pre.Length + c.len);
                if (run.word != pre + c.word || run.end != Run(x, 19).end || !(m > 0 && m < x)) return false;
            }
            return true;
        }
        var rnd = new Random(11); int tried = 0, failed = 0, shortRun = 0;
        foreach (var c in cores)
            for (int made = 0; made < 60; )
            {
                int p = rnd.Next(8, 60); var w = new string(Enumerable.Range(0, p).Select(_ => rnd.NextDouble() < 0.8 ? '1' : '0').ToArray());
                int Kp = w.Count(ch => ch == '1'); if (!(Two(p + c.len) < P3(Kp) * X)) continue;
                made++; tried++; if (w.IndexOf('0') >= 0 && w.IndexOf('0') < 4) shortRun++; if (!Good(c, w)) failed++;
            }
        Check("arbitrary prefixes: smaller origin at the two least parameters", failed == 0, $"{tried} words, {shortRun} with first odd run below 4");

        // ---- square-weight capacity
        BigInteger hn = 0; int Lm = cores.Max(c => c.len); foreach (var c in cores) hn += X * X * BigInteger.Pow(4, Lm - c.len);
        Check("79-core square sum", hn * B("72057594037927936") == B("464596587511245") * BigInteger.Pow(4, Lm), Dec(hn, BigInteger.Pow(4, Lm)));
        int Lx = classes.Keys.Max(c => c.Lmin); BigInteger rn = 0;
        foreach (var c in classes) rn += c.Value * X * X * BigInteger.Pow(4, Lx - c.Key.Lmin) * BigInteger.Pow(16, c.Key.d) * BigInteger.Pow(15, 29 - c.Key.d);
        BigInteger rd = BigInteger.Pow(4, Lx) * BigInteger.Pow(15, 29);
        Check("long-core square tail", rn * B("3261490790400000000000000000000000000000") == B("52167398109757747430759091186086725681") * rd, Dec(rn, rd));
        BigInteger tn = hn * rd + rn * BigInteger.Pow(4, Lm), td = BigInteger.Pow(4, Lm) * rd; tn = tn * 177147 + 74 * td; td *= 177147;
        Check("capacity with the 42 rows below 0.023", tn * 1000 < 23 * td, Dec(tn, td));

        // ---- the larger two-block head
        var seeds = cores.GroupBy(c => { int z = 0; while (c.word[1 + z] == '0') z++; return (c.word.Substring(1 + z), z % 2); }).Select(g => g.OrderBy(c => c.len).First()).ToList();
        string CA = "1101101111110011110001010100001111111111101", CB = "11010101111000001101010001110111111111111101";
        var recs = new HashSet<(string core, int k1, int e1, int k2, int e2)>(); var byWord = cores.ToDictionary(c => c.word);
        void AddFor((BigInteger v, int len, string word) c, int Emax)
        {
            for (int E = 1; E <= Emax; E++) for (int e1 = 1; e1 <= E; e1++)
            {
                int e2 = E - e1, KK = K(c.len + E);
                for (int k2 = 1; k2 < K(c.len + e2) && k2 < KK; k2++) recs.Add((c.word, KK - k2, e1, k2, e2));
            }
        }
        foreach (var c in seeds) AddFor(c, 3);
        AddFor(byWord[CA], 4); AddFor(byWord[CB], 4);
        var big = new List<(BigInteger r, int k)>(); int bf = 0;
        foreach (var x in recs)
        {
            var c = byWord[x.core]; var pre = new string('1', x.k1) + new string('0', x.e1) + new string('1', x.k2) + new string('0', x.e2);
            var ph = Phase(c, pre); big.Add((ph.r, ph.K)); if (!Good(c, pre)) bf++;
        }
        Check("two-block head of 5511 records, all with smaller origin", recs.Count == 5511 && bf == 0, $"records {recs.Count}, failures {bf}");
        var one = new List<(BigInteger r, int k)>();
        foreach (var c in cores) for (int e = 0; e <= 31; e++) { int k = K(c.len + e); one.Add((Phase(c, new string('1', k) + new string('0', e)).r, k)); }
        var mine = new List<(BigInteger r, int k)>();
        foreach (var c in cores) for (int q = 1; q <= 4; q++) for (int e = 1; e <= 2; e++) for (int d = 0; d <= 1; d++)
        { int k = Math.Max(4, K(c.len + e + d) - q); var pre = new string('1', k) + new string('0', e) + new string('1', q) + new string('0', d); mine.Add((Phase(c, pre).r, k + q)); }
        var u1 = Union(one.Concat(old).Concat(big)); var u2 = Union(one.Concat(old).Concat(big).Concat(mine));
        Console.WriteLine($"     one-block head + 42 + 5511: {Dec(u1.n, u1.d)};  plus the 1264: {Dec(u2.n, u2.d)}");
        // gain beyond all one-block classes and the 42 rows, whose density is below 0.000483358
        BigInteger gn = u2.n * 1000000000 - 483358 * u2.d, gd = u2.d * 1000000000;
        Console.WriteLine($"     gain beyond one block at least {Dec(gn, gd)}");
        Check("gain above 1/5600", gn * 5600 > gd);

        // ---- equal-time meetings of w and w+2, w = 1 mod 4
        var rows = new List<(long r, int j)>(); long nodes = 0, leaves = 0;
        var pow3 = new long[40]; pow3[0] = 1; for (int i = 1; i < 40; i++) pow3[i] = pow3[i - 1] * 3;
        void Lift(int j, long r, long y, long z, int a, int b)
        {
            for (int d = 0; d <= 1; d++)
            {
                long r2 = r + ((long)d << j), y2 = y + (d == 1 ? pow3[a] : 0), z2 = z + (d == 1 ? pow3[b] : 0); int a2 = a, b2 = b;
                if ((y2 & 1) == 1) { y2 = (3 * y2 + 1) / 2; a2++; } else y2 /= 2;
                if ((z2 & 1) == 1) { z2 = (3 * z2 + 1) / 2; b2++; } else z2 /= 2;
                if (pow3[b2] <= (1L << (j + 1))) continue;
                nodes++;
                if (a2 == b2 && y2 == z2) { rows.Add((r2, j + 1)); continue; }
                if (j + 1 < 26) Lift(j + 1, r2, y2, z2, a2, b2); else leaves++;
            }
        }
        Lift(2, 1, 1, 8, 1, 2);
        var byDepth = string.Join(",", rows.GroupBy(x => x.j).OrderBy(g => g.Key).Select(g => $"{g.Key}:{g.Count()}"));
        Check("neighbour census through depth 26", rows.Count == 1112 && byDepth == "18:6,19:8,20:26,21:36,22:46,23:131,24:166,25:203,26:490", $"{rows.Count} rows [{byDepth}], nodes {nodes}, open leaves {leaves}");
        Check("sources are 25 or 29 mod 32", rows.All(x => x.r % 32 == 25 || x.r % 32 == 29), $"25: {rows.Count(x => x.r % 32 == 25)}, 29: {rows.Count(x => x.r % 32 == 29)}");
        long cells = rows.Sum(x => 1L << (26 - x.j)), cells20 = rows.Where(x => x.j <= 20).Sum(x => 1L << (20 - x.j));
        var g0 = (long)BigInteger.GreatestCommonDivisor(cells, 1L << 26);
        Check("densities", rows.Count(x => x.j <= 20) == 40 && cells20 == 66 && cells / g0 == 545 && (1L << 26) / g0 == 4194304, $"40 rows occupy {cells20} of 2^20; all rows {cells / g0}/{(1L << 26) / g0}");
        int rowFail = 0;
        foreach (var x in rows) foreach (var h in new BigInteger[] { 0, 1, BigInteger.Pow(10, 30) })
        {
            BigInteger w = x.r + Two(x.j) * h; var s = Run(w, x.j); var t = Run(w + 2, x.j);
            BigInteger y = w + 2; bool above = true; for (int i = 0; i < x.j; i++) { y = T(y); if (y <= w + 2) above = false; }
            if (s.end != t.end || !above || s.word.Count(c => c == '1') != t.word.Count(c => c == '1')) rowFail++;
        }
        Check("every row replays at three parameters, target above itself", rowFail == 0);
        Check("the two displayed members", rows.Contains((121469, 18)) && rows.Contains((48125, 21)) && Run(121469 + 2, 18).end == 246260 && Run(48125 + 2, 21).end == 109766);
        // base-linked members with M0 < w <= 2 M0 - 3
        BigInteger M0 = 2075 * Two(60);
        BigInteger Count(IEnumerable<(long r, int j)> list, out int partial)
        {
            BigInteger total = 0; partial = 0;
            foreach (var x in list)
            {
                BigInteger w = x.r, Bd = 0, cut = 0; int b = 0; var word = Run(w, x.j).word;
                for (int d = 1; d <= x.j; d++)
                {
                    if (word[d - 1] == '1') { Bd = 3 * Bd + Two(d - 1); b++; }
                    cut = BigInteger.Max(cut, (Two(d) * M0 - Bd) / P3(b));
                }
                BigInteger lo = M0 + 1, hi = BigInteger.Min(cut, 2 * M0 - 3), M = Two(x.j);
                BigInteger Cnt(BigInteger top) => top < x.r ? 0 : (top - x.r) / M + 1;
                BigInteger got = Cnt(hi) - Cnt(lo - 1), all = Cnt(2 * M0 - 3) - Cnt(lo - 1);
                if (got != all) partial++;
                total += got;
            }
            return total;
        }
        var c40 = Count(rows.Where(x => x.j <= 20), out int p40); var cAll = Count(rows, out int pAll);
        Check("base-linked counts", c40 == B("150578117423923200") && p40 == 0 && cAll == B("310819606773026476") && pAll == 10, $"40 rows {c40}; all {cAll}; partial rows {pAll}");

        // ---- later-state family in 13 mod 32
        int sf = 0, sn = 0;
        for (int q = 2; q <= 60; q++)
        {
            BigInteger mod = Two(q + 1), cq = Mod((Two(q - 1) * (q % 2 == 0 ? 1 : -1) - 46) * Inv(243, mod), mod);
            if (cq == 0 || !cq.IsEven) sf++;
            foreach (var h in new BigInteger[] { 0, 1, 7, BigInteger.Pow(10, 20) })
            {
                BigInteger u = cq + mod * h, w = 45 + 256 * u, x = w + 2, m = 45 + 243 * u; sn++;
                BigInteger y = x; bool above = true; for (int i = 1; i <= q + 9; i++) { y = T(y); if (y <= x) above = false; }
                if (y != Run(m, q + 1).end || !(m < w) || m.IsEven || !above || !Run(x, 7).word.Equals("1111010") || w % 32 != 13) sf++;
            }
        }
        Check("later-state family q = 2..60", sf == 0, $"{sn} members");
        Check("13 and 15 meet only at unequal times", Run(15, 6).end == 20 && T(13) == 20 && Enumerable.Range(0, 60).All(j => Run(13, j).end != Run(15, j).end));
        Console.WriteLine($"TOTAL failures {bad}");
    }
}

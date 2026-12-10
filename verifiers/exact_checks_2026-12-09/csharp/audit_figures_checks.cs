// Audit figures: 62-family interval, retained C44 overlap, C131 ternary union, twenty-step extension.
// Args: coverage_j4_L24.json coverage_j5_L24.json meetings22.csv
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text.Json;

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
    static BigInteger Floor(BigInteger a, BigInteger b) { var q = BigInteger.DivRem(a, b, out var r); if (r != 0 && (r < 0) != (b < 0)) q--; return q; }
    static (BigInteger n, BigInteger d) Reduce(BigInteger n, BigInteger d) { var g = BigInteger.GreatestCommonDivisor(n, d); return (n / g, d / g); }

    static (BigInteger n, BigInteger d) Union(IEnumerable<(BigInteger r, int k)> list, int Kmax)
    {
        var kept = new SortedDictionary<int, HashSet<BigInteger>>(); BigInteger total = 0;
        foreach (var c in list.OrderBy(c => c.k))
        {
            if (kept.Any(l => l.Value.Contains(c.r % P3(l.Key)))) continue;
            if (!kept.ContainsKey(c.k)) kept[c.k] = new HashSet<BigInteger>();
            kept[c.k].Add(c.r); total += P3(Kmax - c.k);
        }
        return (total, P3(Kmax));
    }

    static void Main(string[] args)
    {
        // ---- 62-family pool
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
        var cores = new List<(BigInteger v, int len, string word)>();
        void Rec(BigInteger v, int odds, int evens, string word)
        {
            if (odds == 29) { cores.Add((v, word.Length, word)); return; }
            if (v % 3 == 0) return;
            for (int a = v % 3 == 2 ? 1 : 2; evens + a - 1 <= 18; a += 2) Rec((Two(a) * v - 1) / 3, odds + 1, evens + a - 1, "1" + new string('0', a - 1) + word);
        }
        Rec(Y0, 0, 0, "");
        BigInteger Delta((BigInteger v, int len, string word) c) => Two(c.len) * (X0 + 1) - X * (c.v + 1);
        (BigInteger v, int len, string word) Expand((BigInteger v, int len, string word) c, int a) => (BigInteger.Pow(4, a) * c.v + (BigInteger.Pow(4, a) - 1) / 3, c.len + 2 * a, "1" + new string('0', 2 * a) + c.word.Substring(1));
        (BigInteger r, int k) Pre((BigInteger v, int len, string word) c, string pre)
        {
            BigInteger Bp = 0; int Kp = 0;
            for (int i = 0; i < pre.Length; i++) if (pre[i] == '1') { Bp = 3 * Bp + Two(i); Kp++; }
            BigInteger m3 = P3(Kp);
            return (Mod((Bp - Two(pre.Length) * c.v) * Inv(Two(pre.Length + c.len), m3), m3), Kp);
        }
        (BigInteger r, int k) One((BigInteger v, int len, string word) c, int e) { int k = K(c.len + e); return Pre(c, new string('1', k) + new string('0', e)); }
        var seeds = cores.GroupBy(c => { int z = 0; while (c.word[1 + z] == '0') z++; return (c.word.Substring(1 + z), z % 2); }).Select(g => g.OrderBy(c => c.len).First()).ToList();
        var CA = cores.First(c => c.word == "1101101111110011110001010100001111111111101"); var CB = cores.First(c => c.word == "11010101111000001101010001110111111111111101");
        var baseline = new List<(BigInteger r, int k)>(old);
        foreach (var c in new[] { CA, CB }) { for (int e = 0; e <= 64; e++) baseline.Add(One(c, e)); for (int a = 0; a <= 8; a++) for (int e = 0; e <= 16; e++) baseline.Add(One(Expand(c, a), e)); }
        foreach (var c in cores.Where(c => Delta(c) > 0)) for (int e = 0; e <= 24; e++) baseline.Add(One(c, e));
        foreach (var c in seeds) for (int a = 0; a <= 6; a++) for (int e = 0; e <= 16; e++) baseline.Add(One(Expand(c, a), e));
        var recs = new HashSet<(string core, int k1, int e1, int k2, int e2)>(); var byWord = cores.ToDictionary(c => c.word);
        void AddFor((BigInteger v, int len, string word) c, int Emax)
        {
            for (int E = 1; E <= Emax; E++) for (int e1 = 1; e1 <= E; e1++)
            { int e2 = E - e1, KK = K(c.len + E); for (int k2 = 1; k2 < K(c.len + e2) && k2 < KK; k2++) recs.Add((c.word, KK - k2, e1, k2, e2)); }
        }
        foreach (var c in seeds) AddFor(c, 3); AddFor(CA, 4); AddFor(CB, 4);
        var two = recs.Select(x => Pre(byWord[x.core], new string('1', x.k1) + new string('0', x.e1) + new string('1', x.k2) + new string('0', x.e2))).ToList();
        int Kmax = Math.Max(baseline.Max(c => c.k), two.Max(c => c.k));
        var dB = Union(baseline, Kmax); var dH = Union(baseline.Concat(two), Kmax);
        var diff = Reduce(dH.n - dB.n, dB.d);
        Check("62-family pool: added measure of the finite head", diff.n == 61414801 && diff.d == BigInteger.Parse("282429536481"), $"{diff.n}/{diff.d}, baseline records {baseline.Count}");
        int big = seeds.Max(c => K(c.len + 29)); BigInteger tn = 0;      // over 52 * 3^big
        foreach (var c in seeds) { tn += 81 * P3(big - K(c.len + 14)); for (int a = 0; a <= 6; a++) tn += 78 * P3(big - K(c.len + 2 * a + 17)); }
        var tau = Reduce(tn, 52 * P3(big));
        Check("62-family pool: tail bound", tau.n == BigInteger.Parse("121951816840665307") && tau.d == BigInteger.Parse("89275779327605324601104076321306"), $"{tau.n}/{tau.d}");

        // ---- retained C44 rows
        List<(int d, BigInteger c, int ell, string v)> Load(string f) => JsonDocument.Parse(File.ReadAllText(f)).RootElement.GetProperty("certificates").EnumerateArray()
            .Select(e => (e.GetProperty("d").GetInt32(), (BigInteger)e.GetProperty("residue").GetInt64(), e.GetProperty("ell").GetInt32(), e.GetProperty("v").GetString())).ToList();
        var j4 = Load(args[0]); var j5 = Load(args[1]);
        BigInteger t5a = (X0 - 7) / 32, t5b = X / 32;
        Check("isolated branch misses every row behind 11101", (X0 - 7) % 32 == 0 && t5a % P3(12) == 0 && t5b % P3(12) == 0 && j5.All(r => r.d <= 12 && r.c % P3(r.d) != 0), $"rows {j5.Count}, largest exponent {j5.Max(r => r.d)}");
        Check("row counts", j4.Count == 3170 && j5.Count == 3171);

        // ---- neighbour rows
        var rows = new List<(long r, int j)>();
        var pow3 = new long[40]; pow3[0] = 1; for (int i = 1; i < 40; i++) pow3[i] = pow3[i - 1] * 3;
        void Lift(int j, long r, long y, long z, int a, int b)
        {
            for (int d = 0; d <= 1; d++)
            {
                long r2 = r + ((long)d << j), y2 = y + (d == 1 ? pow3[a] : 0), z2 = z + (d == 1 ? pow3[b] : 0); int a2 = a, b2 = b;
                if ((y2 & 1) == 1) { y2 = (3 * y2 + 1) / 2; a2++; } else y2 /= 2;
                if ((z2 & 1) == 1) { z2 = (3 * z2 + 1) / 2; b2++; } else z2 /= 2;
                if (pow3[b2] <= (1L << (j + 1))) continue;
                if (a2 == b2 && y2 == z2) { rows.Add((r2, j + 1)); continue; }
                if (j + 1 < 26) Lift(j + 1, r2, y2, z2, a2, b2);
            }
        }
        Lift(2, 1, 1, 8, 1, 2);
        bool C08(BigInteger x) { BigInteger u = x + 1; int q = 0; while (u.IsEven) { u /= 2; q++; } return q >= 2 && u % 4 == (q % 2 == 0 ? 1 : 3); }
        BigInteger M0 = 2075 * Two(60);
        var cut = new BigInteger[rows.Count];
        for (int i = 0; i < rows.Count; i++)
        {
            var x = rows[i]; BigInteger Bd = 0, best = 0; int b = 0; var word = Run(x.r, x.j).word;
            for (int d = 1; d <= x.j; d++) { if (word[d - 1] == '1') { Bd = 3 * Bd + Two(d - 1); b++; } best = BigInteger.Max(best, (Two(d) * M0 - Bd) / P3(b)); }
            cut[i] = BigInteger.Min(best, 2 * M0 - 3);
        }
        BigInteger Count(BigInteger lo, BigInteger hi, BigInteger r, BigInteger mod) => hi < lo ? 0 : Floor(hi - r, mod) - Floor(lo - 1 - r, mod);
        var gross = new BigInteger[2]; var inC08 = new BigInteger[2]; var inC44 = new BigInteger[2];
        var dens = new (BigInteger n, BigInteger d)[2]; int cM = j4.Max(r => r.d); BigInteger Dd = Two(26) * P3(cM); var dn = new BigInteger[2];
        BigInteger c44Cells = j4.Aggregate(BigInteger.Zero, (s, r) => s + P3(cM - r.d));
        for (int i = 0; i < rows.Count; i++)
        {
            var x = rows[i]; BigInteger Pp = Two(x.j), g = Count(M0 + 1, cut[i], x.r, Pp), c08 = 0, c44 = 0;
            if (C08(x.r + 2)) c08 = g;
            else if ((x.r + 2) % 16 == 11)
                foreach (var row in j4)
                {
                    BigInteger q = P3(row.d), w = 9 + 16 * row.c, step = 16 * q;       // w = 9 + 16 t with t = c mod 3^d
                    BigInteger h = Mod((w - x.r) / 16 * Inv(Pp / 16, q), q), r = x.r + Pp * h;
                    c44 += Count(M0 + 1, cut[i], r, Pp * q);
                }
            BigInteger weight = Two(26 - x.j) * P3(cM);
            BigInteger outside = c08 > 0 ? 0 : weight - ((x.r + 2) % 16 == 11 ? weight / P3(cM) * c44Cells : 0);
            for (int s = x.j <= 20 ? 0 : 1; s < 2; s++) { gross[s] += g; inC08[s] += c08; inC44[s] += c44; dn[s] += outside; }
        }
        Check("initial C08 rows: 4 of the 40, 181 of 1112", rows.Count(x => x.j <= 20 && C08(x.r + 2)) == 4 && rows.Count(x => C08(x.r + 2)) == 181);
        string[] eg = { "150578117423923200", "310819606773026476" }, e08 = { "9125946510540800", "36040359070924800" }, e44 = { "4614309183610985", "23000813529611366" }, eo = { "136837861729771415", "251778434172490310" };
        for (int s = 0; s < 2; s++)
        {
            BigInteger outc = gross[s] - inC08[s] - inC44[s];
            Check(s == 0 ? "40 rows: counts outside initial C08 and the retained catalogue" : "1112 rows: the same counts",
                gross[s] == BigInteger.Parse(eg[s]) && inC08[s] == BigInteger.Parse(e08[s]) && inC44[s] == BigInteger.Parse(e44[s]) && outc == BigInteger.Parse(eo[s]), $"gross {gross[s]}, C08 {inC08[s]}, C44 {inC44[s]}, outside {outc}");
        }
        var d0 = Reduce(dn[0], Dd); var d1 = Reduce(dn[1], Dd);
        Check("densities outside both domains", d0.n == 5312417 && d0.d == BigInteger.Parse("92876046336") && d1.n == 1251245333 && d1.d == BigInteger.Parse("11888133931008"), $"{d0.n}/{d0.d}, {d1.n}/{d1.d}");

        // ---- twenty steps after the meeting on the partly linked rows
        BigInteger before = 0, recovered = 0; long nodes = 0; int partial = 0;
        for (int i = 0; i < rows.Count; i++)
        {
            var x = rows[i]; BigInteger Pp = Two(x.j);
            BigInteger hlo = Floor(cut[i] - x.r, Pp) + 1, hhi = Floor(2 * M0 - 3 - x.r, Pp);
            if (hhi < hlo) continue;
            partial++; before += hhi - hlo + 1;
            var end = Run(x.r, x.j); BigInteger y = end.end, inc = P3(end.word.Count(c => c == '1'));
            void Go(BigInteger V, BigInteger I, BigInteger lo, BigInteger hi, int depth)
            {
                nodes++;
                BigInteger top = Floor(M0 - V, I);                   // value V + I g <= M0 exactly for g <= top
                if (top >= lo) { var t = BigInteger.Min(top, hi); recovered += t - lo + 1; lo = t + 1; }
                if (lo > hi || depth == 20) return;
                for (int p = 0; p <= 1; p++)
                {
                    BigInteger v = V + I * p, lo2 = -Floor(-(lo - p), 2), hi2 = Floor(hi - p, 2);
                    if (lo2 > hi2) continue;
                    if (v.IsEven) Go(v / 2, I, lo2, hi2, depth + 1); else Go((3 * v + 1) / 2, 3 * I, lo2, hi2, depth + 1);
                }
            }
            Go(y, inc, hlo, hhi, 0);
        }
        Check("twenty-step extension", partial == 10 && before == BigInteger.Parse("32946242269524") && recovered == BigInteger.Parse("28483111457606"),
            $"partial rows {partial}, unlinked before {before}, recovered {recovered}, left {before - recovered}, enlarged {gross[1] + recovered}, nodes {nodes}");

        // ---- the named ternary union and the later-state family
        var lines = File.ReadAllLines(args[2]).Skip(1).Select(l => l.Split(',').Select(s => s.Trim('"')).ToArray()).ToList();
        var first = lines.Take(16).ToList(); bool replay = true;
        foreach (var l in lines) for (int h = 0; h < 3; h++)
        {
            BigInteger n = BigInteger.Parse(l[2]) + BigInteger.Parse(l[3]) * h, m = BigInteger.Parse(l[4]) + BigInteger.Parse(l[5]) * h;
            var a = Run(n, int.Parse(l[6])); var b = Run(m, int.Parse(l[7]));
            if (a.end != b.end || a.word != l[8] || b.word != l[9] || !(m < n)) replay = false;
        }
        Check("22 stored progressions replay; the first 16 lie in 47 mod 64", replay && lines.Count == 22 && first.All(l => BigInteger.Parse(l[2]) % 64 == 47 && BigInteger.Parse(l[3]) % 64 == 0));
        var cell = new bool[2187];
        for (int v = 0; v < 2187; v++) cell[v] = v % 3 == 2 || v % 9 == 4 || v % 81 == 10;
        int named = cell.Count(c => c);
        foreach (var l in first) { int q = (int)(BigInteger.Parse(l[3]) / 64), r = (int)(BigInteger.Parse(l[2]) % q); for (int v = r; v < 2187; v += q) cell[v] = true; }
        int all = cell.Count(c => c);
        Check("ternary union 999 then 1021 of 2187", named == 999 && all == 1021, $"{named}, {all}");
        var sel = Reduce(2187 - all, 2187 * 4096);
        Check("later-state share outside it", sel.n == 583 && sel.d == 4478976, $"{sel.n}/{sel.d}");
        Console.WriteLine($"TOTAL failures {bad}");
    }
}

// Upper bound for the density of all first-free one-block constructions on the endpoint-19 branch,
// without and with the 42 bounded-search rows.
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
    static int K(int L) { int k = 1; while (!(Two(L + k) < X * P3(k))) k++; return k; }   // least k with 2^(L+k) < X 3^k
    static string Dec(BigInteger n, BigInteger d) { var q = n * BigInteger.Pow(10, 12) / d; return "0." + q.ToString().PadLeft(12, '0'); }

    static void Main()
    {
        // ---- the 42 rows of the bounded search (as in the earlier replay)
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
        var old = new List<(BigInteger r, BigInteger P)>();
        foreach (var f in found.OrderBy(f => f.P)) if (!old.Any(g => f.r % g.P == g.r % g.P)) old.Add((f.r % f.P, f.P));

        // ---- census of first-free cores, and the first omitted inverse block of every longer one
        var cores = new List<(BigInteger v, int len, string word)>(); long states = 0, omitted = 0;
        var classes = new Dictionary<(int Lmin, int d), long>();
        void Rec(BigInteger v, int odds, int evens, string word)
        {
            states++;
            if (odds == 29) { cores.Add((v, word.Length, word)); return; }
            if (v % 3 == 0) return;
            int a = v % 3 == 2 ? 1 : 2;
            for (; evens + a - 1 <= 18; a += 2) Rec((Two(a) * v - 1) / 3, odds + 1, evens + a - 1, "1" + new string('0', a - 1) + word);
            int d = 29 - odds, Lmin = odds + evens + a + d - 1;   // a is now the least allowed exponent that leaves the bound
            omitted++; classes[(Lmin, d)] = classes.GetValueOrDefault((Lmin, d)) + 1;
        }
        Rec(Y0, 0, 0, "");
        Check("census: 79 cores, least length 43", cores.Count == 79 && cores.Min(c => c.len) == 43, $"states {states}");
        Check("first omitted blocks", classes.Keys.All(c => c.Lmin >= 48), $"classes {omitted}, distinct (length, depth) pairs {classes.Count}, least length {classes.Keys.Min(c => c.Lmin)}");
        Check("k0(L+2) >= k0(L)+3 and k0 monotone, L = 43..3000", Enumerable.Range(43, 2958).All(L => K(L + 2) >= K(L) + 3 && K(L + 1) >= K(L)));

        // ---- tail of all longer cores: (3/2) sum count * 3^-k0(Lmin) * (27/26)^d
        int km = classes.Keys.Max(c => K(c.Lmin));
        BigInteger num = 0, den = 2 * P3(km) * BigInteger.Pow(26, 29);
        foreach (var c in classes) num += 3 * c.Value * P3(km - K(c.Key.Lmin)) * BigInteger.Pow(27, c.Key.d) * BigInteger.Pow(26, 29 - c.Key.d);
        var g = BigInteger.GreatestCommonDivisor(num, den); BigInteger tn = num / g, td = den / g;
        Check("long-core bound equals the reported fraction", tn == BigInteger.Parse("138927690138354802329227598100965400683086939") && td == BigInteger.Parse("3105102262079769208774727854015678543520505790464"), Dec(tn, td));

        // ---- the 79 cores without removing overlaps
        BigInteger n79 = 0; foreach (var c in cores) n79 += 3 * P3(16 - K(c.len));
        Check("79-core sum is 11003/28697814", n79 * 28697814 == 11003 * (2 * P3(16)), Dec(n79, 2 * P3(16)));

        // ---- finite head, e = 0..E, every cylinder replayed at its least parameter
        const int E = 40;
        var cyl = new List<(BigInteger r, int k)>(); int replayFail = 0;
        foreach (var c in cores)
            for (int e = 0; e <= E; e++)
            {
                BigInteger S = Two(c.len); int k = K(c.len + e); BigInteger m3 = P3(k);
                BigInteger r = Mod(-(Two(e) * c.v + 1) * Inv(Two(e) * S, m3), m3), Q = (Two(e) * (c.v + S * r) + 1) / m3;
                BigInteger x = X0 + X * r, m = Two(k) * Q - 1; int len = c.len + e + k;
                var run = Run(m, len);
                if (run.word != new string('1', k) + new string('0', e) + c.word || run.end != Run(x, 19).end || !(m > 0 && m < x)) replayFail++;
                cyl.Add((r, k));
            }
        Check("every head cylinder gives 0 < m < x with the same endpoint", replayFail == 0, $"{cyl.Count} cylinders, e up to {E}");
        var oldCyl = old.Select(o => (r: o.r, k: Enumerable.Range(0, 60).First(i => P3(i) == o.P))).ToList();
        Check("the 42 earlier rows: 74 of 3^11", old.Count == 42 && oldCyl.Sum(o => (long)P3(11 - o.k)) == 74);
        int Kmax = Math.Max(cyl.Max(c => c.k), 11);
        BigInteger Union(IEnumerable<(BigInteger r, int k)> list)
        {
            var kept = new SortedDictionary<int, HashSet<BigInteger>>(); BigInteger total = 0;
            foreach (var c in list.OrderBy(c => c.k))
            {
                if (kept.Any(l => l.Value.Contains(c.r % P3(l.Key)))) continue;
                if (!kept.ContainsKey(c.k)) kept[c.k] = new HashSet<BigInteger>();
                kept[c.k].Add(c.r); total += P3(Kmax - c.k);
            }
            return total;
        }
        BigInteger D = P3(Kmax);
        BigInteger headC = Union(cyl), headA = Union(cyl.Concat(oldCyl));
        // tail e > E of the 79 cores: (3/2) 3^-k(E+1) each
        BigInteger tailE = 0; foreach (var c in cores) tailE += 3 * P3(Kmax - K(c.len + E + 1) < 0 ? 0 : Kmax - K(c.len + E + 1)); // numerator over 2*D
        // upper bounds over 2*D*td
        BigInteger upC = (2 * headC + tailE) * td + tn * 2 * D, upA = (2 * headA + tailE) * td + tn * 2 * D, U = 2 * D * td;
        Console.WriteLine($"     cores only: exact head {Dec(headC, D)}, upper bound {Dec(upC, U)} (all digits truncated)");
        Console.WriteLine($"     with the 42 rows: exact head {Dec(headA, D)}, upper bound {Dec(upA, U)}");
        Console.WriteLine($"     42 rows alone {Dec(74, 177147)}");
        Check("all first-free constructions below 0.000429", upC * 1000000 < 429 * U);
        Check("together with the 42 rows below 0.000484", upA * 1000000 < 484 * U);
        Check("exact lower value with the 42 rows above 0.000438", headA * 1000000 > 438 * D);
        Console.WriteLine($"TOTAL failures {bad}");
    }
}

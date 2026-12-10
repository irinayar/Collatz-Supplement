// Codex's later-meeting results: the 34-pattern union and the thirteen families; and counts with the normalized rule.
// Args: later13_extra_certificates.csv
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;

class P
{
    static int bad = 0;
    static void Check(string name, bool ok, string info = "") { if (!ok) bad++; Console.WriteLine($"{(ok ? "ok  " : "FAIL")} {name} {info}"); }
    static BigInteger T(BigInteger x) => x.IsEven ? x / 2 : (3 * x + 1) / 2;
    static BigInteger P3(int e) => BigInteger.Pow(3, e);
    static BigInteger Two(int e) => BigInteger.One << e;
    static (BigInteger end, string word) Run(BigInteger x, int len) { var w = new char[len]; for (int i = 0; i < len; i++) { w[i] = x.IsEven ? '0' : '1'; x = T(x); } return (x, new string(w)); }
    static bool Expanding(string w, int upTo) { int a = 0; for (int i = 0; i < upTo; i++) { if (w[i] == '1') a++; if (!(P3(a) > Two(i + 1))) return false; } return true; }

    // pattern list: prefix W of length 6..12 beginning 111101, all coefficients above 1
    static List<(string W, bool normalized, int qmin)> Patterns()
    {
        var list = new List<(string, bool, int)>();
        for (int p = 6; p <= 12; p++)
            for (int bits = 0; bits < (1 << (p - 6)); bits++)
            {
                var W = "111101" + (p > 6 ? Convert.ToString(bits, 2).PadLeft(p - 6, '0') : "");
                if (!Expanding(W, p)) continue;
                int a = W.Count(c => c == '1'); BigInteger A = P3(a);
                if (A < Two(p + 1)) { int q = 2; while (!(A * P3(q) > Two(p + q + 2))) q++; list.Add((W, false, q)); }
                if (Two(p + 3) < 3 * A && A < Two(p + 2)) list.Add((W, true, 1));
            }
        return list;
    }
    // status of one candidate on a word s: 1 accepted, 0 rejected, 2 pending with acceptance one half
    static int Status(string s, string W, bool normalized, int qmin)
    {
        if (!s.StartsWith(W)) return 0;
        int i = W.Length, q = 0; while (i < s.Length && s[i] == '1') { i++; q++; }
        if (normalized) { if (s.Length < W.Length + 3) throw new Exception("short"); return s.Substring(W.Length, 3) == "100" ? 1 : 0; }
        if (i == s.Length) { if (q < qmin) throw new Exception("pending below qmin"); return 2; }
        if (q < qmin) return 0;
        if (i + 1 == s.Length) return 2;
        return s[i + 1] == '0' ? 1 : 0;
    }

    static void Main(string[] args)
    {
        var pats = Patterns();
        Check("34 patterns", pats.Count == 34, $"{pats.Count}, with halved partner {pats.Count(x => x.normalized)}");
        long roots = 0, full = 0, half = 0, k242Roots = 0, inside = 0;
        for (int bits = 0; bits < (1 << 12); bits++)
        {
            var s = "111101" + Convert.ToString(bits, 2).PadLeft(12, '0');
            if (!Expanding(s, 14)) continue;
            roots++;
            int k242 = Status(s, "1111010", false, 2);
            int best = 0; foreach (var c in pats) { int st = Status(s, c.W, c.normalized, c.qmin); if (st == 1) { best = 1; break; } if (st == 2) best = 2; }
            if (k242 == 1) continue;                       // already in the earlier family
            if (best == 1) full++;
            else if (best == 2 && k242 != 2) half++;
        }
        // measure of pool minus the earlier family, restricted to words not descending through step 14
        Check("depth-18 classification", roots == 1792 && full == 330 && half == 20, $"roots {roots}, full {full}, half {half}");
        var num = new BigInteger(2 * full + half); var den = Two(19); var g = BigInteger.GreatestCommonDivisor(num, den);
        Check("added density 85/65536", num / g == 85 && den / g == 65536, $"{num / g}/{den / g}");
        // replay the pattern meetings at actual integers: every pattern, q = qmin..qmin+3
        int replay = 0, fail = 0;
        foreach (var c in pats)
            for (int q = c.qmin; q <= (c.normalized ? 1 : c.qmin + 3); q++)
            {
                var word = c.W + new string('1', q) + "00";
                // residue of x for this parity word
                BigInteger x = 0; for (int i = 0; i < word.Length; i++) { if (Run(x + Two(word.Length + 5), i + 1).word != word.Substring(0, i + 1)) x += Two(i); }
                x += Two(word.Length + 5); int p = c.W.Length; var z = Run(x, p).end;
                BigInteger m = c.normalized ? (z - 1) / 4 : (z - 1) / 2; replay++;
                BigInteger lhs = Run(x, c.normalized ? p + 3 : p + q + 2).end, rhs = Run(m, c.normalized ? 1 : q + 1).end;
                if (lhs != rhs || m.IsEven || !(m <= x - 2) || Run(x, word.Length).word != word) fail++;
            }
        Check("pattern meetings replay with an odd partner at most x-2", fail == 0, $"{replay} cases");
        Check("the displayed example", new[] { 0, 1, 99 }.All(h => Run(367 + 512 * h, 9).end == T(349 + 486 * h) && 349 + 486 * h < 365 + 512 * h && Run(367 + 512 * h, 9).word.StartsWith("111101100")));

        // thirteen further families
        var lines = File.ReadAllLines(args[0]).Skip(1).Select(l => l.Split(',')).ToList();
        int rowFail = 0; BigInteger dn = 0, dd = BigInteger.Zero; int maxJ = 0; var cyl = new List<(BigInteger r, int j)>();
        foreach (var f in lines)
        {
            int j = int.Parse(f[4]), s = int.Parse(f[5]); BigInteger nr = BigInteger.Parse(f[7]), np = BigInteger.Parse(f[8]), mr = BigInteger.Parse(f[9]), mp = BigInteger.Parse(f[10]);
            for (int k = 0; k < 3; k++)
            {
                BigInteger h = k == 2 ? BigInteger.Pow(10, 25) : k, n = nr + np * h, m = mr + mp * h, x = n + 2;
                var a = Run(x, j); var b = Run(m, s);
                if (a.end != b.end || a.word != f[12] || b.word != f[13] || !(m <= n) || m.IsEven || !Expanding(a.word, j)) rowFail++;
            }
            if (np != Two(j)) rowFail++;
            maxJ = Math.Max(maxJ, j); cyl.Add((nr, j));
            // outside the pool and the earlier family: no pattern completes or is pending on its word
            var w = f[12];
            foreach (var c in pats.Append((W: "1111010", normalized: false, qmin: 2)))
            {
                if (!w.StartsWith(c.W)) continue;
                int i = c.W.Length, q = 0; while (i < w.Length && w[i] == '1') { i++; q++; }
                bool possible = c.normalized ? (w.Length < c.W.Length + 3 || w.Substring(c.W.Length, 3) == "100") : (i == w.Length || (q >= c.qmin && (i + 1 >= w.Length || w[i + 1] == '0')));
                if (possible) rowFail++;
            }
        }
        for (int i = 0; i < cyl.Count; i++) for (int k = i + 1; k < cyl.Count; k++) if ((cyl[i].r - cyl[k].r) % Two(Math.Min(cyl[i].j, cyl[k].j)) == 0) rowFail++;
        Check("thirteen families: meetings, odd smaller partner, outside the pool, disjoint", lines.Count == 13 && rowFail == 0, $"largest target length {maxJ}");
        BigInteger sum = 0; foreach (var c in cyl) sum += Two(maxJ - c.j);
        var g2 = BigInteger.GreatestCommonDivisor(sum, Two(maxJ));
        Check("their density", sum / g2 == BigInteger.Parse("19937444346470401") && Two(maxJ) / g2 == BigInteger.Parse("2361183241434822606848"), $"{sum / g2}/{Two(maxJ) / g2}");

        // counts of undescended words with all three rules (halved partner: run of length one, coefficient below 4)
        BigInteger Count(int n)
        {
            var p3 = new BigInteger[n + 1]; var p2 = new BigInteger[n + 1]; for (int i = 0; i <= n; i++) { p3[i] = P3(i); p2[i] = Two(i); }
            var start = new BigInteger[n + 1, n + 1]; start[0, 0] = 1; BigInteger total = n == 0 ? 1 : 0;
            for (int i = 0; i < n; i++)
                for (int a = 0; a <= i; a++)
                {
                    var ways = start[i, a]; if (ways.IsZero) continue;
                    bool low2 = p3[a] < 2 * p2[i], low4 = p3[a] < 4 * p2[i];
                    for (int q = 1; i + q <= n; q++)
                    {
                        if (i + q == n) { total += ways; break; }
                        int b = a + q, s = i + q;
                        for (int j = 1; s + j <= n; j++)
                        {
                            if (!(p3[b] > p2[s + j])) break;
                            if (j >= 2 && (low2 || (q == 1 && low4))) break;
                            if (j % 2 == 0 && 2 * p3[b] < 3 * p2[s + j]) break;
                            if (s + j == n) total += ways; else start[s + j, b] += ways;
                        }
                    }
                }
            return total;
        }
        var N22 = 93222; var M22 = Count(22);
        // the same count from actual integers
        long direct = 0;
        for (long r = 0; r < (1L << 22); r++)
        {
            long x = r + (1L << 22), y = x; var w = new char[22]; for (int i = 0; i < 22; i++) { w[i] = (y & 1) == 1 ? '1' : '0'; y = (y & 1) == 1 ? (3 * y + 1) / 2 : y / 2; }
            int a = 0; bool ok = true; var odd = new int[23];
            for (int i = 0; i < 22; i++) { if (w[i] == '1') a++; odd[i + 1] = a; if (!(P3Small(a) > (1L << (i + 1)))) { ok = false; break; } }
            if (!ok) continue;
            for (int i = 0; i < 22 && ok; i++)
            {
                if (w[i] == '1' && (i == 0 || w[i - 1] == '0'))
                {
                    int e = i; while (e < 22 && w[e] == '1') e++;
                    bool two = e + 1 < 22 && w[e] == '0' && w[e + 1] == '0';
                    if (two && (P3Small(odd[i]) < 2 * (1L << i) || (e - i == 1 && P3Small(odd[i]) < 4 * (1L << i)))) ok = false;
                }
                if (w[i] == '0') { int s = i; int run = 0; while (s >= 0 && w[s] == '0') { s--; run++; } if (s >= 0 && run % 2 == 0 && 2 * P3Small(odd[i + 1]) < 3 * (1L << (i + 1))) ok = false; }
            }
            if (ok) direct++;
        }
        Check("n = 22 with all three rules, two ways", M22 == direct, $"N {N22}, M {M22}, direct {direct}");
        var N100 = 0.0; Console.WriteLine($"     all-three count at n=100: {Count(100)}");
        bool ineq = true;
        for (int n = 0; n <= 60; n++) { var Nn = CountNone(n); if (Count(n + 7) < Nn) ineq = false; }
        Check("M(n+7) >= N(n), n = 0..60", ineq);
        Console.WriteLine($"TOTAL failures {bad}");
    }
    static long P3Small(int a) { long v = 1; for (int i = 0; i < a; i++) v *= 3; return v; }
    static BigInteger CountNone(int n)
    {
        var cur = new Dictionary<int, BigInteger> { [0] = 1 };
        for (int i = 1; i <= n; i++)
        {
            var nx = new Dictionary<int, BigInteger>();
            foreach (var kv in cur) foreach (int bit in new[] { 0, 1 }) { int a = kv.Key + bit; if (P3(a) > Two(i)) nx[a] = nx.GetValueOrDefault(a) + kv.Value; }
            cur = nx;
        }
        return cur.Values.Aggregate(BigInteger.Zero, (s, v) => s + v);
    }
}

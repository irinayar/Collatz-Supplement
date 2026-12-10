// Codex 13:46: minimum partner in one odd run, the height bound, the finite-cutoff densities for 13 mod 32,
// the captured earlier families, the new class, and the barrier. Args: later13_extra_certificates.csv meetings22.csv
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
    static (BigInteger end, string word) Run(BigInteger x, int len) { var w = new char[len]; for (int i = 0; i < len; i++) { w[i] = x.IsEven ? '0' : '1'; x = T(x); } return (x, new string(w)); }
    static BigInteger[] p3 = Enumerable.Range(0, 200).Select(i => BigInteger.Pow(3, i)).ToArray();
    static BigInteger Two(int e) => BigInteger.One << e;
    static BigInteger Mod(BigInteger a, BigInteger m) => (a % m + m) % m;
    static BigInteger Inv(BigInteger a, BigInteger m) { BigInteger g0 = m, g1 = Mod(a, m), s0 = 0, s1 = 1; while (g1 != 0) { var q = g0 / g1; (g0, g1) = (g1, g0 - q * g1); (s0, s1) = (s1, s0 - q * s1); } return Mod(s0, m); }
    const int Unit = 256;                                  // measures are integers over 2^Unit
    static bool Above(int a, int j) => p3[a] > Two(j);      // coefficient above 1 after j letters with a odd

    // probability (times 2^Unit) of surviving through step 14 from position j with a odd letters
    static Dictionary<(int, int), BigInteger> gm = new();
    static BigInteger G(int j, int a)
    {
        if (j >= 14) return Two(Unit);
        if (gm.TryGetValue((j, a), out var v)) return v;
        BigInteger s = 0; foreach (int bit in new[] { 0, 1 }) if (Above(a + bit, j + 1)) s += G(j + 1, a + bit);
        return gm[(j, a)] = s / 2;
    }
    // is there an affordable suffix start for a run that begins at r (b odd letters before it) and has q odd letters?
    static bool Eligible(int r, int b, int q, int cut)
    {
        for (int t = Math.Max(6, r); t <= Math.Min(cut, r + q - 1); t++)
        {
            int at = b + (t - r), left = r + q - t;
            if (left >= 2 ? p3[at] < Two(t + 1) : p3[at] < Two(t + 2)) return true;
        }
        return false;
    }
    static Dictionary<(int, int), BigInteger> fm;
    // conditional measure of meeting the rule from a position that starts an odd run (the letter there is read here)
    static BigInteger F(int r, int b, int cut)
    {
        if (r > cut) return 0;                               // every later suffix start exceeds the cutoff
        if (fm.TryGetValue((r, b), out var v)) return v;
        BigInteger total = 0; int qMax = cut - r + 4;
        for (int q = 1; q < qMax; q++)
        {
            int s = r + q, a = b + q;                        // letters r..s-1 odd, then one even
            if (!Above(a, s + 1)) continue;                  // descends at the first even letter
            // next letter odd: a new run starts at s+1
            BigInteger part = F(s + 1, a, cut);   // F itself reads the odd letter
            // second even letter: the meeting is completed here
            if (Above(a, s + 2))
            {
                bool earlierFamily = r == 7 && q >= 2;        // 1111010 1^q 00 is the earlier family: removed entirely
                if (!earlierFamily) part += (Eligible(r, b, q, cut) ? G(s + 2, a) : H(s + 2, a, cut)) / 2;
            }
            total += part >> (q + 1);                        // probability of 1^q 0
        }
        // long runs: the start condition no longer changes; the meeting happens exactly when the next zero is followed by a zero
        if (r != 7 && Eligible(r, b, qMax, cut)) total += Two(Unit) >> (qMax - 1 + 1 + 1);
        return fm[(r, b)] = total;
    }
    // after at least two even letters without a meeting
    static BigInteger H(int j, int a, int cut)
    {
        if (j > cut) return 0;
        BigInteger s = F(j, a, cut);                         // F counts its first odd letter itself
        if (Above(a, j + 1)) s += H(j + 1, a, cut) / 2;
        return s;
    }

    static void Main(string[] args)
    {
        // ---- minimum partner within one run, windows
        bool min = true; int cases = 0;
        for (int q = 1; q <= 12; q++)
            for (BigInteger v = 1; v < 400; v += 2)
            {
                if (p3[q] * v % 4 != 1) continue;
                BigInteger z = Two(q) * v - 1, y = Run(z, q + 2).end; var partners = new List<BigInteger>(); BigInteger s = z;
                for (int j = 0; j < q; j++)
                {
                    BigInteger m = q - j >= 2 ? (s - 1) / 2 : (s - 1) / 4;
                    if (m.IsEven || (q - j >= 2 ? Run(m, q - j + 1).end != y : T(m) != y)) min = false;
                    partners.Add(m); s = T(s);
                }
                BigInteger want = q == 1 ? (z - 1) / 4 : q == 2 ? (3 * z - 1) / 8 : (z - 1) / 2;
                if (partners.Min() != want) min = false; cases++;
            }
        Check("smallest partner within one run, q = 1..12", min, $"{cases} states");
        // ---- height bound
        BigInteger best = 0; (int t, int a, int d) at = (0, 0, 0); int states = 0;
        for (int t = 1; t <= 64; t++) foreach (int d in new[] { 2, 4 }) for (int a = 1; a <= t; a++)
        {
            if (!(Two(t) < p3[a] && p3[a] < d * Two(t))) continue;
            states++; BigInteger num = a * p3[a - 1] + (2 * d - 1) * Two(t), den = d * Two(t) - p3[a], c = (num + den - 1) / den;
            if (c > best) { best = c; at = (t, a, d); }
        }
        Check("height threshold 1339 over all count states", best == 1339 && states == 122, $"{states} states, maximum {best} at t={at.t}, a={at.a}, d={at.d}");
        // ---- densities with the suffix start at most `cut`
        var expect = new Dictionary<int, (string n, string d)> { [12] = ("85", "65536"), [18] = ("3935", "2097152"), [24] = ("291623", "134217728"), [32] = ("82411051", "34359738368"), [48] = ("5790325371523", "2251799813685248"), [64] = ("194022311743199313", "73786976294838206464") };
        var dens = new Dictionary<int, (BigInteger n, BigInteger d)>();
        foreach (var kv in expect)
        {
            fm = new Dictionary<(int, int), BigInteger>();
            BigInteger val = F(5, 4, kv.Key);                 // after 11110; the run at position 5 begins with the sixth letter
            BigInteger den = Two(Unit + 5); var g = BigInteger.GreatestCommonDivisor(val, den); dens[kv.Key] = (val / g, den / g);
            Check($"density for starts up to {kv.Key}", val / g == BigInteger.Parse(kv.Value.n) && den / g == BigInteger.Parse(kv.Value.d), $"{val / g}/{den / g}");
        }
        // ---- the earlier thirteen families inside cutoff 64, and the net gain
        bool Met(string w, int cut)
        {
            for (int r = 5; r < w.Length;)
            {
                if (w[r] != '1') { r++; continue; }
                if (r > 5 && w[r - 1] == '1') { r++; continue; }
                int e = r; while (e < w.Length && w[e] == '1') e++;
                int b = w.Substring(0, r).Count(c => c == '1'), q = e - r;
                if (e + 1 < w.Length && w[e] == '0' && w[e + 1] == '0' && Eligible(r, b, q, cut))
                {
                    bool above = true; int a = 0; for (int i = 0; i < e + 2; i++) { if (w[i] == '1') a++; if (!Above(a, i + 1)) above = false; }
                    if (above) return true;
                }
                r = e;
            }
            return false;
        }
        var fam = File.ReadAllLines(args[0]).Skip(1).Select(l => l.Split(',')).Select(f => (w: f[12], j: int.Parse(f[4]), r: BigInteger.Parse(f[7]))).ToList();
        var captured = fam.Where(f => Met(f.w, 64)).ToList();
        BigInteger capU = captured.Aggregate(BigInteger.Zero, (s, f) => s + Two(Unit - f.j));
        var cg = BigInteger.GreatestCommonDivisor(capU, Two(Unit));
        Check("twelve of the thirteen families lie within cutoff 64", fam.Count == 13 && captured.Count == 12 && capU / cg == BigInteger.Parse("2433770061825") && Two(Unit) / cg == BigInteger.Parse("288230376151711744"), $"{captured.Count}, mass {capU / cg}/{Two(Unit) / cg}");
        BigInteger D66 = Two(66), p64 = dens[64].n * (D66 / dens[64].d), p12 = dens[12].n * (D66 / dens[12].d), allFam = fam.Aggregate(BigInteger.Zero, (s, f) => s + Two(Unit - f.j)) >> (Unit - 66), capD = capU >> (Unit - 66);
        BigInteger net = p64 - p12 - capD, remainder = 13 * Two(66 - 11) - p12 - allFam;
        var ng = BigInteger.GreatestCommonDivisor(net, D66);
        Check("net gain beyond the 34 patterns and the thirteen", net / ng == BigInteger.Parse("97697774525749073"), $"{net / ng}/{D66 / ng}");
        Console.WriteLine($"     share of the named set at 64: {(double)(p64 * 1000000 / (13 * Two(55))) / 1e4:F4}%, at 12: {(double)(p12 * 1000000 / (13 * Two(55))) / 1e4:F4}%, net of remainder {(double)(net * 1000000 / remainder) / 1e4:F4}%");
        // ---- the new class
        bool w = true; string tw = "1111010101011011011100";
        foreach (var h in new BigInteger[] { 0, 1, 2, BigInteger.Pow(10, 20) })
        {
            BigInteger n = 987437 + 4194304 * h, m = 667275 + 2834352 * h; var r = Run(n + 2, 22);
            if (r.end != Run(m, 4).end || r.word != tw || Run(m, 4).word != "1101" || !(m < n) || m.IsEven) w = false;
        }
        for (int i = 0, a = 0; i < tw.Length; i++) { if (tw[i] == '1') a++; if (!Above(a, i + 1)) w = false; }
        Check("the class n = 987437 + 2^22 h", w && !Met(tw, 12) && Met(tw, 64) && fam.All(f => !tw.StartsWith(f.w) && !f.w.StartsWith(tw)));
        // ---- barrier
        string B = "111101110"; var br = Run(495, 9);
        bool bar = br.word == B && br.end * 512 == 2187 * 495 + 2363 && p3[7] > 4 * Two(9);
        var level = new List<(string w, int a)> { ("", 0) }; int words = 0;
        for (int len = 0; len <= 13; len++)
        {
            foreach (var v in level) { words++; if (Met(B + v.w + "0000000000000000", 64) && Met(B + v.w, 64)) bar = false; }
            var nx = new List<(string, int)>(); foreach (var v in level) foreach (var bit in "01") { int a = v.a + (bit == '1' ? 1 : 0); if (Above(a, v.w.Length + 1)) nx.Add((v.w + bit, a)); } level = nx;
        }
        Check("words B v with v undescended have no completed meeting", bar, $"{words} words");
        BigInteger L = Two(64), rx = Mod(-2875 * Inv(2187, L), L);
        Check("the residue escaping starts up to 64", rx == BigInteger.Parse("6207957767832752623") && Run(rx, 64).word == B + new string('1', 55) && !Met(Run(rx, 64).word + "00", 64), $"x = {rx} mod 2^64");
        // ---- the shell count
        BigInteger M0 = 2075 * Two(60);
        var rows = File.ReadAllLines(args[1]).Skip(1).Take(16).Select(l => l.Split(',').Select(s => s.Trim('"')).ToArray()).ToList();
        int count = 0, total = 0; BigInteger first = 0;
        for (BigInteger x = rx + L * ((M0 - rx) / L + 1); x < 2 * M0; x += L)
        {
            total++;
            if (x % 3 == 2 || x % 9 == 4 || x % 81 == 10 || rows.Any(l => (x - BigInteger.Parse(l[2])) % BigInteger.Parse(l[3]) == 0)) continue;
            var word = Run(x, 71).word; if (fam.Any(f => word.StartsWith(f.w))) continue;
            if (count == 0) first = x; count++;
        }
        Check("68 shell targets outside the named ternary union and the thirteen", count == 68, $"{count} of {total}, first {first}");
        Console.WriteLine($"TOTAL failures {bad}");
    }
}

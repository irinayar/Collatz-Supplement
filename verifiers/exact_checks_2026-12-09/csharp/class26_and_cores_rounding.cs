// The class-26 progression outside the enlarged successor list, and the core census and expansion at endpoint 19.
// Args: coverage_j4_L24.json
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
    // inverse modulo a power of two or of three
    static BigInteger Inv(BigInteger a, BigInteger m) { BigInteger g0 = m, g1 = Mod(a, m), s0 = 0, s1 = 1; while (g1 != 0) { var q = g0 / g1; (g0, g1) = (g1, g0 - q * g1); (s0, s1) = (s1, s0 - q * s1); } return Mod(s0, m); }

    static void Main(string[] args)
    {
        // ---- class 26 progression
        using var doc = JsonDocument.Parse(File.ReadAllText(args[0]));
        var rows = doc.RootElement.GetProperty("certificates").EnumerateArray().Select(e => (d: e.GetProperty("d").GetInt32(), c: e.GetProperty("residue").GetInt64())).ToList();
        Check("no row of the 1101 catalogue meets tau = 1 mod 729", rows.All(r => { long m = (long)BigInteger.Pow(3, Math.Min(r.d, 6)); return r.c % m != 1 % m; }), $"{rows.Count} rows");
        bool ok = true; BigInteger A = Two(12) * P3(6);
        for (int H = 16; H <= 80; H++)
        {
            BigInteger D = Two(H - 12), rH = Mod(-46 * Inv(P3(14), D), D);
            foreach (int v in new[] { 0, 1, 5 })
            {
                BigInteger r = rH + D * v, n = 26 + A * r, x = n + 1; var run = Run(x, H);
                if (run.word != "11011111010" + new string('1', H - 11)) ok = false;
                BigInteger y = x; for (int i = 1; i <= H; i++) { y = T(y); if (y <= x) ok = false; }
                // none of: ancestors, C74, the imports of this class, the third-step rule
                if (n % 3 == 1 || n % 9 == 3 || n % 81 == 9 || x % 16384 == 839 || x % 512 == 411 || x % 2048 == 155 || x % 2048 == 1787 || x % 1024 == 539) ok = false;
                if ((x - 11) / 16 % 729 != 1) ok = false;
                BigInteger w = 2 + 9 * ((x - 27) / 128); int s = 0; while (w.IsEven) { w /= 2; s++; }
                if ((x - 27) % 128 != 0 || (int)(w % 4) == (s % 2 == 0 ? 1 : 3)) ok = false;
                BigInteger back = (Run(x, 11).end - 1) / 2; if (!(back > x)) ok = false;
            }
        }
        Check("class-26 progressions for H = 16..80", ok);

        // ---- first-free cores: inverse words from T^19(x(0)) ending at the 29th odd inverse, at most 18 even inputs
        var cores = new List<(BigInteger v, int len, int odds, string word, BigInteger delta)>(); long states = 0;
        void Rec(BigInteger v, int odds, int evens, string word)
        {
            states++;
            if (odds == 29) { if (v > 0) cores.Add((v, word.Length, odds, word, Two(word.Length) * (X0 + 1) - X * (v + 1))); return; }
            if (v % 3 == 0) return;
            // choose the next odd block: 2^a v = 1 mod 3, with a - 1 extra even inputs
            int a = v % 3 == 2 ? 1 : 2;
            for (; evens + a - 1 <= 18; a += 2) Rec((Two(a) * v - 1) / 3, odds + 1, evens + a - 1, "1" + new string('0', a - 1) + word);
        }
        Rec(Y0, 0, 0, "");
        var good = cores.Where(c => c.delta > 0).ToList();
        Check("79 first-free cores, 68 with positive shifted margin", cores.Count == 79 && good.Count == 68, $"cores {cores.Count}, admissible {good.Count}, states {states}");
        Console.WriteLine($"     admissible lengths: {string.Join(" ", good.GroupBy(c => c.len).OrderBy(g => g.Key).Select(g => $"{g.Key}:{g.Count()}"))}");
        bool rep = good.All(c => Run(c.v, c.len).word == c.word && Run(c.v, c.len).end == Y0 && Run(c.v + Two(c.len), c.len).end == Y0 + P3(29));
        Check("every admissible core replays", rep);
        string CA = "1101101111110011110001010100001111111111101", CB = "11010101111000001101010001110111111111111101";
        Check("the two earlier words are among them", good.Any(c => c.word == CA) && good.Any(c => c.word == CB));
        // the uniform theorem and the expansion C_a
        bool th = true; int members = 0;
        foreach (var c in good.Take(12).Concat(good.Where(c => c.word == CA || c.word == CB)))
            for (int a = 0; a <= 4; a++)
            {
                string Ca = "1" + new string('0', 2 * a) + c.word.Substring(1);
                BigInteger va = Two(2 * a) * c.v + (Two(2 * a) - 1) / 3, S = Two(c.len + 2 * a), delta = S * (X0 + 1) - X * (va + 1);
                if (c.word[0] != '1' || Run(va, Ca.Length).word != Ca || Run(va, Ca.Length).end != Y0 || delta != Two(2 * a) * c.delta + 2 * X * (Two(2 * a) - 1) / 3 || delta <= 0) th = false;
                for (int e = 0; e <= 3; e++)
                {
                    int k = 1; while (!(S * Two(e + k) < X * P3(k))) k++;
                    BigInteger m3 = P3(k), r = Mod(-(Two(e) * va + 1) * Inv(Two(e) * S, m3), m3), Q = (Two(e) * (va + S * r) + 1) / m3;
                    BigInteger t = r + m3 * 2, x = X0 + X * t, m = Two(k) * Q - 1 + Two(e + k) * S * 2; int len = Ca.Length + e + k;
                    var run = Run(m, len);
                    if (run.word != new string('1', k) + new string('0', e) + Ca || run.end != Run(x, 19).end || !(m > 0 && m < x)) th = false;
                    members++;
                }
            }
        Check("uniform extension theorem and core expansion", th, $"{members} members");
        Check("the two earlier words never cover t = 2 mod 3", new[] { (CA, BigInteger.Parse("1122597077243")), (CB, BigInteger.Parse("2245194154411")) }.All(c => Mod(c.Item2 + 2 * Two(c.Item1.Length), 3) == 0));
        // the displayed 57-step member
        {
            string C = "11011001011001110010001100110111111111111101"; BigInteger v0 = 2245194154427;
            var f = good.FirstOrDefault(c => c.word == C);
            bool ex = f.word != null && f.v == v0;
            BigInteger S = Two(44), m3 = P3(12), r = Mod(-(2 * v0 + 1) * Inv(2 * S, m3), m3);
            ex = ex && r == 264647 && Mod(r, 3) == 2 && Mod(r, 177147) == 87500;
            for (int h = 0; h < 3; h++)
            {
                BigInteger n = BigInteger.Parse("73738136663830374") + BigInteger.Parse("148074416822550528") * h, m = BigInteger.Parse("71766518901141503") + BigInteger.Parse("144115188075855872") * h;
                if (Run(n + 1, 19).end != Run(m, 57).end || !(m < n) || n + 1 != X0 + X * (r + m3 * h)) ex = false;
            }
            Check("the 57-step member on t = 2 mod 3", ex, $"residue {r}");
        }
        // ---- the cores with non-positive margin, under Delta >= -S
        {
            var rest = cores.Where(c => c.delta <= 0).ToList();
            bool bound = cores.All(c => c.delta > -Two(c.len)); int fails = 0, n = 0, minK = 999; bool strictNeg = rest.All(c => c.delta < 0);
            foreach (var c in rest)
                for (int e = 0; e <= 6; e++)
                {
                    BigInteger S = Two(c.len); int k = 1; while (!(S * Two(e + k) < X * P3(k))) k++; minK = Math.Min(minK, k);
                    BigInteger m3 = P3(k), r = Mod(-(Two(e) * c.v + 1) * Inv(Two(e) * S, m3), m3), Q = (Two(e) * (c.v + S * r) + 1) / m3;
                    foreach (int h in new[] { 0, 1, 7 })
                    {
                        BigInteger tt = r + m3 * h, x = X0 + X * tt, m = Two(k) * Q - 1 + Two(e + k) * S * h; int len = c.len + e + k;
                        var run = Run(m, len); n++;
                        if (run.word != new string('1', k) + new string('0', e) + c.word || run.end != Run(x, 19).end || !(m > 0 && m < x)) fails++;
                    }
                }
            Check("all 79 cores have Delta > -S", bound, $"non-positive margins {rest.Count}, all negative {strictNeg}");
            Check("the other 11 cores give smaller origins", rest.Count == 11 && fails == 0 && minK >= 4, $"members {n}, failures {fails}, least k {minK}");
        }
        Console.WriteLine($"TOTAL failures {bad}");
    }
}

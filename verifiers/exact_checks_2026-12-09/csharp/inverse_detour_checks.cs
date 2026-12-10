// Inverse detours for 13 mod 32 (Codex 14:12). Args: barrier_finite_ledger.json meetings22.csv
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
    static BigInteger It(BigInteger x, int n) { for (int i = 0; i < n; i++) x = T(x); return x; }
    static BigInteger P3(int e) => BigInteger.Pow(3, e);
    static BigInteger Two(int e) => BigInteger.One << e;
    static BigInteger Mod(BigInteger a, BigInteger m) => (a % m + m) % m;
    static BigInteger Inv(BigInteger a, BigInteger m) { BigInteger g0 = m, g1 = Mod(a, m), s0 = 0, s1 = 1; while (g1 != 0) { var q = g0 / g1; (g0, g1) = (g1, g0 - q * g1); (s0, s1) = (s1, s0 - q * s1); } return Mod(s0, m); }
    static int V3(int n) { int v = 0; while (n % 3 == 0) { n /= 3; v++; } return v; }

    static void Main(string[] args)
    {
        int K(int s) { int k = 1; while (!(Two(k + 2 * s) < P3(k))) k++; return k; }
        BigInteger Res(int s, int k) { BigInteger m = P3(k), a = BigInteger.Pow(4, s); return Mod(-((a + 2) / 3) * Inv(a, m), m); }
        // general rule on a grid of s, k
        bool gen = true; int cases = 0;
        for (int s = 0; s <= 12; s++) for (int k = Math.Max(1, K(s)); k <= K(s) + 3; k++)
        {
            BigInteger r = Res(s, k), x = r; if (x.IsEven) x += P3(k);
            foreach (var h in new[] { 0, 1, 5 })
            {
                BigInteger y = x + 2 * P3(k) * h, G = BigInteger.Pow(4, s) * y + (BigInteger.Pow(4, s) - 1) / 3, m = Two(k) * (G + 1) / P3(k) - 1;
                if ((G + 1) % P3(k) != 0 || It(m, k + 2 * s + 1) != T(y) || m.IsEven || !(m <= y - 2 || y < 3) || (s % 3 == 2 && y % 3 != 0)) gen = false;
                cases++;
            }
        }
        Check("detour meetings, odd smaller partner, multiple of 3 when s = 2 mod 3", gen, $"{cases} cases");
        bool iso = true; for (int s = 0; s < 60; s++) for (int t = s + 1; t < 60; t++) { BigInteger d = Res(s, 12) - Res(t, 12); int v = 0; d = Mod(d, P3(12)); while (v < 12 && d % 3 == 0) { d /= 3; v++; } if (v != Math.Min(12, V3(t - s))) iso = false; }
        Check("isometry v3(f(s)-f(t)) = v3(s-t) to precision 12", iso);
        var ks = new List<int>(); for (int s = 5; s <= 62; s += 3) ks.Add(K(s));
        Check("minimal k for s = 5, 8, ..., 62", string.Join(",", ks) == "18,28,38,48,59,69,79,89,100,110,120,130,141,151,161,171,182,192,202,212", string.Join(",", ks));
        // the compact parent and the refinement
        bool ex = true;
        foreach (var h in new BigInteger[] { 0, 1, 2, BigInteger.Pow(10, 15) })
            foreach (var (n0, np, m0, mp) in new[] { (BigInteger.Parse("7036373293"), BigInteger.Parse("12397455648"), BigInteger.Parse("4875354111"), BigInteger.Parse("8589934592")),
                (BigInteger.Parse("13970483781642847951577174509"), BigInteger.Parse("914770766015284035973306908672"), BigInteger.Parse("9679852488302192812059262975"), BigInteger.Parse("633825300114114700748351602688")) })
            { BigInteger n = n0 + np * h, m = m0 + mp * h; if (T(n + 2) != It(m, 29) || !(m < n) || m.IsEven || n % 32 != 13) ex = false; }
        Check("both displayed progressions", ex);
        BigInteger xb = BigInteger.Parse("13970483781642847951577174509") + 2; var w = new char[64]; BigInteger z = xb; for (int i = 0; i < 64; i++) { w[i] = z.IsEven ? '0' : '1'; z = T(z); }
        Check("refinement follows 111101110 and then 55 odd steps", new string(w) == "111101110" + new string('1', 55) && xb % Two(71) == BigInteger.Parse("61548189988961407471"));
        // the twenty parent classes against the finite ledger, the extra class and the sixteen stored progressions
        using var doc = JsonDocument.Parse(File.ReadAllText(args[0]));
        var rows = doc.RootElement.GetProperty("finite_ledger").EnumerateArray().Select(e => (id: e.GetProperty("id").GetString(), r: BigInteger.Parse(e.GetProperty("residue").ToString()), m: BigInteger.Parse(e.GetProperty("modulus").ToString()))).ToList();
        rows.Add(("C121", 303, 5184));
        foreach (var l in File.ReadAllLines(args[1]).Skip(1).Take(16).Select(l => l.Split(',').Select(s => s.Trim('"')).ToArray())) rows.Add((l[1], BigInteger.Parse(l[2]), BigInteger.Parse(l[3])));
        int hit = 0, parents = 0; var hit2 = new List<string>();
        for (int s = 2; s <= 62; s += 3)
        {
            int k = K(s); BigInteger M = P3(k), r = Res(s, k);
            // x = r mod 3^k and x = 15 mod 32
            BigInteger x0 = r + M * Mod((15 - r) * Inv(M, 32), 32), per = 32 * M;
            var meets = rows.Where(c => (x0 - c.r) % BigInteger.GreatestCommonDivisor(per, c.m) == 0).Select(c => c.id).ToList();
            if (s == 2) { hit2 = meets; continue; }
            if (meets.Count > 0) hit++; else parents++;
        }
        Check("20 parents avoid every row of the finite ledger, the extra class and the 16 progressions", rows.Count == 136 && parents == 20 && hit == 0, $"rows {rows.Count}, free parents {parents}; the class s=2 meets {string.Join(" ", hit2.Take(3))}");
        // the exact increment
        int kmax = K(62); BigInteger S = 0; for (int s = 5; s <= 62; s += 3) S += P3(kmax - K(s));   // over 3^kmax
        BigInteger num = (13 * Two(71 - 11) - BigInteger.Parse("194022311743199313") * Two(5) - 1) * S, den = Two(71) * P3(kmax);
        double val = (double)(num * BigInteger.Pow(10, 30) / den) / 1e30;
        Check("increment 9.5973926916e-12", Math.Abs(val - 9.5973926916e-12) < 1e-21, val.ToString("E12"));
        Console.WriteLine($"TOTAL failures {bad}");
    }
}

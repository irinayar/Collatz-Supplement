// Codex 15:12 pullback, and whether its starting numbers have smaller ancestors. Args: barrier_finite_ledger.json meetings22.csv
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
    static BigInteger[] p3 = Enumerable.Range(0, 80).Select(i => BigInteger.Pow(3, i)).ToArray();
    static BigInteger Two(int e) => BigInteger.One << e;
    static BigInteger Mod(BigInteger a, BigInteger m) => (a % m + m) % m;
    static BigInteger Inv(BigInteger a, BigInteger m) { BigInteger g0 = m, g1 = Mod(a, m), s0 = 0, s1 = 1; while (g1 != 0) { var q = g0 / g1; (g0, g1) = (g1, g0 - q * g1); (s0, s1) = (s1, s0 - q * s1); } return Mod(s0, m); }

    static void Main(string[] args)
    {
        BigInteger n0 = BigInteger.Parse("1650128071008500235824828010989"), np = BigInteger.Parse("5209905378321422361129224503296"),
                   m0 = BigInteger.Parse("1606006779602072111422023663615"), mp = BigInteger.Parse("5070602400912917605986812821504");
        bool ok = np == Two(64) * p3[24] && mp == Two(102);
        foreach (var h in new BigInteger[] { 0, 1, 2, BigInteger.Pow(10, 12) })
        {
            BigInteger n = n0 + np * h, m = m0 + mp * h, x = n + 2; var r = Run(m, 39);
            if (r.end != T(x) || r.word != new string('1', 25) + new string('0', 14) || !(m < n) || n % 32 != 13 || x % Two(64) != BigInteger.Parse("6207957767832752623") || x % p3[24] != BigInteger.Parse("221027314255") || Run(x, 64).word != "111101110" + new string('1', 55)) ok = false;
        }
        Check("identity, partner word, both phases, hard prefix", ok);
        BigInteger res = BigInteger.Parse("221027314255");
        BigInteger a7 = Two(14), f7 = Mod(-((a7 + 2) / 3) * Inv(a7, p3[24]), p3[24]);
        int k7 = 1; while (!(Two(14 + k7) < p3[k7])) k7++;
        Check("it is the detour with s = 7 at its least k = 24", f7 == res && k7 == 24, $"x mod 3 = {res % 3}, mod 9 = {res % 9}");

        // smaller ancestors of x decided by x mod 3^24: contracting inverse words (2^len < 3^odd) with at most 24 odd letters
        string found = null; long nodes = 0;
        void Rec(BigInteger v, int digits, int len, int odds, string word)
        {
            if (found != null) return; nodes++;
            if (odds > 0 && Two(len) < p3[odds]) { found = word; return; }
            if (odds >= 24 || !(Two(len) < p3[24])) return;
            if (digits > 0 && v % 3 == 2) Rec((2 * v - 1) / 3 % p3[digits - 1], digits - 1, len + 1, odds + 1, "1" + word);
            if (found == null) Rec(2 * v % p3[digits], digits, len + 1, odds, "0" + word);
        }
        Rec(res, 24, 0, 0, "");
        if (found == null) Console.WriteLine($"     no contracting ancestor word with at most 24 odd letters ({nodes} nodes)");
        else
        {
            int k = found.Count(c => c == '1'), len = found.Length;
            BigInteger x = n0 + 2, B = 0; int a = 0; for (int i = 0; i < len; i++) if (found[i] == '1') { B = 3 * B + Two(i); a++; }
            BigInteger m = (Two(len) * x - B) / p3[k]; var r = Run(m, len);
            Console.WriteLine($"     ancestor word found: {found}  (length {len}, odd {k}); on the first member m = {m}, T^{len}(m) = x: {r.end == x}, m < x: {m < x}");
        }
        // the same question for the earlier twenty classes s = 5, 8, ..., 62 which consist of multiples of 3 (control)
        // older rules and the mixed list
        using var doc = JsonDocument.Parse(File.ReadAllText(args[0]));
        var rows = doc.RootElement.GetProperty("finite_ledger").EnumerateArray().Select(e => (id: e.GetProperty("id").GetString(), r: BigInteger.Parse(e.GetProperty("residue").ToString()), m: BigInteger.Parse(e.GetProperty("modulus").ToString()))).ToList();
        rows.Add(("C121", 303, 5184));
        foreach (var l in File.ReadAllLines(args[1]).Skip(1).Take(16).Select(l => l.Split(',').Select(s => s.Trim('"')).ToArray())) rows.Add((l[1], BigInteger.Parse(l[2]), BigInteger.Parse(l[3])));
        BigInteger x0 = n0 + 2, per = np;
        var meet = rows.Where(c => (x0 - c.r) % BigInteger.GreatestCommonDivisor(per, c.m) == 0).Select(c => c.id).ToList();
        Check("the progression avoids all 136 older rules", rows.Count == 136 && meet.Count == 0, meet.Count > 0 ? "meets " + string.Join(" ", meet.Take(5)) : "");
        int mixedHit = 0; var which = new List<string>();
        for (int s = 1; s <= 7; s++) for (int e = 0; 2 * s + e <= 14; e++)
        {
            int k = 1; while (!(Two(2 * s + e + k) < p3[k])) k++; if (k > 24 || (s == 7 && e == 0)) continue;
            BigInteger A = Two(2 * s + e), C = Two(e) * (Two(2 * s) - 1) / 3 + 1;
            if (Mod(A * res + C, p3[k]) == 0) { mixedHit++; which.Add($"({s},{e}) k={k}"); }
        }
        Console.WriteLine($"     other detour classes (any s, e) with k <= 24 containing the same x: {mixedHit} {string.Join(" ", which.Take(5))}");
        // a member of the progression that does have a smaller ancestor, through a longer word
        {
            const int Extra = 14; string w2 = null; BigInteger lift = 0, mod = p3[24];
            void Go(BigInteger v, BigInteger x1, BigInteger xm, int dig, int len, int odds, string word)
            {
                if (w2 != null) return;
                if (odds > 24 && Two(len) < p3[odds]) { w2 = word; lift = x1; mod = xm; return; }
                if (odds >= 24 + Extra || !(Two(len) < p3[24 + Extra])) return;
                // value = v + 2^len * 3^(dig) * t, with dig known digits left
                if (dig > 0) { if (v % 3 == 2) Go((2 * v - 1) / 3, x1, xm, dig - 1, len + 1, odds + 1, "1" + word); }
                else
                {
                    BigInteger slope = Two(len) * (xm / p3[odds]);
                    for (int j = 0; j < 3; j++) { BigInteger vv = v + slope * j; if (vv % 3 == 2) { Go((2 * vv - 1) / 3, x1 + xm * j, xm * 3, 0, len + 1, odds + 1, "1" + word); break; } }
                }
                if (w2 == null) Go(2 * v, x1, xm, dig, len + 1, odds, "0" + word);
            }
            Go(res, res, p3[24], 24, 0, 0, "");
            if (w2 == null) Console.WriteLine("     no longer ancestor word found within the bound");
            else
            {
                // choose h with x0 + np h = lift modulo mod
                BigInteger q = mod / p3[24], h = Mod((lift - (n0 + 2)) / p3[24] * Inv(np / p3[24], q), q);
                BigInteger x = n0 + 2 + np * h, B = 0; int len = w2.Length, k = w2.Count(c => c == '1'); for (int i = 0; i < len; i++) if (w2[i] == '1') B = 3 * B + Two(i);
                BigInteger num = Two(len) * x - B; BigInteger m = num / p3[k]; var r = Run(m, len);
                Check("a member with a smaller ancestor of x", num % p3[k] == 0 && r.end == x && r.word == w2 && m > 0 && m < x, $"h = {h}, odd letters {k}, length {len}, x = {x}, m = {m}");
                Console.WriteLine($"     word {w2}");
            }
        }
        Console.WriteLine($"TOTAL failures {bad}");
    }
}

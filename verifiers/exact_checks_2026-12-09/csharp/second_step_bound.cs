// The detour (6,1) inside the hard cylinder, and the exact second-step bound. Args: barrier_finite_ledger.json meetings22.csv
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text.Json;

class P
{
    static BigInteger T(BigInteger x) => x.IsEven ? x / 2 : (3 * x + 1) / 2;
    static BigInteger It(BigInteger x, int n) { for (int i = 0; i < n; i++) x = T(x); return x; }
    static BigInteger P3(int e) => BigInteger.Pow(3, e);
    static BigInteger Two(int e) => BigInteger.One << e;
    static BigInteger Mod(BigInteger a, BigInteger m) => (a % m + m) % m;
    static BigInteger Inv(BigInteger a, BigInteger m) { BigInteger g0 = m, g1 = Mod(a, m), s0 = 0, s1 = 1; while (g1 != 0) { var q = g0 / g1; (g0, g1) = (g1, g0 - q * g1); (s0, s1) = (s1, s0 - q * s1); } return Mod(s0, m); }
    static void Main(string[] args)
    {
        BigInteger xb = BigInteger.Parse("6207957767832752623"), t3 = Mod(-2731 * Inv(Two(13), P3(23)), P3(23));
        BigInteger per = Two(64) * P3(23), x0 = xb + Two(64) * Mod((t3 - xb) * Inv(Two(64), P3(23)), P3(23));
        bool ok = true;
        foreach (var h in new BigInteger[] { 0, 1, 5, BigInteger.Pow(10, 12) })
        { BigInteger x = x0 + per * h, m = Two(23) * (Two(13) * x + 2731) / P3(23) - 1; if ((Two(13) * x + 2731) % P3(23) != 0 || It(m, 37) != T(x) || !(m <= x - 2) || m.IsEven || x % 32 != 15) ok = false; }
        Console.WriteLine($"detour (6,1) in the hard cylinder: {ok}");
        Console.WriteLine($"n0={x0 - 2} step={per} m0={Two(23) * (Two(13) * x0 + 2731) / P3(23) - 1} mstep={Two(23 + 13 + 64)}");
        Console.WriteLine($"residue f_1(6) mod 3^23 = {t3}; contains the s=7 class: {BigInteger.Parse("221027314255") % P3(23) == t3}");
        using var doc = JsonDocument.Parse(File.ReadAllText(args[0]));
        var rows = doc.RootElement.GetProperty("finite_ledger").EnumerateArray().Select(e => (r: BigInteger.Parse(e.GetProperty("residue").ToString()), m: BigInteger.Parse(e.GetProperty("modulus").ToString()))).ToList();
        rows.Add((303, 5184));
        foreach (var l in File.ReadAllLines(args[1]).Skip(1).Take(16).Select(l => l.Split(',').Select(s => s.Trim('"')).ToArray())) rows.Add((BigInteger.Parse(l[2]), BigInteger.Parse(l[3])));
        Console.WriteLine($"older rules met by this progression: {rows.Count(c => (x0 - c.r) % BigInteger.GreatestCommonDivisor(per, c.m) == 0)} of {rows.Count}");
        // second step, x = 3 mod 4: side branches at y = T^2 x, y = 8 mod 9; cores with two odd letters
        double sum = 0;
        for (int s = 1; s <= 30; s++)
        {
            int zmod3 = (int)(((BigInteger.Pow(4, s) * 2 * 8 - 1) / 3) % 3);        // y = 8 mod 9
            if (zmod3 == 0) continue;
            for (int f = zmod3 == 2 ? 0 : 1; f <= 60; f += 2) sum += Math.Pow(4, -(2 * s + f));
        }
        Console.WriteLine($"capacity of the second-step side branches {sum:F15}, 16/12285 = {16.0 / 12285:F15}");
        // every y = T^2 x really is 8 mod 9, and the cores' values are affine in x with a power of two
        bool y9 = Enumerable.Range(0, 200).All(i => { BigInteger x = 3 + 4 * (BigInteger)i; return It(x, 2) % 9 == 8 && !It(x, 1).IsEven; });
        Console.WriteLine($"T(x) odd and T^2(x) = 8 mod 9 for x = 3 mod 4: {y9}");
        // replay one class of each type: path y -> 2s halvings reversed, odd reversed, f reversed halvings, odd reversed
        bool rep = true;
        foreach (var (s, f) in new[] { (2, 1), (3, 0), (3, 2), (5, 3), (6, 4) })
            for (int i = 0; i < 40; i++)
            {
                BigInteger x = 3 + 4 * (BigInteger)i, y = It(x, 2), z = (Two(2 * s + 1) * y - 1) / 3, w = Two(f + 1) * z - 1;
                if ((Two(2 * s + 1) * y - 1) % 3 != 0 || w % 3 != 0) { rep = false; continue; }
                BigInteger v = w / 3; if (It(v, 2 * s + f + 2) != y) rep = false;
            }
        Console.WriteLine($"side-branch paths replay: {rep}");
    }
}

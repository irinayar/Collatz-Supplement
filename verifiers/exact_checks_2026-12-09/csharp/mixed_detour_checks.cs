// Mixed detours 1^k 0^e 1 0^(2s). Args: barrier_finite_ledger.json meetings22.csv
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
    static BigInteger[] p3 = Enumerable.Range(0, 400).Select(i => BigInteger.Pow(3, i)).ToArray();
    static BigInteger Two(int e) => BigInteger.One << e;
    static BigInteger Mod(BigInteger a, BigInteger m) => (a % m + m) % m;
    static BigInteger Inv(BigInteger a, BigInteger m) { BigInteger g0 = m, g1 = Mod(a, m), s0 = 0, s1 = 1; while (g1 != 0) { var q = g0 / g1; (g0, g1) = (g1, g0 - q * g1); (s0, s1) = (s1, s0 - q * s1); } return Mod(s0, m); }
    static int K(int t) { int k = 1; while (!(Two(t + k) < p3[k])) k++; return k; }
    static BigInteger Res(int s, int e, int k) { BigInteger A = Two(2 * s + e), C = Two(e) * (Two(2 * s) - 1) / 3 + 1; return Mod(-C * Inv(A, p3[k]), p3[k]); }
    static bool Proper(int s, int e) => (s % 3 == 2 && e % 2 == 0) || (s % 3 == 1 && e % 2 == 1);

    static List<(BigInteger r, int k)> Antichain(IEnumerable<(BigInteger r, int k)> list)
    {
        var kept = new SortedDictionary<int, HashSet<BigInteger>>(); var res = new List<(BigInteger, int)>();
        foreach (var c in list.OrderBy(c => c.k))
        {
            if (kept.Any(l => l.Value.Contains(c.r % p3[l.Key]))) continue;
            if (!kept.ContainsKey(c.k)) kept[c.k] = new HashSet<BigInteger>();
            kept[c.k].Add(c.r); res.Add(c);
        }
        return res;
    }
    static BigInteger Weight(List<(BigInteger r, int k)> a, int top) => a.Aggregate(BigInteger.Zero, (s, c) => s + p3[top - c.k]);

    static void Main(string[] args)
    {
        bool gen = true; int cases = 0;
        for (int s = 1; s <= 6; s++) for (int e = 0; e <= 6; e++)
        {
            int k = K(2 * s + e); BigInteger r = Res(s, e, k), x = r.IsEven ? r + p3[k] : r;
            foreach (var h in new[] { 0, 1, 7 })
            {
                BigInteger y = x + 2 * p3[k] * h, A = Two(2 * s + e), C = Two(e) * (Two(2 * s) - 1) / 3 + 1, m = Two(k) * (A * y + C) / p3[k] - 1;
                var run = Run(m, k + e + 2 * s + 1);
                if ((A * y + C) % p3[k] != 0 || run.end != T(y) || run.word != new string('1', k) + new string('0', e) + "1" + new string('0', 2 * s) && e > 0 || m.IsEven || !(m < y) || (y % 3 == 0) != Proper(s, e)) gen = false;
                cases++;
            }
        }
        Check("mixed meetings, odd smaller partner, multiple-of-3 criterion", gen, $"{cases} cases");
        bool dom = true;
        for (int S = 2; S <= 80; S++)
        {
            int k1 = K(2 * S), k2 = K(2 * S - 1);
            if (k1 - k2 < 1 || k1 - k2 > 2 || Res(S, 0, k1) % p3[k2] != Res(S - 1, 1, k2) || Res(S, 0, k1) != Res(S - 1, 1, k1)) dom = false;
        }
        Check("old class S lies in the mixed class (S-1, 1), for S = 2..80", dom);
        bool uniq = true; var seen = new Dictionary<BigInteger, (int, int)>();
        for (int s = 1; s <= 25; s++) for (int e = 0; e <= 25; e++) { var r = Res(s, e, 120); if (seen.TryGetValue(r, out var o)) { if (!(o == (s + 1, 0) && e == 1) && !(o == (s - 1, 1) && e == 0)) uniq = false; } else seen[r] = (s, e); }
        Check("the only coincidences of anchors are f0(S) = f1(S-1)", uniq);
        bool ex = true;
        foreach (var (n0, np, m0, mp, len) in new (string, string, string, string, int)[] { ("148897933", "1377495072", "116064255", "1073741824", 26), ("21990445", "153055008", "19283967", "134217728", 23), ("4850980195578789990052418029", "11293466247102272049053171712", "4253944702179106987822170111", "9903520314283042199192993792", 23) })
            foreach (var h in new BigInteger[] { 0, 1, 3, BigInteger.Pow(10, 12) })
            { BigInteger n = BigInteger.Parse(n0) + BigInteger.Parse(np) * h, m = BigInteger.Parse(m0) + BigInteger.Parse(mp) * h; if (T(n + 2) != Run(m, len).end || !(m < n) || m.IsEven || n % 32 != 13) ex = false; }
        BigInteger xb = BigInteger.Parse("4850980195578789990052418029") + 2;
        Check("three displayed progressions; the third in the hard cell", ex && xb % Two(71) == BigInteger.Parse("61548189988961407471") && Run(xb, 64).word == "111101110" + new string('1', 55));
        // older rules
        using var doc = JsonDocument.Parse(File.ReadAllText(args[0]));
        var rows = doc.RootElement.GetProperty("finite_ledger").EnumerateArray().Select(e => (r: BigInteger.Parse(e.GetProperty("residue").ToString()), m: BigInteger.Parse(e.GetProperty("modulus").ToString()))).ToList();
        rows.Add((303, 5184));
        foreach (var l in File.ReadAllLines(args[1]).Skip(1).Take(16).Select(l => l.Split(',').Select(s => s.Trim('"')).ToArray())) rows.Add((BigInteger.Parse(l[2]), BigInteger.Parse(l[3])));
        bool Free(BigInteger r, int k) { BigInteger M = p3[k], x0 = r + M * Mod((15 - r) * Inv(M, 32), 32), per = 32 * M; return rows.All(c => (x0 - c.r) % BigInteger.GreatestCommonDivisor(per, c.m) != 0); }
        var pairs = new List<(int s, int e)>(); for (int s = 1; 2 * s <= 16; s++) for (int e = 0; 2 * s + e <= 16; e++) if (Proper(s, e)) pairs.Add((s, e));
        var free = pairs.Where(p => Free(Res(p.s, p.e, K(2 * p.s + p.e)), K(2 * p.s + p.e))).ToList();
        var mixed = free.Where(p => p.e > 0).Select(p => (r: Res(p.s, p.e, K(2 * p.s + p.e)), k: K(2 * p.s + p.e))).ToList();
        Check("24 proper templates with 2s+e <= 16, 19 free of the older rules, 17 with e > 0", pairs.Count == 24 && free.Count == 19 && mixed.Count == 17, $"{pairs.Count}, {free.Count}, {mixed.Count}");
        var old = Enumerable.Range(0, 20).Select(i => 5 + 3 * i).Select(S => (r: Res(S, 0, K(2 * S)), k: K(2 * S))).ToList();
        var broad = Enumerable.Range(0, 20).Select(i => 5 + 3 * i).Select(S => (r: Res(S - 1, 1, K(2 * S - 1)), k: K(2 * S - 1))).ToList();
        int top = Math.Max(old.Max(c => c.k), broad.Max(c => c.k));
        var mixedA = Antichain(mixed);
        Check("seventeen mixed classes disjoint, weight 5949317/3^28", mixedA.Count == 17 && Weight(mixedA, top) == 5949317 * p3[top - 28]);
        Check("their overlap with the earlier twenty is 59050/3^28", Weight(mixedA, top) + Weight(Antichain(old), top) - Weight(Antichain(mixed.Concat(old)), top) == 59050 * p3[top - 28]);
        var all = Antichain(mixed.Concat(broad));
        Check("broadened twenty and mixed seventeen: 35 classes, all free of the older rules", all.Count == 35 && broad.All(c => Free(c.r, c.k)) && old.All(o => broad.Any(b => o.r % p3[b.k] == b.r)), $"{all.Count} classes, least broadened exponent {broad.Min(c => c.k)}");
        BigInteger bn = 13 * Two(60) - BigInteger.Parse("194022311743199313") * 32 - 1, bd = Two(71);
        double B = (double)(bn * BigInteger.Pow(10, 30) / bd) / 1e30;
        double gain = B * (double)((Weight(all, top) - Weight(Antichain(old), top)) * BigInteger.Pow(10, 30) / p3[top]) / 1e30;
        Check("increment 9.573447153691e-10", Math.Abs(gain - 9.573447153691456e-10) < 1e-20, gain.ToString("E12"));
        // every one-block word 1^k 0^e from G_s, all s >= 1 and e >= 0
        var every = new List<(BigInteger r, int k)>(); const int Tm = 60;
        for (int s = 1; 2 * s <= Tm; s++) for (int e = 0; 2 * s + e <= Tm; e++) every.Add((Res(s, e, K(2 * s + e)), K(2 * s + e)));
        var ea = Antichain(every); int tp = ea.Max(c => c.k);
        double u = (double)(Weight(ea, tp) * BigInteger.Pow(10, 20) / p3[tp]) / 1e20, tail = 0; for (int t = Tm + 1; t <= 200; t++) tail += (t / 2.0) * Math.Pow(3, -K(t));
        Console.WriteLine($"     union over s >= 1, e >= 0 with 2s+e <= {Tm}: {u:F12}, rest below {tail:E1}, classes {ea.Count} of {every.Count}");
        Console.WriteLine($"TOTAL failures {bad}");
    }
}

// Run-budget figures (ChatGPT 15:21), the first-affordable ceiling on samples, and the seven/eight unions. Args: affine_ledger.csv
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;

class P
{
    static int bad = 0;
    static void Check(string name, bool ok, string info = "") { if (!ok) bad++; Console.WriteLine($"{(ok ? "ok  " : "FAIL")} {name} {info}"); }
    static int Log2(BigInteger x) => (int)x.GetBitLength() - 1;
    static void Main(string[] args)
    {
        BigInteger M = 2075 * (BigInteger.One << 60), Q = M / 2, Bn = BigInteger.Parse("22467302370527"), Bd = BigInteger.Parse("500000000000000");
        var A = new List<int>(); var E = new List<int>(); BigInteger B = 2 * M - 3;
        for (int i = 0; i < 4; i++) { int a = Log2(B + 1); BigInteger P = BigInteger.Pow(3, a) - 1; A.Add(a); E.Add(Log2(P)); B = P / 2; }
        Check("run envelopes", string.Join(" ", A.Zip(E, (a, e) => $"({a},{e})")) == "(72,114) (113,179) (178,282) (281,445)", string.Join(" ", A.Zip(E, (a, e) => $"({a},{e})")));
        (BigInteger n, BigInteger d) H(int K) { BigInteger bn = 0, bd = 1; var p = BigInteger.One; for (int k = 1; k <= K; k++) { p *= 3; var two = BigInteger.One << (int)p.GetBitLength(); BigInteger n = k * two, d = 2 * (two - p); if (n * bd > bn * d) { bn = n; bd = d; } } return (bn, bd); }
        var wantW = new[] { "4104", "82551960", "4166933227128", "519877124569887480" }; var wantH = new[] { "1799", "10124", "149748", "149825" };
        var counts = new List<BigInteger>(); bool tab = true;
        for (int r = 1; r <= 4; r++)
        {
            int Kr = A.Take(r).Sum(), Dr = A.Take(r).Sum() + E.Take(r).Sum();
            BigInteger W = 0;
            for (int t = 1; t <= r; t++) { BigInteger w = E[t - 1] / 2; for (int i = 0; i < t; i++) w *= A[i]; for (int i = 0; i < t - 1; i++) w *= E[i]; W += w; }
            var h = H(Kr - 1); BigInteger ceil = (h.n + h.d - 1) / h.d;
            BigInteger without = Q - ((Bn * Q + Bd - 1) / Bd + W); counts.Add(without);
            if (W != BigInteger.Parse(wantW[r - 1]) || ceil != BigInteger.Parse(wantH[r - 1]) || !(ceil < M)) tab = false;
            Console.WriteLine($"     r={r}: K={Kr} D={Dr} W={W} ceil H={ceil}; without such a partner at least {without} ({(double)(without * 100000000000 / Q) / 1e9:F9}%)");
        }
        Check("run-budget table and the four-run count", tab && counts[3] == BigInteger.Parse("1141887384094052540243"));
        // first affordable normalization and the ceiling on actual meetings
        int checkedCases = 0; bool lem = true; int noncontracting = 0;
        for (long x = 3; x < 20000; x += 2)
        {
            long tx = (3 * x + 1) / 2;
            for (long m = 1; m < x; m += 1)
            {
                long y = m, prev = 0; var path = new List<long> { m }; int L = -1;
                for (int i = 1; i <= 60 && y < 1_000_000_000L; i++) { prev = y; y = (y & 1) == 1 ? (3 * y + 1) / 2 : y / 2; path.Add(y); if (y == tx && prev != x) { L = i; break; } }
                if (L < 0) continue;
                int start = 0; for (int i = 0; i < L; i++) if (path[i] < x) start = i;
                long ms = path[start]; checkedCases++;
                if ((ms & 1) == 0 || path.Skip(start + 1).Take(L - start - 1).Any(v => v < x)) lem = false;
                int len = L - start, b = 0; for (int i = start; i < L; i++) if ((path[i] & 1) == 1) b++;
                int k = b - 1;
                if (BigInteger.Pow(2, len - 1) > BigInteger.Pow(3, k)) { noncontracting++; var p = BigInteger.Pow(3, k); var two = BigInteger.One << (int)p.GetBitLength(); if (!(x * 2 * (two - p) < k * two)) lem = false; }
                break;                                   // one meeting per x is enough
            }
        }
        Check("normalized partners are odd, stay at or above x, and obey the ceiling", lem && checkedCases > 50, $"all properties hold: {lem}; {checkedCases} meetings, {noncontracting} noncontracting after normalization");
        // seven distinct unions among eight projection lists
        var mixed = new List<(int i, long b, long t, int e)>();
        foreach (var f in File.ReadAllLines(args[0]).Skip(1).Select(l => l.Split(',')))
        {
            long res = long.Parse(f[1]), m = long.Parse(f[2]); int i = 0, j = 0; long mm = m; while (mm % 2 == 0) { mm /= 2; i++; } while (mm % 3 == 0) { mm /= 3; j++; }
            long q = 1; for (int s = 0; s < j; s++) q *= 3;
            if (j > 0) mixed.Add((i, res % (1L << i), res % q, j));
        }
        var lists = new HashSet<string>(); var unions = new HashSet<string>();
        for (int bb = 0; bb < 2048; bb++)
        {
            var P = mixed.Where(x => bb % (1L << x.i) == x.b).Select(x => (x.t, x.e)).Distinct().OrderBy(c => c.e).ThenBy(c => c.t).ToList();
            lists.Add(string.Join(";", P));
            var kept = new List<(long t, int e)>();
            foreach (var c in P) { if (!kept.Any(k => { long q = 1; for (int s = 0; s < k.e; s++) q *= 3; return c.t % q == k.t; })) kept.Add(c); }
            unions.Add(string.Join(";", kept));
        }
        Check("eight projection lists, seven distinct unions", lists.Count == 8 && unions.Count == 7, $"{lists.Count}, {unions.Count}");
        Console.WriteLine($"TOTAL failures {bad}");
    }
}

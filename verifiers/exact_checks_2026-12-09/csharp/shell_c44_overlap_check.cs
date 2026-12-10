// Overlap of the twenty-step neighbour extension with the retained catalogue behind 1101 (class C44).
// Args: coverage_j4_L24.json
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text.Json;

class P
{
    static BigInteger Two(int e) => BigInteger.One << e;
    static BigInteger Floor(BigInteger a, BigInteger b) { var q = BigInteger.DivRem(a, b, out var r); if (r != 0 && (r < 0) != (b < 0)) q--; return q; }
    static long Mod(long a, long m) => (a % m + m) % m;
    static void Main(string[] args)
    {
        var certs = JsonDocument.Parse(File.ReadAllText(args[0])).RootElement.GetProperty("certificates").EnumerateArray()
            .Select(e => (d: e.GetProperty("d").GetInt32(), c: e.GetProperty("residue").GetInt64())).ToList();
        int D = certs.Max(c => c.d); long M = 1; for (int i = 0; i < D; i++) M *= 3;
        var S = new bool[M]; foreach (var c in certs) { long q = 1; for (int i = 0; i < c.d; i++) q *= 3; for (long t = c.c % q; t < M; t += q) S[t] = true; }
        long size = S.LongCount(x => x);
        Console.WriteLine($"catalogue: modulus 3^{D}, residues {size}, matches 89570/177147: {size * 177147 == 89570 * M}");

        var rows = new List<(long r, int j)>();
        var p3 = new long[40]; p3[0] = 1; for (int i = 1; i < 40; i++) p3[i] = p3[i - 1] * 3;
        void Lift(int j, long r, long y, long z, int a, int b)
        {
            for (int d = 0; d <= 1; d++)
            {
                long r2 = r + ((long)d << j), y2 = y + (d == 1 ? p3[a] : 0), z2 = z + (d == 1 ? p3[b] : 0); int a2 = a, b2 = b;
                if ((y2 & 1) == 1) { y2 = (3 * y2 + 1) / 2; a2++; } else y2 /= 2;
                if ((z2 & 1) == 1) { z2 = (3 * z2 + 1) / 2; b2++; } else z2 /= 2;
                if (p3[b2] <= (1L << (j + 1))) continue;
                if (a2 == b2 && y2 == z2) { rows.Add((r2, j + 1)); continue; }
                if (j + 1 < 26) Lift(j + 1, r2, y2, z2, a2, b2);
            }
        }
        Lift(2, 1, 1, 8, 1, 2);

        // prefix tables for t = step*k mod M, one per power of two
        var tables = new Dictionary<int, int[]>();
        int[] Table(int e)                                   // step = 2^e mod M
        {
            if (tables.TryGetValue(e, out var t)) return t;
            long step = 1; for (int i = 0; i < e; i++) step = step * 2 % M;
            t = new int[M + 1]; long v = 0;
            for (long k = 0; k < M; k++) { t[k + 1] = t[k] + (S[v] ? 1 : 0); v += step; if (v >= M) v -= M; }
            tables[e] = t; return t;
        }
        long Inverse(long a) { long g = M, x = 0, x1 = 1, aa = Mod(a, M); while (aa != 0) { long q = g / aa; (g, aa) = (aa, g - q * aa); (x, x1) = (x1, x - q * x1); } return Mod(x, M); }
        // members g in [lo,hi] of w = w0 + 2^m g (w0 = 9 mod 16, m >= 4) whose t = (w-9)/16 lies in S
        BigInteger CountIn(BigInteger w0, int m, BigInteger lo, BigInteger hi)
        {
            if (hi < lo) return 0;
            var t = Table(m - 4);
            long step = 1; for (int i = 0; i < m - 4; i++) step = step * 2 % M;
            long t0 = (long)(((w0 - 9) / 16) % M); if (t0 < 0) t0 += M;
            long u = (long)((BigInteger)Inverse(step) * t0 % M);
            BigInteger Upto(BigInteger n) { var q = Floor(n, M); return q * size + t[(long)(n - q * M)]; }
            return Upto(u + hi + 1) - Upto(u + lo);
        }

        BigInteger M0 = 2075 * Two(60), top = 2 * M0 - 3;
        BigInteger unlinked = 0, recovered = 0, c44Unlinked = 0, c44Recovered = 0; long nodes = 0, spot = 0, spotBad = 0; int partial = 0; bool types = true;
        foreach (var x in rows)
        {
            BigInteger w = x.r, Bd = 0, cut = 0; int b = 0; long y = x.r; var end = (BigInteger)x.r;
            for (int d = 1; d <= x.j; d++)
            {
                bool odd = !end.IsEven; if (odd) { Bd = 3 * Bd + Two(d - 1); b++; end = (3 * end + 1) / 2; } else end /= 2;
                cut = BigInteger.Max(cut, (Two(d) * M0 - Bd) / BigInteger.Pow(3, b));
            }
            cut = BigInteger.Min(cut, top);
            BigInteger P = Two(x.j), hlo = Floor(cut - x.r, P) + 1, hhi = Floor(top - x.r, P);
            if (hhi < hlo) continue;
            partial++; unlinked += hhi - hlo + 1;
            bool inType = (x.r + 2) % 16 == 11;
            if ((x.r + 2) % 16 != 11 && (x.r + 2) % 32 != 31) types = false;
            if (inType) c44Unlinked += CountIn(x.r + P * hlo, x.j, 0, hhi - hlo);
            BigInteger inc0 = BigInteger.Pow(3, b);
            void Go(BigInteger V, BigInteger I, BigInteger R, int depth, BigInteger lo, BigInteger hi)
            {
                nodes++;
                BigInteger last = Floor(M0 - V, I);
                if (last >= lo)
                {
                    var t = BigInteger.Min(last, hi); recovered += t - lo + 1;
                    if (inType)
                    {
                        var c = CountIn(x.r + P * R, x.j + depth, lo, t); c44Recovered += c;
                        if (spot < 400 && nodes % 97 == 0)
                        {
                            spot++; int direct = 0; var end2 = BigInteger.Min(t, lo + 999);   // a subinterval, counted one by one
                            for (var g = lo; g <= end2; g++) { var ww = x.r + P * (R + Two(depth) * g); if (S[(long)(((ww - 9) / 16) % M)]) direct++; }
                            if (direct != CountIn(x.r + P * R, x.j + depth, lo, end2)) spotBad++;
                        }
                    }
                    lo = t + 1;
                }
                if (lo > hi || depth == 20) return;
                for (int p = 0; p <= 1; p++)
                {
                    BigInteger v = V + I * p, lo2 = -Floor(-(lo - p), 2), hi2 = Floor(hi - p, 2), R2 = R + Two(depth) * p;
                    if (lo2 > hi2) continue;
                    if (v.IsEven) Go(v / 2, I, R2, depth + 1, lo2, hi2); else Go((3 * v + 1) / 2, 3 * I, R2, depth + 1, lo2, hi2);
                }
            }
            Go(end, inc0, 0, 0, hlo, hhi);
        }
        Console.WriteLine($"partial rows {partial}, nodes {nodes}, source types as expected {types}, direct spot checks {spot} with {spotBad} mismatches");
        Console.WriteLine($"unlinked before {unlinked}, recovered {recovered}");
        Console.WriteLine($"recovered in catalogue {c44Recovered}, recovered outside {recovered - c44Recovered}");
        Console.WriteLine($"left unlinked {unlinked - recovered}: in catalogue {c44Unlinked - c44Recovered}, outside {unlinked - recovered - (c44Unlinked - c44Recovered)}");
        Console.WriteLine($"combined outside both domains {BigInteger.Parse("251778434172490310") + recovered - c44Recovered}");
        bool ok = c44Recovered == BigInteger.Parse("14401780958351") && recovered - c44Recovered == BigInteger.Parse("14081330499255")
            && c44Unlinked - c44Recovered == BigInteger.Parse("2256671739565") && unlinked - recovered - (c44Unlinked - c44Recovered) == BigInteger.Parse("2206459072353") && spotBad == 0;
        Console.WriteLine(ok ? "ALL reported figures reproduced" : "MISMATCH");
    }
}

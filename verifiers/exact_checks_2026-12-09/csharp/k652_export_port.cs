// C# port of fast.cpp (K652 residual enumerator, SourceClip archive, fast.cpp sha256 8aaef166...).
// Line-by-line port of MODE 0, HORIZON 0, parallelised over subtrees of the prefix search.
// UInt128 arithmetic wraps like __uint128_t. Every leaf resets the per-leaf cache, as in fast.cpp,
// so the split into subtrees does not change any count.
// Usage: fastcs <inputfile> [rowsout.csv|-] [threads] [splitdepth]
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Diagnostics;
using System.Threading;
using U = System.UInt128;

static class G0
{
    public const int WMAX = 48, G = 21, J = 12, NB = 1 << J, R = 256;
    public static int W, K, T, prune_s, close_s, ranks;
    public static U Pm;
    public static readonly U Y = (U)2075 << 60;
    public static readonly U X = Y * 5 / 4;
    public static U MOD24 = (U)1 << 24;
    public static U RES24 = 8395937;
    public static readonly U SIX12 = 2176782336UL;
    public static readonly U TWO110 = (U)1 << 110;
    public static readonly U MAXDIV3 = (U.MaxValue - 1) / 3;
    public static U[] inv = new U[WMAX];
    public static Block[] blocks = new Block[NB];

    public class Row
    {
        public U lo, hi, B; public int pl, ph, bas, minadd;
        public int[] d = new int[WMAX]; public int[][] wt = new int[WMAX][]; public int[] add = new int[81];
        public ushort[][] rm = new ushort[54][];
    }
    public struct State { public int id, c; public State(int i, int cc) { id = i; c = cc; } }
    public struct RP { public uint a, b; public byte j; }
    public class Block { public uint a, b; public ushort parity; public byte odd, n; public RP[] rec = new RP[J + 1]; }

    public static void InitBlocks()
    {
        for (int r = 0; r < NB; r++)
        {
            var v = new Block(); blocks[r] = v; uint a = (uint)r, b = NB; v.parity = 0; v.odd = 0; v.n = 1;
            v.rec[0] = new RP { a = a, b = b, j = 0 };
            for (int j = 0; j < J; j++)
            {
                bool o = (a & 1) != 0;
                if (o) { v.parity |= (ushort)(1u << j); v.odd++; a = (3 * a + 1) / 2; b = 3 * b / 2; } else { a /= 2; b /= 2; }
                if (b < v.rec[v.n - 1].b) v.rec[v.n++] = new RP { a = a, b = b, j = (byte)(j + 1) };
            }
            v.a = a; v.b = b;
        }
    }
    public static uint Mod(U v, uint m) { ulong hi = (ulong)(v >> 64), lo = (ulong)v; ulong t = (ulong.MaxValue % m + 1) % m; return (uint)(((hi % m) * t + lo % m) % m); }
    public static int Ctz(U z) { ulong l = (ulong)z; return l != 0 ? BitOperations.TrailingZeroCount(l) : 64 + BitOperations.TrailingZeroCount((ulong)(z >> 64)); }
    public static U Min(U a, U b) => a < b ? a : b;
    public static void FillRm(Row r)
    {
        for (int s = 0; s < 54; s++)
        {
            int step = (int)Mod((U)1 << (s + 1), 81); var a = new ushort[81 * 81];
            for (int x = 0; x < 81; x++) { int m = 65535, y = x; for (int k = 0; k < 81; k++) { if (y % 3 != 0) m = Math.Min(m, r.add[y]); a[x * 81 + k] = (ushort)m; y = (y + step) % 81; } }
            r.rm[s] = a;
        }
    }
}

class Worker
{
    const int WMAX = G0.WMAX, J = G0.J, NB = G0.NB;
    G0.Row[] rows; int first; int W => G0.W; int K => G0.K; int T => G0.T;
    public Worker(G0.Row[] r, int f) { rows = r; first = f; }
    public long fastblocks, fastdrops, allrows, excluded, unknownrows, terminalrows, tests, vis, dead, leaf, crt_rows, crt_nodes, closed_candidates, skip_candidates;
    public List<(U v, int i, int pl, int ph, int c, int res, U end)> recs = new();
    U lastv = 0; int lastresult = 1;
    public int splitDepth = -1; public List<(int j, int s, U C, G0.State[] a)> tasks;

    static int TerminalDrop(U d, U mn, bool twoeven, U lo, U hi, U mod, U residue)
    {
        if (!twoeven || (d & 1) == 0 || 4 * d < 3 * lo + 1 || 4 * d > 3 * hi + 1 || G0.Mod(4 * d - 1, 3) != 0) return 0;
        U x = (4 * d - 1) / 3; return x <= mn && x % mod == residue ? 2 : 0;
    }
    int ExitFast(U v)
    {
        U lo = G0.Y, hi = G0.X, mod = G0.MOD24, residue = G0.RES24; int limit = G0.R;
        U y = v, mn = v; int odd = 0, steps = 0, prev = 3;
        while (true)
        {
            if (odd == limit && (y & 1) != 0) return 1;
            var bl = G0.blocks[(int)(uint)(y & (NB - 1))];
            if (y >= G0.SIX12 && y < G0.TWO110 && odd + bl.odd < limit)
            {
                ++fastblocks; U t = y >> J; var last = bl.rec[bl.n - 1]; U low = last.a + (U)last.b * t;
                if (low < lo)
                {
                    ++fastdrops;
                    for (int k = 1; k < bl.n; k++)
                    {
                        var rr = bl.rec[k]; U d = rr.a + (U)rr.b * t;
                        if (d >= lo) continue;
                        var pr = bl.rec[k - 1]; U m0 = G0.Min(mn, pr.a + (U)pr.b * t); int j = rr.j;
                        bool te = j >= 2 ? ((bl.parity >> (j - 2)) & 3) == 0 : steps >= 1 && (prev & 1) == 0 && (bl.parity & 1) == 0;
                        return TerminalDrop(d, m0, te, lo, hi, mod, residue);
                    }
                    throw new Exception("assert block drop");
                }
                mn = G0.Min(mn, low); y = bl.a + (U)bl.b * t; odd += bl.odd; steps = 2;
                prev = ((bl.parity >> (J - 1)) & 1) | (((bl.parity >> (J - 2)) & 1) << 1); continue;
            }
            bool o = (y & 1) != 0;
            if (o) { if (y > G0.MAXDIV3) return 1; ++odd; y = (3 * y + 1) / 2; } else y /= 2;
            prev = ((prev << 1) | (o ? 1 : 0)) & 3; steps = Math.Min(2, steps + 1);
            if (y < lo) return TerminalDrop(y, mn, steps == 2 && prev == 0, lo, hi, mod, residue);
            mn = G0.Min(mn, y);
        }
    }
    void Record(U v, int i, G0.Row r, int c, U end)
    {
        ++allrows;
        if (v != lastv)
        {
            lastv = v; ++tests;
            if (end != 0 && end < G0.Y) lastresult = 0;
            else if (end != 0 && ExitFast(end) == 0) lastresult = 0;
            else lastresult = ExitFast(v);
        }
        if (lastresult == 0) { ++excluded; return; }
        if (lastresult == 1) ++unknownrows; else ++terminalrows;
        recs.Add((v, i, r.pl, r.ph, c / 4, lastresult, end));
    }
    static U Residue(int p, int s, U C) { if (!(s >= 0 && s < 127)) throw new Exception("s"); return ((((U)1 << s) - C) * G0.inv[p]) & (((U)1 << (s + 1)) - 1); }
    static bool Interval(G0.Row r, U res, int s, out U l, out U h)
    {
        U m = (U)1 << (s + 1), v = r.lo + ((res - r.lo) & (m - 1)); l = h = 0;
        if (v > r.hi) return false; l = (v - res) >> (s + 1); h = (r.hi - res) >> (s + 1); return true;
    }
    static int ProgressionMin(G0.Row r, U res, int s, U l, U h)
    {
        U n = h - l + 1; if (n >= 81) return r.minadd;
        int z = s % 54, step = (int)G0.Mod((U)1 << (s + 1), 81), v = ((int)G0.Mod(res, 81) + (int)G0.Mod(l, 81) * step) % 81;
        return r.rm[z][v * 81 + (int)n - 1];
    }
    bool Affordable(G0.Row r, int c, U v) => c < K && (v >= r.B || (U)c * r.B < (U)K * v);
    int Scaled(G0.Row r, int c, U v) { if (c >= K) return K; if (v >= r.B || c == 0) return c; U z = (U)c * r.B / v; return z >= (U)K ? K : (int)z; }
    static int OddStep(ref U y) { y = 3 * y + 1; int e = G0.Ctz(y); y >>= e; return e; }
    void Accumulate(G0.State[] a, int n, U res, int s)
    {
        ++leaf; lastv = 0; U m = (U)1 << (s + 1);
        for (int t = 0; t < n; t++)
        {
            var r = rows[a[t].id]; if (!Interval(r, res, s, out U l, out U h)) continue;
            for (U k = l; k <= h; k++) { U v = res + k * m; int rr = (int)G0.Mod(v, 81); if (rr % 3 == 0) continue; int c = Scaled(r, a[t].c + r.add[rr], v); if (c < K) Record(v, first, r, c, 0); }
        }
    }
    U[] segl = new U[WMAX], segh = new U[WMAX], pts = new U[2 * WMAX]; int[] segc = new int[WMAX], ids = new int[WMAX], sums = new int[WMAX];
    void ClosePrefix(int j, int s, U C, G0.State[] a, int n, U res)
    {
        ++leaf; lastv = 0; int z = 0;
        for (int t = 0; t < n; t++) { if (Interval(rows[a[t].id], res, s, out U l, out U h)) { segl[z] = l; segh[z] = h; segc[z] = a[t].c; ids[z] = a[t].id; pts[2 * z] = l; pts[2 * z + 1] = h + 1; ++z; } }
        if (z == 0) return; Array.Sort(pts, 0, 2 * z);
        for (int t = 0; t + 1 < 2 * z; t++)
        {
            U l = pts[t], h = pts[t + 1]; if (l == h) continue; bool active = false;
            for (int k = 0; k < z; k++) if (segl[k] <= l && l <= segh[k]) active = true; if (!active) continue;
            U power = 1; for (int k = first; k < j; k++) power *= 3;
            U vbase = res + (l << (s + 1));
            BigInteger big = ((BigInteger)power * (BigInteger)vbase + (BigInteger)C) >> s;
            if (big >= ((BigInteger)1 << 128)) throw new Exception("ybase overflow");
            U ybase = (U)big; if ((ybase & 1) == 0) throw new Exception("assert ybase odd");
            U nslice = h - l;
            for (U k0 = 0; k0 < nslice; k0++)
            {
                U idx = l + k0, v = vbase + (k0 << (s + 1)), y0 = ybase + 2 * power * k0;
                if (G0.Mod(v, 3) == 0) continue; ++closed_candidates; int rr = (int)G0.Mod(v, 81); bool ok = false;
                for (int k = 0; k < z; k++) if (segl[k] <= idx && idx <= segh[k] && Affordable(rows[ids[k]], segc[k] + rows[ids[k]].add[rr], v)) { ok = true; break; }
                if (!ok) { ++skip_candidates; continue; }
                U y = y0; sums[j] = s;
                for (int k = j + 1; k < W; k++) sums[k] = sums[k - 1] + OddStep(ref y);
                for (int k = 0; k < z; k++) if (segl[k] <= idx && idx <= segh[k])
                    {
                        var r = rows[ids[k]]; int c = segc[k] + r.add[rr]; if (c >= K) continue;
                        for (int hh = j + 1; hh < W; hh++) { int g = r.d[hh] - r.d[first] - sums[hh]; if (g < 0 || g > T) { c = K; break; } c += r.wt[hh][g]; if (c >= K) break; }
                        c = Scaled(r, c, v); if (c < K) Record(v, first, r, c, y);
                    }
            }
        }
    }
    G0.State[][] bBuf = MkBuf(), nextBuf = MkBuf();
    static G0.State[][] MkBuf() { var x = new G0.State[WMAX + 1][]; for (int i = 0; i <= WMAX; i++) x[i] = new G0.State[WMAX]; return x; }
    public void Dfs(int j, int s, U C, G0.State[] a, int n)
    {
        if (splitDepth >= 0 && j == splitDepth) { var cp = new G0.State[n]; Array.Copy(a, cp, n); tasks.Add((j, s, C, cp)); return; }
        ++vis;
        if (s >= G0.prune_s || s >= G0.close_s || j == W - 1)
        {
            var b = bBuf[j];
            U r = Residue(j - first, s, C); int z = 0;
            for (int t = 0; t < n; t++)
            {
                if (Interval(rows[a[t].id], r, s, out U l, out U h))
                {
                    if (Affordable(rows[a[t].id], a[t].c + ProgressionMin(rows[a[t].id], r, s, l, h), r + (h << (s + 1)))) b[z++] = a[t]; else ++crt_rows;
                }
            }
            if (z == 0) { ++dead; ++crt_nodes; return; }
            a = b; n = z;
            if (j == W - 1) { Accumulate(a, n, r, s); return; }
            if (s >= G0.close_s) { ClosePrefix(j, s, C, a, n, r); return; }
        }
        int maxa = 0; for (int t = 0; t < n; t++) { var rr = rows[a[t].id]; maxa = Math.Max(maxa, rr.d[j + 1] - rr.d[first] - s); }
        U nc = 3 * C + ((U)1 << s);
        var next = nextBuf[j];
        for (int e = 1; e <= maxa; e++)
        {
            int z = 0;
            for (int t = 0; t < n; t++) { var rr = rows[a[t].id]; int g = rr.d[j + 1] - rr.d[first] - s - e; if (g < 0 || g > T) continue; int c = a[t].c + rr.wt[j + 1][g]; if (c + rr.minadd < K) next[z++] = new G0.State(a[t].id, c); }
            if (z > 0) Dfs(j + 1, s + e, nc, next, z);
        }
    }
}

static class Prog
{
    static string[] tok; static int tp = 0;
    static string Nx() => tok[tp++];
    static int Ni() => int.Parse(Nx());
    static U Nu() { U v = 0; foreach (char ch in Nx()) { if (ch < '0' || ch > '9') throw new Exception("digit"); v = v * 10 + (U)(ch - '0'); } return v; }
    // independent BigInteger source reconstruction: shortcut walk from v to the first value below Y
    static (string d, string x, string ok) Reconstruct(U v)
    {
        BigInteger Y = (BigInteger)G0.Y, X = (BigInteger)G0.X, mod = (BigInteger)G0.MOD24, res = (BigInteger)G0.RES24;
        BigInteger y = (BigInteger)v, mn = y; int odd = 0; bool e1 = false, e2 = false; int steps = 0;
        while (true)
        {
            if (odd >= G0.R && !y.IsEven) return ("-", "-", "BUDGET");
            bool o = !y.IsEven; if (o) { odd++; y = (3 * y + 1) / 2; } else y /= 2;
            e2 = e1; e1 = !o; steps++;
            if (y < Y)
            {
                if (!(steps >= 2 && e1 && e2)) return (y.ToString(), "-", "NOT-TWO-EVEN");
                if (y.IsEven) return (y.ToString(), "-", "EVEN-DROP");
                if (4 * y < 3 * Y + 1 || 4 * y > 3 * X + 1) return (y.ToString(), "-", "OUT-OF-BAND");
                if ((4 * y - 1) % 3 != 0) return (y.ToString(), "-", "NOT-DIVISIBLE");
                BigInteger x = (4 * y - 1) / 3;
                if (!(x <= mn)) return (y.ToString(), x.ToString(), "ABOVE-MIN");
                if (x % mod != res) return (y.ToString(), x.ToString(), "RESIDUE");
                if ((3 * x + 1) != 4 * y) return (y.ToString(), x.ToString(), "STEP");
                return (y.ToString(), x.ToString(), "OK");
            }
            if (y < mn) mn = y;
            if (steps > 100000) return ("-", "-", "LONG");
        }
    }
    static int Main(string[] args)
    {
        var sw = Stopwatch.StartNew();
        int threads = args.Length > 2 ? int.Parse(args[2]) : 1, split = args.Length > 3 ? int.Parse(args[3]) : 6;
        G0.InitBlocks();
        tok = File.ReadAllText(args[0]).Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
        G0.W = Ni(); G0.K = Ni(); G0.T = Ni(); G0.prune_s = Ni(); G0.close_s = Ni(); int groups = Ni(); G0.ranks = Ni(); G0.Pm = Nu();
        for (int i = 0; i < G0.ranks; i++) Ni();
        if (!(G0.Pm < ((U)1 << 96)) || G0.W > G0.WMAX || G0.T >= G0.G) throw new Exception("input asserts");
        U i3 = 1; for (int i = 0; i < 7; i++) i3 *= 2 - 3 * i3; if (i3 * 3 != 1) throw new Exception("inv3");
        G0.inv[0] = 1; for (int p = 1; p < G0.W; p++) G0.inv[p] = G0.inv[p - 1] * i3;
        var totals = new Worker(null, 0); var allrecs = new List<(U v, int i, int pl, int ph, int c, int res, U end)>(); if (args.Length > 4) { int mb = int.Parse(args[4]); G0.MOD24 = (U)1 << mb; G0.RES24 = (U)8395937 % G0.MOD24; Console.Error.WriteLine($"CONTROL MODE: source residue modulus 2^{mb}"); }
        var perFirst = new SortedDictionary<int, (long rows, long tests)>();
        for (int k = 0; k < groups; k++)
        {
            int first = Ni(); int nr = Ni(); if (nr > G0.WMAX) throw new Exception("nr"); var a = new G0.State[nr];
            var rows = new G0.Row[nr];
            for (int t = 0; t < nr; t++)
            {
                var r = new G0.Row(); rows[t] = r; r.pl = Ni(); r.ph = Ni(); r.lo = Nu(); r.hi = Nu(); r.B = Nu(); r.bas = Ni(); r.minadd = 65535;
                for (int i = 0; i < 81; i++) { r.add[i] = Ni(); if (i % 3 != 0) r.minadd = Math.Min(r.minadd, r.add[i]); }
                for (int jj = 0; jj < G0.W; jj++) { r.d[jj] = Ni(); r.wt[jj] = new int[G0.G]; for (int g = 0; g <= G0.T; g++) r.wt[jj][g] = Ni(); }
                G0.FillRm(r);
                a[t] = new G0.State(t, r.bas);
            }
            if (nr == 0) continue;
            var gen = new Worker(rows, first) { splitDepth = Math.Min(first + split, G0.W - 1), tasks = new() };
            gen.Dfs(first, 0, 0, a, nr);
            var ws = new List<Worker> { gen };
            var bag = new System.Collections.Concurrent.ConcurrentBag<Worker>();
            int idx = -1; var tl = gen.tasks;
            var th = Enumerable.Range(0, threads).Select(_ => new Thread(() =>
            {
                var w = new Worker(rows, first); bag.Add(w);
                while (true) { int q = Interlocked.Increment(ref idx); if (q >= tl.Count) break; var tk = tl[q]; w.Dfs(tk.j, tk.s, tk.C, tk.a, tk.a.Length); }
            }, 64 << 20)).ToList();
            th.ForEach(t => t.Start()); th.ForEach(t => t.Join());
            ws.AddRange(bag);
            long gr = 0, gt = 0;
            foreach (var w in ws)
            {
                totals.allrows += w.allrows; totals.excluded += w.excluded; totals.unknownrows += w.unknownrows; totals.terminalrows += w.terminalrows; totals.tests += w.tests;
                totals.vis += w.vis; totals.leaf += w.leaf; totals.fastblocks += w.fastblocks; totals.fastdrops += w.fastdrops; totals.crt_rows += w.crt_rows; totals.crt_nodes += w.crt_nodes;
                totals.closed_candidates += w.closed_candidates; totals.skip_candidates += w.skip_candidates; allrecs.AddRange(w.recs); gr += w.allrows; gt += w.tests;
            }
            perFirst[first] = (gr, gt);
            Console.Error.WriteLine($"group {first} rows {nr} tasks {tl.Count} done t={sw.Elapsed.TotalSeconds:F1}s allrows {totals.allrows}");
        }
        if (tp != tok.Length) throw new Exception("trailing input");
        Console.WriteLine($"K {G0.K} allrows {totals.allrows} excluded {totals.excluded} unknownrows {totals.unknownrows} terminalrows {totals.terminalrows} tests {totals.tests} retained {allrecs.Count}");
        if (totals.allrows != totals.excluded + totals.unknownrows + totals.terminalrows || allrecs.Count != totals.unknownrows + totals.terminalrows) throw new Exception("count asserts");
        long cap = 0; foreach (var r in allrecs) cap += G0.K / 4 - r.c;
        Console.WriteLine($"retained row credit upper {cap}");
        Console.WriteLine($"visited {totals.vis} leaves {totals.leaf}");
        Console.WriteLine($"fastblocks {totals.fastblocks} fastdrops {totals.fastdrops}");
        Console.WriteLine($"crt_rows {totals.crt_rows} crt_nodes {totals.crt_nodes} closed_candidates {totals.closed_candidates} skip_candidates {totals.skip_candidates}");
        Console.Write("perfirst rows/tests:"); foreach (var kv in perFirst) Console.Write($" {kv.Key}:{kv.Value.rows}/{kv.Value.tests}"); Console.WriteLine();
        if (args.Length > 1 && args[1] != "-") using (var f = new StreamWriter(args[1])) { f.WriteLine("v,first,pl,ph,c_div4,status,end,drop_d,source_x,source_check"); foreach (var r in allrecs.OrderBy(x => x.v).ThenBy(x => x.i)) { var (dd, xx, ok) = Reconstruct(r.v); f.WriteLine($"{r.v},{r.i},{r.pl},{r.ph},{r.c},{r.res},{r.end},{dd},{xx},{ok}"); if (r.res == 2 && ok != "OK") throw new Exception("reconstruction failed for compatible row v=" + r.v); } }
        Console.WriteLine($"wall {sw.Elapsed.TotalSeconds:F2} threads {threads} split {split} peakMB {Process.GetCurrentProcess().PeakWorkingSet64 / 1048576}");
        return 0;
    }
}

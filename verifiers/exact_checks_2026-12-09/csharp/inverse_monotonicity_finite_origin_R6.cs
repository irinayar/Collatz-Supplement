// R6 program 3: finite-origin strict monotonicity of the minimum origin H_k(x,r), budgets k=0..24; first failure at k=20.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Numerics;

static class P
{
    const long INF = long.MaxValue;
    static long Pw(long b, int e) { long r = 1; for (int i = 0; i < e; i++) r *= b; return r; }
    static long G(long[] a, int i) => (i >= 0 && i < a.Length) ? a[i] : INF;

    // last-even recursion (independent of the forward table)
    static long[] H(long x, int k)
    {
        int a = 0; long u = x + 1; while (u % 3 == 0) { u /= 3; a++; }
        if (k == 0) { var r0 = new long[a + 1]; for (int r = 0; r <= a; r++) r0[r] = Pw(2, r) * Pw(3, a - r) * u - 1; return r0; }
        var list = new List<long>();
        for (int l = 0; l <= a; l++)
        {
            long y = 2 * (Pw(2, l) * Pw(3, a - l) * u - 1);
            var ch = H(y, k - 1);
            for (int s = 0; s < ch.Length; s++) { int idx = l + s; while (list.Count <= idx) list.Add(INF); if (ch[s] < list[idx]) list[idx] = ch[s]; }
        }
        return list.ToArray();
    }

    static long plateauRecords;
    static void Plateau(long m, int k, Dictionary<long, long> tab)
    {
        long x = m; int ev = 0, r = 0;
        while (true)
        {
            if (ev == k) { plateauRecords++; long key = x * 64 + r; if (!tab.ContainsKey(key)) tab[key] = m; }
            if ((x & 1) == 0) { ev++; x >>= 1; if (ev > k) break; }
            else { r++; x = (3 * x + 1) / 2; }
        }
    }

    // build table for origins 1..cutoff; return stats
    record Stats(long cutoff, long records, long pairs, long adjacent, long terminal, long viol, long recMism, long closureBad, long envBad, List<string> failures);

    static Stats Build(int k, long cutoff, bool crossCheck)
    {
        plateauRecords = 0;
        var tab = new Dictionary<long, long>();
        for (long m = 1; m <= cutoff; m++) Plateau(m, k, tab);
        long adj = 0, term = 0, viol = 0, recMism = 0, closureBad = 0, envBad = 0;
        var fails = new List<string>();
        var xs = new Dictionary<long, long[]>();
        foreach (var kv in tab)
        {
            long x = kv.Key / 64; int r = (int)(kv.Key % 64); long m = kv.Value;
            bool has = tab.TryGetValue(x * 64 + r + 1, out long m2);
            if (has) { adj++; if (m2 >= m) { viol++; if (fails.Count < 12) fails.Add($"x={x} r={r}: H={m}, H(r+1)={m2}"); }
                       // envelope: 3(m'+1) < 2(m+2^k)  (k>=1)
                       if (k >= 1 && !(3 * (m2 + 1) < 2 * (m + Pw(2, k)))) envBad++; }
            else term++;
            if (crossCheck)
            {
                var h = H(x, k);
                if (G(h, r) != m) recMism++;
                bool feas = r + 1 < h.Length;
                if (feas != has) closureBad++;          // successor feasible but missing from table (closure failure) or the opposite
                if (feas && has && h[r + 1] != m2) recMism++;
            }
        }
        return new Stats(cutoff, plateauRecords, tab.Count, adj, term, viol, recMism, closureBad, envBad, fails);
    }

    static void Main(string[] args)
    {
        var sw = Stopwatch.StartNew();
        Console.WriteLine("R6 monotonicity program");
        if (args.Length > 0 && args[0] == "C") goto PartC;
        Console.WriteLine("== Part A: chat reading: origins m<=2^(k+1)");
        long sumPairs = 0, sumAdj = 0, sumOrig = 0, sumTerm = 0, sumViol = 0, sumRec = 0;
        for (int k = 0; k <= 19; k++)
        {
            long c = 1L << (k + 1); sumOrig += c;
            var s = Build(k, c, true);
            sumPairs += s.pairs; sumAdj += s.adjacent; sumTerm += s.terminal; sumViol += s.viol; sumRec += s.records;
            Console.WriteLine($"k={k,2} origins {c,8} records {s.records,9} pairs {s.pairs,8} adjacent {s.adjacent,8} terminal {s.terminal,8} violations {s.viol} | recursion mismatches {s.recMism}, closure problems {s.closureBad}, envelope(3(m'+1)<2(m+2^k)) failures {s.envBad}");
        }
        Console.WriteLine($"TOTAL k=0..19: origins {sumOrig} (registered 2,097,150), distinct pairs {sumPairs} (registered 407,281), adjacent {sumAdj} (registered 270,667), terminal {sumTerm}, violations {sumViol}, records {sumRec}   [{sw.Elapsed.TotalSeconds:F0}s]");

        Console.WriteLine("== Part A2: k=5 (five even inputs) details");
        foreach (long c in new long[] { 60, 61, 62, 63, 64, 65 })
        {
            var s = Build(5, c, true);
            Console.WriteLine($"  cutoff m<={c}: pairs {s.pairs}, adjacent {s.adjacent}, terminal {s.terminal}, violations {s.viol}");
        }

        Console.WriteLine("== Part B: Article II reading: origins m<B_k=3*2^k-4 (k>=1)");
        long[] artEx = new long[20]; artEx[1] = 2; artEx[6] = 168; artEx[11] = 2596; artEx[12] = 4575; artEx[15] = 25650; artEx[16] = 45946; artEx[17] = 83439; artEx[18] = 150546; artEx[19] = 273602;
        long totalAdj17 = 0;
        for (int k = 1; k <= 19; k++)
        {
            long B = 3L * (1L << k) - 4; var s = Build(k, B - 1, k <= 19);
            if (k >= 17) totalAdj17 += s.adjacent;
            string reg = artEx[k] != 0 ? $" (Article II pairs {artEx[k]}: {(artEx[k] == s.pairs ? "MATCH" : "MISMATCH")})" : "";
            Console.WriteLine($"k={k,2} B_k={B,8} records {s.records,9} pairs {s.pairs,8}{reg} adjacent {s.adjacent,8} terminal {s.terminal,8} violations {s.viol} recursion mismatches {s.recMism} closure problems {s.closureBad}");
        }
        Console.WriteLine($"adjacent comparisons k=17,18,19 (Article II: 55336+100030+181770 = 337136): {totalAdj17}");

        PartC:
        Console.WriteLine("== Part C: budgets 20..24, origins m<=2^(k+1)");
        for (int k = 20; k <= 24; k++)
        {
            long c = 1L << (k + 1);
            var s = Build(k, c, false);
            Console.WriteLine($"k={k} origins {c} records {s.records} pairs {s.pairs} adjacent {s.adjacent} terminal {s.terminal} violations {s.viol} | recursion mismatches {s.recMism}, closure problems {s.closureBad}, envelope failures {s.envBad}   [{sw.Elapsed.TotalSeconds:F0}s]");
            foreach (var f in s.failures) Console.WriteLine("    failure: " + f);
        }

        Console.WriteLine("== Part D: endpoint 2, inverse tree, budget k");
        for (int k = 17; k <= 24; k++)
        {
            var h = H(2, k);
            Console.WriteLine($"k={k}: R_k(2)={h.Length - 1}; H_k(2,r) for r={Math.Max(0, k - 3)}..{h.Length - 1}: " + string.Join(",", Enumerable.Range(Math.Max(0, k - 3), h.Length - Math.Max(0, k - 3)).Select(r => h[r])));
        }
        for (int k = 25; k <= 40; k += 5)
        {
            var h = H(2, k);
            Console.WriteLine($"k={k}: R_k(2)={h.Length - 1}, H_k(2,k+1)={G(h, k + 1)}, H_k(2,k+2)={G(h, k + 2)}, H_k(2,k+3)={G(h, k + 3)}");
        }
        // plain inverse tree search from endpoint 2 with exactly 20 even steps
        foreach (int kk in new[] { 19, 20 })
        {
            long nodes = 0, nodesAll = 0; var minAt = new SortedDictionary<int, long>();
            var stack = new Stack<(long y, int e, int r)>(); stack.Push((2, 0, 0));
            long maxState = 0;
            while (stack.Count > 0)
            {
                var (y, e, r) = stack.Pop(); nodes++; if (y > maxState) maxState = y;
                if (e == kk) { if (!minAt.TryGetValue(r, out long cur) || y < cur) minAt[r] = y; }
                if (e < kk) stack.Push((2 * y, e + 1, r));               // even input: predecessor 2y
                if (y % 3 == 2) stack.Push(((2 * y - 1) / 3, e, r + 1)); // odd input: predecessor (2y-1)/3
            }
            Console.WriteLine($"inverse tree from 2 with exactly {kk} even inputs: nodes visited {nodes}; least origin by odd count: " + string.Join(", ", minAt.Select(kv => $"r={kv.Key}:{kv.Value}")));
        }
        // the 251 trajectory
        {
            long x = 251; var seq = new List<long> { x }; int ev = 0, od = 0; int steps = 0;
            while (x != 2 || steps == 0) { if ((x & 1) == 1) { x = (3 * x + 1) / 2; od++; } else { x /= 2; ev++; } steps++; seq.Add(x); if (x == 2) break; }
            Console.WriteLine($"251 -> 2: {steps} steps, {od} odd, {ev} even inputs, max state {seq.Max()}; tail: {string.Join(">", seq.Skip(Math.Max(0, seq.Count - 11)))}");
            x = 1; steps = 0; od = 0; ev = 0; seq = new List<long> { 1 };
            while (steps == 0 || x != 2) { if ((x & 1) == 1) { x = (3 * x + 1) / 2; od++; } else { x /= 2; ev++; } steps++; seq.Add(x); if (steps >= 41) break; }
            Console.WriteLine($"1 -> ...: after {steps} steps endpoint {x}, {od} odd, {ev} even inputs");
        }
        Console.WriteLine($"done [{sw.Elapsed.TotalSeconds:F0}s]");
    }
}

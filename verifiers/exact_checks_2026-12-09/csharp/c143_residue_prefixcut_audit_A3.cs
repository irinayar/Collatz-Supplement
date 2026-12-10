// Published copy: absolute paths of the author's machine were replaced by relative ones (place the named input in the working directory).
// A3 audit program: C143 residue bounds, precision 27, prefix cut 81, next gap.
// Usage: dotnet run -c Release --project A3.csproj -- <part>   (parts: A E D B C F G)
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Text.RegularExpressions;
using System.Diagnostics;

static class P
{
    static BigInteger[] p3 = new BigInteger[2100];
    static int[] q = new int[2100];
    static BigInteger Pow2(int n) => BigInteger.One << n;
    static BigInteger FloorDiv(BigInteger a, BigInteger b)
    {
        var r = BigInteger.DivRem(a, b, out var rem);
        if (rem.Sign < 0) r -= 1;
        return r;
    }
    static int Mod(BigInteger a, int m) { var r = (int)(a % m); if (r < 0) r += m; return r; }
    static void Say(string s) { Console.WriteLine(s); }

    static void Main(string[] args)
    {
        p3[0] = 1; for (int j = 1; j < p3.Length; j++) p3[j] = p3[j - 1] * 3;
        for (int j = 0; j < p3.Length; j++) q[j] = (int)p3[j].GetBitLength();
        string part = args.Length > 0 ? args[0] : "A";
        var sw = Stopwatch.StartNew();
        switch (part)
        {
            case "A": PartA(); break;
            case "E": PartE(); break;
            case "D": PartD(); break;
            case "B": PartB(); break;
            case "C": PartC(); break;
            case "F": PartF(); break;
            case "G": PartG(); break;
            case "H": PartH(); break;
        }
        Say($"[part {part} done in {sw.Elapsed.TotalSeconds:F1}s]");
    }

    // ---------- Part A: scalar ceilings ----------
    static void PartA()
    {
        BigInteger E = 0; int prev = 0; BigInteger best = -1;
        var records = new List<string>();
        int[] lims = { 277, 1024, 2048, 3072 };
        var bestAt = new Dictionary<int, (BigInteger H, List<(int qk, int k)> arg)>();
        foreach (var l in lims) bestAt[l] = (-1, new List<(int, int)>());
        for (int k = 1; q[k] <= 3072; k++)
        {
            E = (E << (q[k] - prev)) + p3[k - 1]; prev = q[k];
            var H = FloorDiv(E - 1, Pow2(q[k]) - p3[k]);
            if (H > best) { best = H; records.Add($"[{q[k]},{k},{H}]"); }
            foreach (var l in lims)
            {
                if (q[k] > l) continue;
                var cur = bestAt[l];
                if (H > cur.H) bestAt[l] = (H, new List<(int, int)> { (q[k], k) });
                else if (H == cur.H) cur.arg.Add((q[k], k));
            }
        }
        Say("A1 records (q_k,k,H): " + string.Join(" ", records));
        foreach (var l in lims) Say($"A1 max ceiling for q_k<={l}: {bestAt[l].H} at (q,k)=" + string.Join(",", bestAt[l].arg.Select(a => $"({a.qk},{a.k})")));

        // A2: verify extremal lemma D_max(p,k)=2^(p-q_k)*E_k by DP for p<=200 (no coefficient crossing, no level)
        int N = 200; bool ok = true; int checkedPairs = 0;
        // dp[k] = max D at layer t
        BigInteger?[] dp = new BigInteger?[N + 2]; dp[0] = 0;
        var Ek = new BigInteger[N + 2]; { BigInteger e = 0; int pv = 0; for (int k = 1; k <= N; k++) { e = (e << (q[k] - pv)) + p3[k - 1]; pv = q[k]; Ek[k] = e; } }
        for (int t = 1; t <= N; t++)
        {
            var nd = new BigInteger?[N + 2];
            for (int b = 0; b <= N; b++)
            {
                if (dp[b] == null) continue;
                var D = dp[b].Value;
                var e2 = D << 1; if (nd[b] == null || e2 > nd[b]) nd[b] = e2;
                if (q[b + 1] <= t) { var o2 = (D << 1) + p3[b]; if (nd[b + 1] == null || o2 > nd[b + 1]) nd[b + 1] = o2; }
            }
            dp = nd;
            for (int k = 1; k <= N && q[k] <= t; k++)
            {
                checkedPairs++;
                if (dp[k] == null || dp[k].Value != (Ek[k] << (t - q[k]))) { ok = false; Say($"A2 MISMATCH at p={t},k={k}"); }
            }
            // no k with q_k>t may be present
            for (int k = 1; k <= N; k++) if (q[k] > t && dp[k] != null) { ok = false; Say($"A2 unexpected state p={t},k={k}"); }
        }
        Say($"A2 extremal formula D_max(p,k)=2^(p-q_k)E_k checked for p<=200, pairs={checkedPairs}, ok={ok}");
    }

    // ---------- Part E: trajectories, binary list ----------
    static long T(long z) => (z & 1) == 1 ? (3 * z + 1) / 2 : z / 2;
    static void PartE()
    {
        string path = @"binary_sources.json";
        var txt = File.ReadAllText(path);
        var nums = Regex.Matches(txt, "\"n_residue\"\\s*:\\s*(\\d+)").Select(m => long.Parse(m.Groups[1].Value)).ToList();
        Say($"E1 binary list: count={nums.Count}, distinct={nums.Distinct().Count()}, min={nums.Min()}, max={nums.Max()}, all in (0,2^32)={nums.All(n => n > 0 && n < (1L << 32))}, all ==47 mod 64={nums.All(n => n % 64 == 47)}");
        foreach (var lim in new[] { 238670L, 420841L, 4862L })
            Say($"E1 members <= {lim}: " + string.Join(",", nums.Where(n => n <= lim).OrderBy(n => n)));
        Say($"E1 total keys in file (n_residue occurrences) = {Regex.Matches(txt, "n_residue").Count}");

        long[] targets = { 61999, 201967, 396527 };
        var tgtEnd = targets.ToDictionary(n => n, n => T(n));
        foreach (var n in targets) Say($"E2 T({n})={T(n)} ; n mod 81 = {n % 81}; n mod 64={n % 64}");
        long NN = 396527;
        // direct replay, no sharing
        var minStart = new Dictionary<long, long>(); var visitStarts = new Dictionary<long, List<long>>();
        foreach (var n in targets) { visitStarts[tgtEnd[n]] = new List<long>(); }
        int maxSteps = 0; long maxState = 0; long argSteps = 0;
        int maxSteps201 = 0; long maxState201 = 0;
        var union = new HashSet<long> { 1, 2 };
        long union201 = -1, union61 = -1, union396 = -1;
        for (long m = 1; m < NN; m++)
        {
            if (m == 61999) union61 = union.Count;
            if (m == 201967) union201 = union.Count;
            long z = m; int steps = 0; long mx = z; bool[] hit = new bool[3];
            var ends = tgtEnd.Values.ToArray();
            while (z != 1)
            {
                foreach (var e in ends) if (z == e) visitStarts[e].Add(m);
                z = T(z); steps++; if (z > mx) mx = z;
                if (steps > 5000) { Say("E3 non-convergence suspected at m=" + m); break; }
            }
            // note: endpoint visits recorded once per occurrence; a trajectory visits each state once before cycle
            if (steps > maxSteps) { maxSteps = steps; argSteps = m; }
            if (mx > maxState) maxState = mx;
            if (m < 201967) { if (steps > maxSteps201) maxSteps201 = steps; if (mx > maxState201) maxState201 = mx; }
            // union (memo set)
            long w = m; while (!union.Contains(w)) { union.Add(w); w = T(w); }
        }
        union396 = union.Count;
        Say($"E3 direct replay of all starts 1..396526: max steps to 1 = {maxSteps} (first at m={argSteps}), max state = {maxState}");
        Say($"E3 starts 1..201966: max steps {maxSteps201}, max state {maxState201}");
        Say($"E3 union sizes (states of trajectories of all m<n, including 1,2): n=61999: {union61}; n=201967: {union201}; n=396527: {union396}");
        foreach (var n in targets)
        {
            var e = tgtEnd[n]; var vs = visitStarts[e];
            var below = vs.Where(s => s < n).ToList();
            Say($"E4 endpoint T({n})={e}: starts m<n that visit it: count={below.Count} {(below.Count <= 5 ? string.Join(",", below) : "")}");
        }
        // ancestor witness
        Say($"E5 264351 -> {T(264351)} -> {T(T(264351))}; (2*396527-1)/3={(2L * 396527 - 1) / 3}, remainder {(2L * 396527 - 1) % 3}");
        // direct check for 61999 and 201967 with plain hashing: min start visiting each endpoint over starts up to 600000 (for information)
        foreach (var n in new long[] { 61999, 201967 })
        {
            long e = T(n); long first = -1;
            for (long m = 1; m < 700000 && first < 0; m++) { long z = m; int c = 0; while (z != 1 && c < 5000) { if (z == e) { first = m; break; } z = T(z); c++; } }
            Say($"E6 smallest start visiting T({n})={e} is {first}  (>= n? {first >= n})");
        }
    }

    // ---------- generic DP ----------
    // Envelope DP at fixed (N,k): states (b, r) -> max D at layer t; roots injected at t=2s for s<=sMax (sMax<0: none, only D=0 root at t=0 i.e. relaxed)
    static BigInteger?[] RunDP(int N, int k, int M, bool inject, int sMax, bool progress = false)
    {
        int W = k + 2;
        var cur = new BigInteger[W * M]; var curHas = new bool[W * M];
        var nxt = new BigInteger[W * M]; var nxtHas = new bool[W * M];
        var bmax = new int[N + 2];
        { int b = 0; for (int t = 0; t <= N + 1; t++) { while (b + 1 < p3.Length && q[b + 1] <= t) b++; bmax[t] = b; } }
        // root at t=0, D=0 (also s=0 root)
        curHas[0 * M + 0] = true; cur[0] = 0;
        var sw = Stopwatch.StartNew();
        for (int t = 0; t < N; t++)
        {
            // inject root for level s at t=2s (s>=1)
            if (inject && t % 2 == 0 && t > 0 && t / 2 <= sMax)
            {
                int s = t / 2; var root = -(Pow2(2 * s) - 1) / 3; int r = Mod(root, M);
                int bLo0 = Math.Max(0, k - (N - t));
                if (bLo0 <= 0)
                {
                    int idx = r; if (!curHas[idx] || root > cur[idx]) { cur[idx] = root; curHas[idx] = true; }
                }
            }
            int lo = Math.Max(0, k - (N - t)), hi = Math.Min(k, bmax[t]);
            int lo2 = Math.Max(0, k - (N - t - 1)), hi2 = Math.Min(k, bmax[t + 1]);
            // clear next window
            for (int b = Math.Max(0, lo2 - 1); b <= Math.Min(k + 1, hi2 + 1); b++) for (int r = 0; r < M; r++) nxtHas[b * M + r] = false;
            for (int b = lo; b <= hi; b++)
            {
                for (int r = 0; r < M; r++)
                {
                    int idx = b * M + r; if (!curHas[idx]) continue;
                    var D = cur[idx]; var D2 = D << 1;
                    // E move
                    if (b >= lo2 && b <= hi2)
                    {
                        int ni = b * M + (2 * r) % M;
                        if (!nxtHas[ni] || D2 > nxt[ni]) { nxt[ni] = D2; nxtHas[ni] = true; }
                    }
                    // O move
                    if (b + 1 <= k && q[b + 1] <= t + 1 && b + 1 >= lo2 && b + 1 <= hi2)
                    {
                        int nr = (int)((2L * r + (long)(p3[b] % M)) % M);
                        int ni = (b + 1) * M + nr; var D3 = D2 + p3[b];
                        if (!nxtHas[ni] || D3 > nxt[ni]) { nxt[ni] = D3; nxtHas[ni] = true; }
                    }
                }
            }
            // clear cur entirely in the old window to avoid stale flags
            for (int b = Math.Max(0, lo - 1); b <= Math.Min(k + 1, hi + 1); b++) for (int r = 0; r < M; r++) curHas[b * M + r] = false;
            (cur, nxt) = (nxt, cur); (curHas, nxtHas) = (nxtHas, curHas);
            if (progress && t % 256 == 0) Say($"   dp t={t} {sw.Elapsed.TotalSeconds:F1}s");
        }
        var res = new BigInteger?[M];
        for (int r = 0; r < M; r++) if (curHas[k * M + r]) res[r] = cur[k * M + r];
        return res;
    }

    // exact enumeration of everything (small cases): levels s=0..(p-k)/2, all admissible words
    static BigInteger?[] Brute(int p, int k, int M)
    {
        var best = new BigInteger?[M];
        void Dfs(int t, int b, BigInteger D)
        {
            if (t == p) { if (b == k) { int r = Mod(D, M); if (best[r] == null || D > best[r]) best[r] = D; } return; }
            if (b + (p - t - 1) >= k) Dfs(t + 1, b, D << 1);
            if (b < k && q[b + 1] <= t + 1) Dfs(t + 1, b + 1, (D << 1) + p3[b]);
        }
        for (int s = 0; 2 * s + k <= p; s++) Dfs(2 * s, 0, -(Pow2(2 * s) - 1) / 3);
        return best;
    }

    // prefix cut theorem: prefixes through h-th odd letter, greedy suffix
    static BigInteger?[] PrefixCut(int N, int k, int h, int sMax)
    {
        int M = (int)p3[h]; int tMax = N - k + h;
        var cur = new BigInteger?[h][]; var nxt = new BigInteger?[h][];
        for (int b = 0; b < h; b++) { cur[b] = new BigInteger?[M]; nxt[b] = new BigInteger?[M]; }
        var term = new Dictionary<int, BigInteger?[]>();
        cur[0][0] = 0;
        for (int t = 0; t < tMax; t++)
        {
            if (t % 2 == 0 && t > 0 && t / 2 <= sMax)
            {
                int s = t / 2; var root = -(Pow2(2 * s) - 1) / 3; int r = Mod(root, M);
                if (cur[0][r] == null || root > cur[0][r]) cur[0][r] = root;
            }
            for (int b = 0; b < h; b++) for (int r = 0; r < M; r++) nxt[b][r] = null;
            for (int b = 0; b < h; b++)
                for (int r = 0; r < M; r++)
                {
                    if (cur[b][r] == null) continue;
                    var D = cur[b][r].Value; var D2 = D << 1;
                    int er = (2 * r) % M;
                    if (nxt[b][er] == null || D2 > nxt[b][er]) nxt[b][er] = D2;
                    if (q[b + 1] <= t + 1)
                    {
                        int orr = (int)((2L * r + (long)(p3[b] % M)) % M); var D3 = D2 + p3[b];
                        if (b + 1 == h)
                        {
                            if (!term.TryGetValue(t + 1, out var arr)) { arr = new BigInteger?[M]; term[t + 1] = arr; }
                            if (arr[orr] == null || D3 > arr[orr]) arr[orr] = D3;
                        }
                        else if (nxt[b + 1][orr] == null || D3 > nxt[b + 1][orr]) nxt[b + 1][orr] = D3;
                    }
                }
            (cur, nxt) = (nxt, cur);
        }
        var best = new BigInteger?[M];
        foreach (var kv in term.OrderBy(x => x.Key))
        {
            int t = kv.Key;
            // greedy suffix
            BigInteger tail = 0; int last = t;
            for (int j = h + 1; j <= k; j++) { last = Math.Max(q[j], last + 1); tail += p3[j - 1] << (N - last); }
            if (k > h && last > N) throw new Exception("greedy suffix beyond N");
            for (int r = 0; r < M; r++)
            {
                if (kv.Value[r] == null) continue;
                var D = (kv.Value[r].Value << (N - t)) + tail; int rr = Mod(D, M);
                if (best[rr] == null || D > best[rr]) best[rr] = D;
            }
        }
        return best;
    }

    static bool Same(BigInteger?[] a, BigInteger?[] b)
    {
        if (a.Length != b.Length) return false;
        for (int i = 0; i < a.Length; i++) if (a[i] != b[i]) return false;
        return true;
    }
    static BigInteger?[] Project(BigInteger?[] a, int M2)
    {
        var res = new BigInteger?[M2];
        for (int r = 0; r < a.Length; r++) if (a[r] != null) { int rr = r % M2; if (res[rr] == null || a[r] > res[rr]) res[rr] = a[r]; }
        return res;
    }
    static int Missing(BigInteger?[] a) => a.Count(x => x == null);

    // ceilings for source class a mod M from final-deficit table; kind 0 raw, 1 integral, 2 odd
    static long? Ceil(BigInteger?[] D, int N, int k, int M, int a, int kind, BigInteger? shiftedD = null)
    {
        int pm = (int)BigInteger.ModPow(2, N, M);
        int r = (int)((long)pm * a % M);
        if (D[r] == null) return null;
        var gap = Pow2(N) - p3[k];
        BigInteger num = kind == 0 ? D[r].Value - 1 : kind == 1 ? D[r].Value - p3[k] : D[r].Value - 2 * p3[k];
        return (long)FloorDiv(num, gap);
    }
    // relaxed (no root prefix) table V with shift: Dbar(a) = max_s V[(2^p a + C_s) mod M] - C_s
    static BigInteger? Dbar(BigInteger?[] V, int N, int k, int M, int a)
    {
        BigInteger? best = null; BigInteger A = Pow2(N); int pm = (int)(A % M);
        for (int s = 0; 2 * s + k <= N; s++)
        {
            var C = (A - Pow2(N - 2 * s)) / 3;
            int r = Mod((BigInteger)pm * a + C, M);
            if (V[r] == null) continue;
            var cand = V[r].Value - C;
            if (best == null || cand > best) best = cand;
        }
        return best;
    }
    static long? CeilFromD(BigInteger? D, int N, int k, int kind)
    {
        if (D == null) return null;
        var gap = Pow2(N) - p3[k];
        BigInteger num = kind == 0 ? D.Value - 1 : kind == 1 ? D.Value - p3[k] : D.Value - 2 * p3[k];
        return (long)FloorDiv(num, gap);
    }

    // ---------- Part D: DP tables at (1539,971) ----------
    static void PartD()
    {
        int N = 1539, k = 971;
        var sw = Stopwatch.StartNew();
        var V9 = RunDP(N, k, 9, false, 0); Say($"D1 relaxed DP mod 9 done {sw.Elapsed.TotalSeconds:F1}s; missing residues: {string.Join(",", Enumerable.Range(0, 9).Where(r => V9[r] == null))}");
        var V27 = RunDP(N, k, 27, false, 0); Say($"D1 relaxed DP mod 27 done {sw.Elapsed.TotalSeconds:F1}s; missing count {Missing(V27)}");
        Say($"D1 relaxed mod27 projects to mod9 exactly: {Same(Project(V27, 9), V9)}");
        // Table of note 1: mod 9, with shift
        Say("D2 mod-9 table (class a: raw, integral, odd) via relaxed DP + shift C_s:");
        for (int a = 0; a < 9; a++)
        {
            var Db = Dbar(V9, N, k, 9, a);
            Say($"   a={a}: {CeilFromD(Db, N, k, 0)}, {CeilFromD(Db, N, k, 1)}, {CeilFromD(Db, N, k, 2)}");
        }
        var rel27 = new long?[27];
        for (int a = 0; a < 27; a++) rel27[a] = CeilFromD(Dbar(V27, N, k, 27, a), N, k, 1);
        var int9 = new long?[9]; for (int a = 0; a < 9; a++) int9[a] = CeilFromD(Dbar(V9, N, k, 9, a), N, k, 1);
        Say("D3 relaxed(+shift) mod27 integral ceilings: " + string.Join(",", rel27));
        int imp = 0; long maxImp = 0; for (int a = 0; a < 27; a++) { long d = int9[a % 9].Value - rel27[a].Value; if (d > 0) imp++; if (d > maxImp) maxImp = d; if (d < 0) Say($"   NOTE: mod27 ceiling larger than mod9 at a={a}"); }
        Say($"D3 precision 27 (relaxed) vs 9: improves {imp} of 27, max improvement {maxImp}; max ceiling mod27 relaxed={rel27.Max()}");

        // actual (injected roots, all levels s<=284)
        int sMaxAll = (N - k) / 2;
        var A27 = RunDP(N, k, 27, true, sMaxAll); Say($"D4 injected DP mod 27 (all levels s<={sMaxAll}) done {sw.Elapsed.TotalSeconds:F1}s; missing {Missing(A27)}");
        var act27 = new long?[27]; for (int a = 0; a < 27; a++) act27[a] = CeilFromD(null == null ? A27[(int)((long)(int)BigInteger.ModPow(2, N, 27) * a % 27)] : null, N, k, 1);
        Say("D4 actual mod27 integral ceilings: " + string.Join(",", act27));
        string noteList = "236280,237505,236600,236962,237121,237281,236160,236684,236480,236572,237649,237377,236620,237265,236940,235787,236828,236106,235835,236876,237521,236184,237409,236504,235823,237025,235628";
        Say("D4 matches note 2 list: " + (string.Join(",", act27) == noteList));
        int imp2 = 0; long maxImp2 = 0; for (int a = 0; a < 27; a++) { long d = rel27[a].Value - act27[a].Value; if (d > 0) imp2++; if (d > maxImp2) maxImp2 = d; if (d < 0) Say($"   NOTE: actual27 larger than relaxed27 at a={a}"); }
        Say($"D4 actual vs relaxed at 27: improves {imp2} of 27, max improvement {maxImp2}; max actual27 ceiling {act27.Max()} at a={Array.IndexOf(act27, act27.Max())}");
        var A9 = Project(A27, 9);
        Say("D4 actual-level mod9 ceilings (integral) by a: " + string.Join(",", Enumerable.Range(0, 9).Select(a => CeilFromD(A9[(int)((long)(int)BigInteger.ModPow(2, N, 9) * a % 9)], N, k, 1))));
        Say($"D4 does relaxed-with-shift mod 9 equal actual-level mod 9 (as ceilings)? {string.Join(",", Enumerable.Range(0, 9).Select(a => CeilFromD(A9[(int)((long)(int)BigInteger.ModPow(2, N, 9) * a % 9)], N, k, 1) == int9[a]))}");

        var A81 = RunDP(N, k, 81, true, sMaxAll); Say($"D5 injected DP mod 81 (all levels) done {sw.Elapsed.TotalSeconds:F1}s; missing {Missing(A81)}");
        Say($"D5 mod81 projects to injected mod27 exactly: {Same(Project(A81, 27), A27)}");
        var act81 = new long?[81];
        int pm81 = (int)BigInteger.ModPow(2, N, 81);
        for (int a = 0; a < 81; a++) act81[a] = CeilFromD(A81[(int)((long)pm81 * a % 81)], N, k, 1);
        int imp3 = 0; long maxImp3 = 0; for (int a = 0; a < 81; a++) { long d = act27[a % 27].Value - act81[a].Value; if (d > 0) imp3++; if (d > maxImp3) maxImp3 = d; if (d < 0) Say($"   NOTE: mod81 larger than mod27 at a={a}"); }
        Say($"D5 precision 81 vs actual 27: improves {imp3} of 81, max improvement {maxImp3}; max ceiling {act81.Max()}; class 34: {act81[34]}; class 32: {act81[32]}");
        Say("D5 mod81 ceilings by a: " + string.Join(",", act81));
        File.WriteAllText(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "A3_d5_mod81_ceilings.txt"), string.Join("\n", act81.Select((c, a) => $"{a},{c}")));
        // independent position enumeration (h=2 relaxed; h=3 with levels) -- Part C does these; here: prefix cut vs DP
        for (int h = 2; h <= 4; h++)
        {
            var pc = PrefixCut(N, k, h, Math.Min((int)p3[h] - 1, sMaxAll));
            var dp = h == 2 ? A9 : h == 3 ? A27 : A81;
            Say($"D6 PrefixCut(h={h}, levels s<3^h) equals injected-all-levels DP at (1539,971): {Same(pc, dp)}");
        }
        var pcAll = PrefixCut(N, k, 4, sMaxAll);
        Say($"D6 PrefixCut(h=4, all levels) equals DP: {Same(pcAll, A81)}");
        Say($"D7 sources 61999,201967 mod 81 = {61999 % 81},{201967 % 81}; ceilings {act81[61999 % 81]}, {act81[201967 % 81]}; 396527 mod 81 = {396527 % 81}: {act81[396527 % 81]}");
        Say($"D7 61999 <= ceiling? {61999 <= act81[34]}  201967 <= ceiling? {201967 <= act81[34]}");
    }

    // ---------- Part B: raw table from note 1 and comparison ----------
    static void PartB()
    {
        // table of note 1 compared with recomputation (uses relaxed mod 9 DP + shift, same as note); done in D, here only compare
        int N = 1539, k = 971;
        var V9 = RunDP(N, k, 9, false, 0);
        long[][] note = {
            new long[]{238330,237309,236288}, new long[]{238670,237649,236627}, new long[]{238542,237521,236499},
            new long[]{238414,237393,236372}, new long[]{238430,237409,236388}, new long[]{238329,237308,236287},
            new long[]{238329,237308,236286}, new long[]{238334,237313,236292}, new long[]{238350,237329,236308} };
        for (int a = 0; a < 9; a++)
        {
            var Db = Dbar(V9, N, k, 9, a);
            var got = new long?[] { CeilFromD(Db, N, k, 0), CeilFromD(Db, N, k, 1), CeilFromD(Db, N, k, 2) };
            bool m = got[0] == note[a][0] && got[1] == note[a][1] && got[2] == note[a][2];
            Say($"B1 a={a}: recomputed {string.Join("/", got)} note {string.Join("/", note[a])} {(m ? "MATCH" : "MISMATCH")}");
        }
        // Dbar vs the actual-root maximization (mod 9)
        var A9 = Project(RunDP(N, k, 9, true, (N - k) / 2), 9);
        int pm = (int)BigInteger.ModPow(2, N, 9);
        for (int a = 0; a < 9; a++)
        {
            var DbarA = Dbar(V9, N, k, 9, a); var act = A9[pm * a % 9];
            Say($"B2 a={a}: Dbar(relaxed+shift) == actual-root max? {DbarA == act}  (diff = {(DbarA.HasValue && act.HasValue ? (DbarA.Value - act.Value).ToString() : "n/a")})");
        }
    }

    // ---------- Part C: independent position enumeration (notes 1 and 2) ----------
    static BigInteger TailFrom(int N, int k, int h, int th)
    {
        BigInteger tail = 0; int last = th;
        for (int j = h + 1; j <= k; j++) { last = Math.Max(q[j], last + 1); tail += p3[j - 1] << (N - last); }
        return tail;
    }
    static void PartC()
    {
        int N = 1539, k = 971;
        // h=2 relaxed (note 1)
        var v2 = new BigInteger?[9];
        for (int t2 = q[2]; t2 <= N - k + 2; t2++)
        {
            var tail = TailFrom(N, k, 2, t2);
            for (int t1 = q[1]; t1 < Math.Min(q[1] + 6, t2); t1++)
            {
                var D = Pow2(N - t1) + (Pow2(N - t2) * 3) + tail; int r = Mod(D, 9);
                if (v2[r] == null || D > v2[r]) v2[r] = D;
            }
        }
        var V9 = RunDP(N, k, 9, false, 0);
        Say($"C1 note-1 position enumeration (mod 9, relaxed) equals my DP: {Same(v2, V9)}; missing residues {string.Join(",", Enumerable.Range(0, 9).Where(r => v2[r] == null))}");
        // h=3 relaxed and with levels (note 2)
        BigInteger?[] Enum3(int s)
        {
            var best = new BigInteger?[27];
            BigInteger C = s == 0 ? 0 : (Pow2(N) - Pow2(N - 2 * s)) / 3;
            int lo1 = Math.Max(q[1], 2 * s + 1);
            for (int t3 = q[3]; t3 <= N - k + 3; t3++)
            {
                var tail = TailFrom(N, k, 3, t3);
                for (int t1 = lo1; t1 < lo1 + 18 && t1 < t3 - 1; t1++)
                {
                    int lo2 = Math.Max(q[2], t1 + 1);
                    for (int t2 = lo2; t2 < lo2 + 6 && t2 < t3; t2++)
                    {
                        var D = Pow2(N - t1) + Pow2(N - t2) * 3 + Pow2(N - t3) * 9 + tail - C; int r = Mod(D, 27);
                        if (best[r] == null || D > best[r]) best[r] = D;
                    }
                }
            }
            return best;
        }
        var rel = Enum3(0);
        var V27 = RunDP(N, k, 27, false, 0);
        Say($"C2 position enumeration mod 27 relaxed (s=0) equals relaxed DP: {Same(rel, V27)}");
        var all = new BigInteger?[27];
        for (int s = 0; s < 27; s++)
        {
            var e = Enum3(s);
            for (int r = 0; r < 27; r++) if (e[r] != null && (all[r] == null || e[r] > all[r])) all[r] = e[r];
        }
        var A27 = RunDP(N, k, 27, true, (N - k) / 2);
        Say($"C3 note-2 checker (levels s=0..26, t1>=2s+1, minus C_s) equals injected-roots DP over all levels: {Same(all, A27)}; missing {Missing(all)}");
    }

    // ---------- Part F: small checks + dominance ----------
    static void PartF()
    {
        int[][] cases = { new[] { 10, 5 }, new[] { 12, 7 }, new[] { 14, 8 } };
        bool allok = true;
        foreach (var c in cases)
            for (int h = 2; h <= 4; h++)
            {
                int p = c[0], k = c[1]; int M = (int)p3[h];
                if (k < h) continue;
                var bf = Brute(p, k, M);
                var pc = PrefixCut(p, k, h, (int)p3[h] - 1);
                var pcAll = PrefixCut(p, k, h, (p - k) / 2);
                var dp = RunDP(p, k, M, true, (p - k) / 2);
                bool ok = Same(bf, pc) && Same(bf, pcAll) && Same(bf, dp);
                allok &= ok;
                Say($"F1 (p,k,h)=({p},{k},{h}): brute==prefixcut(s<3^h)==prefixcut(all s)==DP: {ok}; missing={Missing(bf)}");
            }
        Say($"F1 all nine: {allok}");
        // level-dominance test: DP with all levels vs PrefixCut levels s<3^h for moderately large p
        int[][] big = { new[] { 60, 30 }, new[] { 100, 60 }, new[] { 150, 70 }, new[] { 200, 100 }, new[] { 120, 40 } };
        foreach (var c in big)
            for (int h = 1; h <= 3; h++)
            {
                int p = c[0], k = c[1]; int M = (int)p3[h];
                if (BigInteger.Pow(3, k) >= Pow2(p)) { Say($"F2 skipped ({p},{k}) 3^k>=2^p"); continue; }
                var dpAll = RunDP(p, k, M, true, (p - k) / 2);
                var pcSmall = PrefixCut(p, k, h, Math.Min(M - 1, (p - k) / 2));
                var dpSmall = RunDP(p, k, M, true, Math.Min(M - 1, (p - k) / 2));
                Say($"F2 (p,k,h)=({p},{k},{h}), levels up to {(p - k) / 2}: DP(all s)==DP(s<3^h)=={(Same(dpAll, dpSmall) ? "yes" : "NO")}; prefix cut == DP(all): {Same(pcSmall, dpAll)}; missing {Missing(dpAll)}");
            }
    }

    // ---------- Part G: next gap (2593,1636) ----------
    static void PartG()
    {
        int N = 2593, k = 1636;
        var sw = Stopwatch.StartNew();
        int sMaxAll = (N - k) / 2;
        var P81 = PrefixCut(N, k, 4, 80); var P27 = PrefixCut(N, k, 3, 26); var P9 = PrefixCut(N, k, 2, 8);
        Say($"G1 prefix cut h=4,3,2 at (2593,1636): {sw.Elapsed.TotalSeconds:F1}s; missing mod81 = {Missing(P81)}");
        Say($"G1 proj(81)==27: {Same(Project(P81, 27), P27)}  proj(27)==9: {Same(Project(P27, 9), P9)}");
        var c81 = new long?[81]; int pm = (int)BigInteger.ModPow(2, N, 81);
        for (int a = 0; a < 81; a++) c81[a] = CeilFromD(P81[(int)((long)pm * a % 81)], N, k, 1);
        Say($"G2 uniform integral ceiling mod 81 = {c81.Max()} (at a={Array.IndexOf(c81, c81.Max())}); a=34: {c81[34]}; a=32 (396527): {c81[32]}");
        var c27 = new long?[27]; int pm27 = (int)BigInteger.ModPow(2, N, 27);
        for (int a = 0; a < 27; a++) c27[a] = CeilFromD(P27[(int)((long)pm27 * a % 27)], N, k, 1);
        Say($"G2 uniform ceiling mod 27 = {c27.Max()}; mod-27 class of 61999: {61999 % 27} -> {c27[61999 % 27]}; of 396527: {396527 % 27} -> {c27[396527 % 27]}");
        // full DP replay at mod 27 with all levels (independent of prefix-cut theorem)
        var A27 = RunDP(N, k, 27, true, sMaxAll, true);
        Say($"G3 full injected DP mod 27, all levels s<={sMaxAll} at (2593,1636) == prefix cut h=3: {Same(A27, P27)}  [{sw.Elapsed.TotalSeconds:F1}s]");
        Say("G4 mod81 ceilings by a: " + string.Join(",", c81));
        // check the gap profile is a record: ceilings on neighbouring (p,k) from scalar part are in Part A
    }

    // ---------- Part H: brute-force sanity test of the model (G_s, D, ceiling) on real partners ----------
    static void PartH()
    {
        long found = 0, bad = 0, nonContr = 0; long maxXNever = 0; int maxK = 0;
        BigInteger? worstRatio = null;
        for (long m = 1; m <= 30000; m++)
        {
            long z = m; var path = new List<long> { z };
            for (int L = 1; L <= 150; L++)
            {
                z = T(z); path.Add(z);
                if (z % 3 != 2) continue;
                long x = (2 * z - 1) / 3; if ((x & 1) == 0 || x <= m || x <= 1) continue;
                if (T(x) != z) continue;
                // reverse word: letters for steps z_i -> z_{i-1}, i=L..1 : O if z_{i-1} odd
                var word = new List<int>();
                for (int i = L; i >= 1; i--) word.Add((path[i - 1] & 1) == 1 ? 1 : 0);
                int lead = 0; while (lead < word.Count && word[lead] == 0) lead++;
                if (lead == word.Count) continue; // no odd move: m = 2^L z > x, impossible here
                if (lead % 2 != 0) { Say($"H: odd lead at m={m} L={L}"); bad++; continue; }
                int s = lead / 2; // word[lead] is the O landing on G_s(x)
                // verify landing value
                BigInteger g = BigInteger.Pow(4, s) * x + (BigInteger.Pow(4, s) - 1) / 3;
                // state after lead E and then O from z
                BigInteger w = z; for (int i = 0; i < lead; i++) w *= 2; if ((2 * w - 1) % 3 != 0) { bad++; continue; } w = (2 * w - 1) / 3;
                if (w != g) { Say($"H: G_s mismatch m={m} L={L}"); bad++; continue; }
                // moves after G_s
                int b = 0; int t = 2 * s; bool never = true; BigInteger D = -(BigInteger.Pow(4, s) - 1) / 3;
                for (int i = lead + 1; i < word.Count; i++)
                {
                    t++;
                    if (word[i] == 1) { D = 2 * D + p3[b]; b++; } else D = 2 * D;
                    if (BigInteger.Pow(2, t) < p3[b]) never = false;
                }
                int p = t; if (p != L - 1) { Say("H: p != L-1"); bad++; continue; }
                // identity m = (2^p x - D)/3^b
                var num = Pow2(p) * x - D; if (num % p3[b] != 0 || num / p3[b] != m) { Say($"H: identity fails m={m} L={L}"); bad++; continue; }
                found++;
                if (!never) { nonContr++; continue; }
                int k = b; if (k < 1) { Say("H: never contracting but k=0"); bad++; continue; }
                if (k > maxK) maxK = k; if (x > maxXNever) maxXNever = x;
                var gap = Pow2(p) - p3[k];
                bool c1 = D >= gap * x + p3[k];
                // ceiling lemma via E_k
                BigInteger Ek = 0; int pv = 0; for (int j = 1; j <= k; j++) { Ek = (Ek << (q[j] - pv)) + p3[j - 1]; pv = q[j]; }
                var ceil = FloorDiv(Ek - 1, Pow2(q[k]) - p3[k]);
                bool c2 = x <= ceil; bool c3 = D <= (Ek << (p - q[k]));
                if (!(c1 && c2 && c3)) { Say($"H: INEQUALITY FAIL m={m} x={x} L={L} k={k} c1={c1} c2={c2} c3={c3}"); bad++; }
            }
        }
        Say($"H partners (m<=30000, L<=150, m<x odd) examined: {found}; of which never contracting: {found - nonContr}; max x among never-contracting: {maxXNever}; max k {maxK}; failures: {bad}");
    }
}

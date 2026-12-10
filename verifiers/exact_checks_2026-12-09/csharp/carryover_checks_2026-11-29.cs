// Checks of results that were set aside from earlier articles.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text.RegularExpressions;

class P
{
    static BigInteger Pow3(int k) => BigInteger.Pow(3, k);
    static int Q(int j) => (int)(Pow3(j).GetBitLength());          // least q with 2^q >= 3^j
    static BigInteger FloorDiv(BigInteger a, BigInteger b) { var r = BigInteger.DivRem(a, b, out var m); if (m != 0 && ((m < 0) != (b < 0))) r -= 1; return r; }

    static void Main(string[] args)
    {
        string srcList = args[0];
        var sw = System.Diagnostics.Stopwatch.StartNew();
        Partition(); Histories(); Examples();
        DirectDescent();
        Console.WriteLine($"[{sw.Elapsed.TotalSeconds:F0}s]");
        Ceilings(srcList);
        Console.WriteLine($"[{sw.Elapsed.TotalSeconds:F0}s]");
        Greedy();
        Console.WriteLine($"[{sw.Elapsed.TotalSeconds:F0}s]");
        Residues();
        Console.WriteLine($"[{sw.Elapsed.TotalSeconds:F0}s]");
        Identity();
        Console.WriteLine($"[{sw.Elapsed.TotalSeconds:F0}s]");
    }

    static long T(long n) => (n & 1) == 0 ? n / 2 : (3 * n + 1) / 2;

    // successor certificate layers, n mod 2592, x = n+1
    static void Partition()
    {
        var c = new int[8];
        for (int n = 0; n < 2592; n++)
        {
            int i;
            if (n % 2 == 1) i = 0;
            else if (n % 4 == 0) i = 1;
            else if (n % 16 == 2) i = 2;
            else if (n % 32 == 10 || n % 32 == 22) i = 3;
            else if (n % 3 == 1) i = 4;
            else if (n % 9 == 3) i = 5;
            else if (n % 81 == 9) i = 6;
            else i = 7;
            c[i]++;
        }
        Console.WriteLine("partition counts " + string.Join(" ", c));
        // certificates on many members
        long bad = 0;
        for (long n = 2; n < 400000; n++)
        {
            long x = n + 1;
            if (n % 2 == 1) { if (T(x) >= x) bad++; }
            else if (n % 4 == 0) { if (T(T(x)) >= x) bad++; }
            else if (n % 16 == 2 || n % 32 == 10 || n % 32 == 22) { long y = x; int L = n % 16 == 2 ? 4 : 5; for (int j = 0; j < L; j++) y = T(y); if (y >= x) bad++; }
            else if (n % 3 == 1) { long m = (2 * n + 1) / 3; if (!(m < x && T(m) == x)) bad++; }
            else if (n % 9 == 3) { long m = 3 + 8 * ((n - 3) / 9); if (!(m < x && T(T(T(m))) == x)) bad++; }
            else if (n % 81 == 9) { long m = 7 + 64 * ((n - 9) / 81); long y = m; for (int j = 0; j < 6; j++) y = T(y); if (!(m < x && y == x)) bad++; }
        }
        Console.WriteLine($"partition certificate failures {bad}");
    }

    static void Histories()
    {
        var by = new int[5]; long maxH = 0;
        for (int s = 0; s < 5; s++)
        {
            var st = new Stack<(long A, long B, long d, int dep)>();
            long a0 = 1L << (2 * s);
            st.Push((a0, (a0 - 1) / 3, 1, 0));
            while (st.Count > 0)
            {
                var (A, B, d, dep) = st.Pop();
                if (A < d)
                {
                    by[s]++;
                    long H = Math.Max(1, Math.Max((long)FloorDiv(-B, A) + 1, (long)FloorDiv(B, d - A) + 1));
                    maxH = Math.Max(maxH, H);
                    continue;
                }
                if (dep == 18) continue;
                st.Push((2 * A, 2 * B, d, dep + 1));
                st.Push((2 * A, 2 * B - d, 3 * d, dep + 1));
            }
        }
        Console.WriteLine($"general histories by level {string.Join(",", by)} total {by.Sum()} maxH {maxH}");
    }

    static void Examples()
    {
        long x = 8943; int odd = 0; long y = x; int first = 0; BigInteger p3 = 1;
        for (int j = 1; j <= 31; j++) { if ((y & 1) == 1) { odd++; p3 *= 3; } y = T(y); if (first == 0 && p3 < (BigInteger.One << j)) first = j; }
        Console.WriteLine($"cluster example T^31(8943)={y} odd={odd} first crossing {first}");
        Console.WriteLine($"264351->{T(264351)}->{T(T(264351))}; T(396527)={T(396527)}; T(201967)={T(201967)}; T(61999)={T(61999)}");
        int maxSigma = 0;
        var hit = new Dictionary<long, long>();
        long[] targets = { 92999, 302951, 594791 };
        long[] bounds = { 61999, 201967, 396527 };
        for (long m = 1; m < 396527; m++)
        {
            long z = m; int st = 0;
            while (true)
            {
                for (int i = 0; i < 3; i++) if (z == targets[i] && m < bounds[i] && !hit.ContainsKey(targets[i])) hit[targets[i]] = m;
                if (z == 1) break;
                z = T(z); st++;
            }
            maxSigma = Math.Max(maxSigma, st);
        }
        Console.WriteLine($"max steps to 1 below 396527: {maxSigma}; endpoint hits: " + (hit.Count == 0 ? "none" : string.Join(" ", hit.Select(k => $"{k.Key} from {k.Value}"))));
    }

    // x = 15 mod 32: prefix 11110, then count parity vectors
    static void DirectDescent()
    {
        var union = new Dictionary<(int a, bool f), long>();
        var first = new Dictionary<(int a, bool f), long>();
        union[(4, false)] = 1; first[(4, false)] = 1;
        for (int j = 6; j <= 36; j++)
        {
            union = Step(union, j, j >= 29); first = Step(first, j, true);
            if (j >= 29)
                Console.WriteLine($"descent Q={j}: depths29+ {union.Where(k => k.Key.f).Sum(k => k.Value)}  any-depth {first.Where(k => k.Key.f).Sum(k => k.Value)}  of {1L << (j - 5)}");
        }
        static Dictionary<(int, bool), long> Step(Dictionary<(int a, bool f), long> d, int j, bool mark)
        {
            var e = new Dictionary<(int, bool), long>();
            foreach (var kv in d)
                for (int b = 0; b <= 1; b++)
                {
                    int a = kv.Key.a + b;
                    bool f = kv.Key.f || (mark && Pow3(a) < (BigInteger.One << j));
                    e.TryGetValue((a, f), out long v); e[(a, f)] = v + kv.Value;
                }
            return e;
        }
    }

    static void Ceilings(string srcList)
    {
        BigInteger E = 0; BigInteger H277 = 0, H2048 = 0, H3072 = 0; int arg = 0, argq = 0; int qp = 0;
        for (int k = 1; ; k++)
        {
            int q = Q(k);
            if (q > 3072) break;
            E = (E << (q - qp)) + Pow3(k - 1); qp = q;
            BigInteger H = (E - 1) / ((BigInteger.One << q) - Pow3(k));
            if (q <= 277 && H > H277) H277 = H;
            if (q <= 2048 && H > H2048) H2048 = H;
            if (H > H3072) { H3072 = H; arg = k; argq = q; }
        }
        Console.WriteLine($"ceilings: q<=277 {H277}; q<=2048 {H2048}; q<=3072 {H3072} at (p,k)=({argq},{arg})");
        var list = Regex.Matches(File.ReadAllText(srcList), "\"n_residue\"\\s*:\\s*(\\d+)").Select(m => long.Parse(m.Groups[1].Value)).ToList();
        Console.WriteLine($"source cells {list.Count}, distinct {list.Distinct().Count()}, all 47 mod 64: {list.All(v => v % 64 == 47)}");
        Console.WriteLine("cells <= 2048-ceiling: " + string.Join(" ", list.Where(v => v <= H2048).OrderBy(v => v)));
        Console.WriteLine("cells <= 3072-ceiling: " + string.Join(" ", list.Where(v => v <= H3072).OrderBy(v => v)));
        int notOne = 0, cyc = 0;
        foreach (var n in list)
        {
            BigInteger z = n; int st = 0;
            while (z != 1 && st < 100000) { z = z.IsEven ? z / 2 : (3 * z + 1) / 2; st++; }
            if (z != 1) notOne++;
            if (T(n) <= 2) cyc++;
        }
        Console.WriteLine($"representatives not reaching 1: {notOne}; with T(n) in cycle: {cyc}");
    }

    // greedy words, levels 0..3, odd counts 1..1024
    static void Greedy()
    {
        int tested = 0, afford = 0;
        for (int s = 0; s <= 3; s++)
        {
            BigInteger half = 0; int t = 2 * s;      // half = sum 3^(j-1) 2^(t - t_j)
            for (int k = 1; k <= 1024; k++)
            {
                int tn = Math.Max(Q(k), t + 1);
                half = (half << (tn - t)) + Pow3(k - 1); t = tn;
                int p = t;
                BigInteger Cs = ((BigInteger.One << p) - (BigInteger.One << (p - 2 * s))) / 3;
                BigInteger D = half - Cs, d = Pow3(k), A = BigInteger.One << p;
                // inverse of 2^p mod 3^k: inverse of 2 is (d+1)/2
                BigInteger inv = BigInteger.ModPow((d + 1) / 2, p, d);
                BigInteger x = ((D % d + d) % d) * inv % d;
                if (x == 0) x = d;
                while (x.IsEven || A * x - D <= 0) x += d;
                BigInteger ceil = FloorDiv(D - d, A - d);
                if ((A * x - D) % d != 0) throw new Exception("not integral");
                tested++; if (x <= ceil) afford++;
            }
        }
        Console.WriteLine($"greedy words {tested}, with an affordable least source {afford}");
    }

    static BigInteger?[][] Dp(int M, int P, int K, bool injectLevels)
    {
        var cur = new BigInteger?[K + 1][];
        for (int k = 0; k <= K; k++) cur[k] = new BigInteger?[M];
        var p3m = new int[K + 1]; p3m[0] = 1 % M; for (int k = 1; k <= K; k++) p3m[k] = p3m[k - 1] * 3 % M;
        var p3 = new BigInteger[K + 1]; p3[0] = 1; for (int k = 1; k <= K; k++) p3[k] = p3[k - 1] * 3;
        cur[0][0] = BigInteger.Zero;
        BigInteger pow3next = 1; int maxk = 0;
        for (int p = 1; p <= P; p++)
        {
            var nx = new BigInteger?[K + 1][];
            for (int k = 0; k <= K; k++) nx[k] = new BigInteger?[M];
            while (maxk < K && p3[maxk + 1] <= (BigInteger.One << p)) maxk++;
            for (int k = 0; k <= maxk; k++)
                for (int r = 0; r < M; r++)
                {
                    if (cur[k][r] is not BigInteger D) continue;
                    int r2 = 2 * r % M; var D2 = D << 1;
                    if (nx[k][r2] is not BigInteger a || D2 > a) nx[k][r2] = D2;
                    if (k + 1 <= maxk)
                    {
                        int r3 = (2 * r + p3m[k]) % M; var D3 = D2 + p3[k];
                        if (nx[k + 1][r3] is not BigInteger b || D3 > b) nx[k + 1][r3] = D3;
                    }
                }
            if (injectLevels && p % 2 == 0)
            {
                BigInteger D = -(((BigInteger.One << p) - 1) / 3);
                int r = (int)((D % M + M) % M);
                if (nx[0][r] is not BigInteger a || D > a) nx[0][r] = D;
            }
            cur = nx;
        }
        return cur;
    }

    static void Residues()
    {
        int p = 1539, k = 971;
        BigInteger A = BigInteger.One << p, d = Pow3(k), gap = A - d;
        long[] Relaxed(int M)
        {
            var V = Dp(M, p, k, false);
            var res = new long[M];
            int pm = (int)BigInteger.ModPow(2, p, M);
            for (int a = 0; a < M; a++)
            {
                BigInteger best = -1;
                for (int s = 0; s <= (p - k) / 2; s++)
                {
                    BigInteger Cs = (A - (BigInteger.One << (p - 2 * s))) / 3;
                    int r = (int)((pm * a + Cs % M) % M);
                    if (V[k][r] is BigInteger D) { var c = FloorDiv(D - Cs - d, gap); if (c > best) best = c; }
                }
                res[a] = (long)best;
            }
            return res;
        }
        long[] Actual(int M)
        {
            var V = Dp(M, p, k, true);
            var res = new long[M];
            int pm = (int)BigInteger.ModPow(2, p, M);
            for (int a = 0; a < M; a++) res[a] = V[k][pm * a % M] is BigInteger D ? (long)FloorDiv(D - d, gap) : -1;
            return res;
        }
        void Cmp(string name, long[] fine, long[] coarse)
        {
            int n = 0; long mx = 0;
            for (int a = 0; a < fine.Length; a++) { long c = coarse[a % coarse.Length]; if (fine[a] < c) { n++; mx = Math.Max(mx, c - fine[a]); } if (fine[a] > c) Console.WriteLine($"  {name}: INCREASE at {a}"); }
            Console.WriteLine($"{name}: improves {n} of {fine.Length}, by up to {mx}; uniform ceiling {fine.Max()}");
        }
        var r9 = Relaxed(9); var r27 = Relaxed(27); var a27 = Actual(27); var a81 = Actual(81);
        Console.WriteLine($"relaxed mod 9 uniform ceiling {r9.Max()}; values {string.Join(" ", r9)}");
        Cmp("relaxed27 vs relaxed9", r27, r9);
        Cmp("actual27 vs relaxed27", a27, r27);
        Cmp("actual81 vs actual27", a81, a27);
        Console.WriteLine($"actual81 at residue 34: {a81[34]}  (61999 mod 81 = {61999 % 81}, 201967 mod 81 = {201967 % 81})");
    }

    // n = 13 mod 32: equal-time identities T^Q(n) = T^Q(n+2) with equal odd counts
    static void Identity()
    {
        ulong[] union = null;
        for (int Qd = 29; Qd <= 32; Qd++)
        {
            long count = 1L << (Qd - 5);
            var now = new ulong[(count + 63) / 64];
            long ident = 0, contr = 0;
            double th = Qd * Math.Log(2) / Math.Log(3);
            for (long i = 0; i < count; i++)
            {
                long n = 13 + 32 * i, u = n, v = n + 2; int a = 0, b = 0;
                for (int j = 0; j < Qd; j++)
                {
                    long bu = u & 1, bv = v & 1;
                    u = (u + bu * (2 * u + 1)) >> 1; a += (int)bu;
                    v = (v + bv * (2 * v + 1)) >> 1; b += (int)bv;
                }
                if (a == b && u == v)
                {
                    ident++;
                    if (a < th && v < n + 2) { contr++; now[i >> 6] |= 1UL << (int)(i & 63); }
                }
            }
            long prior = 0, added = contr, total = contr;
            if (union != null)
            {
                long half = count / 2;
                total = 0; added = 0;
                for (long i = 0; i < count; i++)
                {
                    long j = i % half;
                    bool old = (union[j >> 6] >> (int)(j & 63) & 1) != 0;
                    bool cur = (now[i >> 6] >> (int)(i & 63) & 1) != 0;
                    if (old) prior++;
                    if (cur && !old) added++;
                    if (old) now[i >> 6] |= 1UL << (int)(i & 63);
                    if (old || cur) total++;
                }
            }
            union = now;
            Console.WriteLine($"identity Q={Qd}: identities {ident} contracting {contr} prior {prior} new {added} union {total} of {count}");
        }
    }
}

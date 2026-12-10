// (1) Sharper all-length floor for the expanding-ancestor catalogue. (2) Finite carry graph for the (k+2,r+4) layer.
// Args: affine_ledger.csv
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;

class P
{
    static int bad = 0;
    static void Check(string name, bool ok, string info = "") { if (!ok) bad++; Console.WriteLine($"{(ok ? "ok  " : "FAIL")} {name} {info}"); }
    static BigInteger[] p3 = Enumerable.Range(0, 1000).Select(i => BigInteger.Pow(3, i)).ToArray();
    static BigInteger Two(int k) => BigInteger.One << k;
    static BigInteger Mod(BigInteger a, BigInteger m) { var r = a % m; return r < 0 ? r + m : r; }
    static BigInteger Inv(BigInteger a, BigInteger m) { BigInteger g = m, x = 0, x1 = 1, aa = Mod(a, m); while (aa != 0) { var q = g / aa; (g, aa) = (aa, g - q * aa); (x, x1) = (x1, x - q * x1); } return Mod(x, m); }
    static int La(int a) => (int)p3[a].GetBitLength() - 1;
    static string Dec(BigInteger n, BigInteger d) { var q = n * BigInteger.Pow(10, 12) / d; return "0." + q.ToString().PadLeft(12, '0'); }

    static BigInteger Union(IEnumerable<(BigInteger r, int e)> list, int top)
    {
        var kept = new SortedDictionary<int, HashSet<BigInteger>>(); BigInteger mass = 0;
        foreach (var c in list.OrderBy(c => c.e))
        {
            bool covered = false; foreach (var kv in kept) if (kv.Value.Contains(c.r % p3[kv.Key])) { covered = true; break; }
            if (covered) continue;
            if (!kept.TryGetValue(c.e, out var h)) kept[c.e] = h = new HashSet<BigInteger>();
            h.Add(c.r); mass += p3[top - c.e];
        }
        return mass;
    }

    static void Main(string[] args)
    {
        // ---- first-crossing counts and the tail
        const int A = 600; var h = new BigInteger[A + 1]; var last = new BigInteger[A + 1]; last[0] = 1;
        for (int l = 1; l <= La(A); l++)
        {
            var cur = new BigInteger[A + 1];
            for (int a = 0; a <= Math.Min(l, A); a++) { var c = last[a] + (a > 0 ? last[a - 1] : 0); if (p3[a] > Two(l)) h[a] += c; else cur[a] = c; }
            last = cur;
        }
        Check("rational comparisons for the remainder", p3[5] < Two(8) && BigInteger.Pow(8, 8) * BigInteger.Pow(1000, 5) < BigInteger.Pow(5 * 961, 5) * BigInteger.Pow(3, 8));
        (BigInteger n, BigInteger d) Tail(int B)       // sum_{a=B+1}^{600} h_a/3^a + (961/1000)^601/(1-961/1000)
        {
            BigInteger n = 0; for (int a = B + 1; a <= A; a++) n += h[a] * p3[A - a];
            BigInteger rn = BigInteger.Pow(961, A + 1), rd = BigInteger.Pow(1000, A) * 39;
            return (n * rd + rn * p3[A], p3[A] * rd);
        }
        // ---- expanding words by first crossing, a <= 18
        const int Bm = 18; var hits = new List<(BigInteger r, int e)>(); var counts = new long[Bm + 1]; var inv = new Dictionary<(int, int), BigInteger>();
        void Dfs(int l, int a, BigInteger c)
        {
            if (p3[a] > Two(l)) { counts[a]++; if (!inv.TryGetValue((l, a), out var iv)) inv[(l, a)] = iv = Inv(Two(l), p3[a]); hits.Add((c * iv % p3[a], a)); return; }
            if (l + Bm - a > La(Bm) || a == Bm) return;
            Dfs(l + 1, a, 2 * c); Dfs(l + 1, a + 1, 2 * c + p3[a]);
        }
        Dfs(0, 0, 0);
        Check("search counts equal the recurrence through 18", Enumerable.Range(1, Bm).All(a => counts[a] == h[a]), $"words {counts.Sum()}");
        // ---- rule projections and zero-tail head
        var mixed = new List<(int i, int b, BigInteger t, int e)>();
        foreach (var f in File.ReadAllLines(args[0]).Skip(1).Select(l => l.Split(',')))
        {
            var res = BigInteger.Parse(f[1]); var m = BigInteger.Parse(f[2]); int i = 0, j = 0; while (m % 2 == 0) { m /= 2; i++; } while (m % 3 == 0) { m /= 3; j++; }
            if (j > 0) mixed.Add((i, (int)(res % Two(i)), res % p3[j], j));
        }
        mixed.Add((6, 303 % 64, 303 % 81, 4));
        int R0(int j) { int r = 2; while (!(p3[r + j] > Two(r + 2 * j + 1))) r++; return r; }
        var Z = new List<(BigInteger r, int e)>();
        for (int k = 0; k <= 40; k++) for (int s = 0; k + s <= 40; s++) { int r = k + R0(k + s); var q = p3[r + s]; Z.Add((Mod(Inv(Two(k), q) * (1 - p3[s + 1] * Inv(Two(2 * s + 1), q)), q), r + s)); }
        int top = Math.Max(72, Z.Max(z => z.e));
        var profiles = new Dictionary<string, List<(BigInteger r, int e)>>();
        for (int b = 0; b < 2048; b++)
        {
            var P = mixed.Where(x => b % (1 << x.i) == x.b).Select(x => (r: x.t, x.e)).Distinct().OrderBy(c => c.e).ThenBy(c => c.r).ToList();
            profiles[string.Join(";", P.Select(c => $"{c.r}/{c.e}"))] = P;
        }
        Check("eight binary profiles", profiles.Count == 8);
        BigInteger T = p3[top];
        foreach (int B in new[] { 14, 18 })
        {
            var anc = hits.Where(x => x.e <= B).ToList();
            if (B == 14) Check("A14 mass 2233499/3^14", Union(anc, 14) == 2233499);
            if (B == 18) Check("A18 mass 181089049/3^18", Union(anc, 18) == 181089049);
            BigInteger worst = T; foreach (var P in profiles.Values) { var res = T - Union(P.Concat(Z).Concat(anc), top); if (res < worst) worst = res; }
            var t = Tail(B);                                // lower = worst/T - 255/(4*3^72) - tail
            BigInteger num = worst * 4 * t.d - 255 * p3[top - 72] * t.d - t.n * 4 * T, den = 4 * T * t.d;
            Console.WriteLine($"     B={B}: least residual {Dec(worst, T)}, tail below {Dec(t.n, t.d)}, floor {Dec(num, den)}");
            if (B == 18) Check("floor above 0.505057736", num * 1000000000 > 505057736 * den);
        }

        // ---- carry graph for source k even, target k+2 even and four more odd
        BigInteger Num(string w) { BigInteger c = 0; for (int i = 0; i < w.Length; i++) if (w[i] == '1') c = 3 * c + Two(i); return c; }
        HashSet<long> Offsets(int k, out long states)
        {
            int Bk = 1; while (!(p3[Bk] > Two(Bk + k))) Bk++;
            var F = new List<HashSet<long>>();            // F[K] = 81 R(t) over tails with four odd and K even letters
            for (int K = 0; K <= k + 2; K++)
            {
                var set = new HashSet<long>();
                void Fill(int pos, int bPrev, long sum) { if (pos == K) { set.Add(sum); return; } for (int b = bPrev; b <= 4; b++) Fill(pos + 1, b, sum + (long)(Math.Pow(2, pos) * Math.Pow(2, b) * Math.Pow(3, 4 - b))); }
                Fill(0, 0, 0); F.Add(set);
            }
            var good = new HashSet<long>(); long total = 0;
            for (long D = 81 - 64L << 0; false;) { }
            long lo = 81 - 64L * (1L << k), hi = 324L * (1L << k) - 64;
            for (long D = lo; D <= hi; D++)
            {
                var seen = new HashSet<(int, int, long, int)>(); var st = new Stack<(int i, int j, long d, int beta)>(); st.Push((0, 0, D - 17, 0)); bool found = false;
                while (st.Count > 0 && !found)
                {
                    var s = st.Pop(); total++;
                    if (s.beta == Bk && !(s.i == 0 && k >= 2))
                    {
                        long rest = s.d + 64L * ((1L << k) - (1L << s.i));
                        if (rest % (1L << s.j) == 0 && F[k + 2 - s.j].Contains(rest >> s.j)) { found = true; break; }
                    }
                    for (int I = s.i; I <= k; I++)
                    {
                        if (s.i == 0 && I >= 2) continue;
                        if (!(s.beta == 0 && I == 0) && !(p3[s.beta] > Two(s.beta + I))) continue;
                        for (int J = s.j; J <= k + 2; J++)
                        {
                            long c = 81L * ((1L << J) - (1L << s.j)) - 64L * ((1L << I) - (1L << s.i)), diff = s.d - c;
                            if ((diff & 1) != 0) continue;
                            long d2 = 3 * (diff / 2);
                            if (d2 < -64L * ((1L << k) - (1L << I)) || d2 > 81L * ((1L << (k + 2)) - (1L << J))) continue;
                            var nx = (I, J, d2, Math.Min(s.beta + 1, Bk));
                            if (seen.Add(nx)) st.Push(nx);
                        }
                    }
                }
                if (found) good.Add(D);
            }
            states = total; return good;
        }
        var sets = new Dictionary<int, HashSet<long>>();
        for (int k = 1; k <= 5; k++) sets[k] = Offsets(k, out _);
        Check("offset-set sizes for k = 1..5", Enumerable.Range(1, 5).Select(k => sets[k].Count).SequenceEqual(new[] { 21, 21, 21, 22, 30 }), string.Join(",", Enumerable.Range(1, 5).Select(k => sets[k].Count)));
        // direct enumeration of word pairs, bounded odd count
        foreach (var (k, rmax) in new[] { (1, 8), (2, 8), (3, 7) })
        {
            IEnumerable<string> Words(int odd, int even) { if (odd == 0 && even == 0) { yield return ""; yield break; } if (odd > 0) foreach (var w in Words(odd - 1, even)) yield return "1" + w; if (even > 0) foreach (var w in Words(odd, even - 1)) yield return "0" + w; }
            bool Filtered(string u) { int a = 0; for (int i = 0; i < u.Length; i++) { if (u[i] == '1') a++; if (!(p3[a] > Two(i + 1))) return false; } int z = u.IndexOf('0'); return !(z >= 0 && z + 1 < u.Length && u[z + 1] == '0'); }
            var direct = new HashSet<long>(); long pairs = 0;
            for (int r = 1; r <= rmax; r++)
            {
                var sources = Words(r, k).Where(Filtered).Select(Num).ToList(); if (sources.Count == 0) continue;
                var targets = Words(r + 4, k + 2).Select(Num).ToList(); var byRes = targets.GroupBy(c => c % p3[r]).ToDictionary(g => g.Key, g => g.ToList());
                foreach (var cu in sources) if (byRes.TryGetValue(64 * cu % p3[r], out var list)) foreach (var cv in list) { direct.Add((long)((cv - 64 * cu) / p3[r])); pairs++; }
            }
            Check($"direct enumeration k={k}, r<={rmax} lies in the graph set", direct.All(sets[k].Contains), $"integral pairs {pairs}, offsets {direct.Count} of {sets[k].Count}");
        }
        Console.WriteLine($"     offsets k=1: {string.Join(",", sets[1].OrderBy(x => x))}");
        Console.WriteLine($"TOTAL failures {bad}");
    }
}

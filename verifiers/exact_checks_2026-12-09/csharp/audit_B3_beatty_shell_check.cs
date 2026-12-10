// Published copy: absolute paths of the author's machine were replaced by relative ones (place the named input in the working directory).
// B3 audit program 2: subsection seven:beatty of CollatzSeven_v7.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text.Json;

record Row(string Id, BigInteger A, BigInteger M, int B, int V);

static class P
{
    const string Root = @".";
    static BigInteger[] p3 = new BigInteger[40001];
    static BigInteger Mod(BigInteger a, BigInteger m) { var r = a % m; return r < 0 ? r + m : r; }
    static BigInteger Inv(BigInteger a, BigInteger m)
    {
        BigInteger g = m, x = 0, x1 = 1, y = Mod(a, m);
        while (y != 0) { var q = g / y; (g, y) = (y, g - q * y); (x, x1) = (x1, x - q * x1); }
        if (g != 1) throw new Exception("inv");
        return Mod(x, m);
    }
    // least r>=lo with 3^(r+s) > 2^(r+2s+1+k)
    static int E(int s, int k, int lo = 2)
    {
        int r = lo; while (!(p3[r + s] > (BigInteger.One << (r + 2 * s + 1 + k)))) r++; return r + s;
    }
    static int V3(BigInteger x) { int v = 0; while (x % 3 == 0) { x /= 3; v++; } return v; }
    static BigInteger Z(int s, int k, int e)
    {
        var m = p3[e];
        return Mod((1 - p3[s + 1] * Inv(BigInteger.One << (2 * s + 1), m)) * Inv(BigInteger.One << k, m), m);
    }

    struct Q
    {
        public BigInteger n, d;
        public Q(BigInteger a, BigInteger b) { if (b < 0) { a = -a; b = -b; } var g = BigInteger.GreatestCommonDivisor(BigInteger.Abs(a), b); n = a / g; d = b / g; }
        public static Q operator +(Q x, Q y) => new Q(x.n * y.d + y.n * x.d, x.d * y.d);
        public static Q operator -(Q x, Q y) => new Q(x.n * y.d - y.n * x.d, x.d * y.d);
        public static Q operator *(Q x, Q y) => new Q(x.n * y.n, x.d * y.d);
        public static Q operator /(Q x, Q y) => new Q(x.n * y.d, x.d * y.n);
        public bool Eq(Q y) => n == y.n && d == y.d;
        public bool Lt(Q y) => n * y.d < y.n * d;
        public static Q Parse(string s) { var a = s.Split('/'); return new Q(BigInteger.Parse(a[0]), a.Length > 1 ? BigInteger.Parse(a[1]) : 1); }
        public override string ToString() => $"{n}/{d}";
        public double D => Math.Exp(BigInteger.Log(BigInteger.Abs(n)) - BigInteger.Log(d)) * n.Sign;
    }
    static Q I3(int e) => new Q(1, p3[e]);

    static void Main()
    {
        p3[0] = 1; for (int i = 1; i < p3.Length; i++) p3[i] = p3[i - 1] * 3;
        double alpha = Math.Log(2) / Math.Log(1.5), beta = 1 / alpha;
        Console.WriteLine($"alpha={alpha:F12} beta={beta:F12}");

        // ---- Beatty lemma, exact
        int bad = 0, badR = 0, checks = 0;
        // floor(m*alpha) exact: largest f with 3^f <= 2^(f+m)  (f <= m*alpha)
        var fa = new int[13000]; { int f = 0; for (int m = 1; m < fa.Length; m++) { while (p3[f + 1] < (BigInteger.One << (f + 1 + m))) f++; fa[m] = f; } }
        for (int k = 0; k <= 5; k++)
            for (int s = 0; s <= 3000; s++)
            {
                int e = E(s, k, 0 > -s ? 0 : 0);   // minimisation from r=0
                int e2 = fa[s + k + 1] + 1; checks++;
                if (e != e2) bad++;
                if (e2 - s < 2) badR++;
            }
        Console.WriteLine($"lemma e=floor((s+k+1)alpha)+1: {checks} checks (k<=5,s<=3000), mismatches {bad}, cases with r<2: {badR}");
        var e0 = Enumerable.Range(0, 5000).Select(s => fa[s + 1] + 1).ToArray();
        var e2k = Enumerable.Range(0, 5000).Select(s => fa[s + 3] + 1).ToArray();
        Console.WriteLine("e_{s,0}, s=0..8: " + string.Join(",", e0.Take(9)) + " ; e_{s,2}: " + string.Join(",", e2k.Take(9)));
        Console.WriteLine($"e_(101,0)={e0[101]} e_(103,0)={e0[103]} e_(101,2)={e2k[101]} e_(102,0)={e0[102]} e_(47,0)={e0[47]}");

        // ---- rows
        var inv = JsonDocument.Parse(File.ReadAllText(Path.Combine(Root, @"tmp\supplement_stage_2026-11-24\datasets\tmp\targets_E18\counting_inventory_updated.json")));
        var rows = new List<Row>();
        foreach (var x in inv.RootElement.GetProperty("finite_ledger").EnumerateArray())
        {
            BigInteger a = BigInteger.Parse(x.GetProperty("residue").ToString()), m = BigInteger.Parse(x.GetProperty("modulus").ToString());
            int b = 0, v = 0; var t = m; while (t % 2 == 0) { t /= 2; b++; } while (t % 3 == 0) { t /= 3; v++; }
            if (t != 1) throw new Exception("modulus");
            rows.Add(new Row(x.GetProperty("id").ToString(), a, m, b, v));
        }
        var tern = rows.Where(r => r.V > 0).ToList();
        Console.WriteLine($"rows {rows.Count}; pure binary {rows.Count(r => r.V == 0)}; with ternary part {tern.Count}; pure ternary {tern.Count(r => r.B == 0)}; mixed {tern.Count(r => r.B > 0)}");
        Console.WriteLine($"LARGEST ternary exponent {tern.Max(r => r.V)} (rows: {string.Join(",", tern.Where(r => r.V == tern.Max(t => t.V)).Select(r => r.Id))}); exponent histogram: " + string.Join(" ", tern.GroupBy(r => r.V).OrderBy(g => g.Key).Select(g => $"v{g.Key}:{g.Count()}")));
        Console.WriteLine($"max binary exponent among mixed rows {tern.Max(r => r.B)}");

        // ---- classes
        int v3bad = 0;
        foreach (int k in new[] { 0, 2 })
            for (int s = 0; s <= 200; s++)
            {
                int e = fa[s + k + 1] + 1; var z = Z(s, k, e);
                // v3(2^k n -1)=s+1 for every n in the class: representative and shift
                if (V3((BigInteger.One << k) * z - 1) != s + 1 && (BigInteger.One << k) * z != 1) v3bad++;
                int mod9 = (int)(z % 9);
                if (s >= 1 && mod9 != (k == 0 ? 1 : 7)) v3bad++;
            }
        Console.WriteLine($"v3(2^k z-1)=s+1 and mod 9 claims, s<=200: failures {v3bad}");
        var named = new (int k, int s, string row)[] { (0, 0, "C83"), (0, 1, "C84"), (0, 2, "C108-02"), (0, 3, "C108-13"), (0, 4, "C109-15"), (2, 0, "C84"), (2, 1, "C108-20"), (2, 2, "C109-02") };
        foreach (var (k, s, id) in named)
        {
            int e = fa[s + k + 1] + 1; var z = Z(s, k, e);
            var r = rows.Where(x => x.Id == id || x.Id.Replace("_", "-") == id).ToList();
            bool inside = r.Count == 1 && r[0].B == 0 && r[0].V <= e && Mod(z - r[0].A, p3[r[0].V]) == 0;
            var all = rows.Where(x => x.B == 0 && x.V > 0 && x.V <= e && Mod(z - x.A, p3[x.V]) == 0).Select(x => x.Id);
            Console.WriteLine($"k={k} s={s}: {z} mod 3^{e} ; named {id}: {(r.Count == 1 ? $"{r[0].A} mod 2^{r[0].B}3^{r[0].V}" : "ID NOT FOUND")} inside={inside}; all pure ternary rows containing it: {string.Join(",", all)}");
        }
        Console.WriteLine($"91 mod 81 = {91 % 81}; row ids sample: {string.Join(" ", rows.Where(x => x.Id.Contains("108") || x.Id.Contains("109")).Take(6).Select(x => x.Id))}");
        foreach (int k in new[] { 0, 2 })
        {
            int s0 = k == 0 ? 5 : 3; var meets = new HashSet<string>();
            for (int s = s0; s <= 1500; s++)
            {
                int e = fa[s + k + 1] + 1;
                var z = Z(s, k, Math.Min(e, 25));
                foreach (var r in tern) if (Mod(r.A - z, p3[Math.Min(r.V, e)]) == 0) meets.Add($"{r.Id}@s{s}");
            }
            int t = k == 0 ? 6 : 4;
            var pass = tern.Where(r => Mod((BigInteger.One << k) * r.A - 1, p3[Math.Min(r.V, t)]) == 0).ToList();
            Console.WriteLine($"k={k}: classes s={s0}..1500 meeting a ternary row: {meets.Count} {string.Join(",", meets.Take(5))}; rows passing 2^k a=1 mod 3^min(v,{t}): {pass.Count} {string.Join(",", pass.Select(r => $"{r.Id}(a={r.A}, 2^{r.B}3^{r.V}, v3(2^k a-1)={V3((BigInteger.One << k) * r.A - 1)})"))}");
        }
        { var z = Z(3, 2, 11); int e3 = fa[6] + 1; Console.WriteLine($"k=2 s=3: e={e3} class {z} mod 3^11; mod 3^9 = {z % p3[9]}; 9457 mod 3^9 = {9457 % 19683}; v3(4*9457-1)={V3(4 * 9457 - 1)}"); }
        // passing rows for k=2 with the weaker/stronger test used by the text for s>=3
        for (int s = 3; s <= 6; s++) Console.WriteLine($"  s={s}: C109-38 compatible = {Mod(9457 - Z(s, 2, fa[s + 3] + 1), p3[Math.Min(9, fa[s + 3] + 1)]) == 0}");

        // ---- Q: uncovered ternary measure in the parent 103 mod 8192
        var app = tern.Where(r => (103 - r.A) % (BigInteger.One << Math.Min(r.B, 13)) == 0).ToList();
        Console.WriteLine($"mixed/ternary rows compatible with parent 103 mod 8192: {app.Count}");
        var cls = app.Select(r => (r.A % p3[r.V], r.V)).Distinct().ToList();
        Q Unc(BigInteger res, int depth, List<(BigInteger, int)> live)
        {
            if (live.Any(c => c.Item2 <= depth)) return new Q(0, 1);
            if (live.Count == 0) return new Q(1, p3[depth]);
            var sum = new Q(0, 1);
            for (int d = 0; d < 3; d++)
            {
                var nr = res + d * p3[depth];
                sum = sum + Unc(nr, depth + 1, live.Where(c => Mod(c.Item1 - nr, p3[depth + 1]) == 0).ToList());
            }
            return sum;
        }
        var Qv = Unc(0, 0, cls); Console.WriteLine($"Q = {Qv} (claimed 2519180/4782969: {Qv.Eq(Q.Parse("2519180/4782969"))})");

        // ---- digits
        int N = 20000;
        var d = new int[N + 1];
        { BigInteger t = 1; var fl = new long[N + 1]; for (int j = 1; j <= N; j++) { t *= 3; fl[j] = (long)t.GetBitLength() - 1 - j; } for (int j = 1; j <= N; j++) d[j] = (int)(fl[j] - fl[j - 1]); }
        var eset = new HashSet<int>(); for (int s = 0; ; s++) { if (fa[s + 1] + 1 > N) break; eset.Add(fa[s + 1] + 1); }
        int mism = 0; for (int j = 1; j <= N; j++) if ((d[j] == 1) != eset.Contains(j) || d[j] < 0 || d[j] > 1) mism++;
        Console.WriteLine($"d_j=1 iff j=e_(s,0), j<={N}: mismatches {mism}; ones among j<=10: {string.Join(",", Enumerable.Range(1, 10).Where(j => d[j] == 1))}; d_11={d[11]}");
        // ternary digits of the partial sum S
        var w = new int[N + 1];
        { BigInteger num = 0; for (int s = 5; fa[s + 1] + 1 <= N; s++) num += p3[N - (fa[s + 1] + 1)]; var t = num; for (int j = N; j >= 1; j--) { w[j] = (int)(t % 3); t /= 3; } }
        int dm = 0; for (int j = 10; j <= N; j++) if (w[j] != d[j]) dm++;
        Console.WriteLine($"ternary digits of S: positions 1..10 all zero: {Enumerable.Range(1, 10).All(j => w[j] == 0)}; differ from d at j>=10: {dm}; digit-one frequency {w.Skip(1).Sum() / (double)N:F6} vs beta {beta:F6}");
        var wstr = new string(w.Skip(1).Select(c => (char)('0' + c)).ToArray());
        var dstr = new string(d.Skip(1).Select(c => (char)('0' + c)).ToArray());
        var res = new List<string>(); int cbad = 0, dbad = 0;
        for (int Ln = 1; Ln <= 200; Ln++)
        {
            var hs = new HashSet<string>(); var hd = new HashSet<string>();
            for (int i = 0; i + Ln <= wstr.Length; i++) { hs.Add(wstr.Substring(i, Ln)); hd.Add(dstr.Substring(i, Ln)); }
            if (Ln <= 12) res.Add($"p({Ln})={hs.Count}");
            if (Ln >= 10 && hs.Count != Ln + 10) cbad++;
            if (hs.Count > Ln + 10) cbad++;
            if (hd.Count != Ln + 1) dbad++;
        }
        Console.WriteLine($"complexity: {string.Join(" ", res)}; L<=200 violations of (<=L+10, =L+10 for L>=10): {cbad}; d complexity != L+1: {dbad}; '00' in d: {dstr.Contains("00")}");

        // ---- gaps and tail bound
        int gb = 0; for (int s = 0; s < 4900; s++) { int a = e0[s + 1] - e0[s], b = e0[s + 2] - e0[s], c = e0[s + 3] - e0[s]; if (a < 1 || a > 2 || b < 3 || b > 4 || c < 5 || c > 6) gb++; }
        var bound = (new Q(1, 1) + I3(1) + I3(3)) / (new Q(1, 1) - I3(5));
        var low = (new Q(1, 1) + I3(2) + I3(4)) / (new Q(1, 1) - I3(6));
        Console.WriteLine($"gap lemma s<4900 failures {gb}; (1+1/3+1/27)/(1-3^-5) = {bound}; matching lower bound (1+3^-2+3^-4)/(1-3^-6) = {low}");

        // ---- width ratios
        var newW = new Q(333, 242) - new Q(1, 1); var oldW = new Q(3, 2);
        var r113 = newW / oldW; var r110 = r113 * I3(e0[103] - e0[101]);
        Console.WriteLine($"ratio (333/242-1)/(3/2) = {r113}; times 3^-(e103-e101) = {r110}; improvements {100 * (1 - r113.D):F4}% and {100 * (1 - r110.D):F4}%");

        // ---- published enclosures
        var c110 = JsonDocument.Parse(File.ReadAllText(Path.Combine(Root, @"tmp\supplement_stage_2026-11-24\datasets\tmp\targets_E18\infinite_family_accounting.json")));
        var c113 = JsonDocument.Parse(File.ReadAllText(Path.Combine(Root, @"tmp\k2_tail\coverage_extension.json")));
        var base110 = JsonDocument.Parse(File.ReadAllText(Path.Combine(Root, @"tmp\supplement_stage_2026-11-24\datasets\tmp\targets_E18\counting_inventory_with_C110.json")));
        foreach (var T in new[] { "32", "100" })
        {
            var th = Q.Parse(T == "32" ? "69604644749247/9007199254740992" : "123530673091948493683226661/633825300114114700748351602688");
            foreach (var (name, doc, e, s0) in new[] { ("C110", c110, e0, 5), ("C113", c113, e2k, 3) })
            {
                var D = doc.RootElement.GetProperty("depths").GetProperty(T);
                Q G(string n) => Q.Parse(D.GetProperty(n).GetString()!);
                var ser = new Q(0, 1); for (int s = 20; s <= 100; s++) ser = ser + I3(e[s]);
                var up = ser + new Q(3, 2) * I3(e[101]);
                var hm = D.GetProperty(name == "C110" ? "individual_head_marginals" : "head_marginals").EnumerateArray().Select(x => Q.Parse(x.GetString()!)).ToArray();
                int headBad = 0; var head = new Q(0, 1);
                for (int s = 0; s < 20; s++) { var exp = s >= s0 ? th * I3(e[s]) : new Q(0, 1); if (!hm[s].Eq(exp)) headBad++; head = head + hm[s]; }
                var headName = name == "C110" ? "head_gain" : "head";
                Console.WriteLine($"{name} T={T}: theta equal {G("theta").Eq(th)}; head entries {hm.Length}, mismatches with theta*3^-e (zeros for s<{s0}): {headBad}; head sum equal {G(headName).Eq(head)}; series lower equal {G("tail_series_lower").Eq(ser)}; upper equal {G("tail_series_upper").Eq(up)}");
                var inc = name == "C110" ? "increment" : "increment_vs_E18_C110";
                Q lo = head + th * ser, hi = head + th * up;
                Console.WriteLine($"   increment lower equal {G(inc + "_lower").Eq(lo)}; upper equal {G(inc + "_upper").Eq(hi)}; increment ~ {lo.D:E15}");
                var baseNode = base110.RootElement.GetProperty("expected").GetProperty(T);
                if (name == "C110")
                    {
                    Console.WriteLine($"   combined equal base file: {G("combined_lower").Eq(Q.Parse(baseNode.GetProperty("combined_lower").GetString()!))}");
                    { var pv = Q.Parse(inv.RootElement.GetProperty("expected").GetProperty(T).GetProperty("combined").GetString()!); Console.WriteLine($"   C110 combined = E18 combined (counting_inventory_updated) + increment: lower {G("combined_lower").Eq(pv + lo)}, upper {G("combined_upper").Eq(pv + hi)}"); }
                    }
                else
                    Console.WriteLine($"   combined = C110 combined + increment: lower {G("combined_lower").Eq(Q.Parse(baseNode.GetProperty("combined_lower").GetString()!) + lo)}, upper {G("combined_upper").Eq(Q.Parse(baseNode.GetProperty("combined_upper").GetString()!) + hi)}");
                // sharper interval
                int upto = name == "C110" ? 102 : 100;
                var head2 = new Q(0, 1); for (int s = 20; s <= upto; s++) head2 = head2 + I3(e[s]);
                int nx = e[upto + 1];
                Q nl = head2 + I3(nx), nh = head2 + new Q(333, 242) * I3(nx);
                Console.WriteLine($"   sharper interval: exact terms s=20..{upto}, then [3^-{nx}, (333/242)3^-{nx}]; nested inside published {!nl.Lt(ser) && !up.Lt(nh)}; width ratio {(nh - nl) / (up - ser)}");
            }
        }

        // ---- S enclosures quoted (S_42 and S_100)
        var S42 = new Q(0, 1); for (int s = 5; s <= 46; s++) S42 = S42 + I3(e0[s]);
        Console.WriteLine($"S_42 equals Article I fraction: {S42.Eq(Q.Parse("3442126137756879465367893417111436/443426488243037769948249630619149892803"))}");
        var Sapp = new Q(0, 1); for (int s = 5; s <= 200; s++) Sapp = Sapp + I3(e0[s]);
        var R = Q.Parse("2519180/4782969") - Sapp - Sapp;
        Console.WriteLine($"S ~ {Sapp.D:E16}; R = Q-2S ~ {R.D:F18}");

        // ---- parent children and B_T
        long unres = 0; var byA = new long[28]; int notAlive = 0, notEsc = 0, hitPure = 0;
        var pure = rows.Where(r => r.V == 0).ToList();
        var deepHits = new HashSet<string>();
        for (long i = 0; i < 16384; i++)
        {
            long r = 103 + 8192 * i; long x = r; int a = 0; bool cert = false, alive = true; var word = new System.Text.StringBuilder();
            for (int j = 1; j <= 27; j++)
            {
                if ((x & 1) == 1) { x = (3 * x + 1) / 2; a++; word.Append('1'); } else { x /= 2; word.Append('0'); }
                long Lj = 1; for (int t = 0; t < a; t++) Lj *= 3; Lj <<= (27 - j);
                if (x < r && Lj < (1L << 27)) cert = true;
                if (x % 3 == 2 && (2 * x - 1) / 3 < r && 2 * Lj < 3 * (1L << 27) && a >= 1) cert = true;
                if (p3[a] < (BigInteger.One << j)) alive = false;
            }
            if (cert) continue;
            unres++; byA[a]++; if (!alive) notAlive++;
            var ws = word.ToString(); int fz = ws.IndexOf('0'); if (fz < 0 || fz + 1 >= 27 || ws[fz + 1] != '1') notEsc++;
            // class of word followed by ones up to depth 60
            foreach (var pr in pure)
            {
                int m = Math.Min(pr.B, 27);
                if ((r - (long)(pr.A % (BigInteger.One << m))) % (1L << m) != 0) continue;
                if (pr.B <= 27) { hitPure++; continue; }
                // deeper pure rule inside this child: does the child followed by letters 1 enter it?
                long y = (long)pr.A; bool allOnes = true; long yy = y;
                for (int j = 1; j <= pr.B; j++) { if (j > 27 && (yy & 1) == 0) allOnes = false; yy = (yy & 1) == 1 ? checked(3 * yy + 1) / 2 : yy / 2; }
                deepHits.Add($"{pr.Id}(depth {pr.B}) in child {r}; all-ones tail through its depth: {allOnes}");
            }
        }
        Console.WriteLine($"unresolved children {unres}; by odd count 18..23: {string.Join(",", byA.Skip(18).Take(6))}; not alive {notAlive}; not escaped {notEsc}; inside a pure rule of depth<=27: {hitPure}; deeper pure rules inside unresolved children: {deepHits.Count} {string.Join(" | ", deepHits.Take(6))}");
        var counts = byA.Select(c => (BigInteger)c).ToArray();
        // propagate
        var dp = new Dictionary<int, BigInteger>(); for (int a = 0; a < 28; a++) if (byA[a] > 0) dp[a] = byA[a];
        for (int T = 27; T <= 512; T++)
        {
            if (T == 27 || T == 32 || T == 100 || T == 256 || T == 512)
            {
                var tot = dp.Values.Aggregate(BigInteger.Zero, (u, v) => u + v);
                var B = new Q(tot, BigInteger.One << T);
                Console.WriteLine($"B_{T} (parent survivor density) = {B.D:E6}" + (T == 100 ? $"  numerator over 2^100 = {tot}; B*R = {(B * R).D:E15}" : ""));
            }
            var nx = new Dictionary<int, BigInteger>();
            foreach (var kv in dp) foreach (int bit in new[] { 0, 1 })
                if (p3[kv.Key + bit] > (BigInteger.One << (T + 1))) nx[kv.Key + bit] = nx.GetValueOrDefault(kv.Key + bit) + kv.Value;
            dp = nx;
        }
    }
}

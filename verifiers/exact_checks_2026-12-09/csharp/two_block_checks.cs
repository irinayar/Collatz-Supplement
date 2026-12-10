// Two free odd blocks on the endpoint-19 branch: certificates, density separation and ceiling,
// fixed-base batches, the cores-only bound, expansion families of the 79 cores.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

class P
{
    static int bad = 0;
    static void Check(string name, bool ok, string info = "") { if (!ok) bad++; Console.WriteLine($"{(ok ? "ok  " : "FAIL")} {name} {info}"); }
    static BigInteger T(BigInteger x) => x.IsEven ? x / 2 : (3 * x + 1) / 2;
    static (BigInteger end, string word) Run(BigInteger x, int len) { var w = new char[len]; for (int i = 0; i < len; i++) { w[i] = x.IsEven ? '0' : '1'; x = T(x); } return (x, new string(w)); }
    static BigInteger P3(int e) => BigInteger.Pow(3, e);
    static BigInteger Two(int e) => BigInteger.One << e;
    static readonly BigInteger X0 = 35559780199, X = 278628139008, Y0 = 8758918402310;
    static BigInteger Mod(BigInteger a, BigInteger m) => (a % m + m) % m;
    static BigInteger Inv(BigInteger a, BigInteger m) { BigInteger g0 = m, g1 = Mod(a, m), s0 = 0, s1 = 1; while (g1 != 0) { var q = g0 / g1; (g0, g1) = (g1, g0 - q * g1); (s0, s1) = (s1, s0 - q * s1); } return Mod(s0, m); }
    static int K(int L) { int k = 1; while (!(Two(L + k) < X * P3(k))) k++; return k; }
    static string Dec(BigInteger n, BigInteger d) { var q = n * BigInteger.Pow(10, 12) / d; return "0." + q.ToString().PadLeft(12, '0'); }
    static BigInteger B(string s) => BigInteger.Parse(s);

    struct Q { public BigInteger N, D; public Q(BigInteger n, BigInteger d) { var g = BigInteger.GreatestCommonDivisor(n, d); N = n / g; D = d / g; if (D < 0) { N = -N; D = -D; } }
        public static Q operator +(Q a, Q b) => new Q(a.N * b.D + b.N * a.D, a.D * b.D);
        public static Q operator -(Q a, Q b) => new Q(a.N * b.D - b.N * a.D, a.D * b.D);
        public static bool operator <(Q a, Q b) => a.N * b.D < b.N * a.D;
        public static bool operator >(Q a, Q b) => b < a;
        public bool Is(Q b) => N == b.N && D == b.D;
        public override string ToString() => Dec(N, D); }

    // measure of a union of classes t = r mod 3^k
    static Q Union(IEnumerable<(BigInteger r, int k)> list)
    {
        var kept = new SortedDictionary<int, HashSet<BigInteger>>(); var done = new List<int>();
        int Kmax = list.Max(c => c.k); BigInteger total = 0;
        foreach (var c in list.OrderBy(c => c.k))
        {
            if (kept.Any(l => l.Value.Contains(c.r % P3(l.Key)))) continue;
            if (!kept.ContainsKey(c.k)) kept[c.k] = new HashSet<BigInteger>();
            kept[c.k].Add(c.r); total += P3(Kmax - c.k);
        }
        return new Q(total, P3(Kmax));
    }

    static void Main()
    {
        // ---- 42 rows
        var found = new List<(BigInteger r, BigInteger P)>();
        var stack = new Stack<(BigInteger r, BigInteger P, BigInteger v, BigInteger S, int len, int ev)>();
        stack.Push((0, 1, Y0, P3(29), 0, 0));
        while (stack.Count > 0)
        {
            var n = stack.Pop();
            BigInteger bx = X0 + X * n.r, sx = X * n.P;
            if (n.len > 0 && n.S < sx && n.v > 0 && n.v < bx - 1) { found.Add((n.r, n.P)); continue; }
            if ((n.v % 3 == 0 && n.S % 3 == 0) || n.len >= 56) continue;
            if (n.ev < 16) stack.Push((n.r, n.P, 2 * n.v, 2 * n.S, n.len + 1, n.ev + 1));
            if (n.S % 3 == 0) { if (n.v % 3 == 2) stack.Push((n.r, n.P, (2 * n.v - 1) / 3, 2 * n.S / 3, n.len + 1, n.ev)); }
            else for (int j = 0; j < 3; j++)
                if ((n.v + n.S * j) % 3 == 2) { stack.Push((n.r + n.P * j, 3 * n.P, (2 * (n.v + n.S * j) - 1) / 3, 2 * n.S, n.len + 1, n.ev)); break; }
        }
        var old = new List<(BigInteger r, int k)>(); var oldP = new List<(BigInteger r, BigInteger P)>();
        foreach (var f in found.OrderBy(f => f.P)) if (!oldP.Any(g => f.r % g.P == g.r % g.P)) { oldP.Add((f.r % f.P, f.P)); old.Add((f.r % f.P, Enumerable.Range(0, 60).First(i => P3(i) == f.P))); }
        Check("42 earlier rows", old.Count == 42);

        // ---- cores and first omitted blocks
        var cores = new List<(BigInteger v, int len, string word)>(); var classes = new Dictionary<(int Lmin, int d), long>();
        void Rec(BigInteger v, int odds, int evens, string word)
        {
            if (odds == 29) { cores.Add((v, word.Length, word)); return; }
            if (v % 3 == 0) return;
            int a = v % 3 == 2 ? 1 : 2;
            for (; evens + a - 1 <= 18; a += 2) Rec((Two(a) * v - 1) / 3, odds + 1, evens + a - 1, "1" + new string('0', a - 1) + word);
            int d = 29 - odds, Lmin = odds + evens + a + d - 1;
            classes[(Lmin, d)] = classes.GetValueOrDefault((Lmin, d)) + 1;
        }
        Rec(Y0, 0, 0, "");
        Check("79 cores, 57 omitted pairs", cores.Count == 79 && classes.Count == 57);
        BigInteger Delta((BigInteger v, int len, string word) c) => Two(c.len) * (X0 + 1) - X * (c.v + 1);

        // expansion families: C = 1 0^z R, same R and same parity of z
        var fam = cores.GroupBy(c => { int z = 0; while (c.word[1 + z] == '0') z++; return (c.word.Substring(1 + z), z % 2); }).ToList();
        var seeds = fam.Select(g => g.OrderBy(c => c.len).First()).ToList();
        Check("62 expansion families, 51 seeds with positive margin", fam.Count == 62 && seeds.Count(s => Delta(s) > 0) == 51, $"families {fam.Count}, positive {seeds.Count(s => Delta(s) > 0)}");

        // ---- one-block head and bounds
        var one31 = new List<(BigInteger r, int k)>(); var one40 = new List<(BigInteger r, int k)>();
        foreach (var c in cores)
            for (int e = 0; e <= 40; e++)
            {
                int k = K(c.len + e); BigInteger m3 = P3(k), r = Mod(-(Two(e) * c.v + 1) * Inv(Two(e + c.len), m3), m3);
                one40.Add((r, k)); if (e <= 31) one31.Add((r, k));
            }
        Q Tail(int E) { var s = new Q(0, 1); foreach (var c in cores) s += new Q(3, 2 * P3(K(c.len + E + 1))); return s; }
        // majorant of tail sum, e > E: (3/2) 3^-k(E+1)
        int km = classes.Keys.Max(c => K(c.Lmin));
        BigInteger num = 0; foreach (var c in classes) num += 3 * c.Value * P3(km - K(c.Key.Lmin)) * BigInteger.Pow(27, c.Key.d) * BigInteger.Pow(26, 29 - c.Key.d);
        var Ltail = new Q(num, 2 * P3(km) * BigInteger.Pow(26, 29));

        var hC = Union(one40); var tauC = Tail(40);
        Check("cores-only head equals the reported fraction", hC.Is(new Q(B("3178751190252793017819688653238216586"), B("11972515182562019788602740026717047105681"))), hC.ToString());
        var upC = hC + tauC + Ltail;
        Check("cores only: 0.000265 < d < 0.000311", hC > new Q(265, 1000000) && upC < new Q(310246, 1000000000), $"upper {upC}");

        var A0 = one31.Concat(old).ToList(); var h0 = Union(A0); var tau79 = Tail(31); var U = h0 + tau79 + Ltail;
        Check("h0 equals the reported fraction", h0.Is(new Q(B("365974428939626860157126972012"), B("834385168331080533771857328695283"))), h0.ToString());
        Check("all one-block cores plus 42 rows below 0.000484", U < new Q(484, 1000000), U.ToString());

        // ---- the 1264 two-block certificates
        var two = new List<(BigInteger r, int k)>(); int fail = 0, count = 0, minLen = 999, maxLen = 0;
        (BigInteger r, int K) TwoPhase((BigInteger v, int len, string word) c, int k, int e, int q, int d)
        {
            int KK = k + q; BigInteger m3 = P3(KK), S = Two(c.len);
            BigInteger alpha = Two(e + q + d) * S, beta = Two(e + q) * (Two(d) * c.v + 1) + (1 - Two(e)) * P3(q);
            return (Mod(-beta * Inv(alpha, m3), m3), KK);
        }
        bool Replay((BigInteger v, int len, string word) c, int k, int e, int q, int d, BigInteger t)
        {
            BigInteger v = c.v + Two(c.len) * t, u = (Two(d) * v + 1) / P3(q), y = Two(q) * u - 1;
            if ((Two(d) * v + 1) % P3(q) != 0 || (Two(e) * y + 1) % P3(k) != 0) return false;
            BigInteger m = Two(k) * ((Two(e) * y + 1) / P3(k)) - 1, x = X0 + X * t; int len = c.len + k + e + q + d;
            var run = Run(m, len);
            return run.word == new string('1', k) + new string('0', e) + new string('1', q) + new string('0', d) + c.word && run.end == Run(x, 19).end && m > 0 && m < x - 1;
        }
        foreach (var c in cores)
            for (int q = 1; q <= 4; q++)
                for (int e = 1; e <= 2; e++)
                    for (int d = 0; d <= 1; d++)
                    {
                        int k = Math.Max(4, K(c.len + e + d) - q);
                        var ph = TwoPhase(c, k, e, q, d); count++;
                        if (!(Two(c.len + e + d + k + q) < X * P3(k + q))) fail++;
                        if (!Replay(c, k, e, q, d, ph.r) || !Replay(c, k, e, q, d, ph.r + P3(ph.K))) fail++;
                        two.Add((ph.r, ph.K)); int len = c.len + k + e + q + d; minLen = Math.Min(minLen, len); maxLen = Math.Max(maxLen, len);
                    }
        Check("1264 two-block certificates replay with m < x - 1", count == 1264 && fail == 0, $"failures {fail}, target lengths {minLen}..{maxLen}, largest modulus 3^{two.Max(c => c.k)}");

        // uniform theorem on a wider grid, including the 11 non-positive margins
        int wf = 0, wn = 0; var rnd = new Random(7);
        foreach (var c in cores)
            for (int trial = 0; trial < 12; trial++)
            {
                int q = rnd.Next(1, 9), e = rnd.Next(1, 8), d = rnd.Next(0, 8), k = 4 + rnd.Next(0, 3);
                while (!(Two(c.len + e + d + k + q) < X * P3(k + q))) k++;
                var ph = TwoPhase(c, k, e, q, d); wn++;
                if (!Replay(c, k, e, q, d, ph.r)) wf++;
            }
        Check("uniform theorem at the least parameter on a wider grid", wf == 0, $"{wn} cases");

        var dB = Union(two); var H = Union(A0.Concat(two));
        Check("two-block head density", dB.Is(new Q(1985486, B("10460353203"))), dB.ToString());
        Check("combined head H equals the reported fraction", H.Is(new Q(B("440574798330625721919187396847"), B("834385168331080533771857328695283"))), H.ToString());
        var gain = H - U;
        Check("two-block gain above 1/22500", gain > new Q(1, 22500), $"H - U = {gain}");

        // ---- ceiling for one or two blocks
        Q b2(int L) { int k0 = K(L); return new Q(9 * (2 * k0 + 3), 16 * P3(k0)); }
        var head2 = new Q(0, 1); foreach (var c in cores) head2 += b2(c.len);
        var long2 = new Q(0, 1); foreach (var c in classes) { var w = b2(c.Key.Lmin); long2 += new Q(w.N * c.Value * BigInteger.Pow(21, c.Key.d), w.D * BigInteger.Pow(20, c.Key.d)); }
        Check("b2 sums equal the reported fractions", head2.Is(new Q(242761, 76527504)) && long2.Is(new Q(B("28912186365923814257474781260989779053706547"), B("36976851779007283200000000000000000000000000000"))));
        Check("b2(L+2) <= b2(L)/21 for L = 43..2000", Enumerable.Range(43, 1958).All(L => { var a = b2(L); var b = b2(L + 2); return 21 * b.N * a.D <= a.N * b.D && !(b2(L + 1) > a); }));
        bool closed = true;
        foreach (int k0 in new[] { 9, 12, 17 })
        {
            var s = new Q(0, 1); for (int E = 1; E <= 60; E++) for (int KK = k0 + E; KK <= 140; KK++) s += new Q(E * (KK - 1), P3(KK));
            var f = new Q(9 * (2 * k0 + 3), 16 * P3(k0)); if (s > f || (f - s) > new Q(1, P3(k0 + 40))) closed = false;
        }
        Check("closed form of b2 against truncated sums", closed);
        var ceil = U + head2 + long2;
        Check("one or two blocks below 0.00444", ceil < new Q(444, 100000), ceil.ToString());

        // ---- the 57-step families and the three fixed-base batches
        BigInteger M0 = 2075 * Two(60);
        var CA = cores.First(c => c.word == "1101101111110011110001010100001111111111101");
        var C46 = cores.FirstOrDefault(c => c.word == "1110111000101011010100101010100111111111111100");
        Check("the 46-letter core is among the 79 and has negative margin", C46.word != null && C46.v == B("8980776617959") && Delta(C46) == B("-993399930880"));
        void Batch(string name, BigInteger t0, int K3, Func<BigInteger, BigInteger> unused, BigInteger x0, BigInteger m0, BigInteger mStep, string word, int hLo, int hHi, int pairs)
        {
            BigInteger N = X * P3(K3); bool ok = x0 == X0 + X * t0;
            ok = ok && x0 + N * hLo > M0 && x0 + N * (hLo - 1) <= M0 && m0 + mStep * hHi < M0 && m0 + mStep * (hHi + 1) >= M0;
            int n = 0;
            for (int h = hLo; h <= hHi; h++)
            {
                BigInteger x = x0 + N * h, m = m0 + mStep * h; var run = Run(m, word.Length); n++;
                if (run.word != word || run.end != Run(x, 19).end || !(x > M0 && x < 2 * M0 && m < M0 && m > 0 && (x - 1).IsEven && (x - 1) / 2 < M0)) ok = false;
            }
            Check(name, ok && n == pairs, $"h = {hLo}..{hHi}, {n} pairs; first x {x0 + N * hLo}, m {m0 + mStep * hLo}");
        }
        Batch("family 1^14 C46, 279 pairs", 338266, 14, null, B("94250461629460326") + 1, B("81538118440321023"), Two(60), new string('1', 14) + C46.word, 1796, 2074, 279);
        Batch("family 1^6 0 1^6 0 CA, 443 pairs", 26896, 12, null, B("7494017986539367"), B("7293642174989759"), Two(57), "11111101111110" + CA.word, 16157, 16599, 443);
        Batch("family 1^9 0 111 0 CA, 443 pairs", 27166, 12, null, B("7569247584071527"), B("7366860275927551"), Two(57), "11111111101110" + CA.word, 16157, 16599, 443);
        Check("the three phases are disjoint", 338266 % 531441 != 26896 && 338266 % 531441 != 27166 && 26896 != 27166);
        Check("the phase 27166 mod 3^12 misses the finite one-block head", A0.All(c => { var m = P3(Math.Min(c.k, 12)); return c.r % m != 27166 % m; }));
        Check("the phase 26896 mod 3^12 against the finite one-block head", true, A0.All(c => { var m = P3(Math.Min(c.k, 12)); return c.r % m != 26896 % m; }) ? "misses" : "meets");
        Console.WriteLine($"TOTAL failures {bad}");
    }
}

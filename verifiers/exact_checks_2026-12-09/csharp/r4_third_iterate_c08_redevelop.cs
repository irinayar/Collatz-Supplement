// Published copy: absolute paths of the author's machine were replaced by relative ones (place the named input in the working directory).
// R4: redevelopment of the third-iterate C08 rule (sector n = 26 mod 32), the 56-case table,
// the exact marginal, the fixed-horizon family and the scoped two-core recurrence audit.
// Independent C# implementation; the surviving ChatGPT Python/CSV (2026-11-27) are used only as a comparison.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

readonly struct Q
{
    public readonly BigInteger N, D;
    public Q(BigInteger n, BigInteger d)
    {
        if (d.Sign < 0) { n = -n; d = -d; }
        var g = BigInteger.GreatestCommonDivisor(BigInteger.Abs(n), d);
        if (g.IsZero) g = 1;
        N = n / g; D = d / g;
    }
    public static Q operator +(Q a, Q b) => new Q(a.N * b.D + b.N * a.D, a.D * b.D);
    public static Q operator -(Q a, Q b) => new Q(a.N * b.D - b.N * a.D, a.D * b.D);
    public static Q operator *(Q a, Q b) => new Q(a.N * b.N, a.D * b.D);
    public static Q operator /(Q a, Q b) => new Q(a.N * b.D, a.D * b.N);
    public static bool operator ==(Q a, Q b) => a.N == b.N && a.D == b.D;
    public static bool operator !=(Q a, Q b) => !(a == b);
    public static bool operator <(Q a, Q b) => a.N * b.D < b.N * a.D;
    public static bool operator >(Q a, Q b) => a.N * b.D > b.N * a.D;
    public override bool Equals(object? o) => o is Q q && q == this;
    public override int GetHashCode() => N.GetHashCode() ^ D.GetHashCode();
    public override string ToString() => N + "/" + D;
    public double Dbl() => (double)(N * 1000000000000000000L / D) / 1e18;
    public static Q F(BigInteger a, BigInteger b) => new Q(a, b);
}

static class P
{
    static int fails = 0;
    static void Chk(bool c, string msg) { if (!c) { fails++; Console.WriteLine("  FAIL: " + msg); } }
    static void Cmp(string name, Q mine, Q reg)
    {
        bool ok = mine == reg;
        if (!ok) fails++;
        Console.WriteLine($"  {(ok ? "MATCH   " : "MISMATCH")} {name}: mine {mine}  registered {reg}");
    }
    static void CmpI(string name, long mine, long reg)
    {
        bool ok = mine == reg;
        if (!ok) fails++;
        Console.WriteLine($"  {(ok ? "MATCH   " : "MISMATCH")} {name}: mine {mine}  registered {reg}");
    }

    static readonly ulong[] Pow3 = MakePow3();
    static ulong[] MakePow3() { var a = new ulong[41]; a[0] = 1; for (int i = 1; i < 41; i++) a[i] = a[i - 1] * 3; return a; }

    static BigInteger Tb(BigInteger y) => y.IsEven ? y >> 1 : (3 * y + 1) >> 1;
    static int V2(BigInteger a) { int s = 0; while (a.IsEven) { a >>= 1; s++; } return s; }
    static int V2u(ulong a) { int s = 0; while ((a & 1) == 0) { a >>= 1; s++; } return s; }

    // symbolic affine propagation: state = a + b*v, v >= 0; null if some parity is not constant or not the word's letter
    static (BigInteger, BigInteger)? Aff(BigInteger a, BigInteger b, string w)
    {
        foreach (char c in w)
        {
            int bit = c - '0';
            if (a.Sign <= 0 || (int)(a % 2) != bit || !b.IsEven) return null;
            if (bit == 1) { a = (3 * a + 1) / 2; b = 3 * b / 2; } else { a /= 2; b /= 2; }
        }
        return (a, b);
    }
    // T^L(m) = (3^b m + U)/2^L
    static (int, BigInteger) Num(string w)
    {
        BigInteger u = 0; int b = 0;
        for (int i = 0; i < w.Length; i++) if (w[i] == '1') { u = 3 * u + BigInteger.Pow(2, i); b++; }
        return (b, u);
    }
    static string Word(BigInteger x, int len, out BigInteger end)
    {
        var sb = new StringBuilder();
        for (int i = 0; i < len; i++) { sb.Append(x.IsEven ? '0' : '1'); x = Tb(x); }
        end = x; return sb.ToString();
    }
    static BigInteger Inv(BigInteger a, BigInteger mod)
    {
        // extended Euclid
        BigInteger g = mod, x0 = 0, x1 = 1, aa = ((a % mod) + mod) % mod;
        BigInteger r0 = mod, r1 = aa;
        BigInteger s0 = 0, s1 = 1;
        while (!r1.IsZero) { var qq = r0 / r1; (r0, r1) = (r1, r0 - qq * r1); (s0, s1) = (s1, s0 - qq * s1); }
        if (r0 != 1) throw new Exception("not invertible");
        return ((s0 % mod) + mod) % mod;
    }
    static BigInteger Mod(BigInteger a, BigInteger m) => ((a % m) + m) % m;

    // ------------------------------------------------------------------ old binary rules in sector x = 27 mod 32
    static readonly (string name, long a, long p)[] Fin = { ("C71", 411, 512), ("C72", 155, 2048), ("C73", 1787, 2048), ("C82", 539, 1024) };
    static bool FiniteRule(ulong x) { foreach (var f in Fin) if ((long)(x % (ulong)f.p) == f.a) return true; return false; }

    struct Dsc { public int first; public bool firstOk, anyOk, eventual; public ulong end, end16; public string word; }
    static Dsc Desc(ulong x0)
    {
        var d = new Dsc(); ulong y = x0; int o = 0; var sb = new StringBuilder();
        for (int i = 1; i <= 16; i++)
        {
            if ((y & 1) == 1) { sb.Append('1'); y = (3 * y + 1) / 2; o++; } else { sb.Append('0'); y /= 2; }
            bool cross = Pow3[o] < (1UL << i);
            if (cross)
            {
                d.eventual = true;
                if (d.first == 0) { d.first = i; d.firstOk = y < x0; d.end = y; }
                if (y < x0) d.anyOk = true;
            }
        }
        d.word = sb.ToString(); d.end16 = y;
        if (d.first == 0) d.end = y;
        return d;
    }

    static Q Pw2(int e) => Q.F(1, BigInteger.Pow(2, e));

    static void Main(string[] args)
    {
        string baseDir = args.Length > 0 ? args[0] : @".";
        Console.WriteLine("R4 third-iterate C08 redevelopment, program start");

        // ============================================================== 0. the eight table rows of Article V
        Console.WriteLine("\n== 0. Eight certificate rows (Article V table), affine check ==");
        var rows8 = new (string n, long a, long P, long b, long Qq, string wx, string wm)[] {
            ("C71",411,512,391,486,"110111100","1"),("C72",155,2048,111,1458,"11011110100","1"),("C73",1787,2048,1273,1458,"11011011100","1"),
            ("C79",65639,131072,59143,118098,"11101111010011100","1"),("C81",615,1024,519,864,"1110111100","11101"),("C82",539,1024,455,864,"1101111100","11101"),
            ("C121",303,5184,239,4096,"111101","111101111100"),("C130",2247,2592,1775,2048,"11101","11110111100") };
        foreach (var r in rows8)
        {
            var sx = Aff(r.a, r.P, r.wx); var sm = Aff(r.b, r.Qq, r.wm);
            bool ok = sx != null && sm != null && sx.Value == sm.Value && r.b > 0 && r.b < r.a - 1 && r.Qq <= r.P;
            Chk(ok, r.n); if (!ok) Console.WriteLine($"   debug {r.n}: x-side {(sx==null?"null":sx.Value.ToString())} m-side {(sm==null?"null":sm.Value.ToString())}");
            Console.WriteLine($"  {r.n}: x={r.a} mod {r.P} (mod 32 = {r.a % 32}), endpoints equal {ok}");
        }

        // ============================================================== 1. old binary union in sector x = 27 mod 32
        Console.WriteLine("\n== 1. Old pure binary union in sector n = 26 mod 32 (x = 27 mod 32), classes mod 2^16 ==");
        int nA = 0, nA2 = 0, nC = 0, nFin = 0, nUnionA = 0, nUnionA2 = 0, nUnionC = 0, exceptions = 0, anyOnly = 0;
        var oldStatus = new bool[2048];
        for (int r = 0; r < 2048; r++)
        {
            ulong x0 = 27UL + 32UL * (ulong)r;
            var d = Desc(x0);
            bool fin = FiniteRule(x0);
            if (d.firstOk) nA++;
            if (d.anyOk) nA2++;
            if (d.eventual) nC++;
            if (fin) nFin++;
            if (d.eventual && !d.firstOk) exceptions++;
            if (d.anyOk && !d.firstOk) anyOnly++;
            if (d.firstOk || fin) nUnionA++;
            if (d.anyOk || fin) nUnionA2++;
            if (d.eventual || fin) nUnionC++;
            oldStatus[r] = d.firstOk || fin;
        }
        Console.WriteLine($"  classes: 2048. descent by first crossing (A) {nA}; any crossing step (A') {nA2}; eventual (C) {nC}; C71/72/73/82 {nFin}");
        Console.WriteLine($"  union with finite rules: A {nUnionA}, A' {nUnionA2}, C {nUnionC};  classes with a crossing whose first crossing does NOT descend at the least member: {exceptions}");
        CmpI("old binary hits out of 2048 (1699)", nUnionA, 1699);
        Q oldBin = Q.F(nUnionA, 2048);
        Cmp("old binary fraction 1699/2048", oldBin, Q.F(1699, 2048));

        // ============================================================== 2. the rule, theorem check by simulation
        Console.WriteLine("\n== 2. Third-iterate rule: identity, words, rank and pre-descent, by actual trajectories ==");
        long cnt = 0, hit = 0, badRank = 0, badId = 0, badWord = 0, badPre = 0, maxS = 0;
        int Tmax = 1 << 20;
        for (long t = 0; t < Tmax; t++)
        {
            BigInteger x = 27 + 128 * (BigInteger)t;
            BigInteger W = 2 + 9 * (BigInteger)t; int s = V2(W); BigInteger u = W >> s; int q = 4 + s;
            bool cond = (int)(u % 4) == (s % 2 == 0 ? 1 : 3);
            cnt++;
            if (!cond) continue;
            hit++; if (s > maxS) maxS = s;
            BigInteger m = 15 + 72 * (BigInteger)t;
            if (!(m < x - 1 && m > 0)) badRank++;
            if (t < 200000)
            {
                // trajectories
                BigInteger y = x; bool pre = true;
                var wx = new StringBuilder();
                for (int i = 1; i <= q + 5; i++) { wx.Append(y.IsEven ? '0' : '1'); y = Tb(y); if (y <= x) pre = false; }
                BigInteger z = m; var wm = new StringBuilder();
                for (int i = 1; i <= q + 1; i++) { wm.Append(z.IsEven ? '0' : '1'); z = Tb(z); }
                BigInteger target = (BigInteger.Pow(3, q) * u - 1) / 4;
                if (!(y == z && z == target)) badId++;
                if (wx.ToString() != "110" + new string('1', q) + "00" || wm.ToString() != new string('1', q - 1) + "01") badWord++;
                if (!pre) badPre++;
            }
        }
        Console.WriteLine($"  t in [0,2^20): condition holds for {hit} of {cnt} (fraction {(double)hit / cnt:F6}); max valuation s seen {maxS}");
        Console.WriteLine($"  violations: m not in (0,x-1): {badRank}; identity T^(q+5)(x)=T^(q+1)(m)=(3^q u-1)/4: {badId}; words: {badWord}; pre-descent (some T^i(x)<=x, i<=q+5): {badPre}  (identity/word/pre-descent tested for t<200000)");
        Chk(badRank == 0 && badId == 0 && badWord == 0 && badPre == 0, "rule violations");
        // whole cylinders: affine
        Console.WriteLine("  Cylinders t = a_s mod 2^(s+2): symbolic identity on the whole cylinder (affine words 110 1^q 00 and 1^(q-1) 01):");
        var inv9 = new Dictionary<int, BigInteger>();
        var aS = new BigInteger[70];
        for (int s = 0; s < 70; s++)
        {
            BigInteger p = BigInteger.Pow(2, s + 2); int eps = s % 2 == 0 ? 1 : 3;
            aS[s] = Mod((BigInteger.Pow(2, s) * eps - 2) * Inv(9, p), p);
            int q = 4 + s;
            BigInteger x0 = 27 + 128 * aS[s], xs = 128 * p; // x = x0 + xs*k
            BigInteger m0 = 15 + 72 * aS[s], ms = 72 * p;
            var sx = Aff(x0, xs, "110" + new string('1', q) + "00");
            var sm = Aff(m0, ms, new string('1', q - 1) + "01");
            bool ok = sx != null && sm != null && sx.Value == sm.Value;
            // and the defining property: 2+9t = 2^s u with u = (-1)^s mod 4 for k=0..3
            for (int k = 0; k < 4; k++)
            {
                BigInteger tt = aS[s] + p * k; BigInteger W = 2 + 9 * tt; int ss = V2(W);
                ok &= ss == s && (int)((W >> s) % 4) == eps;
            }
            Chk(ok, "cylinder s=" + s);
            if (s < 8 || s == 69) Console.WriteLine($"   s={s}: a_s = {aS[s]} mod {p}  ok={ok}");
        }
        Console.WriteLine($"   (all s=0..69 checked; s=0: t=3 mod 4 = C71 cylinder x=411 mod 512: {27 + 128 * (int)aS[0]}; s=1: t=4 mod 8 = C82 cylinder x=539 mod 1024: {27 + 128 * (int)aS[1]})");

        // ============================================================== 3. the 56-case finite table
        Console.WriteLine("\n== 3. The 56-case table (s = 2,3,4), classes x mod 2^16 ==");
        var csv = new StringBuilder("s,k,k_modulus,t_mod_512,x_mod_65536,word16,endpoint16,coefficient_num,first_crossing_j,T_j_at_least_member,status\n");
        // original CSV for comparison
        var orig = new Dictionary<(int, int), (long x0, string ep, string first, string marg)>();
        string origPath = baseDir + @"ex_combined\results\finite_marginal_cases.csv";
        if (File.Exists(origPath))
        {
            foreach (var line in File.ReadAllLines(origPath).Skip(1))
            {
                var f = line.Split(',');
                orig[(int.Parse(f[0]), int.Parse(f[3]))] = (long.Parse(f[7]), f[10], f[12], f[13]);
            }
        }
        int[] retained = new int[5]; int cells = 0; int origMismatch = 0;
        for (int s = 2; s <= 4; s++)
        {
            int p = 1 << (s + 2); long K = 1L << (7 - s);
            for (int k = 0; k < K; k++)
            {
                long t = (long)aS[s] + p * k; ulong x0 = 27UL + 128UL * (ulong)t;
                Chk(x0 < 65536, "x0 range");
                var d = Desc(x0); bool fin = FiniteRule(x0);
                bool old = d.firstOk || fin; cells++;
                // coefficient numerators at first crossing
                int o = 0; { ulong y = x0; for (int i = 1; i <= d.first; i++) { if ((y & 1) == 1) { y = (3 * y + 1) / 2; o++; } else y /= 2; } }
                string status = old ? (fin ? "covered by finite rule" : "covered by descent") : "retained";
                if (!old) { retained[s]++; Chk(!d.eventual, "retained cell has a coefficient crossing"); }
                if (d.eventual && !d.firstOk) Chk(false, "exception cell");
                csv.AppendLine($"{s},{k},{K},{t % 512},{x0},{d.word},{d.end16},3^{o}/2^{d.first},{(d.first == 0 ? "" : d.first.ToString())},{(d.first == 0 ? "" : d.end.ToString())},{status}");
                if (orig.TryGetValue((s, k), out var og))
                {
                    bool same = og.x0 == (long)x0 && og.ep == d.end16.ToString() && (og.marg == "True") == !old && (og.first == "" ? 0 : int.Parse(og.first)) == d.first;
                    if (!same) origMismatch++;
                }
            }
            Console.WriteLine($"  s={s}: {K} cells, retained {retained[s]}");
        }
        File.WriteAllText(baseDir + "R4_56_case_table.csv", csv.ToString());
        CmpI("cells", cells, 56);
        CmpI("retained s=2", retained[2], 15); CmpI("retained s=3", retained[3], 11); CmpI("retained s=4", retained[4], 7);
        Console.WriteLine($"  comparison with the surviving ChatGPT CSV (x0, endpoint, first crossing, retained flag, all 56 rows): {(File.Exists(origPath) ? (origMismatch == 0 ? "MATCH, 0 differences" : "MISMATCH, " + origMismatch + " rows differ") : "csv not found")}");
        // print the table
        Console.WriteLine("  s  k  t mod 512  x mod 2^16  first-crossing j / T^j(x0) / status");
        foreach (var line in csv.ToString().Split('\n').Skip(1).Where(l => l.Length > 0))
        {
            var f = line.Split(',');
            Console.WriteLine($"  {f[0]} {f[1],2} {f[3],5} {f[4],7}  {f[8],2} {f[9],7}  {f[10]}");
        }
        // lifts: retained cells, no lift descends through 16 (coefficients at least 1 along all 16 steps); check actual lifts
        long liftBad = 0;
        for (int s = 2; s <= 4; s++)
        {
            int p = 1 << (s + 2); long K = 1L << (7 - s);
            for (int k = 0; k < K; k++)
            {
                BigInteger t = aS[s] + p * k; BigInteger x0 = 27 + 128 * t;
                var d = Desc((ulong)x0);
                for (int v = 0; v < 6; v++)
                {
                    BigInteger x = x0 + 65536 * (v == 5 ? BigInteger.Pow(10, 25) : v);
                    BigInteger y = x; bool desc = false;
                    for (int i = 1; i <= 16; i++) { y = Tb(y); if (y < x) desc = true; }
                    bool predicted = d.firstOk;
                    if (desc != predicted) liftBad++;
                }
            }
        }
        Console.WriteLine($"  actual lifts v=0..4 and 10^25 for all 56 cells: disagreements between 'descends within 16 steps' and the affine prediction: {liftBad}");
        Chk(liftBad == 0, "lift disagreement");

        // ============================================================== 4. exact marginal by valuation
        Console.WriteLine("\n== 4. Exact marginal of the rule inside the sector, by valuation s ==");
        Q total = Q.F(0, 1); Q totalAll = Q.F(0, 1);
        for (int s = 0; s <= 60; s++)
        {
            BigInteger mod = BigInteger.Pow(2, s + 9);
            BigInteger xs = (27 + 128 * aS[s % 70]) % mod;
            int notOld = 0, nCls;
            if (s + 9 <= 16)
            {
                nCls = 1 << (7 - s);
                for (int r = 0; r < nCls; r++)
                {
                    ulong x0 = (ulong)xs + (ulong)mod * (ulong)r;
                    int idx = (int)((x0 - 27) / 32);
                    if (!oldStatus[idx]) notOld++;
                }
            }
            else
            {
                nCls = 1;
                ulong x0 = (ulong)(xs % 65536);
                int idx = (int)((x0 - 27) / 32);
                if (!oldStatus[idx]) notOld = 1;
            }
            Q w = Pw2(s + 4) * Q.F(notOld, nCls);
            total += w; totalAll += Pw2(s + 4);
            if (s <= 8) Console.WriteLine($"  s={s}: weight of cylinder 2^-{s + 4} = {Pw2(s + 4)}; not covered by old rules: {notOld}/{nCls}; marginal {w} (= {w * Q.F(2048, 1)}/2048)");
            else if (s == 60) Console.WriteLine($"  s=9..60: every cylinder is wholly outside the old rules (checked individually)");
            if (s >= 5 && notOld != nCls) Console.WriteLine($"  !! s={s}: part of the cylinder is covered by an old rule");
            Chk(s < 5 || notOld == nCls, "tail cylinder s=" + s + " meets an old rule");
        }
        Q tail60 = Pw2(64);
        Q margin = total + tail60;
        Cmp("whole rule density in sector, s=0..60 plus tail 2^-64 (1/8)", totalAll + tail60, Q.F(1, 8));
        Cmp("marginal binary fraction 41/2048", margin, Q.F(41, 2048));
        Cmp("new binary fraction 435/512", oldBin + margin, Q.F(435, 512));
        Console.WriteLine("  decomposition (15+11+7+8)/2048: s=2 15, s=3 11, s=4 7, s>=5 8 (4+2+2 for s=5,6,>=7)");

        // ============================================================== 5. binary censuses 2^17 and 2^20
        Console.WriteLine("\n== 5. Binary censuses of the whole sector at x mod 2^17 and 2^20 ==");
        foreach (int J in new[] { 17, 20 })
        {
            long N = 1L << (J - 5), oldHits = 0, definite = 0, tails = 0, newDef = 0, yesHits = 0, tailOld = 0;
            for (long r = 0; r < N; r++)
            {
                ulong x = 27UL + 32UL * (ulong)r;
                var d = Desc(x); bool old = d.firstOk || FiniteRule(x);
                bool yes = false, tail = false;
                if (x % 128 == 27)
                {
                    ulong W = (9 * x + 13) / 8; int q = V2u(W);
                    if (q >= J - 4) tail = true;
                    else { ulong u = W >> q; yes = (u % 4) == (q % 2 == 0 ? 1UL : 3UL); }
                }
                if (old) oldHits++;
                if (old || yes) definite++;
                if (yes && !old) newDef++;
                if (tail) { tails++; if (old) tailOld++; }
                if (yes) yesHits++;
            }
            Q pOld = Q.F(oldHits, N), pNew = Q.F(2 * definite + tails, 2 * N);
            Console.WriteLine($"  2^{J}: sector cells {N}, old hits {oldHits}, new definite union hits {definite}, tail cells {tails} (of which covered by old rules: {tailOld}), exact new fraction {pNew}");
            Chk(tailOld == 0, "tail cell covered by old rule");
            if (J == 17) { CmpI("2^17 old hits", oldHits, 3398); CmpI("2^17 new definite", definite, 3479); CmpI("2^17 tail cells", tails, 2); CmpI("2^17 sector cells", N, 4096); }
            if (J == 20) { CmpI("2^20 old hits", oldHits, 27184); CmpI("2^20 new definite", definite, 27839); CmpI("2^20 tail cells", tails, 2); CmpI("2^20 sector cells", N, 32768); }
            Cmp($"2^{J} new binary fraction", pNew, Q.F(435, 512));
            Cmp($"2^{J} old binary fraction", pOld, Q.F(1699, 2048));
            Cmp($"2^{J} rule density in sector (definite yes + half of tails)", Q.F(2 * yesHits + tails, 2 * N), Q.F(1, 8));
        }

        // ============================================================== 6. ternary mask (C44 behind 1101)
        Console.WriteLine("\n== 6. Ternary channels: C44 catalogue behind 1101 (x = 11 mod 16, tau=(x-11)/16) ==");
        string jpath = baseDir + @"ex_combined\inputs\coverage_j4_L24.json";
        byte[] raw = File.ReadAllBytes(jpath);
        string sha = Convert.ToHexString(SHA256.HashData(raw)).ToLower();
        Console.WriteLine($"  catalogue sha256 {sha}");
        Chk(sha == "fc130dc5704ec420afce95dbaa7edd420a662c4ccb4ee265f5d104dd37473e88", "catalogue hash");
        using var doc = JsonDocument.Parse(raw);
        var certs = doc.RootElement.GetProperty("certificates");
        int M3 = 531441; // 3^12
        var mask = new byte[M3]; int maxD = 0; int nrows = 0; int rowFail = 0; int overlap = 0; int c1mod = 0; int maxEll = 0;
        foreach (var c in certs.EnumerateArray())
        {
            nrows++;
            int ell = c.GetProperty("ell").GetInt32(), b = c.GetProperty("b").GetInt32(), d = c.GetProperty("d").GetInt32();
            long res = c.GetProperty("residue").GetInt64(); BigInteger U = BigInteger.Parse(c.GetProperty("U").ToString());
            string v = c.GetProperty("v").GetString()!;
            long q3 = 1; for (int i = 0; i < d; i++) q3 *= 3;
            for (long k = res; k < M3; k += q3) { if (mask[k] != 0) overlap++; mask[k] = 1; }
            // row check: tau = res + 3^d h ; x = 11 + 16 tau ; y = T^4(x) = 20 + 27 tau ; m = (2^ell y - U)/3^b has word v and T^ell(m) = y
            BigInteger xc = 11 + 16 * (BigInteger)res, xsl = 16 * (BigInteger)q3;
            BigInteger yc = 20 + 27 * (BigInteger)res, ysl = 27 * (BigInteger)q3;
            var fx = Aff(xc, xsl, "1101");
            bool ok = fx != null && fx.Value == (yc, ysl);
            var nb = Num(v);
            ok &= nb.Item1 == b && nb.Item2 == U && v.Length == ell && ell <= 24;
            BigInteger num0 = BigInteger.Pow(2, ell) * yc - U, num1 = BigInteger.Pow(2, ell) * ysl;
            BigInteger b3 = BigInteger.Pow(3, b);
            ok &= (num0 % b3).IsZero && (num1 % b3).IsZero;
            if (ok)
            {
                BigInteger A = num0 / b3, B = num1 / b3;
                var fm = Aff(A, B, v);
                ok &= fm != null && fm.Value == (yc, ysl) && A > 0 && A < xc && B <= xsl;
            }
            if (!ok) rowFail++;
            if (ell > maxEll) maxEll = ell;
            if (d > maxD) maxD = d;
            long cm = res % (long)Math.Pow(3, Math.Min(6, d));
            if (cm == 1) c1mod++;
        }
        int ones = 0; for (int i = 0; i < M3; i++) ones += mask[i];
        Console.WriteLine($"  rows {nrows}, row-validity failures {rowFail}, overlapping cells {overlap}, max target length {maxEll}");
        Console.WriteLine($"  largest modulus exponent d among rows: {maxD} (mask grid 3^12 requires d <= 12)"); Chk(maxD <= 12, "d>12");
        CmpI("catalogue rows", nrows, 3170);
        CmpI("mask residues on 3^12 grid", ones, 268710);
        Chk(rowFail == 0 && overlap == 0, "catalogue rows");
        Q ternary = Q.F(ones, M3);
        Cmp("ternary fraction 89570/177147", ternary, Q.F(89570, 177147));
        // ancestors
        int ancBad = 0;
        for (int tau = 0; tau < M3; tau++)
        {
            long n = (10 + 16L * tau) % M3;
            if ((n % 3 == 1 || n % 9 == 3 || n % 81 == 9) && mask[tau] == 0) ancBad++;
        }
        Console.WriteLine($"  ancestor residues (n=1 mod 3, 3 mod 9, 9 mod 81) not inside the mask: {ancBad}");
        Chk(ancBad == 0, "ancestors");
        int hit1 = 0; for (int j = 0; j < M3 / 729; j++) hit1 += mask[1 + 729 * j];
        Console.WriteLine($"  rows with c = 1 mod 3^min(d,6): {c1mod}; mask hits with tau = 1 mod 729: {hit1}");
        Chk(c1mod == 0 && hit1 == 0, "tau=1 mod 729 cylinder");

        // sector fractions
        Console.WriteLine("\n== 7. Combination, CRT, global figures ==");
        Q oldSec = Q.F(1, 1) - (Q.F(1, 1) - oldBin) * (Q.F(1, 1) - ternary);
        Q newBin = oldBin + margin;
        Q newSec = Q.F(1, 1) - (Q.F(1, 1) - newBin) * (Q.F(1, 1) - ternary);
        Cmp("old sector-26 fraction", oldSec, Q.F(332232683, 362797056));
        Cmp("new sector-26 fraction", newSec, Q.F(83955835, 90699264));
        Cmp("sector-26 marginal = 41/2048 * (1-89570/177147)", margin * (Q.F(1, 1) - ternary), Q.F(3590657, 362797056));
        Cmp("sector gain equals new minus old", newSec - oldSec, Q.F(3590657, 362797056));
        Q f6 = Q.F(1005762583, 1088391168), f14 = Q.F(38075, 41472), f30 = Q.F(34729, 41472);
        Q oldR = (f6 + f14 + oldSec + f30) / Q.F(4, 1);
        Cmp("old combined density in R = mean of the four sectors", oldR, Q.F(489141101, 544195584));
        Q gainR = (newSec - oldSec) / Q.F(4, 1);
        Cmp("marginal in R", gainR, Q.F(3590657, 1451188224));
        Q newR = oldR + gainR;
        Cmp("enlarged scheme density in R", newR, Q.F(3923900779, 4353564672));
        Cmp("residual density", Q.F(1, 1) - newR, Q.F(429663893, 4353564672));
        Console.WriteLine($"  decimals: old {oldR.Dbl() * 100:F7}%  marginal {gainR.Dbl() * 100:F7}%  new {newR.Dbl() * 100:F7}%  (registered 89.8833279%, 0.2474288%, 90.1307566%; 0.9013075662425809 / 0.0024742875807680204)");
        Console.WriteLine($"  new = {newR.Dbl():F16}, marginal = {gainR.Dbl():F19}");
        // arithmetic on the other three sectors (inherited values: arithmetic of their registered make-up only)
        Q s30 = Q.F(1, 1) - (Q.F(1, 1) - Q.F(1435, 2048)) * (Q.F(1, 1) - Q.F(37, 81));
        Cmp("sector 30 arithmetic from 1435/2048 and 37/81", s30, Q.F(34729, 41472));
        Q s14 = Q.F(1, 1) - (Q.F(1, 1) - Q.F(433, 512)) * (Q.F(1, 1) - Q.F(37, 81)) + Q.F(79, 512) * Q.F(1, 81);
        Cmp("sector 14 arithmetic from 433/512, 37/81 and C121", s14, Q.F(38075, 41472));
        Console.WriteLine("  (sectors 6, 14, 30 as such were not recomputed: REPORTED from the baseline audit; only n = 26 mod 32 changes by the rule, proved above: the rule's domain is x = 27 mod 128)");

        // the domain of the rule lies only in sector 26
        Console.WriteLine("\n== 7b. Which other registered binary rules can meet the sector x = 27 mod 32 ==");
        foreach (var r in rows8) Console.WriteLine($"  {r.n}: a mod 32 = {r.a % 32} -> {(r.a % 32 == 27 ? "in sector" : "other sector")}");
        Console.WriteLine($"  C74: n = 838 mod 16384: 838 mod 32 = {838 % 32} (sector 6). Fourth-iterate rule: x = 7 mod 32. Same-source C08 in sector: n+2 = 28 mod 32, v2 = 2, odd part 3 mod 4 != 1: never applies.");
        { // same-source never applies in the sector, direct test
            int appl = 0;
            for (long n = 26; n < 26 + 32L * 100000; n += 32)
            {
                BigInteger w = n + 2; int k = V2(w); BigInteger u = w >> k;
                if ((int)(u % 4) == (k % 2 == 0 ? 1 : 3)) appl++;
            }
            Console.WriteLine($"  same-source C08 applications for 100000 values n = 26 mod 32: {appl}");
            Chk(appl == 0, "same source applies");
        }

        // ============================================================== 7c. optional: sectors 14 and 30 (binary part), to test the inherited values
        Console.WriteLine("\n== 7c. Optional check of the inherited sectors 14 and 30 (descent through 16 + same-source C08), census mod 2^20 ==");
        foreach (int c in new[] { 14, 30 })
        {
            int J = 20; long N = 1L << (J - 5), defin = 0, tails = 0, tailDesc = 0, uncovNotB47 = 0;
            for (long r = 0; r < N; r++)
            {
                ulong x = (ulong)(c + 1) + 32UL * (ulong)r;
                var d = Desc(x); bool old = d.firstOk;
                ulong W = x + 1; int k = V2u(W); bool yes = false, tail = false;
                if (k >= J - 1) tail = true; else { ulong u = W >> k; yes = (u % 4) == (k % 2 == 0 ? 1UL : 3UL); }
                if (old || yes) defin++;
                if (tail) { tails++; if (old) tailDesc++; }
                if (!(old || yes || tail) && x % 64 != 47) uncovNotB47++;
            }
            Q bin = Q.F(2 * defin + tails, 2 * N);
            Console.WriteLine($"  sector {c}: definite hits {defin} of {N}, tail cells {tails} (covered by descent: {tailDesc}), binary fraction {bin}; uncovered cells outside x = 47 mod 64: {uncovNotB47}");
            if (c == 30) { Cmp("sector 30 binary fraction 1435/2048", bin, Q.F(1435, 2048)); }
            if (c == 14) { Cmp("sector 14 binary fraction 433/512 (descent + same-source only)", bin, Q.F(433, 512)); }
        }

        // ============================================================== 8. fixed-horizon family
        Console.WriteLine("\n== 8. The family outside the enlarged scheme for every fixed horizon H >= 16 ==");
        string w0 = "11011111010";
        BigInteger A0 = BigInteger.Pow(2, 12) * BigInteger.Pow(3, 6);
        var base11 = Aff(27, A0, w0);
        Console.WriteLine($"  first eleven inputs {w0} ({w0.Count(c => c == '1')} odd) of x = 27 + {A0} r reach T^11(x) = {base11!.Value.Item1} + {base11.Value.Item2} r; expected 91 + 2*3^14 r = {2 * BigInteger.Pow(3, 14)}");
        Chk(base11.Value.Item1 == 91 && base11.Value.Item2 == 2 * BigInteger.Pow(3, 14), "T^11");
        var (o11, u11) = Num(w0); Console.WriteLine($"  affine: 3^{o11} x + {u11} over 2^11: 3^8*27 + 9221 = {BigInteger.Pow(3, 8) * 27 + 9221}, /2^11 = {(BigInteger.Pow(3, 8) * 27 + 9221) / 2048}");
        Chk(u11 == 9221, "U");
        var imports = rows8;
        int famBad = 0; int Hcount = 0;
        BigInteger[] lifts = { 0, 1, 2, 7, BigInteger.Parse("100000000000000000001") };
        for (int H = 16; H <= 140; H++)
        {
            BigInteger D = BigInteger.Pow(2, H - 12);
            BigInteger rH = Mod(-46 * Inv(BigInteger.Pow(3, 14), D), D);
            Hcount++;
            foreach (var vv in lifts)
            {
                BigInteger r = rH + D * vv; BigInteger n = 26 + A0 * r; BigInteger x = n + 1;
                bool ok = true;
                // word and no descent through H, actual
                string wanted = w0 + new string('1', H - 11);
                BigInteger y = x; var sb = new StringBuilder();
                for (int i = 1; i <= H; i++) { sb.Append(y.IsEven ? '0' : '1'); y = Tb(y); if (y <= x) ok = false; }
                if (sb.ToString() != wanted) ok = false;
                // same-source C08
                { BigInteger w = n + 2; int k = V2(w); if ((int)((w >> k) % 4) == (k % 2 == 0 ? 1 : 3)) ok = false; }
                // third-iterate C08: needs x = 27 mod 128; evaluate its condition directly
                { if (x % 128 == 27) { BigInteger W = (9 * x + 13) / 8; int qq = V2(W); BigInteger u = W >> qq; if ((int)(u % 4) == (qq % 2 == 0 ? 1 : 3)) ok = false; if (qq != 5) ok = false; } else ok = false; }
                // fourth-iterate: x = 7 mod 32
                if (x % 32 == 7) ok = false;
                // eight imports and C74
                foreach (var ir in imports) if (x % ir.P == ir.a) ok = false;
                if (n % 16384 == 838) ok = false;
                // ancestors
                if (n % 3 == 1 || n % 9 == 3 || n % 81 == 9) ok = false;
                // C44: source 11101 needs x = 7 mod 32 (no); source 1101: x = 11 mod 16, tau
                if (x % 16 != 11) ok = false;
                BigInteger tau = (x - 11) / 16;
                if (mask[(int)(tau % M3)] != 0) ok = false;
                if (tau % 729 != 1) ok = false;
                if (!ok) { famBad++; Console.WriteLine($"  FAIL H={H} v={vv}"); }
            }
        }
        Console.WriteLine($"  H = 16..140, five lifts each, actual integers: failures {famBad}");
        Chk(famBad == 0, "family");
        {
            BigInteger D = BigInteger.Pow(2, 4);
            BigInteger rH = Mod(-46 * Inv(BigInteger.Pow(3, 14), D), D);
            Console.WriteLine($"  H=16: r_H = {rH}, n = {26 + A0 * rH} + {A0 * D} v (registered 5971994 + 47775744 v)");
            CmpI("H=16 n0", (long)(26 + A0 * rH), 5971994); CmpI("H=16 step", (long)(A0 * D), 47775744);
            for (int H = 16; H <= 22; H++) { BigInteger DD = BigInteger.Pow(2, H - 12); Console.WriteLine($"   H={H}: D={DD}, r_H={Mod(-46 * Inv(BigInteger.Pow(3, 14), DD), DD)}"); }
        }
        // rank obstruction at T^11
        {
            BigInteger r = 5; BigInteger x = 27 + A0 * r; var (a11, b11) = base11.Value;
            BigInteger T11 = a11 + b11 * r; BigInteger m11 = (T11 - 1) / 2;
            Console.WriteLine($"  rank obstruction: m_11 - x = {m11 - x}; formula 18 + 1796985 r = {18 + 1796985 * r}; 3^14 - 2^12 3^6 = {BigInteger.Pow(3, 14) - A0}");
            Chk(m11 - x == 18 + 1796985 * r, "rank obstruction");
        }
        Console.WriteLine("  Proof of exclusions of the third-iterate rule on x = 27 mod 4096: (9x+13)/8 = 32 mod 4608 -> v2 = 5, odd part 1 mod 4 (needs 3). Checked directly above (qq == 5).");

        // ============================================================== 9. scoped audit of the two-core recurrence
        Console.WriteLine("\n== 9. Scoped audit of the two-core recurrence (Article V, section 'Later unequal-time meetings') ==");
        BigInteger X0 = BigInteger.Parse("35559780199"), X = BigInteger.Pow(2, 19) * BigInteger.Pow(3, 12), Y0 = BigInteger.Parse("8758918402310"), Y = BigInteger.Pow(3, 29);
        string srcW = "1110111111111111101";
        Console.WriteLine($"  X = 2^19 3^12 = {X} (registered 278628139008)");
        CmpI("X", (long)X, 278628139008L);
        var srcAff = Aff(X0, X, srcW);
        Chk(srcAff != null && srcAff.Value == (Y0, Y), "source endpoint");
        var (so, su) = Num(srcW);
        Console.WriteLine($"  source word length {srcW.Length}, odd {so}, offset {su} (registered 19, 17, 167272843); endpoint {srcAff!.Value.Item1} + {srcAff.Value.Item2} t");
        CmpI("source odd count", so, 17); CmpI("source offset", (long)su, 167272843L);
        { int od = 0; bool allgt = true; for (int j = 1; j <= srcW.Length; j++) { od += srcW[j - 1] - '0'; if (!(BigInteger.Pow(3, od) > BigInteger.Pow(2, j))) allgt = false; } Console.WriteLine($"  prefix coefficients 3^odd/2^j all above 1 for j=1..19: {allgt}"); Chk(allgt, "prefix"); }
        var cores = new (string name, string word, BigInteger v0, long k0, BigInteger regMargin, string regU)[] {
            ("C_A","1101101111110011110001010100001111111111101",BigInteger.Parse("1122597077243"),9,BigInteger.Parse("154453147648"),"746434761842911"),
            ("C_B","11010101111000001101010001110111111111111101",BigInteger.Parse("2245194154411"),11,BigInteger.Parse("21484644859904"),"6640147826052047") };
        long recBad = 0; var lengthsReport = new StringBuilder();
        foreach (var core in cores)
        {
            int L = core.word.Length; BigInteger S = BigInteger.Pow(2, L);
            var (cb, cu) = Num(core.word);
            var ca = Aff(core.v0, S, core.word);
            Console.WriteLine($"  core {core.name}: L={L}, odd letters {cb}, offset {cu} (registered {core.regU}); endpoint = source endpoint: {ca != null && ca.Value == (Y0, Y)}");
            Chk(ca != null && ca.Value == (Y0, Y) && cb == 29 && cu.ToString() == core.regU, "core " + core.name);
            BigInteger margin2 = S * (X0 + 1) - (core.v0 + 1) * X;
            Console.WriteLine($"   shifted margin S(X0+1)-(v0+1)X = {margin2} (registered {core.regMargin}) positive: {margin2.Sign > 0}");
            Chk(margin2 == core.regMargin && margin2.Sign > 0, "margin");
            int prevK = 0; Q prevRho = Q.F(0, 1); var lens = new List<int>();
            for (int e = 0; e <= 40; e++)
            {
                int k = 1; while (BigInteger.Pow(2, L + e + k) >= X * BigInteger.Pow(3, k)) k++;
                Q rho = new Q(BigInteger.Pow(2, L + e + k), X * BigInteger.Pow(3, k));
                Chk(rho.N * 3 >= rho.D * 2 && rho.N < rho.D, "2/3 <= rho < 1");
                if (e == 0) CmpI($"{core.name} k_0", k, core.k0);
                else
                {
                    int incr = prevRho < Q.F(3, 4) ? 1 : 2;
                    if (k != prevK + incr) { recBad++; Console.WriteLine($"   recurrence violated at e={e}"); }
                    Q expectRho = prevRho * (incr == 1 ? Q.F(4, 3) : Q.F(8, 9));
                    if (rho != expectRho) { recBad++; Console.WriteLine($"   rho update violated at e={e}"); }
                }
                lens.Add(L + e + k); prevK = k; prevRho = rho;
                if (e <= 8)
                {
                    // residue, digits, offsets, actual trajectories
                    BigInteger mod = BigInteger.Pow(3, k);
                    BigInteger r = Mod((-Inv(BigInteger.Pow(2, e), mod) - core.v0) * Inv(S, mod), mod);
                    BigInteger Qv = (BigInteger.Pow(2, e) * (core.v0 + S * r) + 1) / mod;
                    // digit-by-digit construction
                    BigInteger rr = 0, qq = BigInteger.Pow(2, e) * core.v0 + 1;
                    for (int j = 0; j < k; j++)
                    {
                        BigInteger digit = Mod(-qq * Inv(BigInteger.Pow(2, e) * S, 3), 3);
                        rr += BigInteger.Pow(3, j) * digit; qq = (qq + BigInteger.Pow(2, e) * S * digit) / 3;
                    }
                    if (rr != r || qq != Qv) recBad++;
                    string target = new string('1', k) + new string('0', e) + core.word;
                    var (tb, tU) = Num(target);
                    BigInteger Uform = Pow(3, 29) * (Pow(3, k) - Pow(2, k)) + Pow(2, e + k) * cu;
                    if (tb != 29 + k || tU != Uform) { recBad++; Console.WriteLine("   offset formula violated"); }
                    for (int h = 0; h < 3; h++)
                    {
                        BigInteger t = r + mod * h;
                        BigInteger x = X0 + X * t;
                        string wx = Word(x, 19, out BigInteger ex);
                        BigInteger vt = core.v0 + S * t;
                        BigInteger num = BigInteger.Pow(2, e) * vt + 1;
                        if (!(num % mod).IsZero) { recBad++; continue; }
                        BigInteger u = num / mod; BigInteger m = BigInteger.Pow(2, k) * u - 1;
                        string wm = Word(m, L + e + k, out BigInteger em);
                        bool ok = wx == srcW && ex == Y0 + Y * t && wm == target && em == ex && m > 0 && m < x - 1;
                        // pre-descent of the source for 19 steps
                        BigInteger y2 = x; for (int i = 1; i <= 19; i++) { y2 = Tb(y2); if (y2 <= x) ok = false; }
                        if (!ok) { recBad++; Console.WriteLine($"   FAIL core {core.name} e={e} k={k} h={h}"); }
                    }
                    if (core.name == "C_B" && e == 1) Console.WriteLine($"   C_B e=1: k={k}, t = {r} mod 3^{k}  (registered 88494 mod 3^12)");
                    if (e <= 4) Console.WriteLine($"   {core.name} e={e}: k={k}, target length {L + e + k}, r = {r} mod 3^{k}, r mod 3^11 = {r % 177147}, offset U = {tU}, rho = {rho}");
                    if (e == 3 && core.name == "C_A") Console.WriteLine($"   C_A e=3 residue mod 3^11: {r % 177147} (registered note: old-grid residue 89386 for e = 3 + 118098 j)");
                }
            }
            {   // Euler periodicity: the residue mod 3^11 of r_{e,k_e} equals that of r_{e,11}, which has period ord_{3^11}(2) = 2*3^10 in e
                BigInteger m11 = BigInteger.Pow(3, 11); int perBad = 0;
                for (int e = 3; e <= 40; e++)
                {
                    int k = 1; while (BigInteger.Pow(2, L + e + k) >= X * BigInteger.Pow(3, k)) k++;
                    if (k < 11) continue;
                    BigInteger mk = BigInteger.Pow(3, k);
                    BigInteger rk = Mod((-Inv(BigInteger.Pow(2, e), mk) - core.v0) * Inv(S, mk), mk);
                    BigInteger r11 = Mod((-Inv(BigInteger.Pow(2, e), m11) - core.v0) * Inv(S, m11), m11);
                    if (rk % m11 != r11) perBad++;
                    BigInteger r11p = Mod((-Inv(BigInteger.Pow(2, e + 118098), m11) - core.v0) * Inv(S, m11), m11);
                    if (r11p != r11) perBad++;
                }
                Console.WriteLine($"   {core.name}: refinement/periodicity violations (e=3..40, period 118098 = 2*3^10): {perBad}"); Chk(perBad == 0, "periodicity");
            }
            Console.WriteLine($"   {core.name} first target lengths e=0..4: {string.Join(", ", lens.Take(5))}");
            lengthsReport.AppendLine(core.name + ": " + string.Join(",", lens.Take(5)));
        }
        Chk(recBad == 0, "core recurrences");
        Console.WriteLine($"  recurrence/actual-trajectory violations: {recBad}");
        Q bound = Q.F(3, 2) * (Q.F(1, 19683) + Q.F(1, 177147));
        Cmp("two-core upper density bound (3/2)(3^-9+3^-11)", bound, Q.F(5, 59049));

        Console.WriteLine($"\nTOTAL failures (internal checks, MISMATCH included): {fails}");
    }
    static BigInteger Pow(int a, int e) => BigInteger.Pow(a, e);
}

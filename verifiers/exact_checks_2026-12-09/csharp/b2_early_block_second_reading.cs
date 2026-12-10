using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using B = System.Numerics.BigInteger;

class P
{
    static B O(B x) => x.IsEven ? x / 2 : 3 * x + 1;              // ordinary map
    static B OIt(B x, int j) { for (int i = 0; i < j; i++) x = O(x); return x; }
    static B Sh(B x) => x.IsEven ? x / 2 : (3 * x + 1) / 2;       // shortcut map
    static int V2(B x) { int v = 0; while (x.IsEven && x != 0) { x /= 2; v++; } return v; }
    static B OddPart(B x) { while (x.IsEven) x /= 2; return x; }
    static int fails = 0;
    static void C(bool ok, string w) { if (!ok) { fails++; if (fails < 60) Console.WriteLine("  FAIL " + w); } }
    static void H(string s) => Console.WriteLine("== " + s);
    // symbolic ordinary trace of A k + c while the parity is parameter free
    static (B A, B c) Sym(B A, B c, int j, out string w)
    {
        w = "";
        for (int i = 0; i < j; i++)
        {
            if (!A.IsEven) { w += "?"; return (-1, -1); }
            if (c.IsEven) { A /= 2; c /= 2; w += "e"; } else { A *= 3; c = 3 * c + 1; w += "o"; }
        }
        return (A, c);
    }

    static void Main()
    {
        H("five-step table, lemma, eight-step");
        var t = new (int r, int A5, int c5, int a, int v, int oA, int oc, int eA, int ec, int c8)[] {
            (7,216,52,3,2,54,13,22,6,40), (15,216,106,3,1,108,53,76,38,80),
            (27,36,31,2,0,36,31,4,4,142), (31,216,214,3,1,108,107,76,76,161) };
        foreach (var f in t)
        {
            var s = Sym(32, f.r, 5, out var w);
            C(s.A == f.A5 && s.c == f.c5, "T5 " + f.r);
            C(w.Count(ch => ch == 'o') == f.a, "a " + f.r);
            C(V2(f.c5) == f.v && f.v < f.a, "v " + f.r);
            var s8 = Sym(32, f.r, 8, out var w8);
            Console.WriteLine($"  r={f.r}: word5={w} T5={s.A}k+{s.c} word8={w8} T8={s8.A}k+{s8.c}");
            C(s8.A == 162 && s8.c == f.c8, "T8 " + f.r);
            for (int k = 0; k < 3000; k++)
            {
                B n = 32 * k + f.r, y = OIt(n, 5);
                C(y == (B)f.A5 * k + f.c5, "num T5");
                C(V2(y) == f.v && OddPart(y) == (B)f.oA * k + f.oc, "odd part");
                C(OddPart(y) - n == (B)f.eA * k + f.ec && OddPart(y) > n && y > n, "excess");
                C(OIt(n, 8) == 162 * (B)k + f.c8, "num T8");
            }
        }
        long cnt = 0;
        for (int a = 1; a <= 12; a++) for (int v = 0; v < a; v++) for (int b = 1; b < 40; b += 2)
        {
            B c = ((B)1 << v) * b, A = B.Pow(6, a), q = ((B)1 << (a - v)) * B.Pow(3, a);
            for (int k = 0; k < 3000; k++)
            {
                B y = A * k + c; cnt++;
                C(V2(y) == v && (y >> v) == q * k + b, "lemma");
            }
        }
        Console.WriteLine($"  lemma cases {cnt}");
        Console.WriteLine($"  odd part of T5 for n=7,15,27,31: {OddPart(OIt(7,5))},{OddPart(OIt(15,5))},{OddPart(OIt(27,5))},{OddPart(OIt(31,5))}");

        H("branch counts");
        C(OIt(63, 8) == 323, "63"); C((16 * 323 - 65) == 81 * 63, "formula"); C((16 * 323 - 63) % 81 != 0, "bad");
        Console.WriteLine($"  16*323-63={16 * 323 - 63}");
        for (long u = 161; u < 200000; u += 162)
            if ((u & 1) == 1)
            {
                long k = (u - 161) / 162;
                C((16 * u - 65) % 81 == 0 && (16 * u - 65) / 81 == 32 * k + 31 && 162 * k + 161 == u, "inv");
            }
        var rng = new Random(20261202);
        int viol = 0;
        for (int trial = 0; trial < 3000; trial++)
        {
            long A = rng.Next(1, 40), c = rng.Next(0, 100), X = rng.Next(0, 3000);
            var F = new HashSet<long>(); int n = rng.Next(1, 8); while (F.Count < n) F.Add(rng.Next(1, 400));
            long got = 0;
            for (long k = 0; k <= X; k++)
            {
                long x = A * k + c; if (x < 1) continue;
                while (true) { if (F.Contains(x)) { got++; break; } if ((x & 1) != 0) break; x >>= 1; }
            }
            long top = A * X + c;
            long bound = top >= 1 ? F.Count * (1 + (long)B.Log(top, 2)) : 0;
            if (top >= 1) { int fl = 0; long q = top; while (q > 1) { q >>= 1; fl++; } bound = F.Count * (1 + fl); }
            if (got > bound) viol++;
        }
        Console.WriteLine($"  logbound random violations {viol} of 3000");
        viol = 0;
        for (int trial = 0; trial < 200; trial++)
        {
            var F = new HashSet<long>(); int n = rng.Next(1, 30); while (F.Count < n) F.Add(161 + 162L * (2 * rng.Next(0, 500)));
            long got = 0; for (long k = 0; k <= 200000; k++) if (F.Contains(162 * k + 161)) got++;
            if (got > F.Count) viol++;
        }
        Console.WriteLine($"  atmostF random violations {viol} of 200");

        H("21-step branch");
        {
            string word = ""; B A = 73728, c = 4223;
            for (int i = 0; i <= 21; i++)
            {
                Console.WriteLine($"  {i}: {A}u+{c}");
                if (i == 21) break;
                C(A.IsEven, "coef even " + i);
                if (c.IsEven) { A /= 2; c /= 2; word += "e"; } else { A *= 3; c = 3 * c + 1; word += "o"; }
                if (i + 1 <= 20) C(A > 73728 && c > 4223, "exceeds " + (i + 1));
            }
            Console.WriteLine($"  word={word} odd positions={string.Join(",", Enumerable.Range(0, word.Length).Where(i => word[i] == 'o'))} odd={word.Count(x => x == 'o')} even={word.Count(x => x == 'e')}");
            Console.WriteLine($"  diff {73728 - A}u+{4223 - c}");
            for (int u = 0; u < 200000; u++)
            {
                B z = 73728L * u + 4223, x = z; int first = -1;
                for (int i = 1; i <= 21; i++) { x = O(x); if (first < 0 && x < z) first = i; }
                C(first == 21 && x == 59049 * (B)u + 3383, "p21 u=" + u);
                B z2 = 36864L * u + 24959, y = z2; int f2 = -1;
                for (int i = 1; i <= 19; i++) { y = O(y); if (f2 < 0 && y < z2) f2 = i; }
                C(y == 19683 * (B)u + 13327 && z2 - y == 17181 * (B)u + 11632 && f2 == 19, "p19 u=" + u);
            }
            var s = Sym(36864, 24959, 19, out var w19); Console.WriteLine($"  19-step: {s.A}u+{s.c} word={w19}");
            var s14 = Sym(73728, 4223, 14, out _); Console.WriteLine($"  14-step: {s14.A}u+{s14.c}; T21(4223)={OIt(4223, 21)}");
            Console.WriteLine($"  19683 mod 32={19683 % 32}, 13121 mod 32={13121 % 32}");
        }

        H("doubling block 2<=M<=400, M<=n<=20000");
        for (long M = 2; M <= 400; M++) for (long n = M; n <= 20000; n++)
        {
            long x = n, prev = n; while (x >= M) { prev = x; x = (x & 1) == 0 ? x / 2 : 3 * x + 1; }
            C((prev & 1) == 0 && prev >= M && prev < 2 * M, "dbl");
        }
        H("fixed depth, even q<=40");
        for (int q = 2; q <= 40; q += 2)
        {
            B n = ((B)1 << q) - 1, x = n; C(n % 3 == 0, "mult3");
            for (int i = 1; i <= 2 * q; i++) { x = O(x); C(x > n, "above"); }
        }

        H("corrected identities");
        {
            var s = Sym(32, 31, 10, out var w); Console.WriteLine($"  1: {s.A}k+{s.c} {w}");
            B x = 31; Console.Write("    path of 31:"); for (int i = 0; i <= 10; i++) { Console.Write(" " + x); x = O(x); } Console.WriteLine();
            for (int k = 0; k < 5000; k++) C(OIt(32 * k + 31, 10) == 243 * k + 242, "id1");
            var s9 = Sym(32, 27, 9, out _); Console.WriteLine($"    27: step9 {s9.A}k+{s9.c}; T10(27)={OIt(27, 10)}");
            s = Sym(256, 39, 13, out w); Console.WriteLine($"  3: {s.A}k+{s.c} {w}");
            for (int k = 0; k < 5000; k++) C(OIt(256 * k + 39, 13) == 243 * k + 38, "id3");
            s = Sym(16, 11, 7, out w); Console.WriteLine($"  4: {s.A}k+{s.c} {w}; T5(151)={OIt(151, 5)} T6(151)={OIt(151, 6)}");
            s = Sym(72, 11, 5, out w); Console.WriteLine($"  5: even h {s.A}t+{s.c} {w}");
            s = Sym(72, 47, 4, out w); Console.WriteLine($"     odd h step4 {s.A}t+{s.c}");
            s = Sym(72, 47, 5, out w); Console.WriteLine($"     step5 {s.A}t+{s.c} {w}");
            Console.WriteLine($"  6: v2(9*3-1)={V2(26)}");
            for (int a = 2; a <= 200; a += 2) C(V2(B.Pow(3, a) - 1) == 2 + V2(a), "lte");
            Console.WriteLine($"  7: {36864L * 207 + 12287}");
            x = 9; Console.Write("  8: path of 9:"); for (int i = 0; i <= 10; i++) { Console.Write(" " + x); x = O(x); } Console.WriteLine();
            // even n = 1 mod 3: the odd predecessor (n-1)/3 is smaller than n
            C(O(3) == 10, "even n counterexample to unrestricted wording");
        }

        H("withdrawn ledger");
        {
            B M = 2075 * B.Pow(2, 60);
            var rows = "1196156061029603737600,199359343504933956267,132906229003289304178,33226031141402164044,1961289837722151190,122513182166454596007,2560617353719989920,1579455005792930302,22861874840938860".Split(',').Select(B.Parse).ToArray();
            B sum = 0; foreach (var r in rows) sum += r;
            B shown = B.Parse("1690285597027179930368");
            Console.WriteLine($"  M={M} M/2={M / 2} sum={sum} shown-sum={shown - sum}");
            foreach (var v in new[] { shown, sum, B.Parse("1535172914460704991250"), B.Parse("1535197113078815957334"), B.Parse("1625177959445942271802"), B.Parse("1654712677002228783841") })
            {
                B pct = (v * 100 * B.Pow(10, 9)) / M;
                Console.WriteLine($"  {v} -> {pct / B.Pow(10, 9)}.{(pct % B.Pow(10, 9)).ToString().PadLeft(9, '0')}%");
            }
        }

        H("odd classes descending (fixed itinerary)");
        var desc = new Dictionary<int, Dictionary<int, int>>();
        for (int q = 3; q <= 12; q++)
        {
            int m = 1 << q; var d = new Dictionary<int, int>();
            for (int r = 1; r < m; r += 2)
            {
                long A = m, c = r; int j = 0;
                while ((A & 1) == 0)
                {
                    if ((c & 1) == 0) { A /= 2; c /= 2; } else { A *= 3; c = 3 * c + 1; }
                    j++;
                    // A k + c < m k + r for all k>=0 (r=1: all k>=1)
                    bool ok = r == 1 ? (A < m && c - 1 < m - A) : (A <= m && c < r);
                    if (ok) { d[r] = j; break; }
                }
            }
            desc[q] = d;
            var hist = d.Values.GroupBy(v => v).OrderBy(g => g.Key).Select(g => g.Key + ":" + g.Count());
            int strict = m / 2 + d.Count - (d.ContainsKey(1) ? 1 : 0);
            Console.WriteLine($"  mod {m}: descending odd {d.Count}/{m / 2} [{string.Join(" ", hist)}]; all-members count without class 1: {strict}/{m} = {100.0 * strict / m:F4}%; open odd {m / 2 - d.Count}");
        }
        Console.WriteLine("  open mod 256: " + string.Join(",", Enumerable.Range(0, 128).Select(i => 2 * i + 1).Where(r => !desc[8].ContainsKey(r))));
        Console.WriteLine("  open mod 128: " + string.Join(",", Enumerable.Range(0, 64).Select(i => 2 * i + 1).Where(r => !desc[7].ContainsKey(r))));

        H("early experiments");
        {
            int within100 = 0, within200 = 0, maxsteps = 0; long arg = 0, end = 0, peak = 0;
            for (long n = 4096; n < 8192; n++)
            {
                long x = n, pk = n; int j = 0; while (x >= 4096) { x = (x & 1) == 0 ? x / 2 : 3 * x + 1; pk = Math.Max(pk, x); j++; }
                if (j <= 100) within100++; if (j <= 200) within200++;
                if (j > maxsteps) { maxsteps = j; arg = n; end = x; peak = pk; }
            }
            Console.WriteLine($"  within100={within100} within200={within200} max={maxsteps} at {arg} end {end} peak {peak}");
            B n0 = B.Pow(2, 51) - 1, y = n0; int s = 0; do { y = O(y); s++; } while (y >= n0);
            Console.WriteLine($"  2^51-1 first below itself at ordinary step {s}");
        }

        H("lift census modulus 9*2^16");
        {
            var open128 = Enumerable.Range(0, 64).Select(i => 2 * i + 1).Where(r => !desc[7].ContainsKey(r)).ToList();
            int[] res9 = { 0, 1, 3, 6, 7 };
            var hist = new SortedDictionary<int, int>(); int total = 0; long M = 9L << 16;
            foreach (var r in open128) foreach (var s9 in res9)
            {
                long r0 = -1; for (long x = r; x < 1152; x += 128) if (x % 9 == s9) { r0 = x; break; }
                for (int l = 0; l < 512; l++)
                {
                    long n = r0 + 1152L * l;
                    long A = M, c = n; int j = 0, found = 0;
                    while ((A & 1) == 0)
                    {
                        if ((c & 1) == 0) { A /= 2; c /= 2; } else { A *= 3; c = 3 * c + 1; }
                        j++;
                        if (A < M && c < n) { found = j; break; }
                    }
                    total++; hist[found] = hist.GetValueOrDefault(found) + 1;
                }
            }
            Console.WriteLine($"  open odd mod 128: {open128.Count}; classes mod 1152: {open128.Count * 5}; lifts {total}; first strict descent step (0 = none while parity fixed): {string.Join(" ", hist.Select(kv => kv.Key + ":" + kv.Value))}");
        }

        H("fixed branch on Z3, words of length <=12");
        {
            long words = 0, intfix = 0;
            for (int k = 1; k <= 12; k++) for (int mask = 1; mask < (1 << k); mask++)
            {
                int a = 0; long Aw = 0; for (int i = 0; i < k; i++) if ((mask >> i & 1) == 1) { Aw = 3 * Aw + (1L << i); a++; }
                long Aw2 = 0; int idx = 0; for (int i = 0; i < k; i++) if ((mask >> i & 1) == 1) { Aw2 += (long)B.Pow(3, a - 1 - idx) * (1L << i); idx++; }
                C(Aw == Aw2, "Aw");
                long p3 = (long)B.Pow(3, a); long D = (1L << k) - p3; C(D % 3 != 0, "unit"); words++;
                int found = 0; long cls = -1;
                for (long r = 0; r < (1L << k); r++) if ((p3 * r + Aw) % (1L << k) == 0) { found++; cls = r; }
                long x = cls == 0 ? (1L << k) : cls, y = x; bool follows = true;
                for (int i = 0; i < k; i++) { if (((y & 1) != 0) != ((mask >> i & 1) == 1)) follows = false; y = (y & 1) == 0 ? y / 2 : (3 * y + 1) / 2; }
                C(found == 1 && follows && y == (p3 * x + Aw) / (1L << k), "class of w");
                if (Aw % D == 0)
                {
                    long z = Aw / D, u = z; bool ok = true; intfix++;
                    for (int i = 0; i < k; i++) { bool odd = (u & 1) != 0; if (odd != ((mask >> i & 1) == 1)) ok = false; u = odd ? (3 * u + 1) / 2 : u / 2; }
                    C(ok && u == z, "integer fixed point follows w");
                }
            }
            Console.WriteLine($"  words {words}; integer fixed points {intfix}, all follow their word");
            Console.WriteLine($"  -5 -> {Sh(-5)} -> {Sh(Sh(-5))} -> {Sh(Sh(Sh(-5)))}");
        }

        H("orbit barriers: inverse words l<=14, y<=300");
        {
            long valid = 0, validWith0 = 0, congr = 0, mism = 0;
            for (int l = 0; l <= 14; l++) for (int mask = 0; mask < (1 << l); mask++)
            {
                int b = 0; long Av = 0, p3 = 1;
                for (int i = 0; i < l; i++) { if ((mask >> i & 1) == 1) { Av = 2 * Av + p3; p3 *= 3; b++; } else Av *= 2; }
                for (long y = 1; y <= 300; y++)
                {
                    long m = y; bool ok = true;
                    for (int i = 0; i < l; i++) { if ((mask >> i & 1) == 1) { if (m % 3 != 2) { ok = false; break; } m = (2 * m - 1) / 3; } else m *= 2; }
                    bool cg = (((1L << l) * y - Av) % p3) == 0;
                    if (cg) congr++;
                    if (cg != ok) mism++;
                    if (ok)
                    {
                        if (l >= 1) valid++; validWith0++;
                        C(m == ((1L << l) * y - Av) / p3 && m >= 1, "closed form");
                        long u = m; for (int i = 0; i < l; i++) u = (u & 1) == 0 ? u / 2 : (3 * u + 1) / 2; C(u == y, "forward");
                    }
                }
            }
            Console.WriteLine($"  valid pairs 1<=l<=14: {valid}; with l=0 too: {validWith0}; congruence pairs (l>=0) {congr}; congruence-vs-validity mismatches {mism}");
            for (long x = 1; x <= 3000; x++) for (long y = 1; y <= 9000; y++)
            {
                if (y % 3 == 2) { long m = (2 * y - 1) / 3; C((m >= x) == (2 * y >= 3 * x + 1) && (m & 1) == 1 && (3 * m + 1) / 2 == y, "row2"); }
                if (y % 4 == 1) { long t2 = (3 * y + 1) / 4; C((t2 >= x) == (3 * y + 1 >= 4 * x), "row3"); long s1 = (3 * y + 1) / 2; C((s1 & 1) == 0 && s1 / 2 == t2, "row3b"); }
                if (y % 2 == 0) C((y / 2 >= x) == (y >= 2 * x), "row1");
            }
        }
        H("basin minimum h<200000");
        for (long h = 0; h < 200000; h++)
        {
            long c = 31 + 36 * h, m = 27 + 32 * h;
            C(8 * c - 5 == 9 * m && m < c && c % 12 == 7, "bm");
            long a1 = 41 + 48 * h, a2 = 62 + 72 * h;
            C((m & 1) == 1 && (3 * m + 1) / 2 == a1 && (a1 & 1) == 1 && (3 * a1 + 1) / 2 == a2 && (a2 & 1) == 0 && a2 / 2 == c, "bm path");
            C((8 * (7 + 36 * h) - 5) % 9 != 0 && (8 * (19 + 36 * h) - 5) % 9 != 0, "bm nonint");
        }
        Console.WriteLine($"TOTAL FAILS {fails}");
    }
}

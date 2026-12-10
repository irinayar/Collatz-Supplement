// Combined union of successor rules for x = n+1, n mod 32 in {6,14,26,30}. Args: coverage_j4_L24.json coverage_j5_L24.json
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text.Json;

class P
{
    static int bad = 0; static bool ThirdOn = false;
    static void Check(string name, bool ok, string info = "") { if (!ok) bad++; Console.WriteLine($"{(ok ? "ok  " : "FAIL")} {name} {info}"); }
    static BigInteger T(BigInteger x) => x.IsEven ? x / 2 : (3 * x + 1) / 2;
    static BigInteger Tk(BigInteger x, int k) { for (int i = 0; i < k; i++) x = T(x); return x; }
    const int J = 17, M3 = 531441;
    struct Q { public BigInteger N, D; public Q(BigInteger n, BigInteger d) { var g = BigInteger.GreatestCommonDivisor(n, d); N = n / g; D = d / g; }
        public static Q operator +(Q a, Q b) => new Q(a.N * b.D + b.N * a.D, a.D * b.D); public static Q operator -(Q a, Q b) => new Q(a.N * b.D - b.N * a.D, a.D * b.D);
        public static Q operator *(Q a, Q b) => new Q(a.N * b.N, a.D * b.D); public override string ToString() => $"{N}/{D}"; public double V => (double)N / (double)D; }

    static readonly int[] Classes = { 6, 14, 26, 30 };
    // eight further certificates: x = a + P t, partner b + Q t, words w (source) and target length
    static readonly (string id, long a, long P, long b, long Q, string w, string v)[] Eight = {
        ("C71", 411, 512, 391, 486, "110111100", "1"), ("C72", 155, 2048, 111, 1458, "11011110100", "1"),
        ("C73", 1787, 2048, 1273, 1458, "11011011100", "1"), ("C79", 65639, 131072, 59143, 118098, "11101111010011100", "1"),
        ("C81", 615, 1024, 519, 864, "1110111100", "11101"), ("C82", 539, 1024, 455, 864, "1101111100", "11101"),
        ("C121", 303, 5184, 239, 4096, "111101", "111101111100"), ("C130", 2247, 2592, 1775, 2048, "11101", "11110111100") };

    class Row { public int d; public int residue; public int ell, b; public long U; public string v = ""; }

    static List<Row> Load(string path, long r, long step, int j)
    {
        using var doc = JsonDocument.Parse(File.ReadAllText(path));
        var rows = doc.RootElement.GetProperty("certificates").EnumerateArray().Select(e => new Row { d = e.GetProperty("d").GetInt32(), residue = e.GetProperty("residue").GetInt32(), ell = e.GetProperty("ell").GetInt32(), b = e.GetProperty("b").GetInt32(), U = e.GetProperty("U").GetInt64(), v = e.GetProperty("v").GetString()! }).ToList();
        int fails = 0;
        foreach (var w in rows)
            foreach (int h in new[] { 0, 5 })
            {
                BigInteger t = w.residue + (BigInteger)h * BigInteger.Pow(3, w.d), x = r + step * t, y = Tk(x, j);
                BigInteger num = BigInteger.Pow(2, w.ell) * y - w.U, p3 = BigInteger.Pow(3, w.b);
                BigInteger m = num / p3, z = m; bool word = true;
                for (int i = 0; i < w.ell; i++) { if ((z.IsEven ? '0' : '1') != w.v[i]) word = false; z = T(z); }
                if (num % p3 != 0 || !word || z != y || !(m > 0 && m < x)) fails++;
            }
        Check($"catalogue rows verified ({Path.GetFileName(path)})", fails == 0, $"{rows.Count} rows, failures {fails}");
        return rows;
    }

    static void Main(string[] args)
    {
        var c4 = Load(args[0], 11, 16, 4); var c5 = Load(args[1], 7, 32, 5);
        // eight certificates on several parameters
        int ef = 0;
        foreach (var e in Eight) for (int t = 0; t < 40; t++)
        {
            BigInteger x = e.a + (BigInteger)e.P * t, m = e.b + (BigInteger)e.Q * t, a = x, b = m; bool ok = true;
            for (int i = 0; i < e.w.Length; i++) { if ((a.IsEven ? '0' : '1') != e.w[i]) ok = false; a = T(a); }
            for (int i = 0; i < e.v.Length; i++) { if ((b.IsEven ? '0' : '1') != e.v[i]) ok = false; b = T(b); }
            if (!ok || a != b || !(m > 0 && m < x - 1)) { ef++; if (t == 0) Console.WriteLine($"     bad {e.id}: word {ok}, meet {a == b}, m<n {m < x - 1}, x={e.a} m={e.b}"); }
        }
        Check("eight further certificates", ef == 0, $"failures {ef}");

        // direct descent: first coefficient crossing within K steps, for residues of x modulo 2^16
        int[] cross = new int[1 << 16]; int exc = 0;
        for (long r = 0; r < (1 << 16); r++)
        {
            long x = r == 0 ? 1L << 16 : r, y = x; int a = 0;
            for (int j = 1; j <= 16; j++) { if ((y & 1) == 1) { a++; y = (3 * y + 1) / 2; } else y /= 2; if (Math.Pow(3, a) < Math.Pow(2, j)) { cross[r] = j; long cls = r % (1L << j), least = cls < 2 ? cls + (1L << j) : cls; if (Tk(least, j) > least - 1) exc++; break; } }
        }
        Check("every crossing class descends to at most n", exc == 0, $"exceptions {exc}");

        // ternary sets as subsets of n mod 3^12
        bool[] Tern(int c, bool c130, bool c44)
        {
            var s = new bool[M3];
            long inv32 = (long)BigInteger.ModPow(32, 354293, M3), inv16 = (long)BigInteger.ModPow(16, 354293, M3);
            for (int n = 0; n < M3; n++)
            {
                bool v = n % 3 == 1 || n % 9 == 3 || n % 81 == 9;
                if (c130 && c == 6 && (n + 1) % 81 == 2247 % 81) v = true;
                s[n] = v;
            }
            if (c44 && (c == 6 || c == 26))
            {
                var rows = c == 6 ? c5 : c4; long r = c == 6 ? 7 : 11, inv = c == 6 ? inv32 : inv16;
                var sets = rows.GroupBy(w => w.d).ToDictionary(g => g.Key, g => new HashSet<long>(g.Select(w => (long)w.residue)));
                for (int n = 0; n < M3; n++)
                {
                    if (s[n]) continue;
                    long t = (((n + 1 - r) % M3 + M3) % M3) * inv % M3, p = 1;
                    for (int d = 0; d <= 12; d++) { if (sets.TryGetValue(d, out var h) && h.Contains(t % p)) { s[n] = true; break; } p *= 3; }
                }
            }
            return s;
        }
        Check("inverses of 32 and 16 modulo 3^12", (long)BigInteger.ModPow(32, 354293, M3) * 32 % M3 == 1 && (long)BigInteger.ModPow(16, 354293, M3) * 16 % M3 == 1);

        // one class: binary rules over n = c + 32 r (r mod 2^12), tails added exactly
        Q Class(int c, Func<long, bool> binary, bool c08, bool later, bool c121, bool[] tern, out int tailClash)
        {
            const int R = 1 << (J - 5); tailClash = 0;
            int cov = 0, covM = 0;      // covM: not covered by pure binary rules but in the binary part of the mixed rule
            int laterTail = 0, c08Tail = 0;
            for (int r = 0; r < R; r++)
            {
                long n = c + 32L * r, x = n + 1; bool b = binary(x);
                bool tailL = false, tail08 = false;
                if (c08) { long u = n + 2; int k = 0; while (u % 2 == 0 && k < J) { u /= 2; k++; } if (k >= J - 1) tail08 = true; else if (u % 4 == (k % 2 == 0 ? 1 : 3)) b = true; }
                if (later && c == 6) { long z = (27 * x + 19) / 16, w = z + 1; int q = 0; while (w % 2 == 0 && q < 12) { w /= 2; q++; } if (q >= 12) tailL = true; else { long p = 1; for (int i = 0; i < q; i++) p = p * 3 % 4; if (p * (w % 4) % 4 == 1) b = true; } }
                if (ThirdOn && c == 26 && x % 128 == 27) { long w3 = 2 + 9 * ((x - 27) / 128); int s3 = 0; while (w3 % 2 == 0 && s3 < 9) { w3 /= 2; s3++; } if (s3 >= 9) tailL = true; else if (w3 % 4 == (s3 % 2 == 0 ? 1 : 3)) b = true; }
                if (tailL) { laterTail++; if (b) tailClash++; }
                if (tail08) { c08Tail++; if (b) tailClash++; }
                if (b) cov++; else if (c121 && c == 14 && x % 64 == 303 % 64) covM++;
            }
            // tails: later rule covers half of the tail residues; the long initial-run rule covers the cylinders of lengths k >= J-1
            Q bin = new Q(cov, R) + new Q(laterTail, 2 * R);
            if (c08Tail > 0) bin += new Q(1, BigInteger.One << (J - 5));
            Q a = new Q(tern.Count(v => v), M3);
            Q uncovered = (new Q(1, 1) - bin) * (new Q(1, 1) - a);
            if (covM > 0)
            {
                int tm = 0; for (int n = 0; n < M3; n++) if (!tern[n] && (n + 1) % 81 == 303 % 81) tm++;
                uncovered -= new Q(covM, R) * new Q(tm, M3);
            }
            return new Q(1, 1) - uncovered;
        }
        Func<long, long, long, bool> In = (x, a, m) => x % m == a % m;
        Func<long, bool> Desc(int K) => x => { int j = cross[x % (1 << 16)]; return j > 0 && j <= K; };
        Func<long, bool> c74 = x => (x - 1) % 16384 == 838;
        Func<long, bool> six = x => Eight.Take(6).Any(e => x % e.P == e.a);
        Q Mean(Q[] q) { var s = new Q(0, 1); foreach (var v in q) s += v; return s * new Q(1, 4); }
        Q[] All(Func<long, bool> bin, bool c08, bool later, bool c121, bool c130, bool c44) => Classes.Select(c => { var q = Class(c, bin, c08, later, c121, Tern(c, c130, c44), out int clash); if (clash != 0) { bad++; Console.WriteLine($"FAIL a binary rule meets a tail in class {c}: {clash}"); } return q; }).ToArray();

        var current = All(x => Desc(14)(x) || c74(x), true, false, false, true, false);
        for (int i = 0; i < 4; i++) Console.WriteLine($"     current class {Classes[i]}: {current[i]}"); Check("the union now in the article is reproduced", Mean(current).N == 46675 && Mean(current).D == 55296, Mean(current).ToString());

        var atlas8 = All(x => (x - 1) % 128 == 6 || (x - 1) % 128 == 58 || (x - 1) % 256 == 38 || c74(x) || six(x), true, false, true, true, false);
        Check("the eight-import union 932099/1327104 is reproduced", Mean(atlas8).N == 932099 && Mean(atlas8).D == 1327104, Mean(atlas8).ToString());

        var k1 = Class(6, x => { long t = (x - 7) / 32; return t % 8 == 0 || t % 8 == 4 || t % 8 == 1 || t % 8 == 6 || c74(x); }, false, false, false, Tern(6, true, false), out _);
        var k2 = Class(6, x => Desc(16)(x) || c74(x), false, false, false, Tern(6, true, false), out _);
        var k3 = Class(6, x => Desc(16)(x) || c74(x), false, false, false, Tern(6, true, true), out _);
        Check("three partial figures for n = 6 mod 32", k1.N == 10169 && k1.D == 13824 && k2.N == 74473 && k2.D == 82944 && k3.N == 246218887 && k3.D == 272097792, $"{k1} {k2} {k3}");

        var full = All(x => Desc(16)(x) || c74(x) || six(x), true, true, true, true, true);
        for (int i = 0; i < 4; i++) Console.WriteLine($"     n = {Classes[i]} mod 32: {full[i]} = {full[i].V:F6}");
        var combined = Mean(full); Console.WriteLine($"     COMBINED over the four classes: {combined} = {combined.V:F8}"); ThirdOn = true; var full3 = All(x => Desc(16)(x) || c74(x) || six(x), true, true, true, true, true); var c3 = Mean(full3); Console.WriteLine($"     WITH THIRD-STEP RULE: {c3} = {c3.V:F10}; class 26: {full3[2]}"); var gain = c3 - combined; Check("enlarged union and increment", c3.N == BigInteger.Parse("3923900779") && c3.D == BigInteger.Parse("4353564672") && gain.N == 3590657 && gain.D == 1451188224, $"gain {gain}");

        // the progression behind the fixed-horizon obstruction
        var t5 = new HashSet<long>(); foreach (var w in c5) t5.Add(w.residue * 100L + w.d);
        Check("residue 0 of the 11101 parameter is outside every row", c5.All(w => w.residue % (long)BigInteger.Pow(3, w.d) != 0));
        bool ob = true;
        for (int H = 6; H <= 80; H++)
        {
            BigInteger d = BigInteger.One << (H - 5), A = BigInteger.Pow(3, 15), inv = 1;
            for (int i = 0; i < 9; i++) inv = ((inv * (2 - A * inv)) % d + d) % d;
            BigInteger s = ((-7 * inv) % d + d) % d;
            foreach (int l in new[] { 0, 3 })
            {
                BigInteger t = BigInteger.Pow(3, 12) * (s + d * l), x = 7 + 32 * t, y = x;
                for (int i = 0; i < H; i++) { char bit = y.IsEven ? '0' : '1'; if (bit != (i == 3 ? '0' : '1')) ob = false; y = T(y); if (y <= x) ob = false; }
                if (t.IsEven || t % BigInteger.Pow(3, 12) != 0) ob = false;
            }
        }
        Check("obstruction progressions for H = 6..80", ob);
        bool d29 = true;
        foreach (var h in new BigInteger[] { 0, 1, 12345, BigInteger.Pow(10, 30) })
        {
            BigInteger x = 731262823 + BigInteger.Pow(3, 12) * (BigInteger.One << 29) * h, y = x; var w = "";
            for (int i = 0; i < 29; i++) { w += y.IsEven ? '0' : '1'; y = T(y); }
            if (w != "11101111111111110110010000000" || y != 527698921 + BigInteger.Pow(3, 30) * h || !(y < x - 1)) d29 = false;
        }
        Check("29-step descent subprogression", d29);
        Console.WriteLine($"TOTAL failures {bad}");
    }
}

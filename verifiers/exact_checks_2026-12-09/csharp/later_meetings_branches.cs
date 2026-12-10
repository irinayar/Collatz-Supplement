// Later meetings on successor classes: third-iterate rule, the endpoint-19 inverse search, and the two recurrence cores.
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

    static void Main()
    {
        // ---- C08 at the third iterate, x = 27 + 128 t
        int hold = 0, fail = 0;
        for (int t = 0; t <= 4000; t++)
        {
            BigInteger x = 27 + 128 * (BigInteger)t, m = 15 + 72 * (BigInteger)t, w = 2 + 9 * (BigInteger)t; int s = 0; while (w.IsEven) { w /= 2; s++; }
            int q = 4 + s; if ((int)((w % 4 + 4) % 4) != (s % 2 == 0 ? 1 : 3)) continue;
            var a = Run(x, q + 5); var b = Run(m, q + 1); BigInteger y = x; bool above = true; for (int i = 1; i <= q + 5; i++) { y = T(y); if (y <= x) above = false; }
            if (a.end == b.end && a.word == "110" + new string('1', q) + "00" && b.word == new string('1', q - 1) + "01" && m < x - 1 && above) hold++; else fail++;
        }
        Check("meeting after the third step on x = 27 mod 128", fail == 0 && hold > 1900, $"holds {hold} of 4001 parameters, failures {fail}");

        // ---- bounded inverse search at endpoint 19 on x = X0 + X h
        var source = Run(X0, 19);
        Check("source word and endpoint", source.word == "1110111111111111101" && source.end == Y0 && Run(X0 + X, 19).end == Y0 + P3(29));
        var found = new List<(BigInteger r, BigInteger P, BigInteger v, BigInteger S, string word)>(); long nodes = 0; int shifted = 0;
        var stack = new Stack<(BigInteger r, BigInteger P, BigInteger v, BigInteger S, string word, int ev)>();
        stack.Push((0, 1, Y0, P3(29), "", 0));
        while (stack.Count > 0)
        {
            var n = stack.Pop(); nodes++;
            BigInteger bx = X0 + X * n.r, sx = X * n.P;
            if (n.word.Length > 0 && n.S < sx)
            {
                if (n.v > 0 && n.v < bx - 1) { found.Add((n.r, n.P, n.v, n.S, n.word)); continue; }
                shifted++;
            }
            if (n.v % 3 == 0 && n.S % 3 == 0) continue;
            if (n.word.Length >= 56) continue;
            if (n.ev < 16) stack.Push((n.r, n.P, 2 * n.v, 2 * n.S, "0" + n.word, n.ev + 1));
            if (n.S % 3 == 0) { if (n.v % 3 == 2) stack.Push((n.r, n.P, (2 * n.v - 1) / 3, 2 * n.S / 3, "1" + n.word, n.ev)); }
            else for (int k = 0; k < 3; k++)
                if ((n.v + n.S * k) % 3 == 2) { stack.Push((n.r + n.P * k, 3 * n.P, (2 * (n.v + n.S * k) - 1) / 3, 2 * n.S, "1" + n.word, n.ev)); break; }
        }
        int rowFail = 0;
        foreach (var f in found) for (int j = 0; j < 3; j++)
        {
            BigInteger h = f.r + f.P * j, x = X0 + X * h, m = f.v + f.S * j; var run = Run(m, f.word.Length);
            if (run.word != f.word || run.end != Run(x, 19).end || !(m > 0 && m < x - 1)) rowFail++;
        }
        var disjoint = new List<(BigInteger r, BigInteger P, BigInteger v, BigInteger S, string word)>();
        foreach (var f in found.OrderBy(f => f.P)) if (!disjoint.Any(g => f.r % g.P == g.r % g.P)) disjoint.Add(f);
        var grid = new bool[177147]; foreach (var f in disjoint) for (BigInteger k = f.r % f.P; k < 177147; k += f.P) grid[(int)k] = true;
        int cells = grid.Count(g => g);
        Check("endpoint-19 search: 46 records, 42 disjoint, 74 of 3^11 cells", found.Count == 46 && disjoint.Count == 42 && cells == 74 && rowFail == 0, $"records {found.Count}, disjoint {disjoint.Count}, cells {cells}, replay failures {rowFail}, nodes {nodes}, shifted thresholds {shifted}");
        Console.WriteLine($"     lengths in disjoint table: {string.Join(" ", disjoint.GroupBy(f => f.word.Length).OrderBy(g => g.Key).Select(g => $"{g.Key}:{g.Count()}"))}; largest period {disjoint.Max(f => f.P)}");

        // two displayed members: ell = 1 + 8 h, parent n = 731262822 + 34828517376 ell
        bool ex = true;
        foreach (var (ell0, ellStep, n0, nStep, m0, mStep, len, inc) in new (BigInteger, BigInteger, BigInteger, BigInteger, BigInteger, BigInteger, int, int)[] {
            (69601, 157464, 2424100369149798, 5484237660094464, 1990646320572415, 4503599627370496, 52, 38),
            (973425, 1417176, 33902950257995622, 49358138940850176, 24747337306480639, 36028797018963968, 55, 40) })
            for (int h = 0; h < 3; h++)
            {
                BigInteger n = n0 + nStep * h, m = m0 + mStep * h;
                if (n != 731262822 + 34828517376 * (ell0 + ellStep * h) || Run(n + 1, 19).end != Run(m, len).end || !(m < n) || mStep != Two(len) || nStep != Two(19) * P3(inc - 17)) ex = false;
            }
        Check("the two displayed families", ex);

        // ---- recurrence cores
        var cores = new[] {
            ("A", "1101101111110011110001010100001111111111101", BigInteger.Parse("1122597077243"), BigInteger.Parse("746434761842911"), BigInteger.Parse("154453147648"), 9, 3),
            ("B", "11010101111000001101010001110111111111111101", BigInteger.Parse("2245194154411"), BigInteger.Parse("6640147826052047"), BigInteger.Parse("21484644859904"), 11, 1) };
        foreach (var (name, C, v0, U, margin, k0, e57) in cores)
        {
            int L = C.Length; BigInteger S = Two(L); bool ok = C.Count(c => c == '1') == 29;
            for (int t = 0; t < 4; t++) { var r = Run(v0 + S * t, L); if (r.word != C || r.end != Y0 + P3(29) * t) ok = false; }
            BigInteger u = 0; for (int i = 0; i < L; i++) if (C[i] == '1') u = 3 * u + Two(i);
            if (u != U || S * (X0 + 1) - (v0 + 1) * X != margin) ok = false;
            Check($"core {name}: identity, offset and shifted margin", ok, $"length {L}");
            int prevK = 0; BigInteger prevNum = 0, prevDen = 1; bool rec = true; int tested = 0;
            for (int e = 0; e <= 40; e++)
            {
                int k = 1; while (!(S * Two(e + k) < X * P3(k))) k++;
                if (e == 0 && k != k0) rec = false;
                if (e > 0) { bool small = 4 * prevNum < 3 * prevDen; if (k != prevK + (small ? 1 : 2)) rec = false; }
                prevK = k; prevNum = S * Two(e + k); prevDen = X * P3(k);
                BigInteger mod = P3(k), a = Two(e) * S % mod, inv = BigInteger.ModPow(a, 2 * P3(k - 1) - 1, mod);
                BigInteger r = ((-(Two(e) * v0 + 1) % mod + mod) % mod) * inv % mod, Q = (Two(e) * (v0 + S * r) + 1) / mod;
                foreach (int h in new[] { 0, 2 })
                {
                    BigInteger t = r + mod * h, x = X0 + X * t, m = Two(k) * Q - 1 + Two(L + e + k) * h;
                    var run = Run(m, L + e + k);
                    if (run.word != new string('1', k) + new string('0', e) + C || run.end != Run(x, 19).end || !(m > 0 && m < x)) rec = false;
                    tested++;
                }
                if (name == "B" && e == 1 && (r != 88494 || grid[(int)(88494 % 177147)])) rec = false;
                if (name == "A" && e == 3 && grid[(int)(r % 177147)]) rec = false;
            }
            Check($"core {name}: recurrence for e = 0..40", rec, $"{tested} members, first length {L + k0}");
        }
        // the unbounded new subsequence: 2 has order dividing P modulo 3^11
        Check("period of the residue modulo 3^11", BigInteger.ModPow(2, 118098, 177147) == 1);
        Console.WriteLine($"TOTAL failures {bad}");
    }
}

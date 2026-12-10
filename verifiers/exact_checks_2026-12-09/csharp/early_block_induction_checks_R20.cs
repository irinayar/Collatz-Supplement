using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

class P
{
    static BigInteger Ord(BigInteger x) => x.IsEven ? x / 2 : 3 * x + 1;   // ordinary map
    static BigInteger It(BigInteger x, int j) { for (int i = 0; i < j; i++) x = Ord(x); return x; }
    static int fails = 0;
    static void Check(bool ok, string what) { if (!ok) { fails++; Console.WriteLine("FAIL: " + what); } }

    // symbolic trace of A*u+B under the ordinary map while parity is parameter independent
    static List<(BigInteger A, BigInteger B, string par)> Trace(BigInteger A, BigInteger B, int steps)
    {
        var l = new List<(BigInteger, BigInteger, string)>();
        l.Add((A, B, ""));
        for (int i = 0; i < steps; i++)
        {
            if (!A.IsEven) { l.Add((0, 0, "NONUNIFORM")); break; }
            if (B.IsEven) { A /= 2; B /= 2; l.Add((A, B, "e")); }
            else { A *= 3; B = 3 * B + 1; l.Add((A, B, "o")); }
        }
        return l;
    }
    static void PrintTrace(string name, BigInteger A, BigInteger B, int steps)
    {
        var t = Trace(A, B, steps);
        Console.WriteLine("TRACE " + name);
        for (int i = 0; i < t.Count; i++) Console.WriteLine($"  step {i}: {t[i].A}u+{t[i].B} {t[i].par}");
    }

    static void Main()
    {
        // A. five-step table
        var five = new (int r, BigInteger A5, BigInteger B5, BigInteger OA, BigInteger OB, BigInteger EA, BigInteger EB)[]
        {
            (7, 216, 52, 54, 13, 22, 6),
            (15, 216, 106, 108, 53, 76, 38),
            (27, 36, 31, 36, 31, 4, 4),
            (31, 216, 214, 108, 107, 76, 76),
        };
        foreach (var f in five)
            for (int k = 0; k < 3000; k++)
            {
                BigInteger n = 32 * k + f.r;
                var v = It(n, 5);
                Check(v == f.A5 * k + f.B5, $"T5 32k+{f.r} k={k}");
                var o = v; while (o.IsEven) o /= 2;
                Check(o == f.OA * k + f.OB, $"odd part 32k+{f.r} k={k}");
                Check(o - n == f.EA * k + f.EB && o > n, $"excess 32k+{f.r} k={k}");
            }
        // lemma: v2(6^a k+B)=v for v<a, random-ish
        for (int a = 1; a <= 12; a++)
            for (int v = 0; v < a; v++)
                for (int b0 = 1; b0 < 40; b0 += 2)
                {
                    BigInteger B = BigInteger.Pow(2, v) * b0; BigInteger A = BigInteger.Pow(6, a);
                    for (int k = 0; k < 50; k++)
                    {
                        var x = A * k + B; int c = 0; while (x.IsEven) { x /= 2; c++; }
                        Check(c == v, $"lemma a={a} v={v} b={b0} k={k}");
                    }
                }
        Console.WriteLine("A done fails=" + fails);

        // B. eight and ten step identities
        for (int k = 0; k < 5000; k++)
        {
            Check(It(32 * k + 31, 8) == 162 * k + 161, "T8 31");
            Check(It(32 * k + 31, 10) == 243 * k + 242, "T10 31");
            Check(It(32 * k + 27, 8) == 162 * k + 142, "T8 27");
            Check(It(32 * k + 27, 9) == 81 * k + 71, "T9 27");
            Check(It(256 * k + 39, 13) == 243 * k + 38, "T13 256k+39");
            Check(It(16 * k + 11, 7) == 27 * k + 20, "T7 16k+11");
        }
        Console.WriteLine("T10(27)=" + It(27, 10) + " T9(27)=" + It(27, 9));
        PrintTrace("32k+31 ten steps", 32, 31, 10);
        PrintTrace("256k+39 thirteen steps", 256, 39, 13);
        PrintTrace("16k+11 seven steps", 16, 11, 8);
        // odd parts of T8(32k+31)=162k+161 odd always
        for (int k = 0; k < 100; k++) Check((162 * k + 161) % 2 == 1, "odd");
        // inverse numerator 16u-65
        for (int k = 0; k < 2000; k++) { BigInteger u = 162 * k + 161; Check((16 * u - 65) % 81 == 0 && (16 * u - 65) / 81 == 32 * k + 31, "16u-65"); }
        Console.WriteLine("u=323: (16u-65)/81=" + (16 * 323 - 65) / 81 + "  (16u-63)/81 -> " + (16 * 323 - 63) + "/81 not integer: " + ((16 * 323 - 63) % 81));
        Console.WriteLine("B done fails=" + fails);

        // C. 21-step family
        PrintTrace("z=73728u+4223, 21 steps", 73728, 4223, 21);
        PrintTrace("z=36864u+24959, 19 steps", 36864, 24959, 19);
        for (long u = 0; u < 200000; u++)
        {
            BigInteger z = 73728 * u + 4223;
            Check(It(z, 21) == 59049 * u + 3383, $"T21 u={u}");
            Check(z - It(z, 21) == 14679 * u + 840 && z > It(z, 21), $"diff21 u={u}");
            // first descent step exactly 21? check intermediates > z
            if (u < 2000) { var x = z; for (int i = 1; i <= 20; i++) { x = Ord(x); Check(x > z, $"intermediate {i} u={u}"); } }
        }
        for (long u = 0; u < 200000; u++)
        {
            BigInteger z = 36864 * u + 24959;
            Check(It(z, 19) == 19683 * u + 13327, $"T19 u={u}");
            Check(z - It(z, 19) == 17181 * u + 11632, $"diff19 u={u}");
        }
        // relation z = 1152h+767, h=64u+3 ; E(h)=19683h+13121
        for (long u = 0; u < 1000; u++)
        {
            long h = 64 * u + 3; Check(1152 * h + 767 == 73728 * u + 4223, "z h"); Check(19683 * h + 13121 == 1259712 * u + 72170, "E h");
            Check(It(1152 * h + 767, 14) == 19683 * h + 13121, "T14 = E");
        }
        Console.WriteLine("least member u=0: z=4223 T21=" + It(4223, 21) + " ; u=1 z=" + (73728 + 4223) + " T21=" + It(73728 + 4223, 21));
        Console.WriteLine("C done fails=" + fails);

        // D. counting bounds
        var rnd = new Random(12345);
        int worst = 0;
        for (int trial = 0; trial < 3000; trial++)
        {
            long A = rnd.Next(1, 40), B = rnd.Next(0, 100); int X = rnd.Next(0, 3000);
            var F = new HashSet<long>(); int nf = rnd.Next(1, 8); while (F.Count < nf) F.Add(rnd.Next(1, 500));
            int cnt = 0;
            for (long k = 0; k <= X; k++)
            {
                long H = A * k + B; if (H < 1) continue;
                long m = H; while (m % 2 == 0) m /= 2;
                // H = 2^m u with u in F ?  u in F (any) means exists m>=0 with H/2^m = u
                long y = H; bool hit = false; while (true) { if (F.Contains(y)) { hit = true; break; } if (y % 2 != 0) break; y /= 2; }
                if (hit) cnt++;
            }
            long bound = (A * X + B >= 1) ? (long)F.Count * (1 + (long)Math.Floor(Math.Log2(A * X + B))) : 0;
            Check(cnt <= bound, $"log bound trial {trial}");
            worst = Math.Max(worst, cnt);
        }
        // fixed valuation: H(k)=162k+161, F odd set
        for (int trial = 0; trial < 200; trial++)
        {
            var F = new HashSet<long>(); int nf = rnd.Next(1, 30); while (F.Count < nf) F.Add(2L * rnd.Next(0, 100000) + 1);
            int cnt = 0;
            for (long k = 0; k <= 200000; k++) { long H = 162 * k + 161; long y = H; while (true) { if (F.Contains(y)) { cnt++; break; } if (y % 2 != 0) break; y /= 2; } }
            Check(cnt <= F.Count, "|F| bound");
        }
        Console.WriteLine("D done fails=" + fails + " worst count seen=" + worst);

        // E. ledger arithmetic
        BigInteger M = BigInteger.Pow(2, 60) * 2075;
        Console.WriteLine("M=" + M);
        string[] rows = { "1196156061029603737600", "199359343504933956267", "132906229003289304178", "33226031141402164044", "1961289837722151190", "122513182166454596007", "2560617353719989920", "1579455005792930302", "22861874840938860" };
        BigInteger sum = 0; foreach (var r in rows) sum += BigInteger.Parse(r);
        BigInteger shown = BigInteger.Parse("1690285597027179930368");
        Console.WriteLine("sum rows=" + sum + " shown=" + shown + " diff=" + (shown - sum));
        Func<BigInteger, string> pct = x => ((double)(x * 100000000 / M) / 1e6).ToString("F6");
        // percent as shown/M
        foreach (var s in new[] { "1690285597027179930368", "1690285070917759768368", "1535172914460704991250", "1535197113078815957334", "1625177959445942271802", "1654712677002228783841" })
        {
            var x = BigInteger.Parse(s); BigInteger scaled = x * 100000000 / M; Console.WriteLine(s + " -> " + (scaled / 1000000) + "." + (scaled % 1000000).ToString("D6") + "%");
        }
        Console.WriteLine("M/2=" + (M / 2));
        Console.WriteLine("5642-2460=" + (5642 - 2460) + " ; 2460+198+407+1+369+1+1=" + (2460 + 198 + 407 + 1 + 369 + 1 + 1) + " ; 3437+546=" + (3437 + 546));
        BigInteger.TryParse("1196156061029603737600", out var half);
        Console.WriteLine("M/2 equals first row: " + (half == M / 2));
        // 0.0685474747
        Console.WriteLine("density 2460 keys claimed .0685474747 (reported only)");

        // F. turn-15 experiment
        {
            int within100 = 0, within200 = 0, maxT = 0, argmax = 0; BigInteger peakAtMax = 0; long endAtMax = 0;
            int notWithin100 = 0, noDescent = 0;
            for (long n = 4096; n < 8192; n++)
            {
                BigInteger x = n; int t = 0; BigInteger peak = x; bool done = false;
                while (t < 100000) { x = Ord(x); t++; if (x > peak) peak = x; if (x < 4096) { done = true; break; } }
                if (!done) { noDescent++; continue; }
                if (t <= 100) within100++; if (t <= 200) within200++;
                if (t > maxT) { maxT = t; argmax = (int)n; peakAtMax = peak; endAtMax = (long)x; }
            }
            Console.WriteLine($"EXP15: within100={within100} within200={within200} maxFirstEntry={maxT} at {argmax} end={endAtMax} peak={peakAtMax} noDescent={noDescent}");
        }
        // G. 2^51-1
        {
            BigInteger n = BigInteger.Pow(2, 51) - 1; BigInteger x = n; int t = 0;
            while (x >= n) { x = Ord(x); t++; }
            Console.WriteLine("2^51-1 first below itself at ordinary step " + t);
        }
        // H. mod-256 sieve
        {
            // for each odd r mod 256 follow symbolic until coefficient nonuniform; record first j with descent for all k>=0
            var cnt = new SortedDictionary<int, int>(); var remaining = new List<int>();
            for (int r = 1; r < 256; r += 2)
            {
                BigInteger A = 256, B = r; int j = 0; bool ok = false;
                while (true)
                {
                    if (!A.IsEven) break;
                    if (B.IsEven) { A /= 2; B /= 2; } else { A *= 3; B = 3 * B + 1; }
                    j++;
                    // descent for all k>=0: A<256 and B<r  (strict for k=0, slope below 256)  ; A==256 needs B<r
                    if (A < 256 && B < r) { ok = true; break; }
                    if (j > 200) break;
                }
                if (ok) { if (!cnt.ContainsKey(j)) cnt[j] = 0; cnt[j]++; } else remaining.Add(r);
            }
            Console.WriteLine("SIEVE256 descend=" + cnt.Values.Sum() + " by depth: " + string.Join(", ", cnt.Select(kv => kv.Key + ":" + kv.Value)) + " remaining(" + remaining.Count + "): " + string.Join(",", remaining));
            // also moduli 512.. 4096
            foreach (int q in new[] { 9, 10, 11, 12 })
            {
                int mod = 1 << q; int total = 0, rem = 0; var cnt2 = new SortedDictionary<int, int>();
                for (int r = 1; r < mod; r += 2)
                {
                    BigInteger A = mod, B = r; int j = 0; bool ok = false;
                    while (A.IsEven && j < 300)
                    {
                        if (B.IsEven) { A /= 2; B /= 2; } else { A *= 3; B = 3 * B + 1; }
                        j++;
                        if (A < mod && B < r) { ok = true; break; }
                    }
                    if (ok) total++; else rem++;
                }
                Console.WriteLine($"SIEVE mod {mod}: descend={total} remaining={rem} (of {mod / 2} odd)");
            }
        }
        // I. n=2^q-1 q even, iterates above n for 1<=i<=2q; multiples of 3 have only doubling ancestors
        for (int q = 2; q <= 40; q += 2)
        {
            BigInteger n = BigInteger.Pow(2, q) - 1; BigInteger x = n; bool ok = n % 3 == 0;
            for (int i = 1; i <= 2 * q; i++) { x = Ord(x); if (x <= n) ok = false; }
            Check(ok, "q=" + q);
            for (int j = 0; j <= q; j++) Check(It(n, 2 * j) == BigInteger.Pow(3, j) * BigInteger.Pow(2, q - j) - 1, "growth");
        }
        // J. first-crossing: M=2..400, every n in [M,2M): x=T^{j-1}(n) first-below-M is even and in [M,2M)
        for (int Mm = 2; Mm <= 400; Mm++)
            for (int n = Mm; n < 2 * Mm; n++)
            {
                BigInteger x = n; BigInteger prev = x; int guard = 0;
                while (x >= Mm && guard < 100000) { prev = x; x = Ord(x); guard++; }
                Check(prev.IsEven && prev >= Mm && prev < 2 * Mm && x == prev / 2, $"firstcross M={Mm} n={n}");
            }
        // K. misc correction facts
        Console.WriteLine("v2(3^2*3-1)=" + (BigInteger.Pow(3, 2) * 3 - 1) + " (=26, valuation 1)");
        Console.WriteLine("36h+10 mod 9 = " + (10 % 9) + " ; 11 mod 9 = " + (11 % 9) + " ; z=2 mod 9 and 2 mod 4 -> z mod 36 =" + Enumerable.Range(0, 36).Where(z => z % 9 == 2 && z % 4 == 2).First());
        PrintTrace("72t+47 (36h+11,h=2t+1)", 72, 47, 6);
        PrintTrace("72t+22? (36h+11,h=2t)", 72, 11, 6);
        Console.WriteLine("u=207: 36864*207+12287=" + (36864 * 207 + 12287));
        Console.WriteLine("151 path: " + string.Join(",", Enumerable.Range(0, 7).Select(i => It(151, i).ToString())));
        Console.WriteLine("9 ancestors: " + string.Join(",", Enumerable.Range(0, 11).Select(i => It(9, i).ToString())));
        Console.WriteLine("TOTAL FAILS=" + fails);
    }
}

// R1: thresholds 814, 1531(?), 29795, 8369330 (+ cross-check of 76929449, 586464555) with exact BigInteger arithmetic.
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Linq;

class P
{
    // smallest b with prod_{i<b} (3u_i+1)/(3u_i) > 3 where u = list generator; also returns last u
    static (int b, long lastU) Crossing(Func<int, long> u, long cap = 400000)
    {
        BigInteger num = 1, den = 1;
        for (int b = 1; b <= cap; b++)
        {
            long x = u(b - 1);
            num *= (3 * x + 1); den *= (3 * x);
            if (num > 3 * den) return (b, x);
        }
        return (-1, -1);
    }

    static long[] Seq(Func<long, bool> allowed, int count, long start)
    {
        var l = new List<long>();
        for (long v = start; l.Count < count; v++) if (allowed(v)) l.Add(v);
        return l.ToArray();
    }

    // majorant with possible single extra value e (a multiple of 3): M_b = P_{b-1} * f(min(e, S[b-1]))
    static (int b, long lastU) CrossingWithExtra(long[] S, long e)
    {
        BigInteger num = 1, den = 1; // product of first b-1
        for (int b = 1; b <= S.Length; b++)
        {
            long x = Math.Min(e, S[b - 1]);
            BigInteger n2 = num * (3 * x + 1), d2 = den * (3 * x);
            if (n2 > 3 * d2) return (b, x);
            long y = S[b - 1];
            num *= (3 * y + 1); den *= (3 * y);
        }
        return (-1, -1);
    }

    static void Report(string name, (int b, long lastU) r, int registered)
    {
        string v = registered == 0 ? "" : (r.b == registered ? "  MATCH registered " + registered : "  registered " + registered + " -> " + (r.b == registered ? "MATCH" : "MISMATCH"));
        Console.WriteLine($"{name}: crossing b*={r.b} (last input {r.lastU}) => A_j(m)>= {r.b}, A_j(n)>= {r.b + 1}, j>= {r.b + 1}{v}");
    }

    static void Main()
    {
        Console.WriteLine("== Part A: product majorants Q_b (exact) ==");
        // Q_b = prod_{r<b} (6r+10)/(6r+9) : u=2r+3
        {
            BigInteger num = 1, den = 1; int b1 = -1;
            for (int b = 1; b <= 2000; b++)
            {
                long r = b - 1;
                num *= (6 * r + 10); den *= (6 * r + 9);
                if (b == 813) Console.WriteLine("Q_813 < 3 ? " + (num < 3 * den) + "  (ratio " + (double)num / (double)den + ")");
                if (b == 814) Console.WriteLine("Q_814 > 3 ? " + (num > 3 * den) + "  (ratio " + Math.Exp(BigInteger.Log(num) - BigInteger.Log(den)) + ")");
                if (num > 3 * den && b1 < 0) b1 = b;
            }
            Console.WriteLine("first b with Q_b>3: " + b1 + "   registered 814: " + (b1 == 814 ? "MATCH" : "MISMATCH"));
        }

        Console.WriteLine("\n== Part B: variants of the distinct-odd-state majorant ==");
        Func<long, bool> nm3 = v => v % 2 == 1 && v % 3 != 0;
        Report("V0 all odd>=3 (=Q_b)", Crossing(i => 2 * i + 3), 814);
        Report("V1 all odd>=5", Crossing(i => 2 * i + 5), 0);
        var V2 = Seq(v => v % 2 == 1 && v >= 5 && v != 19 && v != 23, 20000, 5);
        Report("V2 all odd>=5 minus {19,23} (7,19,23 at most one: keep 7)", Crossing(i => V2[i]), 0);
        var V2b = Seq(v => v % 2 == 1 && v >= 5 && v != 7 && v != 23, 20000, 5);
        Report("V2b all odd>=5 minus {7,23} (keep 19)", Crossing(i => V2b[i]), 0);
        var V2c = Seq(v => v % 2 == 1 && v >= 5 && v != 7 && v != 19, 20000, 5);
        Report("V2c all odd>=5 minus {7,19} (keep 23)", Crossing(i => V2c[i]), 0);
        var V2d = Seq(v => v % 2 == 1 && v >= 5 && v != 7 && v != 19 && v != 23, 20000, 5);
        Report("V2d all odd>=5 minus {7,19,23} (drop all)", Crossing(i => V2d[i]), 0);
        var V3 = Seq(v => nm3(v) && v >= 5, 60000, 5);
        Report("V3 non-multiples of 3, >=5 (no antichain, no multiple of 3)", Crossing(i => V3[i]), 0);
        var V4 = Seq(v => nm3(v) && v >= 5 && v != 19 && v != 23, 60000, 5);
        Report("V4 non-multiples of 3, >=5, minus {19,23}", Crossing(i => V4[i]), 29795);
        // with explicit multiples of 3
        Report("V3+3 (3 allowed first, non-multiples >=5)  [Article III elementary]", CrossingWithExtra(V3, 3), 8673);
        Report("V3+9 (one multiple of 3, minimal 9)", CrossingWithExtra(V3, 9), 0);
        Report("V4+9 (antichain + one multiple 9)", CrossingWithExtra(V4, 9), 0);
        Report("V4+89397 (antichain + multiple of 3 >=89397)", CrossingWithExtra(V4, 89397), 29795);
        // detail around 29795
        {
            BigInteger num = 1, den = 1;
            for (int b = 1; b <= 29795; b++)
            {
                long x = V4[b - 1]; num *= (3 * x + 1); den *= (3 * x);
                if (b == 29794 || b == 29795) Console.WriteLine($"V4: b={b}, u_b={x}, M_b<3? {num < 3 * den}  M_b>3? {num > 3 * den}  ratio~{Math.Exp(BigInteger.Log(num) - BigInteger.Log(den)):F9}");
            }
            Console.WriteLine("u_{29794}=" + V4[29793] + ", u_{29795}=" + V4[29794] + " (needs to be <= 89397 for the multiple-of-3 replacement)");
        }

        Console.WriteLine("\n== Part C: finite certificate over odd z in [3,89393] ==");
        int X = 89393;
        BigInteger bestNum = 0, bestDen = 1; int bestZ = 0; int maxHit = 0, maxOdd = 0, count = 0, mult3 = 0, maxOddMult3 = 0, maxHitMult3 = 0, maxOddArg = 0;
        int bestS = 0, bestO = 0;
        for (int z = 3; z <= X; z += 2)
        {
            long x = z; int s = 0, o = 0;
            while (x != 1) { if ((x & 1) == 1) { x = (3 * x + 1) / 2; o++; } else x /= 2; s++; }
            count++;
            // F = 2^s / (3^o z) : compare to best
            BigInteger fn = BigInteger.Pow(2, s), fd = BigInteger.Pow(3, o) * z;
            if (fn * bestDen > bestNum * fd) { bestNum = fn; bestDen = fd; bestZ = z; bestS = s; bestO = o; }
            if (s > maxHit) maxHit = s;
            if (o > maxOdd) { maxOdd = o; maxOddArg = z; }
            if (z % 3 == 0) { mult3++; if (o > maxOddMult3) maxOddMult3 = o; if (s > maxHitMult3) maxHitMult3 = s; }
        }
        Console.WriteLine($"odd starts: {count}  (registered 44696: {(count == 44696 ? "MATCH" : "MISMATCH")})");
        Console.WriteLine($"odd multiples of 3: {mult3} (registered 14899: {(mult3 == 14899 ? "MATCH" : "MISMATCH")}); max odd steps among them {maxOddMult3} (registered 129: {(maxOddMult3 == 129 ? "MATCH" : "MISMATCH")}); max hitting time among them {maxHitMult3}");
        Console.WriteLine($"max odd steps over all 44696: {maxOdd} (at z={maxOddArg}); max hitting time {maxHit} (Article III: 221)");
        BigInteger g = BigInteger.GreatestCommonDivisor(bestNum, bestDen);
        Console.WriteLine($"F_X max at z={bestZ}: s={bestS}, o={bestO}, F = {bestNum / g} / {bestDen / g}  = 2^{bestS}/(3^{bestO}*{bestZ}); equals 2^61/(3^32*993)? {(bestNum == BigInteger.Pow(2, 61) && bestDen == BigInteger.Pow(3, 32) * 993 || (bestNum * BigInteger.Pow(3, 32) * 993 == BigInteger.Pow(2, 61) * bestDen))}");
        Console.WriteLine($"F_X ~ {Math.Exp(BigInteger.Log(bestNum) - BigInteger.Log(bestDen)):F6} (registered ~1.253142)");
        Console.WriteLine("odd multiples of 3 up to 89391 count check: " + (89391 / 3 + 1) / 2);

        Console.WriteLine("\n== Part D: conditional bound with split at X=89393 (no mod-3 use) ==");
        BigInteger p = BigInteger.Pow(2, 61), q = BigInteger.Pow(3, 32) * 993;
        // F(1+2b/(X+1))^(1/6) < 3  <=>  p^6 (X+1+2b) < 3^6 q^6 (X+1)
        BigInteger p6 = BigInteger.Pow(p, 6), q6 = BigInteger.Pow(3 * q, 6);
        BigInteger lhsMax = ((X + 1) * (q6 - p6) - 1) / (2 * p6); // largest b with 2 b p^6 < (X+1)(q6-p6)
        BigInteger bmax = lhsMax;
        Console.WriteLine($"largest b with bound<3: {bmax} => A_j(m)>= {bmax + 1}  (registered 8369330: {((bmax + 1) == 8369330 ? "MATCH" : "MISMATCH")})");
        // verify crossing both sides exactly
        for (int d = -1; d <= 1; d++)
        {
            BigInteger bb = bmax + d;
            bool ok = p6 * (X + 1 + 2 * bb) < q6 * (X + 1);
            Console.WriteLine($"  b={bb}: bound<3 ? {ok}");
        }
        // single-step inequality: (3v+1)^6 (v-1) <= (3v)^6 (v+1)  exact for v=2..20000 and polynomial identity coefficients
        {
            bool all = true;
            for (long v = 2; v <= 20000; v++)
            {
                BigInteger L = BigInteger.Pow(3 * v + 1, 6) * (v - 1), R = BigInteger.Pow(3 * v, 6) * (v + 1);
                if (!(L < R)) { all = false; Console.WriteLine("FAIL at " + v); break; }
                BigInteger diff = R - L, poly = 243 * BigInteger.Pow(v, 5) + 675 * BigInteger.Pow(v, 4) + 405 * BigInteger.Pow(v, 3) + 117 * v * v + 17 * v + 1;
                if (diff != poly) { all = false; Console.WriteLine("POLY MISMATCH at " + v); break; }
            }
            Console.WriteLine("f(v)^6 (v-1) < (v+1) i.e. f(v)<=((v+1)/(v-1))^(1/6), exact for v=2..20000 and difference == 243v^5+675v^4+405v^3+117v^2+17v+1: " + all);
        }

        Console.WriteLine("\n== Part E: cross-check of the later Article III thresholds (exact) ==");
        {
            // convergent: S=p(3(X+2)+1), D=q 3 (X+2): 6 S^9 R < (X+1)((3D)^9 - S^9)
            BigInteger S = p * (3 * (X + 2) + 1), D = q * 3 * (X + 2);
            BigInteger S9 = BigInteger.Pow(S, 9), D9 = BigInteger.Pow(3 * D, 9);
            BigInteger Rm = ((X + 1) * (D9 - S9) - 1) / (6 * S9);
            Console.WriteLine($"convergent: R_max={Rm} (registered 38464724 {(Rm == 38464724 ? "MATCH" : "MISMATCH")}) b>= {2 * Rm + 1} (registered 76929449 {(2 * Rm + 1 == 76929449 ? "MATCH" : "MISMATCH")})");
            BigInteger S2 = 3 * (X + 4) + 1, D2 = 3 * (X + 4);
            BigInteger S29 = BigInteger.Pow(S2, 9), D29 = BigInteger.Pow(3 * D2, 9);
            BigInteger Rs = ((X + 1) * (D29 - S29) - 1) / (6 * S29);
            Console.WriteLine($"nonperiodic: R_*={Rs} (registered 293232277 {(Rs == 293232277 ? "MATCH" : "MISMATCH")}) b>= {2 * Rs + 1} (registered 586464555 {(2 * Rs + 1 == 586464555 ? "MATCH" : "MISMATCH")})");
        }

        Console.WriteLine("\n== Part F: structural facts ==");
        long[] seeds = { 7, 19, 23 };
        foreach (var s0 in seeds)
        {
            var orb = new List<long>(); long x = s0; orb.Add(x);
            while (x != 1) { x = (x & 1) == 1 ? (3 * x + 1) / 2 : x / 2; orb.Add(x); }
            Console.WriteLine($"orbit of {s0}: {string.Join(",", orb)}  contains 7? {orb.Skip(1).Contains(7)} 19? {orb.Skip(1).Contains(19)} 23? {orb.Skip(1).Contains(23)}");
        }
        {
            // orbit of 3: odd inputs before endpoint>=3
            long x = 3; var st = new List<long> { 3 };
            while (x != 1) { x = (x & 1) == 1 ? (3 * x + 1) / 2 : x / 2; st.Add(x); }
            Console.WriteLine("orbit of 3: " + string.Join(",", st));
        }
        // preimages of 3 are only 6 (and 6's: 12 ...), check: states t with T(t)=3 : t=6 only (odd t: (3t+1)/2=3 -> t=5/3)
        Console.WriteLine("T(x)=3: even x=6; odd x would need 3x+1=6 -> x=5/3 (none).");
        // empirical: all prefixes n<=1e5, endpoint>=3: at most one odd multiple of 3, and 3 as odd input only when b<=2
        long viol = 0, viol3 = 0, tested = 0;
        for (long n = 1; n <= 100000; n++)
        {
            long x = n; int mult = 0, b = 0; bool has3 = false;
            for (int j = 0; j < 400 && x != 1; j++)
            {
                if ((x & 1) == 1) { if (x % 3 == 0) mult++; if (x == 3) has3 = true; b++; x = (3 * x + 1) / 2; }
                else x /= 2;
                if (x >= 3) { tested++; if (mult > 1) viol++; if (has3 && b >= 3) viol3++; }
            }
        }
        Console.WriteLine($"empirical over n<=1e5 prefixes (endpoint>=3): tested {tested}, >1 odd multiple of 3: {viol}, 3 present with >=3 odd inputs: {viol3}");
    }
}

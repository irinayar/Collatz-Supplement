// B3 audit program 1: subsection seven:thresholds-proofs of CollatzSeven_v7.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Numerics;
using BitOperations = System.Numerics.BitOperations;

static class P
{
    static BigInteger Pw(BigInteger b, int e) => BigInteger.Pow(b, e);

    static BigInteger LargestR(BigInteger S, BigInteger D, BigInteger X)
    {
        BigInteger S9 = Pw(S, 9), N = (X + 1) * (Pw(3 * D, 9) - S9), M = 6 * S9;
        BigInteger R = (N - 1) / M;
        if (!(M * R < N) || M * (R + 1) < N) throw new Exception("crossing check failed");
        return R;
    }

    // polynomial helpers
    static BigInteger[] Mul(BigInteger[] a, BigInteger[] b)
    {
        var r = new BigInteger[a.Length + b.Length - 1];
        for (int i = 0; i < a.Length; i++) for (int j = 0; j < b.Length; j++) r[i + j] += a[i] * b[j];
        return r;
    }
    static BigInteger[] Add(params BigInteger[][] ps)
    {
        int n = 0; foreach (var p in ps) n = Math.Max(n, p.Length);
        var r = new BigInteger[n];
        foreach (var p in ps) for (int i = 0; i < p.Length; i++) r[i] += p[i];
        return r;
    }
    static BigInteger[] L(long c0, long c1) => new BigInteger[] { c0, c1 };
    static BigInteger[] K(long c) => new BigInteger[] { c };

    // product F(z) as exact (num, den) over the odd inputs until 1
    static (BigInteger, BigInteger, int, int) Exact(long z)
    {
        BigInteger n = 1, d = 1; long x = z; int steps = 0, odd = 0;
        while (x != 1)
        {
            if ((x & 1) == 1) { n *= 3 * x + 1; d *= 3 * x; x = checked(3 * x + 1) / 2; odd++; } else x >>= 1;
            steps++;
        }
        return (n, d, steps, odd);
    }

    // maximum of F(z) over odd 3<=z<=X; memo for odd z < memoLimit
    static void MaxF(long X, long memoLimit, double Fref, long zref)
    {
        var sw = Stopwatch.StartNew();
        long lim = Math.Min(memoLimit, X + 1);
        var memo = new double[lim / 2 + 1]; memo[0] = 1.0; // z=1
        double best = 0; long bestZ = 0, near = 0, count = 0; var cand = new List<long>();
        double second = 0; long secondZ = 0;
        for (long z = 3; z <= X; z += 2)
        {
            long bound = z < lim ? z : lim;
            long x = z; double prod = 1.0; int guard = 0;
            do
            {
                prod *= 1.0 + 1.0 / (3.0 * x);
                x = checked(3 * x + 1) >> 1;
                x >>= BitOperations.TrailingZeroCount(x);
                if (++guard > 5000) throw new Exception("no descent from " + z);
            } while (x >= bound);
            double F = prod * memo[x >> 1];
            if (z < lim) memo[z >> 1] = F;
            count++;
            if (F > best) { best = F; bestZ = z; }
            if (z != zref && F > second) { second = F; secondZ = z; }
            if (z != zref && F > Fref * (1 - 1e-9)) { near++; if (cand.Count < 10) cand.Add(z); }
        }
        Console.WriteLine($"  X={X}: odd 3..X count {count}; all descend to 1; max F = {best:F12} at z={bestZ}; next largest {second:F12} at z={secondZ}; others within 1e-9 of F(993) or above: {near} [{string.Join(",", cand)}]; {sw.Elapsed.TotalSeconds:F0}s");
    }

    static void Main()
    {
        const long X0 = 89393;
        Console.WriteLine("== finite base ==");
        BigInteger bp = 0, bq = 1; long bz = 0; int count = 0, maxT = 0; int ties = 0;
        for (long z = 3; z <= X0; z += 2)
        {
            count++;
            var (n, d, s, o) = Exact(z);
            // F(z)=2^s/(3^o z) identity
            if (n * Pw(3, o) * z != d * Pw(2, s)) throw new Exception("identity " + z);
            if (s > maxT) maxT = s;
            if (n * bq > bp * d) { bp = n; bq = d; bz = z; ties = 1; } else if (n * bq == bp * d) ties++;
        }
        var g = BigInteger.GreatestCommonDivisor(bp, bq); bp /= g; bq /= g;
        BigInteger fn = Pw(2, 61), fd = Pw(3, 32) * 993;
        Console.WriteLine($"count={count} maxHit={maxT} argmax={bz} attainers={ties} F_X==2^61/(3^32*993): {bp * fd == fn * bq}  F_X={(double)fn / (double)fd:F9}  gcd(2^61,3^32*993)={BigInteger.GreatestCommonDivisor(fn, fd)}");

        Console.WriteLine("== lemma pair: derivative identity as polynomials ==");
        // g' = (1/9)(1/(v+5)-1/(v-1)) + 1/(v(3v+1)) + 1/((v+4)(3v+13)); multiply by D = 3 v (v-1)(v+4)(v+5)(3v+1)(3v+13)
        BigInteger[] v = L(0, 1), vm1 = L(-1, 1), v4 = L(4, 1), v5 = L(5, 1), t1 = L(1, 3), t13 = L(13, 3);
        // (1/9)(1/(v+5)-1/(v-1)) = -2/(3 (v+5)(v-1))
        var termA = Mul(K(-2), Mul(v, Mul(v4, Mul(t1, t13))));
        var termB = Mul(K(3), Mul(vm1, Mul(v4, Mul(v5, t13))));
        var termC = Mul(K(3), Mul(v, Mul(vm1, Mul(v5, t1))));
        var lhs = Add(termA, termB, termC);
        var cubic = new BigInteger[] { 390, -65, -8, 3 };
        var rhs = Mul(K(-2), cubic);
        var diff = Add(lhs, Mul(K(-1), rhs));
        bool zero = true; foreach (var c in diff) if (c != 0) zero = false;
        Console.WriteLine($"g' formula identity: {zero}; lhs coefficients [{string.Join(",", lhs)}]");
        var t5 = L(5, 1);
        var sub = Add(Mul(K(3), Mul(t5, Mul(t5, t5))), Mul(K(-8), Mul(t5, t5)), Mul(K(-65), t5), K(390));
        Console.WriteLine($"cubic at v=t+5, coefficients t^0..t^3: [{string.Join(",", sub)}]");
        double vm = (16 + Math.Sqrt(256 + 2340)) / 18; Console.WriteLine($"cubic min at v={vm:F5}: {3 * vm * vm * vm - 8 * vm * vm - 65 * vm + 390:F4}");
        long viol = 0;
        for (long a = 101; a <= 300000; a += (a < 3000 ? 1 : 97)) // v = a/100 > 1
        {
            // ((3v+1)(3v+13)/(9v(v+4)))^9 <= (v+5)/(v-1), v=a/100
            BigInteger num = (BigInteger)(3 * a + 100) * (3 * a + 1300), den = (BigInteger)9 * a * (a + 400);
            if (Pw(num, 9) * (a - 100) >= Pw(den, 9) * (a + 500)) viol++;
        }
        Console.WriteLine($"pair inequality (strict) at rational v=a/100 samples in (1,3000]: violations {viol}");

        Console.WriteLine("== theorem thresholds ==");
        BigInteger X = X0;
        BigInteger Rc4 = LargestR(fn * (3 * (X + 4) + 1), fd * 3 * (X + 4), X);
        BigInteger Rc2 = LargestR(fn * (3 * (X + 2) + 1), fd * 3 * (X + 2), X);
        BigInteger Rn = LargestR(3 * (X + 4) + 1, 3 * (X + 4), X);
        Console.WriteLine($"conv f(X+4): R={Rc4} b>={2 * Rc4 + 1}; conv f(X+2): R={Rc2} b>={2 * Rc2 + 1}; nonper f(X+4): R={Rn} b>={2 * Rn + 1}");
        Console.WriteLine($"C_* = {3 * (X + 4) + 1}/{3 * (X + 4)}; (X+1) mod 6={(long)((X0 + 1) % 6)} (X+1)%3={(X0 + 1) % 3}; (X+2)%3={(X0 + 2) % 3}; (X+4)%3={(X0 + 4) % 3}; X%6={X0 % 6}");

        Console.WriteLine("== remark 3: prefix test ==");
        double lnFX = Math.Log((double)fn / (double)fd), lnC = Math.Log(1 + 1.0 / (3.0 * 89397));
        long pref = 0, bad = 0, prefAll = 0; double minSlack = 1e9;
        for (long m = 3; m <= 2_000_000; m++)
        {
            long x = m; double lnP = 0; long b = 0; long j = 0;
            while (x != 1 && x != 2)
            {
                if ((x & 1) == 1) { lnP += Math.Log(1 + 1.0 / (3.0 * x)); b++; x = (3 * x + 1) / 2; } else x >>= 1;
                // prefix of length j+1 ending at x
                if (x >= 3 && b > 0)
                {
                    pref++;
                    double slack = lnFX + lnC + Math.Log(1 + 6.0 * ((b + 1) / 2) / 89394.0) / 9.0 - lnP;
                    if (slack < minSlack) minSlack = slack;
                    if (slack <= 0) bad++;
                }
            }
        }
        Console.WriteLine($"m=3..2e6, prefixes (endpoint>=3, b>=1) {pref}; violations of bound with f(X+4): {bad}; min log slack {minSlack:E4}");
        // alternative counting: prefixes of length j>=0 whose current state is >=3 and b>=1 recorded before the step
        long alt = 0;
        for (long m = 3; m <= 2_000_000; m++)
        {
            long x = m; long b = 0;
            while (x >= 3) { if (b > 0) alt++; if ((x & 1) == 1) { b++; x = (3 * x + 1) / 2; } else x >>= 1; }
        }
        Console.WriteLine($"same count by second loop: {alt}");

        Console.WriteLine("== remark 4: larger bases ==");
        double F993 = (double)fn / (double)fd;
        MaxF(89393, 1L << 24, F993, 993);
        MaxF(4999999, 1L << 24, F993, 993);
        foreach (long Y in new long[] { 4999997, (1L << 30) - 5 })
        {
            BigInteger y = Y;
            var a = LargestR(fn * (3 * (y + 4) + 1), fd * 3 * (y + 4), y);
            var a2 = LargestR(fn * (3 * (y + 2) + 1), fd * 3 * (y + 2), y);
            var c = LargestR(3 * (y + 4) + 1, 3 * (y + 4), y);
            Console.WriteLine($"X={Y} (mod 6 = {Y % 6}; (X+4)%3={(Y + 4) % 3}): conv b>={2 * a + 1} (with f(X+2): {2 * a2 + 1}); nonper b>={2 * c + 1}");
        }
        BigInteger M = 2075 * Pw(2, 60), XM = M - 3;
        var Rm = LargestR(3 * (XM + 4) + 1, 3 * (XM + 4), XM);
        Console.WriteLine($"X=M-3 (mod 6 = {XM % 6}): nonper R={Rm} b>={2 * Rm + 1} ~ {(double)(2 * Rm + 1):E5}");
        MaxF((1L << 30) - 5, 1L << 24, F993, 993);
    }
}

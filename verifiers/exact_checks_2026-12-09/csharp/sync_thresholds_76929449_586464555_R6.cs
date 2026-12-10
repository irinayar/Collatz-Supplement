// R6 program 1: thresholds 76,929,449 (convergent partner) and 586,464,555 (nonperiodic common future).
// Exact BigInteger. Independent re-derivation of: finite base F_X, pair inequality (g' identity), threshold solve, variants.
using System;
using System.Collections.Generic;
using System.Numerics;

static class P
{
    static BigInteger Pow(BigInteger b, int e) => BigInteger.Pow(b, e);

    // largest R >= 0 with 6 S^9 R < (X+1) ((3D)^9 - S^9)
    static BigInteger LargestR(BigInteger S, BigInteger D, BigInteger X)
    {
        BigInteger S9 = Pow(S, 9);
        BigInteger N = (X + 1) * (Pow(3 * D, 9) - S9);
        BigInteger Dn = 6 * S9;
        return (N - 1) / Dn;   // N>0, largest R with R*Dn < N
    }
    static bool Cond(BigInteger S, BigInteger D, BigInteger X, BigInteger R)
    {
        BigInteger S9 = Pow(S, 9);
        return 6 * S9 * R < (X + 1) * (Pow(3 * D, 9) - S9);
    }

    struct Fr { public BigInteger n, d; public Fr(BigInteger a, BigInteger b) { if (b.Sign < 0) { a = -a; b = -b; } var g = BigInteger.GreatestCommonDivisor(BigInteger.Abs(a), b); if (g.IsZero) g = 1; n = a / g; d = b / g; }
        public static Fr operator +(Fr x, Fr y) => new Fr(x.n * y.d + y.n * x.d, x.d * y.d);
        public static Fr operator -(Fr x, Fr y) => new Fr(x.n * y.d - y.n * x.d, x.d * y.d);
        public bool Eq(Fr y) => n * y.d == y.n * d; }

    static void Main()
    {
        Console.WriteLine("R6 thresholds program");
        BigInteger X = 89393;
        // ---------- finite base ----------
        BigInteger bestP = 0, bestQ = 1; long bestZ = 0; int maxTime = 0; int count = 0; int mult3 = 0; int maxOdd = 0;
        BigInteger[] pow3 = new BigInteger[400]; pow3[0] = 1; for (int i = 1; i < 400; i++) pow3[i] = pow3[i - 1] * 3;
        int maxO = 0;
        for (long z = 3; z <= 89393; z += 2)
        {
            count++;
            long x = z; int s = 0, o = 0;
            while (x != 1) { if ((x & 1) == 1) { x = (3 * x + 1) / 2; o++; } else x /= 2; s++; if (s > 5000) throw new Exception("no convergence"); }
            if (s > maxTime) maxTime = s;
            if (o > maxO) maxO = o;
            if (z % 3 == 0) { mult3++; if (o > maxOdd) maxOdd = o; }
            // F = 2^s / (3^o z)
            BigInteger p = BigInteger.Pow(2, s), q = pow3[o] * z;
            if (p * bestQ > bestP * q) { bestP = p; bestQ = q; bestZ = z; }
        }
        var gg = BigInteger.GreatestCommonDivisor(bestP, bestQ);
        BigInteger Fp = bestP / gg, Fq = bestQ / gg;
        Console.WriteLine($"base: odd starts 3..89393 = {count}; all reach 1; max hitting time {maxTime}; max odd count {maxO}; odd multiples of 3: {mult3}, max odd count among them {maxOdd}");
        Console.WriteLine($"F_X = {Fp}/{Fq} at z={bestZ}; target 2^61/(3^32*993) = {BigInteger.Pow(2, 61)}/{BigInteger.Pow(3, 32) * 993}  equal={(Fp == BigInteger.Pow(2, 61) / BigInteger.GreatestCommonDivisor(BigInteger.Pow(2,61), BigInteger.Pow(3,32)*993) && Fq == BigInteger.Pow(3, 32) * 993)}");
        Console.WriteLine($"F_X ~ {(double)Fp / (double)Fq}");
        // uniqueness of maximizer
        int ties = 0; for (long z = 3; z <= 89393; z += 2) { long x = z; int s = 0, o = 0; while (x != 1) { if ((x & 1) == 1) { x = (3 * x + 1) / 2; o++; } else x /= 2; s++; }
            BigInteger p = BigInteger.Pow(2, s), q = pow3[o] * z; if (p * Fq == Fp * q) ties++; }
        Console.WriteLine($"number of z attaining F_X exactly: {ties}");

        // ---------- pair inequality (b): f(v)f(v+4) <= ((v+5)/(v-1))^(1/9) at integers v=2..N exactly, i.e. [(3v+1)(3v+13)/(3v(3v+12))]^9 <= (v+5)/(v-1)
        int viol = 0; long N = 3000;
        for (long v = 2; v <= N; v++)
        {
            BigInteger a = (3 * v + 1) * (3 * v + 13), b = 3 * v * (3 * v + 12);
            if (BigInteger.Pow(a, 9) * (v - 1) > BigInteger.Pow(b, 9) * (v + 5)) viol++;
        }
        Console.WriteLine($"pair inequality at integers v=2..{N}: violations {viol}");
        // g' identity
        int bad = 0;
        for (long v = 2; v <= 400; v++)
        {
            // g' = (1/9)(1/(v+5) - 1/(v-1)) + 1/(v(3v+1)) + 1/((v+4)(3v+13))
            Fr a1 = new Fr(1, 9 * (v + 5)); Fr a2 = new Fr(1, 9 * (v - 1)); Fr a3 = new Fr(1, v * (3 * v + 1)); Fr a4 = new Fr(1, (v + 4) * (3 * v + 13));
            Fr g = a1 - a2 + a3 + a4;
            BigInteger cub = 3 * v * v * v - 8 * v * v - 65 * v + 390;
            Fr rhs = new Fr(-2 * cub, 3 * v * (v - 1) * (v + 4) * (v + 5) * (3 * v + 1) * (3 * v + 13));
            if (!g.Eq(rhs)) bad++;
        }
        Console.WriteLine($"g' closed form identity at v=2..400: mismatches {bad}");
        // cubic positivity: 3v^3-8v^2-65v+390 > 0 for all real v>=1: min over v>=1 at derivative 9v^2-16v-65=0 -> v=(16+sqrt(256+2340))/18
        double vm = (16 + Math.Sqrt(256 + 4 * 9 * 65)) / 18.0; double cm = 3 * vm * vm * vm - 8 * vm * vm - 65 * vm + 390;
        Console.WriteLine($"cubic minimum on v>=1 at v={vm:F4}: value {cm:F3} (>0)");

        // ---------- thresholds ----------
        BigInteger p61 = BigInteger.Pow(2, 61), q61 = BigInteger.Pow(3, 32) * 993;
        // convergent, C=f(X+2)  (printed version)
        BigInteger X2 = X + 2, X4 = X + 4;
        BigInteger R_conv2 = LargestR(p61 * (3 * X2 + 1), q61 * (3 * X2), X);
        BigInteger R_conv4 = LargestR(p61 * (3 * X4 + 1), q61 * (3 * X4), X);
        BigInteger R_conv_noC = LargestR(p61, q61, X); // not valid (multiple of 3 omitted); for comparison only
        BigInteger R_non = LargestR(3 * X4 + 1, 3 * X4, X);
        Console.WriteLine($"convergent, C=f(X+2): R={R_conv2}, cond(R)={Cond(p61 * (3 * X2 + 1), q61 * (3 * X2), X, R_conv2)}, cond(R+1)={Cond(p61 * (3 * X2 + 1), q61 * (3 * X2), X, R_conv2 + 1)} => b >= {2 * R_conv2 + 1}");
        Console.WriteLine($"convergent, C=f(X+4) (valid sharpening): R={R_conv4} => b >= {2 * R_conv4 + 1}");
        Console.WriteLine($"convergent, no multiple-of-3 factor (NOT valid, comparison): R={R_conv_noC} => b >= {2 * R_conv_noC + 1}");
        Console.WriteLine($"nonperiodic, C=f(X+4): R*={R_non}, cond(R*)={Cond(3 * X4 + 1, 3 * X4, X, R_non)}, cond(R*+1)={Cond(3 * X4 + 1, 3 * X4, X, R_non + 1)} => b >= {2 * R_non + 1}");
        Console.WriteLine($"registered: 38464724 -> {R_conv2 == 38464724}; 76929449 -> {2 * R_conv2 + 1 == 76929449}; 293232277 -> {R_non == 293232277}; 586464555 -> {2 * R_non + 1 == 586464555}");
        // nonperiodic with C=f(X+2) would be invalid (no input X+2 multiple of 3), just to show sensitivity
        // exact crossing in terms of b: smallest b such that bound >= 3 for b = 2R+1 odd etc.: check b=2R and 2R+1 bound values by double
        // conditional large base M = 2075 * 2^60, X = M-3
        BigInteger M = 2075 * BigInteger.Pow(2, 60); BigInteger XM = M - 3;
        Console.WriteLine($"M-3 mod 6 = {(int)(((XM % 6) + 6) % 6)} (need 5)");
        BigInteger Rm_non = LargestR(3 * (XM + 4) + 1, 3 * (XM + 4), XM);
        BigInteger Rm_conv2 = LargestR(p61 * (3 * (XM + 2) + 1), q61 * (3 * (XM + 2)), XM);
        Console.WriteLine($"X=M-3 nonperiodic: R*={Rm_non}, b >= {2 * Rm_non + 1}   (registered R*=7847581197728220254464664, b>=15695162395456440508929329)");
        Console.WriteLine($"   match R*: {Rm_non.ToString() == "7847581197728220254464664"}, match b: {(2 * Rm_non + 1).ToString() == "15695162395456440508929329"}");
        Console.WriteLine($"X=M-3 convergent with F_X (assumes F_X unchanged), C=f(X+2): R={Rm_conv2}, b >= {2 * Rm_conv2 + 1}");
        // sensitivity: how many units of b does each refinement give?
        Console.WriteLine($"difference conv f(X+4) vs f(X+2): {2 * R_conv4 - 2 * R_conv2} in b");

        // ---------- asymptotic explanation: R ~ (X+1)/6 * ((3/(C*F))^9 - 1)
        double Fd = (double)Fp / (double)Fq; double Cd = 1.0 + 1.0 / (3.0 * (89393 + 2));
        double Rapprox = (89393 + 1) / 6.0 * (Math.Pow(3.0 / (Fd * Cd), 9) - 1);
        Console.WriteLine($"floating approximation of R_conv: {Rapprox:F1}");

        // ---------- sanity: the bound P_j(m) <= F_X * C * (1+6*ceil(b/2)/(X+1))^(1/9) on all prefixes of orbits m=3..LIM
        double lnFX = Math.Log(Fd); double lnC = Math.Log(1 + 1.0 / (3.0 * 89395));
        long LIM = 2_000_000; long prefixes = 0, violations = 0; double minSlack = 1e9; long maxB = 0; long argmaxB = 0; long argSlack = 0;
        for (long m = 3; m <= LIM; m++)
        {
            long x = m; double lnP = 0; long b = 0;
            while (x >= 3)
            {
                // prefix up to current time: endpoint x >= 3
                if (b > 0)
                {
                    prefixes++;
                    double bound = lnFX + lnC + Math.Log(1 + 6.0 * ((b + 1) / 2) / 89394.0) / 9.0;
                    double slack = bound - lnP;
                    if (slack < minSlack) { minSlack = slack; argSlack = m; }
                    if (slack < -1e-12) violations++;
                    if (b > maxB) { maxB = b; argmaxB = m; }
                }
                if ((x & 1) == 1) { lnP += Math.Log(1 + 1.0 / (3.0 * x)); b++; x = (3 * x + 1) / 2; } else x /= 2;
            }
        }
        Console.WriteLine($"sanity: m=3..{LIM}: prefixes {prefixes}, violations of printed bound {violations}, min slack {minSlack:E3} at m={argSlack}, max odd count {maxB} (m={argmaxB})");
    }
}

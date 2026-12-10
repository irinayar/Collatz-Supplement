// Take-back checks: K294 (later endpoints of the 21 long-horizon starts) and the new rational figures.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

class P
{
    static BigInteger T(BigInteger v) => v.IsEven ? v / 2 : (3 * v + 1) / 2;
    static long calls = 0;
    static bool Affordable(BigInteger z, int evens, int odds, BigInteger b0, BigInteger[] p3)
    {
        calls++;
        if (z <= b0) return true;
        if (odds == 0) return false;
        // prune: even with all remaining odd reversals the origin stays too large
        if ((BigInteger.One << odds) * (z + 1) > p3[odds] * (b0 + 1)) return false;
        BigInteger n = 2 * z - 1;
        if (n % 3 == 0) { var w = n / 3; if (w > 0 && !w.IsEven && Affordable(w, evens, odds - 1, b0, p3)) return true; }
        if (evens > 0 && Affordable(2 * z, evens - 1, odds, b0, p3)) return true;
        return false;
    }
    static string Dec(BigInteger num, BigInteger den, int digits) => (num * BigInteger.Pow(10, digits) / den).ToString();
    static void Main()
    {
        BigInteger M0 = 2075 * (BigInteger.One << 60), b0 = M0 - 1;
        var p3 = new BigInteger[400]; p3[0] = 1; for (int i = 1; i < 400; i++) p3[i] = 3 * p3[i - 1];
        var claimed = new (int d, int j)[] { (173,8),(330,323),(345,342),(226,225),(286,285),(223,223),(221,212),(199,199),(234,233),(220,220),(188,185),(239,239),(279,279),(277,277),(188,188),(298,286),(218,210),(231,231),(260,260),(304,300),(287,287) };
        BigInteger n0 = BigInteger.Parse("2462450552522594384031"), step = BigInteger.Parse("110680464442257309696");
        int mismatch = 0, earlier = 0; var got = new List<string>();
        for (int i = 0; i <= 20; i++)
        {
            BigInteger n = n0 + step * i, v = n; var orbit = new List<BigInteger> { n }; int d = 0;
            while (v >= M0) { v = T(v); orbit.Add(v); d++; }
            int jf = d;
            for (int j = 8; j < d; j++)
            {
                BigInteger y = orbit[j]; int B = 0; while ((BigInteger.One << (B + 8)) * y > p3[B] * b0) B++;
                if (Affordable(y, 8, B, b0, p3)) { jf = j; break; }
            }
            if (jf < d) earlier++;
            if (d != claimed[i].d || jf != claimed[i].j) mismatch++;
            got.Add($"({d},{jf})");
            if (i == 13) Console.WriteLine($"start 13: n={n}, endpoint {orbit[d]}");
        }
        Console.WriteLine($"K294: pairs differing from the claim {mismatch}; earlier endpoint in {earlier} cases; calls {calls}");
        // core figures
        BigInteger hC = BigInteger.Parse("3178751190252793017819688653238216586"), d84 = p3[84];
        BigInteger sumN = hC * 6 + 10625, sumD = d84 * 6;                 // h_C + 10625/(2*3^85)
        Console.WriteLine($"h_C = {Dec(hC, d84, 15)}e-15; h_C+tau_C+L_tail < 0.000310246: {sumN * BigInteger.Pow(10, 20) + sumD * BigInteger.Parse("4474174388231012") < sumD * BigInteger.Parse("31024600000000000")}");
        // two-seed gain bounds
        BigInteger gn = BigInteger.Parse("866078569172165451822956590"), gd = BigInteger.Parse("834385168331080533771857328695283");
        BigInteger bn = BigInteger.Parse("47213871066083138"), bd = BigInteger.Parse("32541021564912140817102435819116037");
        BigInteger cn = 43, cd = BigInteger.Parse("5006311009986483202631143972171698");
        BigInteger ln = BigInteger.Parse("33777064197667238750029223872"), un = BigInteger.Parse("5196471415032992710937739583");
        Console.WriteLine($"g_h - b equals lower fraction: {(gn * bd - bn * gd) * bd == ln * gd * bd}; g_h + c equals upper fraction: {(gn * cd + cn * gd) * cd == un * gd * cd}");
        BigInteger H1 = BigInteger.Parse("786331650061323860965435727807529150760799598157828594"), H2 = BigInteger.Parse("786333626587735005198348986701389365941923933778428568"), H0 = BigInteger.Parse("754898073441202126309239279275147171229246384785021704");
        BigInteger d120 = p3[120];
        BigInteger tEn = BigInteger.Parse("582887297111024"), tEd = 13 * p3[66];
        Console.WriteLine($"H2-H1+tau_E = {Dec(((H2 - H1) * tEd + tEn * d120), d120 * tEd, 23)}e-23; H1-H0 = {Dec(H1 - H0, d120, 20)}e-20");
        BigInteger Q = M0 / 2;
        Console.WriteLine($"three-run share of odd starts: {Dec(BigInteger.Parse("1142407257051689200595") * 100, Q, 15)}e-15 percent");
        int[] counts = { 899380, 11264, 2816, 2816, 44, 5632, 5632, 2048, 2423 };
        Console.WriteLine($"atlas: finite sum + remainder = 1327104: {counts.Sum() + 395049 == 1327104}; enlarged {counts.Sum() + 44}; old {counts[0] + 44} = 347/512: {(counts[0] + 44) * 512L == 347L * 1327104}");
        Console.WriteLine($"N0/D < 0.469287341 and N1/D < 0.484637821: {BigInteger.Parse("26873588009068231767719482204386368748565551676647091994624") * 1000000000 < 469287341 * BigInteger.Parse("57264677067185777866979411891422555981747945628838918094848")} {BigInteger.Parse("27752628309320340458928081902264981971710322678391713562624") * 1000000000 < 484637821 * BigInteger.Parse("57264677067185777866979411891422555981747945628838918094848")}");
    }
}

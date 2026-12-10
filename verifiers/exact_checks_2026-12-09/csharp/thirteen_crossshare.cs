// Share of the root class 3 mod 4 whose first coefficient crossing (least k with 3^{a_k} < 2^k) occurs at a step k <= T,
// exact over the parity words (each residue class modulo 2^k has one word): surviving words of length T starting 11, by a count DP over the
// number of ones, in exact integers. Checks the reported 96.1492156 / 99.4027738 / 99.9045287 % at T = 32 / 64 / 100; also T = 300, 1000 (not-descended share).
using System;
using System.Numerics;

public static class CrossShare
{
    public static void Main()
    {
        int Tmax = 1000; BigInteger[] cnt = new BigInteger[Tmax + 2]; // cnt[a] = surviving words of the current length with a ones
        cnt[2] = 1; // prefix 11 (length 2): 3^1 > 2, 3^2 > 4
        BigInteger p3, p2;
        for (int k = 3; k <= Tmax; k++)
        {
            BigInteger[] nx = new BigInteger[Tmax + 2];
            for (int a = 0; a <= k - 1; a++)
            {
                if (cnt[a].IsZero) continue;
                p2 = BigInteger.Pow(2, k);
                // next letter 1: a+1 ones
                if (BigInteger.Pow(3, a + 1) > p2) nx[a + 1] += cnt[a];
                // next letter 0
                if (BigInteger.Pow(3, a) > p2) nx[a] += cnt[a];
            }
            cnt = nx;
            if (k == 32 || k == 64 || k == 100 || k == 300 || k == 1000)
            {
                BigInteger surv = 0; foreach (var c in cnt) surv += c;
                // share of 3 mod 4 = 1 - surv / 2^{k-2}, printed to 9 decimals of percent
                BigInteger scale = BigInteger.Pow(10, 11); BigInteger q = surv * scale / BigInteger.Pow(2, k - 2);
                BigInteger pct = scale - q; // share * 10^11 = percent * 10^9
                string s = pct.ToString().PadLeft(12, '0');
                double nd = Math.Exp(BigInteger.Log(surv) - (k - 2) * Math.Log(2)); Console.WriteLine("T=" + k + ": not crossed share " + nd.ToString("E3") + "; crossing by step T in " + s.Substring(0, s.Length - 9) + "." + s.Substring(s.Length - 9) + " % of 3 mod 4 (surviving words " + surv + ")");
            }
        }
    }
}

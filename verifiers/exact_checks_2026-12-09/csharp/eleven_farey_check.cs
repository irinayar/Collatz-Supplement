// Farey cone for the fourth cell: enclosures of log2(3) in integers scaled by 10^80, the two fractions
// L = A/B < beta < U = C/D with C*B - A*D = 1, the inequalities with M = 2075*2^60, and the occupation numbers.
using System;
using System.Numerics;
using System.Text;

public static class Farey
{
    // 2*atanh(1/d) = ln((d+1)/(d-1)); returns [low, high] scaled
    static BigInteger[] Atanh2(int d, BigInteger S)
    {
        BigInteger lo = 0, dd = (BigInteger)d * d, p = d; int terms = 120;
        for (int i = 0; i < terms; i++) { lo += 2 * S / ((2 * i + 1) * p); p *= dd; }
        return new BigInteger[] { lo, lo + terms + 2 };
    }
    public static string Run()
    {
        BigInteger S = BigInteger.Pow(10, 80);
        BigInteger[] l2 = Atanh2(3, S), l32 = Atanh2(5, S);
        BigInteger[] l3 = { l2[0] + l32[0], l2[1] + l32[1] };
        BigInteger A = 103768467013, B = 65470613321, C = 10439860591, D = 6586818670, M = (BigInteger)2075 << 60;
        StringBuilder sb = new StringBuilder("det " + (C * B - A * D));
        // A/B + 3/(28M) < beta  <=>  (28 M A + 3 B) * ln2 < 28 M B * ln3
        sb.Append("; lower " + ((28 * M * A + 3 * B) * l2[1] < 28 * M * B * l3[0]));
        // beta < C/D - 9/(20M)  <=>  20 M D * ln3 < (20 M C - 9 D) * ln2
        sb.Append("; upper " + (20 * M * D * l3[1] < (20 * M * C - 9 * D) * l2[0]));
        // (A+C)/(B+D) > beta + 9/(35M)
        BigInteger a = A + C, b = B + D;
        sb.Append("; m=1 excluded " + (35 * M * b * l3[1] + 9 * b * l2[1] < 35 * M * a * l2[0]));
        sb.Append("\ncandidates: p>=" + b + " j>=" + a + "; with x>=7M/4 (" + (7 * M / 4) + "): p>=" + (2 * B + D) + " j>=" + (2 * A + C));
        // first candidate: j ln2 - p ln3 > 5e-12
        BigInteger diffLo = a * l2[0] - b * l3[1];
        BigInteger e12 = BigInteger.Pow(10, 12);
        sb.Append("\nj ln2 - p ln3 > 5e-12: " + (diffLo * e12 > 5 * S) + " value about " + ((double)(diffLo * e12 / (S / 1000)) / 1000) + "e-12");
        BigInteger bb = b - 13;
        BigInteger lhs = 60 * M - bb * e12; BigInteger den = 3 * e12;
        sb.Append("\nbelow 4x at least " + ((lhs + den - 1) / den));
        BigInteger num = 3 * M * 49; BigInteger d13 = BigInteger.Pow(10, 13);
        sb.Append("; below 2^900 at least " + (num / d13 + 1));
        sb.Append("\nentropy step " + (BigInteger.Pow(10000, 10000) < BigInteger.Pow(2, 9500) * BigInteger.Pow(6309, 6309) * BigInteger.Pow(3691, 3691)));
        sb.Append("; ln2/ln3 > 6309/10000 " + (10000 * l2[0] > 6309 * l3[1]));
        sb.Append("; c<3 " + ((BigInteger)(1 << 22) - 18708 < 3 * BigInteger.Pow(3, 13)));
        return sb.ToString();
    }
}

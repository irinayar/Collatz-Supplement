// Cone consequences of the layered coefficients: exact comparisons with logarithms to 600 bits.
using System;
using System.Numerics;
using System.Text;

public static class LayerCone4
{
    static int Bits = 600;
    static BigInteger Atanh2(int den)
    {
        BigInteger one = BigInteger.One << Bits, term = one / den, sum = 0, d2 = (BigInteger)den * den;
        for (int i = 0; !term.IsZero; i++) { sum += term / (2 * i + 1); term /= d2; }
        return 2 * sum;
    }
    public static string Run()
    {
        BigInteger ln2 = Atanh2(3), ln3 = ln2 + Atanh2(5);
        BigInteger A = BigInteger.Parse("103768467013"), B = BigInteger.Parse("65470613321"), E = BigInteger.Parse("10439860591"), D = BigInteger.Parse("6586818670");
        BigInteger M = 2075 * (BigInteger.One << 60);
        // true if (j ln2 - p ln3)/p > coefN/coefD / (3 x), x = xn/xd
        Func<int, int, long, long, BigInteger, BigInteger, bool> big = delegate(int m, int n, long cn, long cd, BigInteger xn, BigInteger xd)
        {
            BigInteger j = m * A + n * E, p = m * B + n * D;
            BigInteger lhs = (j * ln2 - p * ln3) * 3 * cd * xn; BigInteger rhs = (cn * p * xd) << Bits;
            return lhs > rhs;
        };
        StringBuilder sb = new StringBuilder();
        sb.Append("K630 n/m=1092/1000, x=M, 0.6354: " + big(1000, 1092, 6354, 10000, M, 1));
        sb.Append("\nK630 n/m=1, x=1157M/1000, 0.63501: " + big(1, 1, 63501, 100000, 1157 * M, 1000));
        sb.Append("\nK630 n/m=1, x=5M/4, 0.6354: " + big(1, 1, 6354, 10000, 5 * M, 4));
        sb.Append("\nK630 n/m=1, x=1156M/1000 (just below, left larger?): " + big(1, 1, 63501, 100000, 1156 * M, 1000));
        sb.Append("\nK632 n/m=109/100, x=M, 0.63403: " + big(100, 109, 63403, 100000, M, 1));
        sb.Append("\nK632 n/m=1, x=231M/200, 0.63381: " + big(1, 1, 63381, 100000, 231 * M, 200));
        sb.Append("\nK632 n/m=1, x=5M/4, 0.63403: " + big(1, 1, 63403, 100000, 5 * M, 4));
        sb.Append("\n2A+E = " + (2 * A + E));
        return sb.ToString();
    }
}
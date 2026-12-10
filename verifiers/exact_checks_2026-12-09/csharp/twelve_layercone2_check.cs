// Cone consequences of the layered coefficients: exact comparisons with logarithms to 600 bits.
using System;
using System.Numerics;
using System.Text;

public static class LayerCone2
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
        sb.Append("sliding n/m=11/10, x=M, 0.639: " + big(10, 11, 639, 1000, M, 1));
        sb.Append("\nsliding n/m=1, x=7M/6, 0.638: " + big(1, 1, 638, 1000, 7 * M, 6));
        sb.Append("\nsliding n/m=1, x=5M/4, 0.639: " + big(1, 1, 639, 1000, 5 * M, 4));
        sb.Append("\nsliding n/m=1, x=29M/25 (below 7M/6), 0.638 left larger? " + big(1, 1, 638, 1000, 29 * M, 25));
        sb.Append("\nunion n/m=1099/1000, x=M, 0.6376: " + big(1000, 1099, 6376, 10000, M, 1));
        sb.Append("\nunion n/m=1, x=29M/25, 0.6364: " + big(1, 1, 6364, 10000, 29 * M, 25));
        sb.Append("\nunion n/m=1, x=5M/4, 0.6376: " + big(1, 1, 6376, 10000, 5 * M, 4));
        sb.Append("\nunion n/m=1, x=7M/6 would the old threshold 6M/5 also work with 0.6364? x=6M/5: " + big(1, 1, 6364, 10000, 6 * M, 5));
        sb.Append("\nunion n/m=1, x=M, 0.6376 (passes if false): " + big(1, 1, 6376, 10000, M, 1));
        sb.Append("\n2A+E = " + (2 * A + E));
        return sb.ToString();
    }
}
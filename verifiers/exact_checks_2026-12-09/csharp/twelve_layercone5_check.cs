// Cone consequences of the layered coefficients: exact comparisons with logarithms to 600 bits.
using System;
using System.Numerics;
using System.Text;

public static class LayerCone5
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
        sb.Append("K634 n/m=2179/2000, x=M, 0.633915: " + big(2000, 2179, 633915, 1000000, M, 1));
        sb.Append("\nK634 n/m=1, x=11547M/10000, 0.633761: " + big(1, 1, 633761, 1000000, 11547 * M, 10000));
        sb.Append("\nK634 n/m=1, x=5M/4, 0.633915: " + big(1, 1, 633915, 1000000, 5 * M, 4));
        sb.Append("\nK634 n/m=1, x=11546M/10000 (just below; left larger?): " + big(1, 1, 633761, 1000000, 11546 * M, 10000));
        sb.Append("\n2A+E = " + (2 * A + E));
        return sb.ToString();
    }
}
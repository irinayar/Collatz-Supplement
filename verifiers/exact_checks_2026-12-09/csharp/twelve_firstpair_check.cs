// Cone consequences of the layered coefficients: exact comparisons with logarithms to 600 bits.
using System;
using System.Numerics;
using System.Text;

public static class LayerCone3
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
        BigInteger jj = A + E, pp = B + D; BigInteger num = (jj * ln2 - pp * ln3) * 3 * M * 1000000000; BigInteger val = (num / pp) >> Bits;
        sb.Append("required coefficient for (1,1) at x=M: " + ((double)val / 1e9).ToString("F6"));
        return sb.ToString();
    }
}
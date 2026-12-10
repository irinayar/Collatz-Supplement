// Cone consequences of the layered coefficients: exact comparisons with logarithms to 600 bits.
using System;
using System.Numerics;
using System.Text;

public static class LayerCone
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
        sb.Append("n/m=67/60, x=M, 0.659: left larger " + big(60, 67, 659, 1000, M, 1));
        sb.Append("\nn/m=1, x=6M/5, 0.6584: left larger " + big(1, 1, 6584, 10000, 6 * M, 5));
        sb.Append("\nn/m=1, x=5M/4, 0.659: left larger " + big(1, 1, 659, 1000, 5 * M, 4));
        sb.Append("\nn/m=1, x=M, 0.659 (still passes if false): " + big(1, 1, 659, 1000, M, 1));
        sb.Append("\nn/m=1, x=119M/100, 0.6584 (just below 6M/5, left larger?): " + big(1, 1, 6584, 10000, 119 * M, 100));
        sb.Append("\n2A+E = " + (2 * A + E));
        return sb.ToString();
    }
}
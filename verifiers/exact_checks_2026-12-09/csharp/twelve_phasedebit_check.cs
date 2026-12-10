// Arithmetic of the phase envelope with an integer-word debit (fourth-cell count cone).
using System;
using System.Numerics;
using System.Text;

public static class PhaseDebit
{
    static int Bits = 600;
    // ln((den+1)/(den-1)) = 2 atanh(1/den), fixed point
    static BigInteger Atanh2(int den)
    {
        BigInteger one = BigInteger.One << Bits, term = one / den, sum = 0, d2 = (BigInteger)den * den;
        for (int i = 0; !term.IsZero; i++) { sum += term / (2 * i + 1); term /= d2; }
        return 2 * sum;
    }
    public static string Run()
    {
        StringBuilder sb = new StringBuilder();
        const int L = 1326, W = 51;
        BigInteger ten17 = BigInteger.Pow(10, 17); int bad = 0;
        for (int k = -(L - 1); k <= L - 1; k++)
        {
            if (k == 0) continue;
            // c = ceil(k*log2 3); test 2^c / 3^k > 1 + 10^-17
            if (k > 0) { BigInteger p = BigInteger.Pow(3, k); int c = 0; BigInteger q = 1; while (q < p) { q <<= 1; c++; } if (!(q * ten17 > p * (ten17 + 1))) bad++; }
            else { BigInteger p = BigInteger.Pow(3, -k); int a = 0; BigInteger q = 1; while ((q << 1) < p) { q <<= 1; a++; } /* c = -a, 2^-a * 3^|k| */ if (!(p * ten17 > q * (ten17 + 1))) bad++; }
        }
        sb.Append("phase gap failures " + bad);
        double beta = Math.Log(3) / Math.Log(2); double[] f = new double[2 * L + 1];
        for (int k = -L; k <= L; k++) { double x = k * beta; f[k + L] = Math.Pow(2, -(x - Math.Floor(x))); }
        double best = 0; for (int h = 0; h < L; h++) { double s = 0; for (int i = 0; i < L; i++) s += f[i - h + L]; if (s > best) best = s; }
        sb.Append("\nS/L " + (best / L).ToString("F12"));
        BigInteger N = 0; BigInteger[] ch = { 1, 51, 1275, 20825 }; for (int u = 0; u <= 3; u++) N += ch[u] * BigInteger.Pow(4, u); N *= W;
        sb.Append("\nN " + N);
        BigInteger M = 2075 * (BigInteger.One << 60);
        sb.Append("\nfloor(47 beta)=" + (int)Math.Floor(47 * beta) + " 2^75>9M " + ((BigInteger.One << 75) > 9 * M) + " 4Cx<9M " + (4 * (2 * M + 2) * (ten17 + 1) < 9 * M * ten17));
        double coeff = (1 + 1e-17) * ((best - 26) / L + (69023655.0 + L) / 72057431978.0);
        sb.Append("\ncoefficient " + coeff.ToString("F12") + " (S-26)>=L/2 " + (best - 26 >= L / 2.0));
        // logarithms
        BigInteger ln2 = Atanh2(3);                 // ln 2
        BigInteger ln3 = ln2 + Atanh2(5);           // ln 3 = ln 2 + ln(3/2)
        BigInteger A = BigInteger.Parse("103768467013"), B = BigInteger.Parse("65470613321"), E = BigInteger.Parse("10439860591"), D = BigInteger.Parse("6586818670");
        sb.Append("\nEB-AD=" + (E * B - A * D));
        // test (j ln2 - p ln3)/p against 704/(3000 x), x = xn/xd
        Func<int, int, BigInteger, BigInteger, int> cmp = delegate(int m, int n, BigInteger xn, BigInteger xd)
        {
            BigInteger j = m * A + n * E, p = m * B + n * D;
            BigInteger lhs = (j * ln2 - p * ln3) * 3000 * xn; BigInteger rhs = (704 * p * xd) << Bits;
            return lhs.CompareTo(rhs);
        };
        sb.Append("\n(m,n)=(6,7), x=M: lhs>rhs " + (cmp(6, 7, M, 1) > 0));
        sb.Append("\n(m,n)=(1,1), x=77M/60: lhs>rhs " + (cmp(1, 1, 77 * M, 60) > 0));
        sb.Append("\n(m,n)=(1,1), x=M passes (lhs<rhs) " + (cmp(1, 1, M, 1) < 0));
        sb.Append("\n(m,n)=(1,1), x=76M/60: lhs>rhs " + (cmp(1, 1, 76 * M, 60) > 0));
        sb.Append("\n2A+E=" + (2 * A + E) + " 2B+D=" + (2 * B + D) + " B+D-13=" + (B + D - 13));
        sb.Append("\nA ln2 - B ln3 >0 " + (A * ln2 - B * ln3 > 0) + ", E ln2 - D ln3 >0 " + (E * ln2 - D * ln3 > 0));
        BigInteger cnum = (BigInteger.One << 22) - 18708; sb.Append("\nc=" + cnum + "/3^13 =" + ((double)cnum / Math.Pow(3, 13)).ToString("F6"));
        return sb.ToString();
    }
}
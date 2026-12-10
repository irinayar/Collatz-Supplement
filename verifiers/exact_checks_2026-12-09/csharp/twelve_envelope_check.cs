// Exact envelope S/L of the phase weights (rolling sum, integers) and the six conservative caps.
using System;
using System.Numerics;
using System.Text;

public static class Envelope
{
    public static string Run()
    {
        StringBuilder sb = new StringBuilder(); int L = 9600;
        // f(k) = 2^{floor(k beta)}/3^k with beta = log2 3; exact via bit lengths
        BigInteger[] p3 = new BigInteger[L]; p3[0] = 1; for (int i = 1; i < L; i++) p3[i] = p3[i - 1] * 3;
        int[] bl = new int[L]; for (int i = 0; i < L; i++) { int b = 0; BigInteger t = p3[i]; while (!t.IsZero) { t >>= 1; b++; } bl[i] = b; }
        int u = L - 1; BigInteger D = (BigInteger.One << bl[u]) * p3[u];
        BigInteger[] w = new BigInteger[2 * u + 1];
        for (int k = -u; k <= u; k++)
        {
            BigInteger v;
            if (k == 0) v = D;
            else if (k > 0) v = (D / p3[k]) * (BigInteger.One << (bl[k] - 1));                 // f(a) = 2^(B_a-1)/3^a
            else { int a = -k; v = (D / (BigInteger.One << bl[a])) * p3[a]; }                  // f(-a) = 3^a/2^B_a
            w[k + u] = v;
        }
        BigInteger s = 0; for (int i = 0; i < L; i++) s += w[i]; BigInteger mx = s; int bh = 0;
        for (int i = 1; i < L; i++) { s += w[i + L - 1] - w[i - 1]; if (s > mx) { mx = s; bh = i; } }
        // window sum_{t=0}^{L-1} f(t-h): index t-h+u ; start i corresponds to h = u... report floor of S/L * 10^15
        BigInteger scaled = mx * BigInteger.Pow(10, 15) / (D * L);
        sb.Append("exact S/L * 1e15 floor = " + scaled + " (claimed 721577527602666) at window start index " + bh + " (h=" + (u - bh - 0) + "?)\n");
        // conservative caps with S_upper/L = 721577528/1e9
        object[,] rows = { { 290, "1395674610866", "length 2M+2" }, { 286, "1482264627733", "mod3 2M+2" }, { 290, "1389096194136", "joint 2M+2" }, { 290, "1358349439739", "length 5M/4" }, { 287, "1533816995659", "mod3 5M/4" }, { 290, "1355030721330", "joint 5M/4" } };
        BigInteger W = 48, Q = 64, b0 = BigInteger.Parse("72057431978"), rn = BigInteger.Pow(10, 17) + 1, rd = BigInteger.Pow(10, 17);
        for (int r = 0; r < 6; r++)
        {
            BigInteger K = (int)rows[r, 0], A = BigInteger.Parse((string)rows[r, 1]);
            // cap = rho*(S/L - U/L + (A/(W Q) + L)/b0), U = (L-W+1)K/(W Q)
            BigInteger Ln = L;
            // common denominator: 1e9 * (W Q) * L * b0
            BigInteger den = BigInteger.Pow(10, 9) * W * Q * Ln * b0;
            BigInteger term1 = 721577528 * W * Q * Ln * b0;                                    // S/L
            BigInteger term2 = (Ln - W + 1) * K * BigInteger.Pow(10, 9) * Ln * b0 / Ln;       // U/L = (L-W+1)K/(W Q L)  -> times den
            // U/L * den = (L-W+1) K /(W Q L) * 1e9 W Q L b0 = (L-W+1) K 1e9 b0
            term2 = (Ln - W + 1) * K * BigInteger.Pow(10, 9) * b0;
            BigInteger term3 = (A * BigInteger.Pow(10, 9) * Ln + Ln * W * Q * BigInteger.Pow(10, 9) * Ln) ;      // (A/(WQ) + L)/b0 * den = (A/(WQ)+L) * 1e9 W Q L = (A + L W Q) * 1e9 L
            term3 = (A + Ln * W * Q) * BigInteger.Pow(10, 9) * Ln;
            BigInteger num = (term1 - term2 + term3) * rn, dd = den * rd;
            BigInteger lo = num * BigInteger.Pow(10, 12) / dd; BigInteger hi = lo + 1;
            sb.Append(rows[r, 2] + ": cap in [" + lo + "," + hi + "] /1e12\n");
        }
        return sb.ToString();
    }
}
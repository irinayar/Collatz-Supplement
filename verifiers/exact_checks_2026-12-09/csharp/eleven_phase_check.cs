// Recursion with image width H_r = 3^r + ceil((3/2)^r) (H_0 = 1) for all states and for odd states,
// against 5 and 4 times (9659/5000)^L/sqrt(L+1) in exact integers; the four phase rows; the tail coefficient.
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

public static class PhaseOcc
{
    static int CeilLog2(BigInteger v) { int bits = 0; BigInteger t = v - 1; while (t > 0) { t >>= 1; bits++; } return bits; }
    public static string Run(int max)
    {
        double a = Math.Log(2.0) / Math.Log(3.0), g = -a * Math.Log(a, 2.0) - (1 - a) * Math.Log(1 - a, 2.0);
        BigInteger[] B = new BigInteger[max + 1], O = new BigInteger[max + 1]; B[0] = 1; O[0] = 1;
        BigInteger[] row = { 1 }; List<BigInteger> H = new List<BigInteger>(); List<int> M = new List<int>(); BigInteger p3 = 1;
        int bad = 0; double supW = 0, supO = 0;
        BigInteger n = 1, d = 1; // (9659/5000)^L = n/d
        for (int L = 1; L <= max; L++)
        {
            BigInteger[] prev = row; row = new BigInteger[L + 1]; row[0] = 1; row[L] = 1; for (int r = 1; r < L; r++) row[r] = prev[r - 1] + prev[r];
            while (H.Count <= L)
            {
                int r = H.Count; BigInteger two = BigInteger.One << r;
                BigInteger h = r == 0 ? BigInteger.One : p3 + (p3 + two - 1) / two;
                H.Add(h); M.Add(CeilLog2(h)); p3 *= 3;
            }
            BigInteger w = L, o = L;
            for (int r = 0; r <= L; r++)
            {
                BigInteger v = M[r] < L ? B[M[r]] : H[r];
                w += BigInteger.Min(row[r], v);
                if (r >= 1) o += BigInteger.Min(prev[r - 1], v);
            }
            B[L] = BigInteger.Min(BigInteger.One << L, w); O[L] = BigInteger.Min(BigInteger.One << (L - 1), o);
            n *= 9659; d *= 5000;
            if (L <= 511)
            {
                // B^2 (L+1) d^2 <= 25 n^2 and O^2 (L+1) d^2 <= 16 n^2
                if (B[L] * B[L] * (L + 1) * d * d > 25 * n * n) bad++;
                if (O[L] * O[L] * (L + 1) * d * d > 16 * n * n) bad++;
            }
            double rw = Math.Pow(2.0, BigInteger.Log(B[L]) / Math.Log(2.0) - g * L + 0.5 * Math.Log(L + 1.0, 2.0));
            double ro = Math.Pow(2.0, BigInteger.Log(O[L]) / Math.Log(2.0) - g * L + 0.5 * Math.Log(L + 1.0, 2.0));
            if (rw > supW) supW = rw; if (ro > supO) supO = ro;
        }
        StringBuilder sb = new StringBuilder("base failures to 511: " + bad + "; sup W/f " + supW.ToString("F4") + " (8), sup O/f " + supO.ToString("F4") + " (6) up to L=" + max);
        double q = Math.Pow(3, -g), q0 = 0.353, K = 1.95 * 1.07 * q0 * q0 / (1 - q0), t = 0.6;
        double[] low = { 0.403, 0.311, 0.240, 0.185 }, hi = { 1.65, 1.89, 2.16, 2.46 };
        sb.Append("\nq=" + q.ToString("F6") + " 2^(1.01g)=" + Math.Pow(2, 1.01 * g).ToString("F4"));
        for (int k = 0; k < 4; k++)
        {
            double lo = K * Math.Pow(q0, k / 4.0) + 0.0001, h = 0.84 * Math.Pow(1.711, 1 + (k + 1) / 4.0);
            double W = 8 * low[k] + hi[k] / (1 - t) + 0.001, Od = 8 * low[k] + hi[k] * (0.631 / (1 - t) + t / (512 * (1 - t) * (1 - t))) + 0.001;
            sb.Append("\nk=" + k + " low " + lo.ToString("F4") + "<=" + low[k] + " high " + h.ToString("F4") + "<=" + hi[k] + " W " + W.ToString("F4") + " O " + Od.ToString("F4"));
        }
        double sum8 = 0; for (int i = 0; i < 8; i++) sum8 += 8.0 / (8 + i);
        double coef = 2 * Math.Pow(2, -3 * g) * sum8 / (1 - Math.Pow(2, g - 1));
        int first = 0; for (int J = 3; J < 300; J++) if (48 * Math.Pow(2, (g - 1) * J) / Math.Sqrt(J - 2.0) < Math.Log(1.5)) { first = J; break; }
        sb.Append("\ncoefficient " + coef.ToString("F3") + " (48); first J below ln 3/2: " + first + "; at 76 " + (48 * Math.Pow(2, (g - 1) * 76) / Math.Sqrt(74.0)).ToString("F4"));
        return sb.ToString();
    }
}
